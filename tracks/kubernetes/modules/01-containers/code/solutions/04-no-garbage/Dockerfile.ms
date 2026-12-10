# Solution: exercise 4, fix 2 — use the big file in a throwaway stage.
#
# Module: kubernetes/01-containers (exercises)
# Build:  head -c 20000000 /dev/zero > big.bin
#         docker build -t g:ms -f Dockerfile.ms .   ->  same size as alpine:3.22
# Tests:  bats tests (from the code/ folder)

FROM alpine:3.22 AS build
COPY big.bin /big.bin
# Stand-in for real work that needs the big input and produces a small output.
RUN echo result > /out.txt

# Only what COPY --from names reaches the final image.
FROM alpine:3.22
COPY --from=build /out.txt /out.txt
