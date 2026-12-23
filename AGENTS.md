# Distroless .NET HealthChecks

A Native AOT executable that users copy into distroless images and run as their `HEALTHCHECK`. The published image is the public API: file layout, executable name, `--uri`, and `DISTROLESS_HEALTHCHECKS_*` settings.

## Build and test

`dotnet build Distroless.slnx -c Release`. AOT and trim analysis is off in Debug.

Tests run the health check from a Docker image, never from your build output. Rebuild the image after each change under `src/`, or the tests exercise the old code:

```bash
docker build -f src/Distroless.HealthChecks/Dockerfile -t distroless-dotnet-healthchecks:test --target binary .
dotnet test --project test/Distroless.HealthChecks.Test/Distroless.HealthChecks.Test.csproj --filter-class '*.NoneLogLevelTest'
```

Drop the filter for the full suite, which is slow. The Alpine commands are under Tests in `README.md`.

## Releases

- A change to the published image needs a changeset. `pnpm changeset` prompts, so write `.changeset/<slug>.md` yourself, addressed to users of the image:

  ```markdown
  ---
  "distroless-dotnet-healthchecks": patch
  ---

  What changes for users.
  ```

- CI owns `CHANGELOG.md`, `Version.props`, and the version in `src/Distroless.HealthChecks/package.json`.
- PR titles become the squash commit and a line in the GitHub release notes. Write a plain imperative sentence, such as `Identify the health check in Docker SBOM scans`.
- Read `docs/renovate-release-notes.md` before changing image labels, release tags, or where the changelog lives.

## Dependencies

The license allow list lives in both `allowed-licenses.json` and `.github/dependency-review-action-config.yml`.

## Workflows

- The `main` ruleset requires the jobs `check-dotnet`, `check-npm`, and `success` by name. Renaming one blocks every merge until the ruleset changes too.
- Give each job a `timeout-minutes`, its own minimal `permissions`, and `step-security/harden-runner` as its first step.
- Use `!cancelled()` for steps that must run after a failure; `always()` also survives cancellation.
- CI does not lint workflows. Run `actionlint` and `zizmor --offline .github/workflows` on your changes.
