#!/usr/bin/env bash
# Example: Git does not record renames; it detects them from similar content.
#
# Module: git/01-basics (advanced)
# Run:    bash examples/06-rename-detection.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

cd "$WORK"
git init -q demo && cd demo
echo x > x.txt && git add . && git commit -qm "Add x"
run 'git mv x.txt y.txt && git status --short'
git commit -qm rename
run 'git log --oneline -- y.txt'            # history stops at the rename...
run 'git log --oneline --follow -- y.txt'   # ...unless --follow is used
