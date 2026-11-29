# LocalBites — COMP306 Group Project

A restaurant discovery REST API for Toronto. This implementation deliberately uses the City of Toronto's DineSafe open data: restaurants, their locations and historical inspection snapshots. This is a practical adjustment from the proposal's menu/cuisine idea because these three resources have authentic, attributable data that is readily available. There are 30 records for EACH resource (90 total, in one DynamoDB table). No invented menu items or prices. See `data/README.md`.

## Project status

The LocalBites REST API and its AWS infrastructure have been implemented and deployed. The deployed Swagger interface has been accessed successfully through the ECS task's public IP. The repository contains the registered ECS task definition and the deployed API test output; the labelled AWS screenshots are maintained separately in the group's submission DOCX.

### Completed backend and cloud work

| Complementary document | Deliverable | Status / evidence |
|---|---|---|
| 1.2 | Cloud DynamoDB table with authentic data | Created and populated; dataset contains 90 records (30 per resource). Screenshots in the submission DOCX. |
| 2.1 | Docker image pushed to Amazon ECR | Image `localbites-api:1.0` in private ECR repository. Screenshots in the submission DOCX. |
| 2.2 | Registered ECS task definition referencing ECR | `2.2ECSTaskDefinition.json` (actual AWS export; use the revision recorded there). |
| 2.3 | One ECS Fargate task started and reached RUNNING | Deployed API accessible via its public IP; ECS screenshots in the submission DOCX. |
| 2.4 | Six HTTP operations per controller (18 total) against deployed API | Deployed test results: `2.4_ECS_API_Test_Results.txt`. Confirm the final PASS summary and retain the screenshots of all operations for submission. |

The AWS resources are managed separately from GitHub. Deployment status above records the completed deployment, not a guarantee that the task is still running when this repository is cloned.

### Remaining group work

- **3.1.1–3.1.4:** Apigee API proxy targeting LocalBites; API product; three registered developers; developer app linked to the product.
- **3.2.1–3.2.3:** VerifyAPIKey policy, with a valid key accepted and missing/invalid keys rejected.
- **3.3.1–3.3.2:** Publish a public developer portal and API documentation.
- **Marking scheme 2.16:** Consumer client demonstrating all 18 required operations through the published API with an API key.
- Complete the report, presentation, local demonstration, submission evidence and cloud cleanup after the group has finished testing.

## What is included

- ASP.NET Core Web API targeting .NET 8, with three explicit resource controllers.
- GET all, GET by ID, POST, PUT (full replacement), PATCH (partial object), DELETE — 18 operations.
- Generic repository interface and DynamoDB implementation; three models and four DTOs per resource; AutoMapper profile.
- Input validation, conditional writes, reference checks, pagination, sorting, keyword/relationship filters, consistent error status codes.
- Swagger/OpenAPI, Dockerfile, DynamoDB Local Compose file, authentic seed dataset, import and smoke-test scripts.
- No AWS keys, database passwords or Apigee keys are required in source code. Deployment identifiers in the registered task definition are not credentials.

## 1. Run the backend locally (Windows)

Install .NET 8 SDK (Visual Studio 2022 ASP.NET and web development workload or command line), Docker Desktop, and Python 3. From PowerShell in the LocalBites folder:

```powershell
docker compose up -d
dotnet restore
dotnet build
dotnet run --project LocalBites.Api
```

Wait for the API to start at http://localhost:5080. Open http://localhost:5080/swagger in a browser. The Development configuration uses DynamoDB Local at localhost:8000 and creates the table if absent. No AWS account or paid AWS resources are needed. For Visual Studio, open LocalBites.sln and start the LocalBites.Api profile; run DynamoDB Local first.

In a second PowerShell at the LocalBites folder:

```powershell
py -3 scripts/seed.py
py -3 scripts/smoke_test.py
```

Use `python` or `python3` instead of `py -3` if appropriate for your installed Python. The importer adds records using the API, preserves links and skips existing source IDs; it does not reset existing changes. Smoke tests add temporary records, verify all 18 operations and expected failures, and delete only those temporary records.

To stop local services: Ctrl+C on the API terminal, then `docker compose down` (keeps database volume). Do not remove the volume before the live demonstration unless you are intentionally rebuilding it. If the Compose configuration uses `-inMemory`, data is temporary and needs to be seeded again after restarting the container.

