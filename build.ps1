$ErrorActionPreference = "Stop";
$buildArgs = $args;

New-Item -ItemType Directory -Force -Path ./nuget
Remove-Item ./nuget/*.nupkg -Force -ErrorAction SilentlyContinue
Remove-Item ./nuget/*.snupkg -Force -ErrorAction SilentlyContinue

pushd ./src/Storage
& ./build.ps1 @buildArgs
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
popd

pushd ./src/IdentityServer4
& ./build.ps1 @buildArgs
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
popd
