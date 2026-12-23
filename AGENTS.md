# Distroless .NET HealthChecks

A Native AOT executable that users copy into distroless images and run as their `HEALTHCHECK`. The published image is the public API: file layout, executable name, `--uri`, and `DISTROLESS_HEALTHCHECKS_*` settings.

## Build and test

`dotnet build Distroless.slnx -c Release`. AOT and trim analysis is off in Debug.

The full `dotnet test` is slow, so filter it. It builds the health check image itself; set `HEALTHCHECK_IMAGE` to test an existing image, and `BASE_IMAGE_TYPE=alpine` for Alpine.

```bash
dotnet test --project test/Distroless.HealthChecks.Test/Distroless.HealthChecks.Test.csproj --filter-class '*.NoneLogLevelTest'
```

The Aspire CLI is pinned in the test project's own `.config/dotnet-tools.json`. The image build restores the root one on Alpine arm64, which the CLI does not support.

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
