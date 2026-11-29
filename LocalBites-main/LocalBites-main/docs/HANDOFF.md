# Group handoff — must-have work only

## Priority / suggested ownership

### Ivan — backend + integration handoff
- Complete local verification: run DynamoDB Local, build solution, seed 90 authentic items, smoke-test all 18 operations.
- Provide repository/API contract/Swagger to teammates. Commit source and data; never commit secrets or build outputs.
- Help resolve API issues during integration. Capture locally generated evidence and prepare data modeling/architecture material for report.

### Teammate A — AWS deployment and Apigee (can begin immediately)
1. Create cloud DynamoDB table LocalBites (ResourceType String partition key, Id String sort key; On-demand). Use the same region for ECR/ECS/DynamoDB. Seed using scripts/seed.py against an API connected to this table; verify cloud items and take screenshots. Include account-identifying AWS console context while hiding credentials.
2. Create private ECR repository localbites-api. Authenticate Docker with ECR using the AWS CLI, tag and push localbites-api:1.0. Capture repository/image and digest.
3. Create ECS cluster and Fargate task definition (Linux x86_64 if the Docker build is amd64, otherwise match architecture). Use ECR image URI, port 8080, smallest suitable CPU/memory, awsvpc networking, execution role for ECR/logs, task IAM role restricted to the table. Production environment must have AWS region/table name; do not inject AWS access keys. Configure CloudWatch logs.
4. Run standalone Fargate task, not an always-on service. Configure subnets, public IP/routing or other authorized reachability, and a security group restricted to necessary traffic. Avoid exposing unprotected writes broadly. Apigee must reach the target endpoint; use a short-lived controlled demo target or secure origin routing/auth if needed. Verify the actual task public endpoint, then seed and test using the appropriate base URL. Capture RUNNING status and all 18 successful operations (GET all, GET by ID, POST, PUT, PATCH, DELETE on each controller). Download the **actual registered task definition as JSON** for submission (Console or aws ecs describe-task-definition --task-definition NAME --query taskDefinition).
5. In Google Apigee, create/deploy API proxy forwarding to the Fargate API (target endpoint clearly visible). Preserve /api/v1 paths. Create API product containing the proxy and allowed methods/resources. Register **three developers** and a developer app associated with the product.
6. Attach VerifyAPIKey policy to the proxy request flow and extract request.header.x-api-key. Demonstrate valid key accepted and missing/invalid key rejected, capture both. Do not show key value in screenshots; use a masked environment variable in Postman or terminal.
7. Create a developer portal, publish homepage and API documentation; public pages should be accessible without sign-in. Check API docs and capture screenshots.
8. Coordinate with teammate B to test all 18 operations through the proxy before deleting cloud resources. A Fargate standalone task's public IP can change on restart; update proxy target if applicable. Review CORS at proxy and backend if browser calls directly. Prefer a small server-side client proxy so API keys are not exposed in browser bundles.
9. After cloud verification + screenshots + report evidence, delete project-specific billable resources. Stop Fargate task/delete any service, remove project ECS cluster, ECR images/repository, unnecessary log groups and project DynamoDB table once no longer needed. Clean up load balancers/NAT gateways only if created for this project; never delete shared/default VPC or unrelated resources. Verify AWS Billing. Check Apigee account billing/evaluation terms and remove project resources according to instructor requirements. Keep local DynamoDB volume or reseed for live demo.

### Teammate B — consumer client (19/60 implementation marks; start now)
- Build simple React frontend. It must consume all **18 published methods**, NOT just a list of restaurants.
- Three pages/tabs: Restaurants, Locations, Inspections. Each has list and detail by ID, create, full-edit PUT, partial-edit PATCH and delete. Dropdowns reference location/restaurant IDs from API. Use fetch or Axios for HTTP, validate inputs and show errors/loading.
- Use environment-driven base URL. Local mode http://localhost:5080; deployed mode deployed Apigee proxy. Send x-api-key on deployed calls (prefer server-side proxy with key in server env, never hardcode a real key; browser-distributed API keys are visible). If using React only for classroom demonstration, use a dedicated limited demo key and rotate/delete it afterwards, not a sensitive key.
- Use source attribution in data display. Clearly label inspection date and educational snapshot; don't imply current restaurant safety.
- Demonstrate all 18 calls with an actual key through Apigee, then verify all operations locally with DynamoDB Local before presentation. Local backend does not enforce Apigee; explain this in report.
- Suggested UI: one list/detail/form screen per resource; no login, payments, menus, reservations, analytics, maps or fancy styling until core works.

## Submission evidence checklist (shared)
- Source code and report by the rubric deadline, one group submission. Confirm the exact calendar deadline in Luminate.
- Data in cloud: DynamoDB table, key schema, count and authentic records; include source/license; include data model diagram.
- Repository and DTO/AutoMapper explanation (3 controllers, 4 DTOs per controller).
- ECR image, ECS task definition JSON, ECS RUNNING task, API callable from deployed endpoint; 18 operation screenshots/results.
- Apigee proxy target, product, 3 developers, developer app, VerifyAPIKey policy, request without/invalid key rejected, valid key accepted, public developer portal homepage and API documentation.
- Consumer client working against published API with key, all 18 operations demonstrated.
- Live local demo of database, API, and client. Use docker compose + seed + backend and client. No prerecorded demo.
- Report: architecture, data model/sample records, experience and lessons learned. Include project cloud cleanup evidence and screenshots with relevant account identifiers but no passwords, access keys, API keys, session tokens or private credentials.

## Remaining implementation and limitations
- This is a backend starter, not a completed group project. ECR/ECS/Apigee/client/report and live presentation are not completed.
- Current local/demo backend is intentionally unauthenticated; Apigee enforces the required API key after deployment. Gateway key is not equivalent to end-user or owner/admin authorization. For public exposure, restrict direct origin access and add appropriate auth; never claim that this is production-ready.
- GET list performs filtering/sorting in memory within one DynamoDB resource partition. Suitable for the 90-item sample, not high-volume production. Reference checks are non-transactional and PATCH updates are read-modify-write; add concurrency control if required.
- Latest source snapshot is from a limited public data extract, not a comprehensive or current food-safety database. Project deliberately does not include cuisine or menu data without a reliable source.
- Docker build, AWS runtime credentials and Apigee integration need verification in the actual group environment.

The checked local smoke-test and seed logs are in local-smoke-test-results.txt and local-seed-results.txt. These are local test results only, not proof of cloud deployment.
