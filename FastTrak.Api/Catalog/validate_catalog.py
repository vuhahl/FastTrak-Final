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
    fields = ("schemaVersion", "catalogVersion", "restaurantId", "market", "source", "items")
    if isinstance(catalog, dict) and "choiceGroups" in catalog:
        fields += ("choiceGroups",)
    require_fields(catalog, fields, "catalog")
    require(type(catalog["schemaVersion"]) is int and catalog["schemaVersion"] in (1, 2),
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
    web_table = catalog["schemaVersion"] == 2
    publication = None if web_table and source["publishedOn"] is None else parse_date(source["publishedOn"], "source.publishedOn")
    review = parse_date(source["reviewedOn"], "source.reviewedOn")
    require((publication is None or publication <= review) and review <= release_date, "source dates are out of order")

    items = catalog["items"]
    require(isinstance(items, list) and items, "items must be a nonempty array")
    items_by_id = {}
    for index, item in enumerate(items):
        location = f"items[{index}]"
        require_fields(item, ("id", "name", "serving", "availability", "sourceSection" if web_table else "sourcePage", "nutrition"),
                       location)
        item_id = item["id"]
        require(is_slug(item_id), f"{location}.id must be a lowercase slug")
        require(item_id not in items_by_id, f"duplicate item id: {item_id}")
        items_by_id[item_id] = item

        for field in ("name", "serving"):
            require(isinstance(item[field], str) and item[field].strip(),
                    f"{location}.{field} must be nonempty text")
        availability = ("listed",) if web_table else ("permanent", "limited-time")
        require(item["availability"] in availability,
                f"{location}.availability is unsupported")
        if web_table:
            require(isinstance(item["sourceSection"], str) and item["sourceSection"].strip(),
                    f"{location}.sourceSection must name the table section")
        else:
            require(type(item["sourcePage"]) is int and item["sourcePage"] >= 1,
                    f"{location}.sourcePage must be a positive integer")

        nutrition = item["nutrition"]
        require_fields(nutrition, NUTRIENTS, f"{location}.nutrition")
        for field, value in nutrition.items():
            # Null is unavailable. Zero remains a measured value.
            require(value is None or (type(value) in (int, float) and 0 <= value < float("inf")),
                    f"{location}.nutrition.{field} must be a nonnegative finite number or null")


    validate_choice_groups(catalog.get("choiceGroups", []), items_by_id)


def validate_choice_groups(groups, items):
    require(isinstance(groups, list), "choiceGroups must be an array")
    group_ids = set()
    assigned_items = set()
    for index, group in enumerate(groups):
        location = f"choiceGroups[{index}]"
        require_fields(group, ("id", "name", "label", "options"), location)
        group_id = group["id"]
        require(is_slug(group_id) and group_id not in group_ids, f"{location} has an invalid or duplicate id")
        group_ids.add(group_id)
        for field in ("name", "label"):
            require(isinstance(group[field], str) and group[field].strip(), f"{location}.{field} must be nonempty text")

        options = group["options"]
        require(isinstance(options, list) and len(options) >= 2, f"{location} needs at least two options")
        labels = set()
        servings = set()
        for option in options:
            require_fields(option, ("label", "itemId"), f"{location}.options")
            label = option["label"]
            item_id = option["itemId"]
            require(isinstance(label, str) and label.strip() and label not in labels,
                    f"{location} has an invalid or duplicate option label")
            require(is_slug(item_id) and item_id in items and item_id not in assigned_items,
                    f"{location} references an unknown or previously assigned item")
            labels.add(label)
            assigned_items.add(item_id)
            item = items[item_id]
            servings.add((item["serving"], item["availability"]))
        require(len(servings) == 1, f"{location} options must have the same serving and availability")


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
