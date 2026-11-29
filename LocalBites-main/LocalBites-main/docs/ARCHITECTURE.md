# Project architecture

```mermaid
flowchart LR
  A[React consumer client] -->|HTTPS / x-api-key| B[Google Apigee proxy]
  B -->|Verify API key / forward HTTP| C[Amazon ECS standalone Fargate task]
  C -->|ASP.NET Core resource controllers| D[Repository and AutoMapper]
  D -->|ECS task IAM role| E[Amazon DynamoDB LocalBites table]
  F[Amazon ECR image] -. task definition pulls .-> C
  C -. logs .-> G[CloudWatch Logs]
  H[Public developer portal] -. OpenAPI documentation .-> B
```

Local demo: React client -> localhost ASP.NET Core API -> DynamoDB Local. No running paid cloud services are required for this local demonstration once the deployed workflow has been verified and documented.

Three resources: restaurants, their locations, and dated food-safety inspections. The data source is City of Toronto DineSafe Open Data; historical statuses are not guarantees of present conditions. Seed data and original record fields are in data/.
