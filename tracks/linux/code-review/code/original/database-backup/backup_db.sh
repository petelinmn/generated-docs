#!/bin/bash
# Usage: backup_db.sh DB_NAME DEST_DIR   (DB_PASSWORD comes from the environment)
DB=$1
DEST=$2
STAMP=$(date +%Y-%m-%d)

mysqldump -u backup -p"$DB_PASSWORD" "$DB" | gzip > $DEST/$DB-$STAMP.sql.gz
echo "backup done: $DEST/$DB-$STAMP.sql.gz"

find $DEST -name '*.sql.gz' -mtime +14 -delete
