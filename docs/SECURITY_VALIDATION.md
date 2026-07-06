# Security Validation

This document tracks the minimum security checks for LibreIdentityServer maintenance releases.

## Reporting

- Private reports go to `mobwiz@hotmail.com`.
- Do not request vulnerability details in public GitHub issues.
- Use GitHub Security Advisories for accepted vulnerability reports.

## Release Checks

Run these before public release:

```powershell
.\build.ps1 quick
dotnet test src\IdentityServer4\test\IdentityServer.UnitTests\IdentityServer.UnitTests.csproj -c Release --no-build --nologo
dotnet nuget verify --all .\nuget\Libre.IdentityServer4.Storage.<version>.nupkg
dotnet nuget verify --all .\nuget\Libre.IdentityServer4.<version>.nupkg
```

Unsigned packages may report `NU3004` until package author-signing is enabled.

## Inherited Issue Register

Track inherited IdentityServer4 issues here when triaged.

| Issue | Status | Notes |
| --- | --- | --- |
| No inherited issues currently tracked | Not applicable | Add a row when a report or advisory is triaged. |

## Dependency Monitoring

- Dependabot monitors NuGet dependencies under `src/IdentityServer4` and `src/Storage`.
- Review dependency PRs one at a time.
- Prefer patch/minor updates unless a security advisory requires a major update.

## Security-Critical Areas

- redirect URI validation
- authorization code and PKCE validation
- client authentication
- token creation and validation
- refresh token rotation and reuse handling
- persisted grant serialization compatibility
- CORS and response headers
