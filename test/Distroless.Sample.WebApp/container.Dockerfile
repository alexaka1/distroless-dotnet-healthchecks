# Puts the prebuilt sample app and health check on the runtime image under test, so a test compiles nothing.
ARG IMAGE
ARG RUNTIME_TAG
ARG HEALTHCHECK_IMAGE
ARG SAMPLE_IMAGE

FROM ${HEALTHCHECK_IMAGE} AS healthcheck
FROM ${SAMPLE_IMAGE} AS sample

FROM ${IMAGE}:${RUNTIME_TAG}
EXPOSE 8080
EXPOSE 8081
WORKDIR /healthchecks
COPY --from=healthcheck / .
HEALTHCHECK --interval=1s --timeout=1s --retries=3 \
   CMD ["/healthchecks/Distroless.HealthChecks"]
USER $APP_UID
WORKDIR /app
COPY --from=sample --chown=$APP_UID / .

ENTRYPOINT ["./Distroless.Sample.WebApp"]
