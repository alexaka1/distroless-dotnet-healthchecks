#!/usr/bin/env bash

# PackageGuard checks NuGet only: it cannot parse the two-document pnpm-lock.yaml that pnpm 12 writes, and still passes.

set -euo pipefail

pnpm licenses list --recursive --json | jq -r --slurpfile policy allowed-licenses.json '
  ([.[][]] | length) as $count
  | del(.[$policy[0].settings.allow.licenses[]])
  | if . == {} then "All \($count) npm packages have an allowed license."
    else "Disallowed licenses: \(map_values(map(.name)))" | error end
'
