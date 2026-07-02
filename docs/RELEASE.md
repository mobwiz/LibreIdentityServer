# Release Process

This project is not ready for NuGet.org publishing until package signing and prefix ownership are configured.

## Local validation

```powershell
dotnet restore
dotnet build src/Storage/src/IdentityServer4.Storage.csproj -c Release
dotnet build src/IdentityServer4/src/IdentityServer4.csproj -c Release
./build.ps1 quick
```

Expected package output:

- `nuget/Libre.IdentityServer4.Storage.<version>.nupkg`
- `nuget/Libre.IdentityServer4.<version>.nupkg`

Inspect package metadata before any release:

```powershell
tar -tf .\nuget\Libre.IdentityServer4.<version>.nupkg
dotnet nuget verify --all .\nuget\Libre.IdentityServer4.<version>.nupkg
```

Unsigned local packages will report `NU3004`. That is acceptable for local validation only.

## NuGet.org prerequisites

1. Create or use a Mobwiz-owned NuGet.org organization.
2. Request the `Libre.IdentityServer4.*` package ID prefix.
3. Register the Mobwiz code signing certificate with NuGet.org.
4. Store the scoped NuGet API key only as a CI secret.

## Signing

Do not use the old DotNet Foundation SignClient configuration. Sign packages with a Mobwiz-owned code signing certificate:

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

Publishing is intentionally manual until signing and package prefix ownership are stable.
