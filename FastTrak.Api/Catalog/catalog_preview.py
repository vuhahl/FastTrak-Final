"""Rehearse publishing the Dunkin pilot without rebuilding the app or API."""

import argparse
from hashlib import sha256
from http.server import BaseHTTPRequestHandler, HTTPServer
import json
import os
from pathlib import Path
from tempfile import NamedTemporaryFile

from validate_catalog import require, unique_fields, validate


MAX_BYTES = 64 * 1024
ROUTE = "/api/v1/catalog/pilot/dunkin"


def read_snapshot(path):
    with path.open("rb") as source:
        contents = source.read(MAX_BYTES + 1)
    require(len(contents) <= MAX_BYTES, "snapshot exceeds 64 KiB")
    document = json.loads(contents.decode("utf-8"), object_pairs_hook=unique_fields)
    validate(document)
    require(document["restaurantId"] == "dunkin", "pilot requires the Dunkin catalog")
    return document, contents


def publish(candidate, live):
    document, contents = read_snapshot(candidate)
    pending = None
    try:
        # Keep the temporary file on the same volume as the served snapshot.
        with NamedTemporaryFile(dir=live.parent, delete=False) as output:
            pending = Path(output.name)
            output.write(contents)
        os.replace(pending, live)
    finally:
        if pending is not None:
            pending.unlink(missing_ok=True)
    print(f"Published {document['catalogVersion']} ({len(document['items'])} items)")


def serve(live, port):
    class CatalogHandler(BaseHTTPRequestHandler):
        def setup(self):
            self.request.settimeout(5)
            super().setup()

        def do_GET(self):
            if self.path != ROUTE:
                self.send_error(404)
                return

            try:
                _, contents = read_snapshot(live)
            except (OSError, ValueError, RecursionError):
                self.send_error(503, "No valid catalog is available")
                return

            tag = '"' + sha256(contents).hexdigest().upper() + '"'
            candidates = set(value.strip() for value in self.headers.get("If-None-Match", "").split(","))
            unchanged = bool(candidates.intersection(("*", tag, "W/" + tag)))
            self.send_response(304 if unchanged else 200)
            self.send_header("ETag", tag)
            self.send_header("Cache-Control", "no-cache")
            self.send_header("X-Content-Type-Options", "nosniff")
            if not unchanged:
                self.send_header("Content-Type", "application/json")
                self.send_header("Content-Length", str(len(contents)))
            self.end_headers()
            if not unchanged:
                self.wfile.write(contents)

    with HTTPServer(("127.0.0.1", port), CatalogHandler) as server:
        print(f"Pilot listening on http://127.0.0.1:{server.server_port}{ROUTE}", flush=True)
        server.serve_forever()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    commands = parser.add_subparsers(dest="command", required=True)
    publish_command = commands.add_parser("publish")
    publish_command.add_argument("candidate", type=Path)
    publish_command.add_argument("live", type=Path)
    serve_command = commands.add_parser("serve")
    serve_command.add_argument("live", type=Path)
    serve_command.add_argument("--port", type=int, default=5050)
    args = parser.parse_args()

    try:
        if args.command == "publish":
            publish(args.candidate, args.live)
        else:
            serve(args.live, args.port)
    except KeyboardInterrupt:
        return
    except (OSError, ValueError, RecursionError) as error:
        parser.exit(1, f"Catalog rehearsal failed: {error}\n")


if __name__ == "__main__":
    main()
