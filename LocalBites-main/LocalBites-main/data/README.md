# Authentic seed data
Source: City of Toronto Open Data, DineSafe, https://open.toronto.ca/dataset/dinesafe/
License: Open Government Licence - Toronto, https://www.toronto.ca/city-government/data-research-maps/open-data/open-data-licence/
Data accessed November 28, 2026 (Toronto time).
CKAN resource ID: 75dbb3ff-8281-4f03-9de2-bd1214761302
Retrieval endpoint: https://ckan0.cf.opendata.inter.prod-toronto.ca/api/3/action/datastore_search?resource_id=75dbb3ff-8281-4f03-9de2-bd1214761302&limit=2000
Four pages (offset 0, 2000, 4000, 6000) were retrieved. Selected establishments with “restaurant” in the name and a non-empty address, establishment ID, date and status, grouped by establishment ID, then selected up to 30 distinct establishments with the most recent available dated record in that subset. One representative inspection record per establishment is included. The extraction is not a comprehensive listing and must not be interpreted as an official current food-safety rating.
Original source fields used are retained in source-records.json. The seed contains three resource objects per establishment. Names, phones, coordinates, inspection dates and statuses are from the actual source records, not fabricated. City and province follow the dataset jurisdiction. The literal missing-unit placeholder “None” is stripped from address strings; postal code is extracted if present.
The seed uses sourceId references for links; scripts/seed.py replaces those references with API-created IDs.
If sharing the dataset or UI, attribute City of Toronto Open Data / DineSafe and show the inspection date. The inspection records may be outdated. This project is an educational demo, not the official DineSafe service.
