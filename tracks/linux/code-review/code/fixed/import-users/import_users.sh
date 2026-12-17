#!/usr/bin/env bash
# Usage: import_users.sh USERS.csv   (OUT: the import log; IMPORT_LOCK: the lock path)
set -euo pipefail

lock=${IMPORT_LOCK:-/tmp/import.lock}

# mkdir is atomic: of two processes only one can create the directory
if ! mkdir "$lock" 2>/dev/null; then
  echo "already running" >&2
  exit 1
fi
trap 'rmdir "$lock"' EXIT

count=0
while IFS= read -r line || [[ -n $line ]]; do
  name=${line%%,*}
  email=${line##*,}
  echo "importing $name <$email>" >> "$OUT"
  count=$((count + 1))
done < "$1"

echo "imported $count users"
