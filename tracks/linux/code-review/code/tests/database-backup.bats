# Task 02: each problem is shown on the original script and checked on the fixed one.
load helpers

TASK=database-backup
SCRIPT=backup_db.sh

setup() {
  new_sandbox
  # a stub mysqldump: records the arguments and the environment password, prints a fake dump, exits with $DUMP_EXIT
  stub mysqldump 'echo "$*" > "$STUB_DIR/dump.args"
echo "${MYSQL_PWD:-}" > "$STUB_DIR/dump.pwd"
echo "-- fake dump"
exit "${DUMP_EXIT:-0}"'
  export DB_PASSWORD=s3cret
  mkdir -p "$SB/dest"
  touch -d '20 days ago' "$SB/dest/shop-old.sql.gz"
}

teardown() {
  teardown_sandbox
}

today() { date +%Y-%m-%d; }

@test "original: a failed dump is reported as success" {
  DUMP_EXIT=3 run_script original $TASK $SCRIPT shop "$SB/dest"
  [ "$status" -eq 0 ]
  [[ "$output" == *"backup done"* ]]
}

@test "original: after a failed dump an empty file looks like today's backup and the good old copy is gone" {
  DUMP_EXIT=3 run_script original $TASK $SCRIPT shop "$SB/dest"
  [ -e "$SB/dest/shop-$(today).sql.gz" ]
  [[ "$(gzip -dc "$SB/dest/shop-$(today).sql.gz")" == "-- fake dump" ]]
  [ ! -e "$SB/dest/shop-old.sql.gz" ]
}

@test "fixed: a failed dump is an error, leaves no backup file and keeps the old copy" {
  DUMP_EXIT=3 run_script fixed $TASK $SCRIPT shop "$SB/dest"
  [ "$status" -ne 0 ]
  [[ "$output" != *"backup done"* ]]
  [ ! -e "$SB/dest/shop-$(today).sql.gz" ]
  [ -e "$SB/dest/shop-old.sql.gz" ]
  [ -z "$(ls -A "$SB/dest" | grep -v '^shop-old.sql.gz$' || true)" ]
}

@test "original: the password is in the arguments of mysqldump, visible to ps" {
  run_script original $TASK $SCRIPT shop "$SB/dest"
  grep -q -- '-ps3cret' "$SB/dump.args"
}

@test "fixed: the password goes through the environment" {
  run_script fixed $TASK $SCRIPT shop "$SB/dest"
  ! grep -q s3cret "$SB/dump.args"
  [ "$(cat "$SB/dump.pwd")" = "s3cret" ]
}

@test "original: a destination directory with a space breaks the redirection" {
  mkdir -p "$SB/my backups"
  run_script original $TASK $SCRIPT shop "$SB/my backups"
  [[ "$output" == *"ambiguous redirect"* ]]
}

@test "fixed: a good run creates a complete backup, prints its path and rotates old copies" {
  mkdir -p "$SB/my backups"
  touch -d '20 days ago' "$SB/my backups/shop-old.sql.gz"
  run_script fixed $TASK $SCRIPT shop "$SB/my backups"
  [ "$status" -eq 0 ]
  [[ "$output" == *"backup done: $SB/my backups/shop-$(today).sql.gz"* ]]
  [[ "$(gzip -dc "$SB/my backups/shop-$(today).sql.gz")" == "-- fake dump" ]]
  [ ! -e "$SB/my backups/shop-old.sql.gz" ]
}
