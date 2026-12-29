#!/usr/bin/env bash
# Runs only the named test classes, split over parallel processes (the suite itself is
# single-threaded):  tools/test_some.sh ProductionChangePenalty LostWonderBank ...
# SHARDS=3 processes by default; each is stopped after LIMIT=240 seconds.
set -uo pipefail
cd "$(dirname "$0")/.."
export DOTNET_CLI_UI_LANGUAGE=en
if ! log=$(dotnet build tests/CivOne.Tests.csproj -v q -m:4 -nodeReuse:false 2>&1); then
	grep -E 'error' <<<"$log" | sort -u; exit 1   # never test the old build
fi
n=${SHARDS:-3}; [ $# -lt "$n" ] && n=$#
filters=(); i=0
for t in "$@"; do
	filters[i % n]="${filters[i % n]:+${filters[i % n]}|}FullyQualifiedName~.${t%Tests}Tests."; i=$((i + 1))
done
out=$(mktemp -d); pids=()
for ((k = 0; k < n; k++)); do
	timeout "${LIMIT:-240}" dotnet test tests/CivOne.Tests.csproj --no-build --filter "${filters[k]}" >"$out/$k" 2>&1 & pids+=($!)
done
bad=0
for ((k = 0; k < n; k++)); do
	wait "${pids[k]}" || { bad=1; echo "shard $k failed or timed out"; }
	grep -E '^\s+(Failed|Assert|Expected|Actual|Error|D:|at )|Passed!|Failed!|^[A-Z].*Exception|No test matches' "$out/$k" | head -40
done
rm -rf "$out"; exit $bad
