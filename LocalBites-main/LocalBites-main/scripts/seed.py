"""Load checked City of Toronto records through the API. No overwrites on repeat runs."""
import argparse
import json
import os
from pathlib import Path
import urllib.request
import urllib.error

def request(base, path, method="GET", obj=None):
    headers = {"Accept": "application/json"}
    api_key = os.environ.get("LOCALBITES_API_KEY")
    if api_key:
        headers["x-api-key"] = api_key
    data = None
    if obj is not None:
        headers["Content-Type"] = "application/json"
        data = json.dumps(obj).encode()
    req = urllib.request.Request(base.rstrip("/") + "/api/v1/" + path,
                                 data=data, headers=headers, method=method)
    try:
        with urllib.request.urlopen(req, timeout=30) as resp:
            b = resp.read()
            return json.loads(b) if b else None
    except urllib.error.HTTPError as error:
        raise RuntimeError(f"{method} {path} -> {error.code}: {error.read().decode()}") from error

def list_all(base, resource):
    result, page = [], 1
    while True:
        batch = request(base, f"{resource}?page={page}&pageSize=100")
        result.extend(batch)
        if len(batch) < 100:
            return result
        page += 1

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--base-url", default="http://localhost:5080")
    parser.add_argument("--data", type=Path, default=Path(__file__).resolve().parents[1] / "data" / "seed.json")
    args = parser.parse_args()
    dataset = json.loads(args.data.read_text(encoding="utf-8"))
    mappings = {}
    for resource, dependency, id_field in (
        ("locations", None, None),
        ("restaurants", "locations", "locationId"),
        ("inspections", "restaurants", "restaurantId"),
    ):
        existing = {item["sourceId"]: item for item in list_all(args.base_url, resource)
                    if item.get("sourceId")}
        mappings[resource] = {}
        created = 0
        for row in dataset[resource]:
            item = dict(row)
            source_id = item["sourceId"]
            if source_id in existing:
                saved = existing[source_id]
            else:
                if dependency:
                    ref = item.pop(id_field)
                    item[id_field] = mappings[dependency][ref]
                saved = request(args.base_url, resource, "POST", item)
                created += 1
            mappings[resource][source_id] = saved["id"]
        print(f"{resource}: {created} created, {len(dataset[resource]) - created} already present")
    print("Seed completed. Read the dataset attribution in data/README.md.")

if __name__ == "__main__":
    main()
