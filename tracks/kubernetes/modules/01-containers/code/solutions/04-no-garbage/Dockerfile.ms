# Solution: exercise 4, fix 2 — use the big file in a throwaway stage.
#
# Module: kubernetes/01-containers (exercises)
# Folder: tracks/kubernetes/modules/01-containers/code/solutions
#         (Git Bash: export MSYS_NO_PATHCONV=1)
# Run:    mkdir -p ../tmp-run && head -c 20000000 /dev/zero > ../tmp-run/big.bin
#         docker build -t g:ms -f 04-no-garbage/Dockerfile.ms ../tmp-run
#         docker images g:ms   ->  12.8MB
# Clean:  rm -rf ../tmp-run
# Tests:  bats tests (from the code/ folder)

FROM alpine:3.22 AS build
COPY big.bin /big.bin
# Stand-in for real work that needs the big input and produces a small output.
RUN echo result > /out.txt

# Only what COPY --from names reaches the final image.
FROM alpine:3.22
COPY --from=build /out.txt /out.txt
