$ErrorActionPreference = "Stop";
$buildArgs = $args;

New-Item -ItemType Directory -Force -Path ./nuget
Remove-Item ./nuget/*.nupkg -Force -ErrorAction SilentlyContinue

dotnet tool restore
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

pushd ./src/Storage
& ./build.ps1 @buildArgs
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
popd

pushd ./src/IdentityServer4
& ./build.ps1 @buildArgs
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
popd

# pushd ./src/EntityFramework.Storage
# Invoke-Expression "./build.ps1 $args"
# popd

# pushd ./src/EntityFramework
# Invoke-Expression "./build.ps1 $args"
# popd

# pushd ./src/AspNetIdentity
# Invoke-Expression "./build.ps1 $args"
# popd
