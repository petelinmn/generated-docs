# Example: ARG exists only at build time, ENV stays in the image — and both leak to history.
#
# Module: kubernetes/01-containers (expert)
# Folder: tracks/kubernetes/modules/01-containers/code/examples
#         (Git Bash: export MSYS_NO_PATHCONV=1)
# Build:  docker build --build-arg TOKEN=abc -t g:arg 05-arg-vs-env
# Run:    docker run --rm g:arg                          ->  run: TOKEN=[] MODE=[prod]
#         docker history g:arg --no-trunc --format '{{.CreatedBy}}' | grep TOKEN=abc
# Never pass secrets this way: use RUN --mount=type=secret (see solutions/04-no-garbage).
# Tests:  bats tests (from the code/ folder)

FROM alpine:3.22
ARG TOKEN
ENV MODE=prod
# BuildKit records the ARG values a RUN saw: "RUN |1 TOKEN=abc ..." in docker history.
RUN echo "build sees TOKEN=$TOKEN"
CMD ["sh", "-c", "echo run: TOKEN=[$TOKEN] MODE=[$MODE]"]
