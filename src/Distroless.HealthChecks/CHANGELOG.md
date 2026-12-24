# alexaka1/distroless-dotnet-healthchecks

## 1.8.2

### Patch Changes

- [#1544](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/1544) [`c7779c7`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/c7779c7fa865a46dd80ae9b7428745fd36439048) Thanks [@alexaka1](https://github.com/alexaka1)! - Let environment variables with the `DISTROLESS_HEALTHCHECKS_` prefix override `appsettings.json` and environment variables without the prefix. `DISTROLESS_HEALTHCHECKS_Logging__LogLevel__Default` was ignored, because the `appsettings.json` in the image set the level back to `Error`. Command line arguments, such as `--uri`, still override environment variables.

## 1.8.1

### Patch Changes

- [#1474](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/1474) [`66ad680`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/66ad680dc42ab413757587c15722959ad61964b8) Thanks [@alexaka1](https://github.com/alexaka1)! - Build the health check with the .NET 11 RC 3 SDK, which fixes the Native AOT compiler vulnerability [GHSA-p3jp-9v83-76w9](https://github.com/advisories/GHSA-p3jp-9v83-76w9) (CVE-2026-111497). 1.8.0 was never published, because its release build failed on this advisory, so this release ships the 1.8.0 changes too.

## 1.8.0

### Minor Changes

- [#1471](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/1471) [`3cf084b`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/3cf084b900295f829b280a3de3c6b023453787f6) Thanks [@alexaka1](https://github.com/alexaka1)! - Attach the health check to each GitHub release as a tarball for linux-x64, linux-arm64, linux-musl-x64 and linux-musl-arm64. Each tarball holds the image root (the executable, `appsettings.json` and the CycloneDX SBOM) and has a signed build provenance attestation.

### Patch Changes

- [#1460](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/1460) [`2cfddcc`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/2cfddccb211fc23cbf8a6c54a0a4549d8b4c198f) Thanks [@alexaka1](https://github.com/alexaka1)! - Identify the Native AOT health check in Docker SBOM scans. The executable carries an ELF package note with its name and version, and publish writes a CycloneDX file next to it so a copied image root includes the NuGet graph and the .NET runtime pack.

## 1.7.0

### Minor Changes

- [#1447](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/1447) [`05759c4`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/05759c4846699508423390e501512dddaef3a319) Thanks [@alexaka1](https://github.com/alexaka1)! - Upgrade the Native AOT health check to .NET 11. Container tests now include .NET 11 runtime-deps images, alongside the existing .NET 8, 9, and 10 images.

## 1.6.1

### Patch Changes

- [#1320](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/1320) [`c4bc3fc`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/c4bc3fc487eac91943c85e0677a1f50509f8acd6) Thanks [@alexaka1](https://github.com/alexaka1)! - Point the container image source metadata at the package directory so Renovate can discover the existing changelog and include release notes in downstream update pull requests.

## 1.6.0

### Minor Changes

- [#1293](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/1293) [`7ff6304`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/7ff630443a8ca2481afeec9fd2f6084d10515471) Thanks [@alexaka1](https://github.com/alexaka1)! - Reduce native binary size by removing health check framework dependencies, using a static HttpClient, and enabling AOT feature switches. Restore structured JSON failure reports and console-compatible stderr output without using `ILogger` in application code.

## 1.5.8

### Patch Changes

- [#1300](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/1300) [`fcf3386`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/fcf33863cb62394ad5f75928fea825c334866196) Thanks [@alexaka1](https://github.com/alexaka1)! - Fix release workflow failure when appending binary size comparison to release notes. The append step no longer re-fetches the previous release by tag (which returned 404 after the failed 1.5.6 release); it uses the already-fetched releases list instead.

## 1.5.7

### Patch Changes

- [#1298](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/1298) [`91105c5`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/91105c57e2636901f9433f8e4c598bc0161ef7fa) Thanks [@alexaka1](https://github.com/alexaka1)! - Fix release binary size measurement by reading build output locally instead of pulling digest images, and exclude buildx SBOM/provenance artifacts from total size.

## 1.5.6

### Patch Changes

- [#1162](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/1162) [`b0a8795`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/b0a8795bedfebc75b7f7f1cadc3e2fe2acbeaf5a) Thanks [@copilot-swe-agent](https://github.com/apps/copilot-swe-agent)! - Bump dependencies

- [#1291](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/1291) [`766b736`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/766b7367f33d303bc28e05cb7d534ad7aa900526) Thanks [@alexaka1](https://github.com/alexaka1)! - Add binary size comparison table to GitHub release notes, showing executable and total publish size per variant and platform with deltas from the previous release.

## 1.5.5

### Patch Changes

- [#1096](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/1096) [`2168797`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/216879733b3f5b56f23b7aa143246af4ac75bd33) Thanks [@copilot-swe-agent](https://github.com/apps/copilot-swe-agent)! - update dotnet version

## 1.5.4

### Patch Changes

- [#1066](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/1066) [`874bce2`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/874bce20cb5ce8a342f766fa431639bcf455474f) Thanks [@copilot-swe-agent](https://github.com/apps/copilot-swe-agent)! - Update dependencies

## 1.5.3

### Patch Changes

- [#1000](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/1000) [`968510e`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/968510e04c3015ea712d0592e2a8ce64751c977a) Thanks [@alexaka1](https://github.com/alexaka1)! - Update release naming strategy

## 1.5.2

### Patch Changes

- [#992](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/992) [`b6786b8`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/b6786b8ee88af5e0284944a348789d52d9341dad) Thanks [@alexaka1](https://github.com/alexaka1)! - Refactor release workflow

## 1.5.1

### Patch Changes

- [#988](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/988) [`7e7eaf0`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/7e7eaf0ade774a2b72e7825bce51900a87975517) Thanks [@alexaka1](https://github.com/alexaka1)! - Update dependencies

## 1.5.0

### Minor Changes

- [#930](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/930) [`f0e8955`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/f0e8955c56bf4170c269f7b28e2b8ef32ee7296e) Thanks [@alexaka1](https://github.com/alexaka1)! - Upgrade to .net 10

## 1.4.1

### Patch Changes

- [#929](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/929) [`baf3477`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/baf3477a245149699cc7c55f075280fdc30e88c1) Thanks [@alexaka1](https://github.com/alexaka1)! - Upgrade dependencies

## 1.4.0

### Minor Changes

- [#734](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/734) [`61806c1`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/61806c1538a5372be1b13a78b00d8d630018beb6) Thanks [@alexaka1](https://github.com/alexaka1)! - Add annotations to `docker buildx imagetools create` steps, pass annotations through `docker/build-push-action`, and split annotation levels between manifest and index in nightly and release workflows.

## 1.3.0

### Minor Changes

- [#705](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/705) [`8481c8d`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/8481c8df1c73da46b6a501e674fb909255d4cebd) Thanks [@alexaka1](https://github.com/alexaka1)! - Add alpine arm64 image.

  Alter tests to test alpine arm64 image too.

## 1.3.0-beta.8

### Minor Changes

- [`5cc84d4`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/5cc84d49c682e95b47c4649f679857640c17d4ce) Thanks [@alexaka1](https://github.com/alexaka1)! - Test sbom

## 1.3.0-beta.7

### Minor Changes

- [`97c4240`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/97c42403b63fe7fedbd64603df52a61e6e596283) Thanks [@alexaka1](https://github.com/alexaka1)! - .

## 1.3.0-beta.6

### Minor Changes

- [#718](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/718) [`281142b`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/281142bf42478e6302230e308727427778e6ecac) Thanks [@github-actions](https://github.com/apps/github-actions)! - .

## 1.3.0-beta.5

### Minor Changes

- [`6fc1c25`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/6fc1c251b91c9c29a2a2b070b36593fd644caab5) Thanks [@alexaka1](https://github.com/alexaka1)! - .

## 1.3.0-beta.4

### Minor Changes

- [`2985c47`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/2985c47c46a5100bbf1b6b2dd7eb6008c536cd4f) Thanks [@alexaka1](https://github.com/alexaka1)! - .

## 1.3.0-beta.3

### Minor Changes

- [#715](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/715) [`f5b3e5a`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/f5b3e5abe2ca82b16a68353127ef76e702ca2bf0) Thanks [@github-actions](https://github.com/apps/github-actions)! - .

## 1.3.0-beta.2

### Minor Changes

- [`0df9737`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/0df973770978140641e98472261b71f144102f65) Thanks [@alexaka1](https://github.com/alexaka1)! - .

## 1.3.0-beta.1

### Minor Changes

- [`3b44307`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/3b4430780bf02f6513aa96879a9bf5454c5060c6) Thanks [@alexaka1](https://github.com/alexaka1)! - .

## 1.3.0-beta.0

### Minor Changes

- [#705](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/705) [`8481c8d`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/8481c8df1c73da46b6a501e674fb909255d4cebd) Thanks [@alexaka1](https://github.com/alexaka1)! - Add alpine arm64 image.

  Alter tests to test alpine arm64 image too.

## 1.2.0

### Minor Changes

- [#686](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/686) [`3a583e6`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/3a583e690a5a8dbdcae2f6963d29102ec86522b3) Thanks [@alexaka1](https://github.com/alexaka1)! - Only allow amd64 alpine build, as cross compilation is not working with musl

- [#683](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/683) [`f1d838b`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/f1d838bf37c9f1b774234969d810d83f1c407548) Thanks [@alexaka1](https://github.com/alexaka1)! - Remove extra cpu instruction platforms as they are not used anyway

- [#683](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/683) [`f1d838b`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/f1d838bf37c9f1b774234969d810d83f1c407548) Thanks [@alexaka1](https://github.com/alexaka1)! - Add support for alpine based healthchecks under the `-alpine` suffix tags

### Patch Changes

- [#696](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/696) [`4d513be`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/4d513be4216519f78a54269edb93b97f294bfc7f) Thanks [@copilot-swe-agent](https://github.com/apps/copilot-swe-agent)! - Remove --platform=$BUILDPLATFORM from base runtime layers that should use target platform

## 1.2.0-beta.2

### Minor Changes

- [#686](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/686) [`3a583e6`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/3a583e690a5a8dbdcae2f6963d29102ec86522b3) Thanks [@alexaka1](https://github.com/alexaka1)! - Only allow amd64 alpine build, as cross compilation is not working with musl

### Patch Changes

- [#696](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/696) [`4d513be`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/4d513be4216519f78a54269edb93b97f294bfc7f) Thanks [@copilot-swe-agent](https://github.com/apps/copilot-swe-agent)! - Remove --platform=$BUILDPLATFORM from base runtime layers that should use target platform

## 1.2.0-beta.1

### Minor Changes

- [#680](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/680) [`4ac4bf2`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/4ac4bf218f8222cac4a77a81da4f7235c6af1289) Thanks [@alexaka1](https://github.com/alexaka1)! - Remove extra cpu instruction platforms as they are not used anyway

## 1.2.0-beta.0

### Minor Changes

- [`0e799a0`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/0e799a08da1a62502c0e57916d029ad91874e046) Thanks [@alexaka1](https://github.com/alexaka1)! - Add support for alpine based healthchecks under the `-alpine` suffix tags

## 1.1.3

### Patch Changes

- [#664](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/664) [`c315148`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/c315148ccc7c24bb2d70d25c119b0ea7feff47c8) Thanks [@alexaka1](https://github.com/alexaka1)! - Upgrade dependencies

## 1.1.2

### Patch Changes

- [#611](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/611) [`2fe8d7d`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/2fe8d7dad2883a2094fe5776415bed3b9de4d458) Thanks [@alexaka1](https://github.com/alexaka1)! - Update dependencies

## 1.1.1

### Patch Changes

- [#485](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/485) [`f928ae2`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/f928ae21032e7255c93180afa5d7d636d79c1163) Thanks [@alexaka1](https://github.com/alexaka1)! - Recompile with newer sdk

  Bump dependencies

## 1.1.0

### Minor Changes

- [#160](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/160) [`a11e7c0`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/a11e7c068fec0b5b024799471d67ff9f28a6957e) Thanks [@alexaka1](https://github.com/alexaka1)! - Add .Net 10 support

### Patch Changes

- [#160](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/160) [`a11e7c0`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/a11e7c068fec0b5b024799471d67ff9f28a6957e) Thanks [@alexaka1](https://github.com/alexaka1)! - This is a pre-release test. It is the same as 1.0.1

## 1.0.2

### Patch Changes

- [#335](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/335) [`7e45ca2`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/7e45ca20edd1d3564b815e5daf1ebb1c2da08db6) Thanks [@alexaka1](https://github.com/alexaka1)! - Rebuild with newer SDK

## 1.1.0-next.1

### Minor Changes

- [#160](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/160) [`2b4c7fb`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/2b4c7fb69f04dcd1c6a09e4b8a3f7b930110a6a9) Thanks [@alexaka1](https://github.com/alexaka1)! - Add .Net 10 support

## 1.0.2-next.0

### Patch Changes

- [`dfbcd68`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/dfbcd6810b565050e0a34568aeb1373bf4842672) Thanks [@alexaka1](https://github.com/alexaka1)! - This is a pre-release test. It is the same as 1.0.1

## 1.0.1

### Patch Changes

- [#112](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/112) [`0ff7660`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/0ff76609eff4c256df75436db51268dddb3412e2) Thanks [@alexaka1](https://github.com/alexaka1)! - Bump deps to .NET 9.0.1

  Recompile with newer SDK

## 1.0.0

### Major Changes

- [#44](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/44) [`fa4804d`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/fa4804de735c947c0b2038409af0e970e4edfcab) Thanks [@alexaka1](https://github.com/alexaka1)! - Initial release 🎉

## 0.2.0

### Minor Changes

- [#27](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/27) [`9af1f1a`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/9af1f1acf8680db05864886166240bee53c5ac26) Thanks [@alexaka1](https://github.com/alexaka1)! - Change arguments to be `Uri` and `Uris` respectively

  `Uri` takes a single uri, and is mutually exclusive with `Uris` which takes a list of uris using the index syntax such as `Uris__0`, `Uris__1` etc.

## 0.1.0

### Minor Changes

- [#21](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/21) [`8d4cea7`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/8d4cea73d9bca6430fd29de367189c5445532eed) Thanks [@alexaka1](https://github.com/alexaka1)! - Add docs and license

## 0.0.1

### Patch Changes

- [#15](https://github.com/alexaka1/distroless-dotnet-healthchecks/pull/15) [`0297c9e`](https://github.com/alexaka1/distroless-dotnet-healthchecks/commit/0297c9ee420abe556e52ea623a0dd0b7f24ae9fb) Thanks [@alexaka1](https://github.com/alexaka1)! - Restrict health checks to be only valid on loopback addresses.

  This limits the attack surface of the app, so that it can't be used to exfiltrate data from the container, by a malicious healthcheck address.
