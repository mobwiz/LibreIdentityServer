# Release Process

LibreIdentityServer releases are manual until the package prefix, signing policy, and validation flow are stable.

## Local validation

```powershell
dotnet restore
dotnet build src/Storage/src/IdentityServer4.Storage.csproj -c Release
dotnet build src/IdentityServer4/src/IdentityServer4.csproj -c Release
./build.ps1 quick
```

Expected package output:

- `nuget/Libre.IdentityServer4.Storage.<version>.nupkg`
- `nuget/Libre.IdentityServer4.Storage.<version>.snupkg`
- `nuget/Libre.IdentityServer4.<version>.nupkg`
- `nuget/Libre.IdentityServer4.<version>.snupkg`

Inspect package metadata before any release:

```powershell
tar -tf .\nuget\Libre.IdentityServer4.<version>.nupkg
tar -tf .\nuget\Libre.IdentityServer4.<version>.snupkg
dotnet nuget verify --all .\nuget\Libre.IdentityServer4.<version>.nupkg
```

Unsigned local packages will report `NU3004`. That is acceptable for local validation only.

## NuGet.org prerequisites

1. Create or use a Mobwiz-owned NuGet.org organization.
2. Request the `Libre.IdentityServer4` package ID prefix.
3. Store the scoped NuGet API key outside the repository.
4. Register a Mobwiz code signing certificate only when package author-signing is ready.

## Signing

Do not use the old DotNet Foundation SignClient configuration.

Author-signing is optional for now. When enabled, sign packages with a Mobwiz-owned code signing certificate:

```powershell
dotnet nuget sign .\nuget\Libre.IdentityServer4.Storage.<version>.nupkg --certificate-fingerprint <fingerprint> --timestamper <url>
dotnet nuget sign .\nuget\Libre.IdentityServer4.<version>.nupkg --certificate-fingerprint <fingerprint> --timestamper <url>
dotnet nuget verify --all .\nuget\Libre.IdentityServer4.Storage.<version>.nupkg
dotnet nuget verify --all .\nuget\Libre.IdentityServer4.<version>.nupkg
```

## Publish order

1. Publish `Libre.IdentityServer4.Storage`.
2. Publish `Libre.IdentityServer4`.
3. Validate a sample project can restore and run from the published feed.

```powershell
dotnet nuget push .\nuget\Libre.IdentityServer4.Storage.<version>.nupkg --api-key <key> --source https://api.nuget.org/v3/index.json --skip-duplicate
dotnet nuget push .\nuget\Libre.IdentityServer4.<version>.nupkg --api-key <key> --source https://api.nuget.org/v3/index.json --skip-duplicate
```

NuGet.org accepts the matching `.snupkg` when it is present beside the `.nupkg`.
