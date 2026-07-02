# Migrating From IdentityServer4

LibreIdentityServer keeps the initial migration small by preserving existing namespaces and assembly names.

## Package references

Replace:

```xml
<PackageReference Include="IdentityServer4" Version="4.1.2" />
<PackageReference Include="IdentityServer4.Storage" Version="4.1.2" />
```

With:

```xml
<PackageReference Include="Libre.IdentityServer4" Version="8.0.2" />
<PackageReference Include="Libre.IdentityServer4.Storage" Version="8.0.2" />
```

Most application code can keep existing `using IdentityServer4...` statements for the first release line.

## Target framework

Move hosting applications to .NET 8 before adopting the first LibreIdentityServer packages.

## Validation checklist

Validate these flows in your application after switching packages:

- discovery document
- authorization code flow
- client credentials flow
- token refresh
- token introspection
- token revocation
- end session
- persisted grants

## Package sources

If you test private packages before public NuGet.org publishing, use package source mapping so `Libre.IdentityServer4.*` resolves only from the intended feed.
