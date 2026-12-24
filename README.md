[![Docker Image Version (tag)](https://img.shields.io/docker/v/alexaka1/distroless-dotnet-healthchecks/latest?logo=docker&label=docker.io&cacheSeconds=3600)](https://hub.docker.com/r/alexaka1/distroless-dotnet-healthchecks)
[![Release images](https://github.com/alexaka1/distroless-dotnet-healthchecks/actions/workflows/release-distroless-image.yml/badge.svg?event=push)](https://github.com/alexaka1/distroless-dotnet-healthchecks/actions/workflows/release-distroless-image.yml)
[![Nightly build](https://github.com/alexaka1/distroless-dotnet-healthchecks/actions/workflows/nightly.yml/badge.svg)](https://github.com/alexaka1/distroless-dotnet-healthchecks/actions/workflows/nightly.yml)
[![OpenSSF Scorecard](https://api.scorecard.dev/projects/github.com/alexaka1/distroless-dotnet-healthchecks/badge)](https://scorecard.dev/viewer/?uri=github.com/alexaka1/distroless-dotnet-healthchecks)
[![Qodana](https://github.com/alexaka1/distroless-dotnet-healthchecks/actions/workflows/code-quality.yml/badge.svg)](https://github.com/alexaka1/distroless-dotnet-healthchecks/actions/workflows/code-quality.yml)
![CodeRabbit Pull Request Reviews](https://img.shields.io/coderabbit/prs/github/alexaka1/distroless-dotnet-healthchecks?utm_source=oss&utm_medium=github&utm_campaign=alexaka1%2Fdistroless-dotnet-healthchecks&labelColor=171717&color=FF570A&link=https%3A%2F%2Fcoderabbit.ai&label=CodeRabbit+Reviews)

# Docker HEALTHCHECK for .NET chiseled containers

Docker images can specify a [`HEALTHCHECK`](https://docs.docker.com/reference/dockerfile/#healthcheck) command to run a test to determine if the container is healthy. Docker compose also has a similar feature. This, however, is executed in the container itself and not on the host. This creates a problem for [Distroless images](https://github.com/GoogleContainerTools/distroless), as they do not have common binaries like `curl` or `wget` installed by design. There have been many requests to expand on this functionality ([#183](https://github.com/GoogleContainerTools/distroless/issues/183), [#316](https://github.com/dotnet/sdk-container-builds/issues/316), [#4296](https://github.com/dotnet/dotnet-docker/discussions/4296)), but until official support is added by either Google, Docker or Microsoft, this utility is here to help.

This is a simple AOT .NET app, that is able to run a health check against a list of URIs. It runs on the minimal `runtime-deps:*-chiseled` image, so it will run on any chiseled as well.

## Usage

It works with any `.NET 8`, `.NET 9`, `.NET 10`, or `.NET 11` base image. For example

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled AS final
# Get the executable and copy it to /healthchecks
COPY --from=ghcr.io/alexaka1/distroless-dotnet-healthchecks:1 / /healthchecks
# Setup the healthcheck using the EXEC array syntax
HEALTHCHECK CMD ["/healthchecks/Distroless.HealthChecks", "--uri", "http://localhost:8080/healthz"]

# Start your app as normal
WORKDIR /app
ENTRYPOINT ["dotnet", "My.Awesome.Webapp.dll"]
```

The published docker image contains the health check at its root. This is so it can be conveniently copied inside a Dockerfile.

It takes in a single argument named `uri`, which is a URI that the app will check. If the URI returns a 200 status code, the health check will pass.

If you don't want to use GitHub Container Registry, the image is also available on [Docker Hub](https://hub.docker.com/r/alexaka1/distroless-dotnet-healthchecks).

> [!NOTE]
> You can only use loopback address for the URIs. Using a URI that does not resolve to the container will result in a failure.

## Advanced Usage

Health check is compiled as [AOT](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/?tabs=windows%2Cnet8), so it can run on the most bare `runtime-deps:*-chiseled` images with no issues.

It uses a [generic host](https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host?tabs=appbuilder), so you have the full [.NET Configuration system](https://learn.microsoft.com/en-us/dotnet/core/extensions/configuration) available to you. For example, you don't have to bake in your healthcheck uri into your image, you can use `DISTROLESS_HEALTHCHECKS_` prefixed environment variables to specify the runtime settings.

```dockerfile
FROM mcr.microsoft.com/dotnet/nightly/runtime-deps:8.0-noble-chiseled

# Get the executable and copy it to any path you want
COPY --from=ghcr.io/alexaka1/distroless-dotnet-healthchecks:1 / /iamspecial
# Setup your healthcheck endpoints via environment variable in Dockerfile, or at runtime via `docker run -e DISTROLESS_HEALTHCHECKS_URIS__0="http://localhost/healthz" -e DISTROLESS_HEALTHCHECKS_URIS__1="http://localhost/some/other/endpoint"`
ENV DISTROLESS_HEALTHCHECKS_URI="http://localhost/healthz"
# Setup the healthcheck using the EXEC array syntax
HEALTHCHECK CMD ["/iamspecial/Distroless.HealthChecks"]

# Start your app as normal
WORKDIR /app
ENTRYPOINT ["./My.Awesome.Aot.WebApp"]
```

> [!IMPORTANT]
> For simplicity's sake the health check uses the generic host from `Host.CreateApplicationBuilder(settings)`. This means that if your app uses `DOTNET_` prefixed environment variables, they will interfere with the health check as they will be read by the host.

> [!NOTE]
> The `DISTROLESS_HEALTHCHECKS_` prefix environment variables are read after the `DOTNET_` prefixed environment variables, so if `DOTNET_` prefixed environment variables are defined, they will take precedence for certain defaults of the generic host. This may not be ideal for all use cases. Feel free to open an issue with your use case.

The image uses semver. It is recommended that you pin it to at least a major version, instead of `latest`. I.e. `ghcr.io/alexaka1/distroless-dotnet-healthchecks:1`.

### Release binaries

If you can't copy from the image, each [GitHub release](https://github.com/alexaka1/distroless-dotnet-healthchecks/releases) has the image root as a tarball. It contains the executable, `appsettings.json`, and the CycloneDX SBOM.

| Asset | libc | Architecture |
| --- | --- | --- |
| `distroless-dotnet-healthchecks-linux-x64.tar.gz` | glibc (from the `ubuntu-chiseled` build) | x64 |
| `distroless-dotnet-healthchecks-linux-arm64.tar.gz` | glibc (from the `ubuntu-chiseled` build) | arm64 |
| `distroless-dotnet-healthchecks-linux-musl-x64.tar.gz` | musl (from the `alpine` build) | x64 |
| `distroless-dotnet-healthchecks-linux-musl-arm64.tar.gz` | musl (from the `alpine` build) | arm64 |

```shell
curl -fsSLO https://github.com/alexaka1/distroless-dotnet-healthchecks/releases/latest/download/distroless-dotnet-healthchecks-linux-x64.tar.gz
gh attestation verify distroless-dotnet-healthchecks-linux-x64.tar.gz --repo alexaka1/distroless-dotnet-healthchecks
mkdir -p healthchecks && tar -xzf distroless-dotnet-healthchecks-linux-x64.tar.gz -C healthchecks
```

### .NET Configuration

The `Uri` parameter is just a convenience input for baking in the url to the Dockerfile. You can however set logic to your builds to configure the underlying Uri array instead. Such as: `DISTROLESS_HEALTHCHECKS_Uris__0=http://localhost:8080/healthz` and `DISTROLESS_HEALTHCHECKS_Uris__1=http://localhost/some/other/path`.

When a setting is in more than one place, the last of these wins:

1. `appsettings.json`
2. Environment variables without a prefix, which your app may use too
3. Environment variables with the `DISTROLESS_HEALTHCHECKS_` prefix
4. Command line arguments, such as `--uri`

For example, `DISTROLESS_HEALTHCHECKS_Logging__LogLevel__Default=None` stops the health check from logging failed checks, and leaves your app's log level alone. A more specific category still beats `Default`, so if your app sets `Logging__LogLevel__Microsoft`, set `DISTROLESS_HEALTHCHECKS_Logging__LogLevel__Microsoft=None` too.

### Framework exception messages

When a `System.*` exception is thrown, its message is a **resource key** (for example `ArgumentNull_Generic`) instead of the full text. Parameters may be appended after a comma, for example `ArgumentNull_Generic, value`.

To decode a key:

1. Take the key name (the part before the first `,`, if present).
2. Search the [.NET runtime repository](https://github.com/dotnet/runtime) for that string in a `Strings.resx` file.
3. The matching `<value>` entry is the human-readable message.

## SBOM and vulnerability scanning

This section is for teams that track their image contents with SBOMs or vulnerability scanners. If that's not you, the usage above is all you need.

The health check is a Native AOT executable, so the .NET runtime and its NuGet dependencies are compiled into it. A scanner can't find them by looking at the file. We publish that information in these places:

| Where | What it contains | How to read it |
| --- | --- | --- |
| `Distroless.HealthChecks.cdx.json` at the image root | CycloneDX SBOM, generated at publish from the restored packages. It lists the NuGet packages and the .NET runtime pack compiled into the executable. | Syft and `docker buildx build --sbom=true` pick it up when it is copied into your image. |
| ELF `.note.package` in the executable | The tool's name, version, architecture, and license | Syft reads it from the executable itself. |
| BuildKit attestations on each release image | SPDX SBOM and SLSA provenance of this image | `docker buildx imagetools inspect ghcr.io/alexaka1/distroless-dotnet-healthchecks:1 --format '{{ json .SBOM }}'` |
| GitHub artifact attestation on each release image and [release binary](#release-binaries) | Signed build provenance | `gh attestation verify`, as shown under [Security](#security) |

The tool is identified as `pkg:generic/Alexaka1.Distroless.HealthChecks@<version>`. Its dependencies keep their `pkg:nuget` purls, which are what .NET security advisories match.

What your scanner sees depends on what you copy:

- **Copy the image root** (`COPY --from=ghcr.io/alexaka1/distroless-dotnet-healthchecks:1 / /healthchecks`, as in the examples above). The CycloneDX file comes along, so your image's SBOM includes the .NET runtime version and a .NET CVE will be reported against your image.
- **Copy only the executable.** Your SBOM records the tool's name and version, but not the .NET runtime inside it, so .NET CVEs in the health check will not be reported.

A .NET runtime fix reaches you through a new release of this image. Rebuild your image on that release to pick it up, for example by letting Renovate or Dependabot update the image digest.

## Building

You will need the .NET 11 SDK and the .NET 10 runtime installed, along with docker and buildx. You don't need Node, unless you plan to open PRs, in which case it is recommended you also add changesets to your PRs.

On Windows you must use WSL2 as the docker backend.

### Tests

```bash
dotnet test
```

It can take a long time. To test only the Alpine or only the glibc images, filter by trait:

```bash
dotnet test --filter-trait BaseImageType=alpine
dotnet test --filter-trait BaseImageType=ubuntu-chiseled
```

# Contributing

The `beta` branch should be used for releasing `beta` versions. Because the main branch also tags the release with `latest`, which is not desirable.

# Security

To verify attestation, you could use the GitHub CLI:  
i.e.:

```shell
gh attestation verify \
  oci://ghcr.io/alexaka1/distroless-dotnet-healthchecks:1 \           
  --repo alexaka1/distroless-dotnet-healthchecks
```
