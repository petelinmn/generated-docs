# syntax=docker/dockerfile:1
# Example: multi-stage build — compile in one stage, ship only the binary.
#
# Module: kubernetes/01-containers (basics, advanced)
# Folder: tracks/kubernetes/modules/01-containers/code/examples
#         (Git Bash: export MSYS_NO_PATHCONV=1)
# Build:  docker build -t hello:multi 01-hello
# Run:    docker run --rm -p 18080:8080 hello:multi     (Ctrl+C stops it)
#         curl -s localhost:18080   ->  Hello from <container id>
# Tests:  bats tests (from the code/ folder)

# Stage 1: has the compiler, never shipped.
FROM golang:1.24-alpine AS build
WORKDIR /src
# Rarely changing files first: editing main.go keeps this layer cached.
COPY go.mod ./
COPY *.go ./
# CGO_ENABLED=0 links statically: scratch has no C library to load.
RUN CGO_ENABLED=0 go build -o /hello .

# Stage 2: empty base, one layer with the binary (~13 MB instead of ~500 MB).
# No shell inside, so `docker exec ... sh` fails: debug with ephemeral containers.
FROM scratch
COPY --from=build /hello /hello
EXPOSE 8080
# Exec form: /hello is PID 1 and receives SIGTERM directly.
ENTRYPOINT ["/hello"]
