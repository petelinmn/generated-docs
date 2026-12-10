# Solution: exercise 2 — list what actually reached the image.
#
# Module: kubernetes/01-containers (exercises)
# Run:    put a.txt, .env and node_modules/ next to this file, then
#         docker build --no-cache --progress=plain .
#         -> "transferring context: ~100B", the listing has no .env and node_modules
# Tests:  bats tests (from the code/ folder)

FROM alpine:3.22
COPY . /ctx
# -A shows dotfiles too: .env would be visible here if it leaked.
RUN ls -A /ctx
