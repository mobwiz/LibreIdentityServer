# LibreIdentityServer Roadmap

LibreIdentityServer is a compatibility-focused, Apache-2.0 continuation path for applications that still depend on the IdentityServer4 programming model.

This roadmap keeps the project small on purpose. Security, NuGet trust, compatibility, and migration stability come before new protocol features.

## Current Position

- Package line: `8.0.x`
- Target framework: `net8.0`
- Public packages:
  - `Libre.IdentityServer4`
  - `Libre.IdentityServer4.Storage`
- Compatibility stance:
  - Keep `IdentityServer4.*` namespaces for the `8.x` line.
  - Keep existing assembly names for the `8.x` line.
  - Keep migration from IdentityServer4 package references as small as possible.

## Phase 1: Stabilize Public Maintenance

Goal: make the first public package line trustworthy enough for real projects.

### NuGet Trust

- Reserve the package ID prefix for `Libre.IdentityServer4`.
- Add symbol package generation (`.snupkg`) for public releases.
- Keep package metadata current:
  - `PackageId`
  - `Authors`
  - `RepositoryUrl`
  - `PackageProjectUrl`
  - `PackageLicenseExpression`
  - `PackageReadmeFile`
  - `PackageIcon`
- Document the exact local package validation commands.
- Decide whether to author-sign packages after the first stable public release flow is repeatable.

### Security Process

- Keep `SECURITY.MD` as the canonical private reporting path.
- Enable GitHub Security Advisories for private vulnerability coordination.
- Add dependency update automation for NuGet packages.
- Maintain a security validation note covering:
  - known inherited IdentityServer4 issues,
  - fixed issues,
  - not-applicable issues,
  - still-open issues.
- Prefer security patches over feature releases.

### Technical Debt Cleanup

- Replace obsolete `ISystemClock` usage with `TimeProvider`.
- Replace direct response header `Add` calls with append/set APIs where analyzers warn.
- Fix logging template analyzer warnings.
- Review `IdentityModel` and `Microsoft.IdentityModel.*` package updates one at a time.
- Keep persisted-grant JSON compatibility stable.
- Keep `System.Text.Json`; do not reintroduce Newtonsoft.Json for shipped packages.

### Phase 1 Exit Criteria

- `.\build.ps1 quick` succeeds.
- Unit tests for changed behavior succeed.
- NuGet packages include icon, readme, license, repository metadata, and symbols where configured.
- Package validation commands are documented and repeatable.
- Security reporting and advisory process are documented.

## Phase 2: Compatibility Coverage

Goal: prove that common IdentityServer4 deployments can migrate with low friction.

- Add migration smoke tests for:
  - discovery,
  - authorization code + PKCE,
  - client credentials,
  - refresh tokens,
  - device flow,
  - introspection,
  - revocation,
  - end session.
- Add one minimal migration sample that uses `Libre.IdentityServer4` packages.
- Document common package replacement steps from IdentityServer4 to LibreIdentityServer.

## Phase 3: .NET 10 Line

Goal: create a long-term support line without breaking the `8.x` migration story.

- Keep `8.x` as the .NET 8 maintenance line.
- Start a `10.x` line targeting .NET 10 LTS.
- Avoid a .NET 9 mainline unless a real consumer needs it.
- Preserve API compatibility first; defer namespace and assembly renames to a documented major-version migration.

## Phase 4: Protocol Improvements

Goal: add only security-relevant protocol work with clear demand.

Candidate features:

- Pushed Authorization Requests (PAR)
- DPoP sender-constrained tokens
- OAuth 2.0 Token Exchange
- private_key_jwt validation hardening
- OpenTelemetry-friendly events and traces

## Non-Goals For Now

- SAML support
- User management UI
- Admin UI
- BFF framework
- FAPI certification work
- Namespace or assembly renames in the `8.x` line

These are large product areas. They should only be added if the project has maintainers, tests, and users ready to support them.
