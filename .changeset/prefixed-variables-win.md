---
"distroless-dotnet-healthchecks": patch
---

Let environment variables with the `DISTROLESS_HEALTHCHECKS_` prefix override `appsettings.json` and environment variables without the prefix. `DISTROLESS_HEALTHCHECKS_Logging__LogLevel__Default` was ignored, because the `appsettings.json` in the image set the level back to `Error`. Command line arguments, such as `--uri`, still override environment variables.
