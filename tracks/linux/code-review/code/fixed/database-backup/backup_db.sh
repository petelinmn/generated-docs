#!/usr/bin/env bash
# Usage: backup_db.sh DB_NAME DEST_DIR   (DB_PASSWORD comes from the environment)
set -euo pipefail

db=${1:?usage: backup_db.sh DB_NAME DEST_DIR}
dest=${2:?usage: backup_db.sh DB_NAME DEST_DIR}
stamp=$(date +%Y-%m-%d)
final="$dest/$db-$stamp.sql.gz"

# write to a temporary file in the same directory, then rename: the final name appears only for a complete copy
tmp=$(mktemp "$dest/.$db.XXXXXX")
trap 'rm -f "$tmp"' EXIT

# the password goes through the environment, not through the process arguments
MYSQL_PWD=$DB_PASSWORD mysqldump -u backup "$db" | gzip > "$tmp"
mv "$tmp" "$final"
echo "backup done: $final"

find "$dest" -name '*.sql.gz' -mtime +14 -delete
