# Solution: exercise 2 — list what actually reached the image.
#
# Module: kubernetes/01-containers (exercises)
# Folder: tracks/kubernetes/modules/01-containers/code/solutions
#         (Git Bash: export MSYS_NO_PATHCONV=1)
# Run:    mkdir -p ../tmp-run/node_modules && cp 02-dockerignore/Dockerfile ../tmp-run/
#         echo a > ../tmp-run/a.txt; echo SECRET=1 > ../tmp-run/.env
#         head -c 5000000 /dev/urandom > ../tmp-run/node_modules/big.bin
#         printf '.env\nnode_modules\n' > ../tmp-run/.dockerignore
#         docker build --no-cache --progress=plain ../tmp-run
#         -> "transferring context: ~100B", the listing has no .env and node_modules
# Clean:  rm -rf ../tmp-run
# Tests:  bats tests (from the code/ folder)

FROM alpine:3.22
COPY . /ctx
# -A shows dotfiles too: .env would be visible here if it leaked.
RUN ls -A /ctx
