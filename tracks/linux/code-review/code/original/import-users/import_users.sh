#!/bin/bash
# Usage: import_users.sh USERS.csv   (OUT: the import log; IMPORT_LOCK: the lock path)
set -euo pipefail

LOCK=${IMPORT_LOCK:-/tmp/import.lock}

if [ -f $LOCK ]; then
  echo "already running" >&2
  exit 1
fi
touch $LOCK

count=0
cat "$1" | while read line; do
  name=${line%%,*}
  email=${line##*,}
  echo "importing $name <$email>" >> "$OUT"
  count=$((count + 1))
done

echo "imported $count users"
rm $LOCK
