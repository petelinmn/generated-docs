# Solution: exercise 3 — make `sleep` stoppable without --init.
#
# Module: kubernetes/01-containers (exercises)
# Folder: tracks/kubernetes/modules/01-containers/code/solutions
#         (Git Bash: export MSYS_NO_PATHCONV=1)
# Build:  docker build -t t:trap 03-trap
# Run:    docker run -d --name tr t:trap; time docker stop tr   ->  <1 s; docker logs tr -> bye
# Clean:  docker rm tr
# Tests:  bats tests (from the code/ folder)

FROM alpine:3.22
# The shell is PID 1 and installs a TERM handler. `sleep &` + `wait` matters:
# sh runs traps only between commands, and `wait` is interrupted by the signal,
# while a foreground `sleep 300` would delay the handler for 300 s.
CMD ["sh", "-c", "trap \"echo bye; exit 0\" TERM; sleep 300 & wait"]
