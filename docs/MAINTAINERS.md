# LibreIdentityServer Maintainers

## Principles

- Keep the fork legally clear: retain Apache-2.0 licensing, preserve attribution, and avoid implying official IdentityServer4 or Duende endorsement.
- Keep migration boring: avoid namespace or assembly renames until a major-version migration guide exists.
- Security work wins over feature work.
- Prefer small, reviewable changes with tests or package validation.

## Current package identity

- `Libre.IdentityServer4`
- `Libre.IdentityServer4.Storage`

The packages are authored by `Mobwiz` and point to `https://github.com/mobwiz/LibreIdentityServer`.

## Versioning

Use SemVer. During the bootstrap period, publish preview builds first, for example `8.0.2-preview.1`. Use stable versions only after package metadata, signing, and migration docs are verified.

## Compatibility policy

The first release line keeps:

- `IdentityServer4.*` namespaces
- `IdentityServer4` assembly names
- existing strong-name key

This minimizes migration work for existing applications. Namespace or assembly renames belong in a future major version.

## Maintenance backlog

1. Replace Newtonsoft.Json usage with System.Text.Json where it affects shipped packages.
2. Audit known IdentityServer4 security issues and document which are fixed, not applicable, or still open.
3. Add protocol regression tests for discovery, authorize, token, introspection, revocation, refresh tokens, device flow, and end session.
4. Restore or replace extension packages only when there is a real consumer need.
