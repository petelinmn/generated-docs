#!/usr/bin/env bash
# Example: what a commit really is — objects, a tree and a reference.
#
# Module: git/01-basics (advanced, expert)
# Run:    bash examples/03-objects.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
echo 'hello' > readme.md; echo '*.log' > .gitignore
git add . && git commit -qm "Add readme"
echo 'world' >> readme.md && git commit -qam "Extend readme"

run 'git cat-file -t HEAD'
run 'git cat-file -p HEAD'             # a commit: tree, parent, author, message
run 'git cat-file -p "HEAD^{tree}"'    # a tree: names, modes, blobs
run 'cat .git/HEAD'                    # HEAD points to a branch...
run 'cat .git/refs/heads/main'         # ...which is a file with a commit hash
run 'echo hello | git hash-object --stdin'   # a blob name depends only on the content
run 'git ls-files -s'