Windows troubleshooting: if the `latest` DynamoDB Local image fails with a missing `dynamodblocal` user, use the tested image tag `amazon/dynamodb-local:3.3.1` in `docker-compose.yml`. If the API hangs during startup, check `docker compose logs dynamodb-local`; a SQLite database-file error generally indicates volume permissions. Resolve the volume issue or use in-memory mode for a disposable local demo.

## 2. REST API contract

Local API base URL: `http://localhost:5080/api/v1`. Deployed API base URL: `http://CURRENT_ECS_PUBLIC_IP:8080/api/v1`. Obtain the current public IP from the AWS deployment owner. Apigee should expose the same resource paths; configure the proxy base path and forwarding so these routes reach the backend without duplicated prefixes.

| Resource | Path | Fields for POST / PUT |
|---|---|---|
| Locations | /locations | address, city, province; optional postalCode, latitude, longitude, sourceId, sourceUrl |
| Restaurants | /restaurants | name, locationId; optional phone, sourceId, sourceUrl |
| Inspections | /inspections | restaurantId, inspectionDate (YYYY-MM-DD), status; optional sourceId, sourceUrl |

For each path:
- **GET path** — collection; optional q, page (default 1), pageSize (default 100, max 100). X-Total-Count header contains number of matching resources before pagination. Locations can also filter city; restaurants locationId; inspections restaurantId.
- **GET path/{id}** — one record; 200 or 404.
- **POST path** — new server-generated ID; 201 and Location header.
- **PUT path/{id}** — full replacement, including clearing omitted optional fields; 200 or 404.
- **PATCH path/{id}** — JSON object with only modified fields; omitted or null fields unchanged, 200 or 404. To clear an optional value, use PUT with the entire resource.
- **DELETE path/{id}** — 204 or 404; 409 if another resource references it.

Example workflow: create a location, use its ID to create restaurant, use restaurant ID to create inspection. Delete in reverse order. Do not replace/delete official seed records when demonstrating mutation; create temporary demo records first. The database is a mutable educational copy of the source data, not an official inspection service.

Swagger definition: http://localhost:5080/swagger/v1/swagger.json

## 3. Data model

One table named LocalBites:
- Partition key (String): ResourceType, values Location / Restaurant / Inspection.
- Sort key (String): Id, server-generated UUID without hyphens.
- Each item stores common SourceId and SourceUrl attributes when present plus its own model fields.
- GET collection uses DynamoDB Query on ResourceType with DynamoDB pagination (not a full table scan). GET by ID uses the composite key. API page/keyword filters are applied after querying the resource partition; this is intentionally small-scale, not a production high-volume search system.
- Logical relationships: Location 1 — many Restaurant; Restaurant 1 — many Inspection. IDs refer to existing resources. Deletion checks protect links in ordinary sequential usage, not atomic across simultaneous requests.

```mermaid
erDiagram
  LOCATION ||--o{ RESTAURANT : hosts
  RESTAURANT ||--o{ INSPECTION : has
  LOCATION {
    string Id PK
    string Address
    string City
    string Province
    string PostalCode
    number Latitude
    number Longitude
  }
  RESTAURANT {
    string Id PK
    string LocationId FK
    string Name
    string Phone
  }
  INSPECTION {
    string Id PK
    string RestaurantId FK
    date InspectionDate
    string Status
  }
```

## 4. AWS cloud deployment (completed)

### Deployment architecture

```mermaid
flowchart LR
    Client["Consumer client (pending)"] --> Apigee["Apigee gateway (pending)"]
    Apigee --> ECS["Amazon ECS Fargate / LocalBites API"]
    ECR["Private Amazon ECR / localbites-api:1.0"] --> ECS
    ECS --> DB["Amazon DynamoDB / LocalBites"]
    ECS --> Logs["Amazon CloudWatch Logs"]
```

The backend, ECR, DynamoDB and Fargate deployment are implemented. The client and Apigee components in the diagram are remaining work, not deployed features.

### Current AWS configuration

| Resource | Configuration |
|---|---|
| AWS region | Canada (Central), `ca-central-1` |
| DynamoDB | `LocalBites`; on-demand; `ResourceType` and `Id` string keys |
| ECR private repository | `localbites-api`, image tag `1.0` |
| ECS cluster | `LocalBitesCluster` |
| ECS task definition family | `localbites-api`; use the actual exported revision in `2.2ECSTaskDefinition.json` |
| Compute and network | Standalone Fargate Linux/X86_64 task, `awsvpc` networking, public IPv4, container port 8080 |
| Task role | `LocalBitesTaskRole`; limited to DynamoDB Query, GetItem, PutItem and DeleteItem on the LocalBites table |
| Execution role | `ecsTaskExecutionRole`; pulls the ECR image and publishes logs |
| Security group | `LocalBitesApiSG`; TCP 8080; verify current allowed sources in AWS |
| CloudWatch log group | `/ecs/localbites-api`; three-day log retention |

