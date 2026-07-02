# Contributing

LibreIdentityServer is a Mobwiz-maintained fork of IdentityServer4.

Before opening a pull request, please open an issue or discussion for non-trivial changes so we can agree on scope. Keep changes focused, include tests for behavior changes, and make sure the core build still passes.

Useful local checks:

```powershell
.\build.ps1 quick
dotnet test src\IdentityServer4\test\IdentityServer.UnitTests\IdentityServer.UnitTests.csproj -c Release --no-build --nologo
```
