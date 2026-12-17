#!/usr/bin/env bash
# Usage: prune_branches.sh [--dry-run]
set -euo pipefail

dry=0
if [[ ${1:-} == --dry-run ]]; then dry=1; fi

current=$(git rev-parse --abbrev-ref HEAD)
protected=" main develop $current "

# --merged main: merged into main, not into whatever is checked out; --format has no "* " marker
while IFS= read -r b; do
  [[ $protected == *" $b "* ]] && continue
  if (( dry )); then
    echo "would delete $b"
    continue
  fi
  echo "deleting $b"
  git branch -d "$b"
  if git ls-remote --exit-code --heads origin "$b" > /dev/null 2>&1; then
    git push origin --delete "$b"
  fi
done < <(git branch --merged main --format='%(refname:short)')