The deployed container runs in Production and connects to the real AWS DynamoDB table, not the local emulator. It uses IAM task credentials rather than AWS access keys embedded in the image. See the exported task definition for the exact registered CPU, memory, roles, image URI and environment configuration.

### Use the deployed API

The deployment owner must provide the current ECS public IP to the group privately. Do not hardcode it in the source, since the address may change whenever the standalone task is stopped and restarted.

| Endpoint | URL |
|---|---|
| Swagger UI | `http://CURRENT_ECS_PUBLIC_IP:8080/swagger` |
| Health | `http://CURRENT_ECS_PUBLIC_IP:8080/health` |
| Restaurants | `http://CURRENT_ECS_PUBLIC_IP:8080/api/v1/restaurants` |
| Locations | `http://CURRENT_ECS_PUBLIC_IP:8080/api/v1/locations` |
| Inspections | `http://CURRENT_ECS_PUBLIC_IP:8080/api/v1/inspections` |

Test deployed operations from the project directory (replace the placeholder):

```powershell
$baseUrl = "http://CURRENT_ECS_PUBLIC_IP:8080"
Invoke-RestMethod "$baseUrl/health"
py -3 -u scripts/smoke_test.py --base-url $baseUrl
```

The smoke test exercises all 18 required HTTP operations, validates returned data and status codes, and removes temporary test records. Expected success codes are 200 (GET, PUT and PATCH), 201 (POST) and 204 (DELETE). The final success message is `All 18 core operations and extra validation tests passed.` Additional expected validation responses are also checked. Use the recorded deployed test output and separate screenshots as evidence; the older local test logs are proof of local testing only.

### Apigee integration and access

Import or reference `docs/openapi.json` to configure the API proxy. Use the deployed ECS origin as the target, preserve the `/api/v1` resource paths, and apply the VerifyAPIKey policy to the proxy request flow. Use the `x-api-key` HTTP header, as defined in the provided OpenAPI specification. The client should use the published Apigee endpoint once it is available. Avoid exposing API keys in committed source or frontend bundles.

The current ECS API does not independently authenticate write requests. Apigee must be able to reach it, but the origin should not remain unrestricted on the public internet. Coordinate with the deployment owner to allow required teammate and Apigee egress IP addresses (or use a secure origin connection). If access was temporarily opened for group testing, restrict it afterward. Do not send sensitive credentials over the plain HTTP origin; use HTTPS and appropriate origin authentication for production use. Teammates do not need the deployment owner's AWS access keys to call the running API.

### Redeployment and cleanup

The cloud environment already exists; teammates do not need to recreate it unless the deployment owner stops it or the team decides to deploy in another account. If a new image is needed, rebuild with:

```powershell
docker build --platform linux/amd64 -t localbites-api:1.0 .
```

Tag and push to ECR using authorized AWS credentials, then register the appropriate ECS revision and run it with the task role, execution role and security group. Never commit or embed AWS access keys. The original `docs/HANDOFF.md` includes setup and redeployment guidance; use the project status in this README to determine which tasks have already been completed.

Fargate and public IPv4 incur usage charges while the task runs; ECR storage, DynamoDB and logs may also incur charges. Three-day CloudWatch retention is not an ECS shutdown timer. Coordinate a testing window and stop the task when no longer needed. After all evidence is captured and the group agrees that the resources are no longer required, remove the project-specific cloud resources. Keep the local source, seed data and submitted evidence for the live demonstration.

## 5. Dependencies / license

AutoMapper 17 requires an appropriate license. Check the college or obtain an eligible community/academic license from the vendor before use; set it as `AutoMapper__LicenseKey` or the vendor's documented environment variable (never commit it). See https://docs.automapper.io/en/latest/License-configuration.html. The application does not disable license checks. NuGet packages are pinned in the csproj.

DineSafe data attribution and limitations are in data/README.md. Include that attribution in the client and report.

An OpenAPI export for Apigee is provided at docs/openapi.json (18 resource operations, x-api-key security scheme for the published proxy).
