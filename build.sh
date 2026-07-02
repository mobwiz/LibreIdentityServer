#!/usr/bin/env bash
set -euo pipefail

rm -rf nuget
mkdir nuget

pushd ./src/Storage
./build.sh "$@"
popd

pushd ./src/IdentityServer4
./build.sh "$@"
popd
