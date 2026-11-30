"""Validate a FastTrak pilot snapshot locally without network or database access."""

import argparse
from datetime import date
import json
from pathlib import Path
import re
from urllib.parse import urlsplit


NUTRIENTS = (
    "caloriesKcal",
    "proteinGrams",
    "carbohydrateGrams",
    "fatGrams",
    "sodiumMilligrams",
)


def require(condition, message):
    if not condition:
        raise ValueError(message)


def require_fields(value, expected, location):
    require(isinstance(value, dict), f"{location} must be an object")
    require(value.keys() == set(expected), f"{location} has missing or unknown fields")


def unique_fields(pairs):
    result = {}
    for key, value in pairs:
        require(key not in result, f"duplicate JSON field: {key}")
        result[key] = value
    return result


def parse_date(value, location):
    require(isinstance(value, str) and re.fullmatch(r"[0-9]{4}-[0-9]{2}-[0-9]{2}", value),
            f"{location} must use YYYY-MM-DD")
    return date.fromisoformat(value)


def is_slug(value):
    return isinstance(value, str) and re.fullmatch(r"[a-z0-9]+(?:-[a-z0-9]+)*", value)


def validate(catalog):
    require_fields(catalog, ("schemaVersion", "catalogVersion", "restaurantId", "market",
                             "source", "items"), "catalog")
    require(type(catalog["schemaVersion"]) is int and catalog["schemaVersion"] == 1,
            "unsupported schemaVersion")
    version = catalog["catalogVersion"]
    require(isinstance(version, str) and re.fullmatch(r"[0-9]{4}-[0-9]{2}-[0-9]{2}\.[1-9][0-9]*", version),
            "catalogVersion must use YYYY-MM-DD.revision")
    release_date = parse_date(version.partition(".")[0], "catalogVersion")
    require(is_slug(catalog["restaurantId"]), "invalid restaurantId")
    require(catalog["market"] == "US", "only US is supported by this pilot")

    source = catalog["source"]
    require_fields(source, ("url", "publishedOn", "reviewedOn"), "source")
    require(isinstance(source["url"], str), "source.url must be text")
    url = urlsplit(source["url"])
    require(url.scheme == "https" and url.hostname and not url.username and not url.password,
            "source.url must be an HTTPS URL without credentials")
    publication = parse_date(source["publishedOn"], "source.publishedOn")
    review = parse_date(source["reviewedOn"], "source.reviewedOn")
    require(publication <= review <= release_date, "source dates are out of order")

    items = catalog["items"]
    require(isinstance(items, list) and items, "items must be a nonempty array")
    seen = set()
    for index, item in enumerate(items):
        location = f"items[{index}]"
        require_fields(item, ("id", "name", "serving", "availability", "sourcePage", "nutrition"),
                       location)
        item_id = item["id"]
        require(is_slug(item_id), f"{location}.id must be a lowercase slug")
        require(item_id not in seen, f"duplicate item id: {item_id}")
        seen.add(item_id)

        for field in ("name", "serving"):
            require(isinstance(item[field], str) and item[field].strip(),
                    f"{location}.{field} must be nonempty text")
        require(item["availability"] in ("permanent", "limited-time"),
                f"{location}.availability is unsupported")
        require(type(item["sourcePage"]) is int and item["sourcePage"] >= 1,
                f"{location}.sourcePage must be a positive integer")

        nutrition = item["nutrition"]
        require_fields(nutrition, NUTRIENTS, f"{location}.nutrition")
        for field, value in nutrition.items():
            # Null is unavailable. Zero remains a measured value.
            require(value is None or (type(value) in (int, float) and 0 <= value < float("inf")),
                    f"{location}.nutrition.{field} must be a nonnegative finite number or null")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("snapshot", type=Path)
    args = parser.parse_args()
    try:
        with args.snapshot.open(encoding="utf-8") as source:
            catalog = json.load(source, object_pairs_hook=unique_fields)
        validate(catalog)
    except (OSError, ValueError) as error:
        parser.exit(1, f"Invalid catalog: {error}\n")
    print(f"Valid catalog: {catalog['restaurantId']} {catalog['catalogVersion']} ({len(catalog['items'])} items)")


if __name__ == "__main__":
    main()
