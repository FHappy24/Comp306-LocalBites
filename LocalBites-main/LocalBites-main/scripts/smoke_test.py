"""Exercise all 18 REST operations using temporary test records; never edit the seed records."""
import argparse
import json
import os
import urllib.request
import urllib.error
from datetime import date
from uuid import uuid4

def req(base, method, path, expected, body=None):
    headers = {"Accept": "application/json"}
    if os.environ.get("LOCALBITES_API_KEY"):
        headers["x-api-key"] = os.environ["LOCALBITES_API_KEY"]
    data = None
    if body is not None:
        headers["Content-Type"] = "application/json"
        data = json.dumps(body).encode()
    request = urllib.request.Request(base.rstrip("/") + "/api/v1/" + path,
                                     data=data, method=method, headers=headers)
    try:
        with urllib.request.urlopen(request, timeout=30) as response:
            status, raw = response.status, response.read()
    except urllib.error.HTTPError as error:
        status, raw = error.code, error.read()
    assert status == expected, f"{method} {path}: expected {expected}, got {status}: {raw.decode()}"
    print(f"PASS {method:6} {path:55} {status}")
    return json.loads(raw) if raw else None

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--base-url", default="http://localhost:5080")
    args = parser.parse_args()
    b = args.base_url
    tag = "TEST-" + uuid4().hex[:8]
    cleanup = []
    try:
        # POST in dependency order. GET ALL is exercised after creation so a q filter
        # matches test records even when the table contains many real records.
        loc_body = {"address": tag + " test address", "city":"Toronto", "province":"Ontario", "postalCode":"TEST"}
        loc = req(b, "POST", "locations", 201, loc_body)
        lid = loc["id"]; cleanup.append(("locations", lid))
        rest_body = {"name": tag + " test restaurant", "locationId": lid, "phone": "555-0100"}
        rest = req(b, "POST", "restaurants", 201, rest_body)
        rid = rest["id"]; cleanup.append(("restaurants", rid))
        ins_body = {"restaurantId": rid, "inspectionDate": date.today().isoformat(), "status":"TEST"}
        ins = req(b, "POST", "inspections", 201, ins_body)
        iid = ins["id"]; cleanup.append(("inspections", iid))

        for resource, ident, original, updated, patch, filter_query in [
            ("locations",lid,loc_body,{**loc_body,"address":tag+" updated address","postalCode":"TEST2"},
             {"city":"Test City"},f"q={tag}"),
            ("restaurants",rid,rest_body,{"name":tag+" updated restaurant","locationId":lid},
             {"name":tag+" patched restaurant"},f"q={tag}"),
            ("inspections",iid,ins_body,{**ins_body,"status":"TEST_REPLACED"},
             {"status":"TEST_PATCHED"},f"restaurantId={rid}"),
        ]:
            rows = req(b,"GET",f"{resource}?{filter_query}",200)
            assert any(x["id"]==ident for x in rows), "GET ALL omitted new item"
            item = req(b,"GET",f"{resource}/{ident}",200)
            assert item["id"] == ident
            item = req(b,"PUT",f"{resource}/{ident}",200,updated)
            assert all(item[k]==v for k,v in updated.items()), "PUT did not replace all fields"
            if resource=="restaurants": assert item.get("phone") is None, "PUT did not clear omitted optional value"
            previous=dict(item)
            item = req(b,"PATCH",f"{resource}/{ident}",200,patch)
            assert all(item[k]==v for k,v in patch.items()), "PATCH did not apply updates"
            assert all(item[k]==v for k,v in previous.items() if k not in patch), "PATCH changed unrelated fields"

        req(b,"DELETE",f"locations/{lid}",409)
        req(b,"POST","restaurants",400,{"name":"Invalid restaurant","locationId":"missing"})
        req(b,"POST","inspections",400,{"restaurantId":rid,"status":"TEST"})
        for resource, ident in reversed(cleanup):
            req(b,"DELETE",f"{resource}/{ident}",204)
            req(b,"GET",f"{resource}/{ident}",404)
        cleanup.clear()
        print("All 18 core operations and extra validation tests passed.")
    finally:
        for resource, ident in reversed(cleanup):
            try: req(b,"DELETE",f"{resource}/{ident}",204)
            except Exception: pass

if __name__ == "__main__":
    main()
