# Dynamic Learning Planner integration

The feature is added to the existing backend solution. No Android changes and no Azure SQL.

## Important security activation prerequisite
The original API has NO authentication middleware or authorization scheme. Therefore `LearningPlanner:EnableEndpoint` defaults to false. Do not set true until authentication and per-session StudentId ownership authorization are configured. `.RequireAuthorization()` alone is not sufficient; without a default authentication scheme it can fail at runtime. Implement a trusted caller identity and check ownership BEFORE model invocation. The existing session endpoints are unauthenticated and should also be reviewed before production.

## Existing ILlmClient
The real interface only supports `CompleteAsync(system,user,ct)` and the existing AzureOpenAiClient uses ChatCompletionOptions without structured response format. This implementation reuses it without modifying it, asks for JSON in the prompt, then validates the result. Strict schema generation is NOT enabled. To enable strict schema, extend ILlmClient with a backward-compatible optional method and use ChatResponseFormat.CreateJsonSchemaFormat on the Azure SDK after validating version compatibility.

## Behavior
POST `/api/v1/study-sessions/{id}/learning-plan`: 201 created, 200 existing, 404 missing, 502 invalid JSON/plan, 503 model error, 504 timeout. The plan does not call `StartDiagnostic` or mutate session state. It uses a default school level because StudySession does not contain a Level property.

## Commands
From backend directory:
```
dotnet restore ScienceQuest.slnx
dotnet build ScienceQuest.slnx -c Release
dotnet test ScienceQuest.slnx -c Release --filter 'Category!=AuthorizedFoundryIntegration'
```
Run real integration only on authorized agent with managed identity and Foundry permissions:
```
SCIENCEQUEST_FOUNDRY_TEST=authorized AI_ENDPOINT=https://aoai-sciencequest-dev.cognitiveservices.azure.com/ AI_DEPLOYMENT=gpt-4.1-mini dotnet test ScienceQuest.slnx --filter 'Category=AuthorizedFoundryIntegration'
```
The guarded test does nothing unless opted in. Never run from public CI. The authorized test requires a managed identity with Foundry model inference permission.

## Deployment after secure activation and passing tests
The repository already has `.github/workflows/backend-deploy.yml`; prefer the existing pipeline rather than a new architecture. For manual controlled release, build/push via existing ACR and update Container App:
```
az containerapp update -g rg-sciencequest-dev -n ca-sciencequest-api-dev --image <acr-image:tag>
az containerapp revision list -g rg-sciencequest-dev -n ca-sciencequest-api-dev -o table
```
Only enable the endpoint after authentication and ownership enforcement are implemented. Verify first POST returns 201 and second returns 200 for same ID; nonexisting ID 404; invalid responses 502; service errors 503; timeout 504. Never log full prompts or responses.

## Limitations
- InMemory repositories are per process and reset on restart. In-process single-flight cannot prevent duplicate LLM calls across multiple Container Apps replicas. Multi-replica exactly-once requires an approved shared store/distributed lease.
- The per-session SemaphoreSlim dictionary is not evicted; suitable for prototype scale only.
- JSON response schema is not passed to Foundry because the existing ILlmClient has no structured output method.
- Authentication and ownership are not present in the uploaded code. Feature remains disabled by default.
