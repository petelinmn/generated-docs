# Example: run the process as an unprivileged user.
#
# Module: kubernetes/01-containers (advanced)
# Folder: tracks/kubernetes/modules/01-containers/code/examples
#         (Git Bash: export MSYS_NO_PATHCONV=1)
# Build:  docker build -t t:user 02-non-root
# Run:    docker run --rm t:user   ->  uid=1000(app) gid=1000(app) groups=1000(app)
# Tests:  bats tests (from the code/ folder)

FROM alpine:3.22
# Without USER the process is root inside the container: an escaped attacker gets everything.
RUN adduser -D app
USER app
CMD ["id"]
