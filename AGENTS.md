# Legacy.Maliev.CountryService contributor guide

Run commands from this independent repository's root. The five projects in
`Legacy.Maliev.CountryService.slnx` target `net11.0`. Preserve the integer-key
Country schema and the existing HTTP contract described in [README.md](README.md).

## Build and test

Use the .NET 11 SDK selected by `.github/workflows/_build-and-test.yml`.
Use the exact ServiceDefaults and CompatibilityContracts revisions declared there.
The local build expects both `Legacy.Maliev.*` repositories in a common parent.
`MalievWorkspaceRoot` defaults to this repository's parent. When using CI's
`.dependencies` layout, set it to that directory in your shell before restoring.

```powershell
$solution = 'Legacy.Maliev.CountryService.slnx'
$tests = 'Legacy.Maliev.CountryService.Tests/Legacy.Maliev.CountryService.Tests.csproj'
dotnet restore $solution -p:UseLocalMalievDependencies=true
dotnet build $solution --configuration Release --no-restore -warnaserror -p:UseLocalMalievDependencies=true
dotnet test $tests --configuration Release --no-build --no-restore --filter 'FullyQualifiedName=Legacy.Maliev.CountryService.Tests.Controllers.CountriesControllerCompatibilityTests.GetCountryAsync_MissingCountry_ReturnsNotFound'
dotnet test $tests --configuration Release --no-build --no-restore --filter 'FullyQualifiedName~CountriesControllerCompatibilityTests'
dotnet format $solution --verify-no-changes --no-restore
dotnet list $solution package --vulnerable --include-transitive --no-restore
```

The full suite uses Testcontainers. Run it in an isolated environment with
disposable PostgreSQL and Redis fixtures. Keep real service credentials and
persistent stores outside the test environment.

```powershell
dotnet test $solution --configuration Release --no-build --no-restore -v normal
dotnet test $solution --configuration Release --no-build --no-restore --collect 'XPlat Code Coverage'
```

Keep `TreatWarningsAsErrors` enabled. Require zero warnings and errors without
suppression. Preserve the minimum 80% service coverage requirement and any
additional source-parity checks applicable to the changed paths.

## Project responsibilities

| Project under `Legacy.Maliev.CountryService` | Responsibility |
| --- | --- |
| `Api` | Controllers, authorization, request binding, diagnostics and OpenAPI |
| `Application` | Country use cases, interfaces, request and response models |
| `Domain` | The legacy `Country` entity with integer `Id` |
| `Data` | `CountryDbContext`, EF Core migrations, repositories and cache adapter |
| `Tests` | xUnit controller, HTTP, persistence, contract and workflow tests |

`Directory.Build.props` sets the workspace default and shared EF Core package
updates. Keep EF Core design tooling private to `Data`. Schema changes require
separate review. Preserve the existing timestamp conversions and column limits.
If concurrency mapping requires `xmin`, use a shadow property with type `xid`
and `IsRowVersion()`. Keep it out of the entity and avoid the obsolete
`UseXminAsConcurrencyToken()` extension.

## HTTP and data contracts

- `CountriesController` owns `/Countries`. The anonymous list returns 404 when
  empty. `CountryV1Controller` exposes the anonymous `GET /country/v1/countries`
  facade, which returns 200 with a list even when empty.
- Keep `[Authorize]` on the legacy controller and `[AllowAnonymous]` on list
  actions. Use `[RequirePermission]` with the existing `CountryPermissions`
  constants on protected operations. Read, create, update and delete require
  `legacy-country.countries.read`, `legacy-country.countries.create`,
  `legacy-country.countries.update` and `legacy-country.countries.delete`,
  respectively. Delete retains both `RequireLiveCheck` and `IsCritical`.
- Preserve the `GetCountry` named route used for the create response's Location
  header. Keep the existing ID binding, status codes, empty error bodies and
  validation details. Never expose internal exceptions or stack traces.
- `UpsertCountryRequest` requires `Name` with a maximum length of 50. Optional
  `Continent` and `CountryCode` allow up to 50 and 30 characters. Optional
  `Iso2` and `Iso3` allow up to 2 and 3 characters. Preserve the existing
  validation, JSON reader and discarded-input behavior.
- Keep the `legacy:country:` cache prefix and `/countries/scalar` documentation
  route. Use the compatibility namespace from `Legacy.Maliev.ServiceDefaults`
  for logging, health checks and telemetry.

## Regression tests

Use standard xUnit `Assert` methods. Name tests
`MethodName_StateUnderTest_ExpectedBehavior` or
`HTTP_METHOD_Path_Scenario_ExpectedStatus`. Add regressions for observable
behavior and run them against the original and corrected code when feasible.

- Use `CountriesControllerCompatibilityTests` with mocked dependencies for
  controller results. Use `CountryRequestHttpTests` for HTTP request behavior.
- Follow the existing `CountryLifecycleFixture` and `CountryMutationBoundaryFixture`
  patterns for service integration. Preserve the `Country lifecycle external configuration`
  collection, fixture reset and disposal. Use each fixture's actual client and
  synthetic records. Verify state by stable test values across database restarts.
- Use bounded condition-based waits for eventual consistency. Avoid fixed
  `Task.Delay` calls. Cover any new MassTransit consumer with the test harness.
- Coordinate cross-service system tests with the shared AppHost owner. Avoid
  starting a separate AppHost per test class.

## Coding and repository rules

- Use file-scoped namespaces, four spaces, UTF-8, LF and no trailing whitespace.
  Follow `.gitattributes` for PowerShell files. Sort imports with System first,
  then third-party and local namespaces. Remove unused imports.
- Use PascalCase for types, methods and properties, `_camelCase` for private
  fields and `camelCase` for parameters and locals. Prefix interfaces with `I`.
  Use Allman braces and constructor injection. Document all public methods and
  properties with XML comments.
- Keep nullable references enabled. Use asynchronous calls throughout, suffix
  async methods with `Async` and pass cancellation tokens. Use structured
  `ILogger<T>` messages without string interpolation. Prefer `[LoggerMessage]`.
- Use manual mapping, DataAnnotations or explicit validation, standard xUnit
  assertions, Scalar and PostgreSQL integration fixtures. Do not introduce
  AutoMapper, FluentValidation, FluentAssertions, Swashbuckle, Swagger or the
  EF Core InMemory provider.
- Keep secrets out of source. Use the existing managed secrets or environment
  configuration only where authorized. Clean up task-owned temporary files.

## Git rules

- Work from this independent repository. Commit each meaningful change separately.
- Preserve local edits. Never use `git checkout` to restore files.
- Push only when authorized. Use a topic branch and a reviewed pull request.
  The current protected migration branch is `main`. Check the intended base
  and the required validation before merging.
- Source validation grants no permission to publish an image or deploy a service.
