#!/usr/bin/env bash
# Usage: release.sh X.Y.Z
set -euo pipefail

version=${1:?usage: release.sh X.Y.Z}
[[ $version =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]] || { echo "bad version: $version" >&2; exit 2; }
tag="v$version"

[[ $(git rev-parse --abbrev-ref HEAD) == main ]] || { echo "release only from main" >&2; exit 1; }
[[ -z $(git status --porcelain) ]] || { echo "working tree is not clean" >&2; exit 1; }
if git rev-parse -q --verify "refs/tags/$tag" > /dev/null; then
  echo "tag exists: $tag" >&2
  exit 1
fi

git pull --ff-only origin main        # stops if local and remote main have diverged
git tag -a "$tag" -m "Release $version"
git push origin main "refs/tags/$tag" # exactly these refs, no force
echo "released $version"
