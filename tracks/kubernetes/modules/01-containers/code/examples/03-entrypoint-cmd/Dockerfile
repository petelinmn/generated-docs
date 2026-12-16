# Example: ENTRYPOINT is the program, CMD is its default arguments.
#
# Module: kubernetes/01-containers (advanced)
# Folder: tracks/kubernetes/modules/01-containers/code/examples
#         (Git Bash: export MSYS_NO_PATHCONV=1)
# Build:  docker build -t t:cmd 03-entrypoint-cmd
# Run:    docker run --rm t:cmd                         ->  entry default-arg
#         docker run --rm t:cmd custom-arg              ->  entry custom-arg   (replaces CMD)
#         docker run --rm --entrypoint echo t:cmd x     ->  x                  (replaces both)
# In Kubernetes: command: replaces ENTRYPOINT, args: replaces CMD.
# Tests:  bats tests (from the code/ folder)

FROM alpine:3.22
ENTRYPOINT ["echo", "entry"]
CMD ["default-arg"]
