# Task 03: each problem is shown on the original script and checked on the fixed one.
load helpers

TASK=import-users
SCRIPT=import_users.sh

setup() {
  new_sandbox
  export OUT="$SB/import.log"
  export IMPORT_LOCK="$SB/import.lock"
  printf 'ann,ann@example.com\nbob,bob@example.com\ncy,cy@example.com\n' > "$SB/users.csv"
}

teardown() {
  teardown_sandbox
}

@test "original: the summary says 0 because the loop runs in a pipeline subshell" {
  run_script original $TASK $SCRIPT "$SB/users.csv"
  [ "$status" -eq 0 ]
  [ "$(wc -l < "$OUT")" -eq 3 ]
  [[ "$output" == *"imported 0 users"* ]]
}

@test "fixed: the summary shows the real number" {
  run_script fixed $TASK $SCRIPT "$SB/users.csv"
  [ "$status" -eq 0 ]
  [[ "$output" == *"imported 3 users"* ]]
}

@test "original: the last line without a newline is silently lost" {
  printf 'ann,ann@example.com\nbob,bob@example.com' > "$SB/users.csv"
  run_script original $TASK $SCRIPT "$SB/users.csv"
  [ "$(wc -l < "$OUT")" -eq 1 ]
  ! grep -q bob "$OUT"
}

@test "fixed: every line is processed, with or without the final newline" {
  printf 'ann,ann@example.com\nbob,bob@example.com' > "$SB/users.csv"
  run_script fixed $TASK $SCRIPT "$SB/users.csv"
  [[ "$output" == *"imported 2 users"* ]]
  grep -q 'importing bob <bob@example.com>' "$OUT"
}

@test "original: read without -r eats the backslash and the leading spaces" {
  printf '  a\\b,x@example.com\n' > "$SB/users.csv"
  run_script original $TASK $SCRIPT "$SB/users.csv"
  grep -q '^importing ab <x@example.com>$' "$OUT"
}

@test "fixed: the line is taken as it is" {
  printf '  a\\b,x@example.com\n' > "$SB/users.csv"
  run_script fixed $TASK $SCRIPT "$SB/users.csv"
  grep -qF 'importing   a\b <x@example.com>' "$OUT"
}

@test "original: after a failure the lock stays and every next run refuses" {
  run_script original $TASK $SCRIPT "$SB/no-such-file.csv"
  [ "$status" -ne 0 ]
  [ -e "$IMPORT_LOCK" ]
  run_script original $TASK $SCRIPT "$SB/users.csv"
  [ "$status" -eq 1 ]
  [[ "$output" == *"already running"* ]]
}

@test "fixed: the lock is released after a failure, so the next run works" {
  run_script fixed $TASK $SCRIPT "$SB/no-such-file.csv"
  [ "$status" -ne 0 ]
  [ ! -e "$IMPORT_LOCK" ]
  run_script fixed $TASK $SCRIPT "$SB/users.csv"
  [ "$status" -eq 0 ]
}

@test "fixed: a held lock makes the second instance refuse, and the lock stays with its owner" {
  mkdir "$IMPORT_LOCK"
  run_script fixed $TASK $SCRIPT "$SB/users.csv"
  [ "$status" -eq 1 ]
  [[ "$output" == *"already running"* ]]
  [ -d "$IMPORT_LOCK" ]
  [ ! -e "$OUT" ]
}

@test "fixed: the lock is released after a signal" {
  printf 'ann,ann@example.com\n' > "$SB/users.csv"
  stub slowlog 'sleep 2'
  # a script variant that blocks inside the loop, so that the signal arrives while the lock is held
  sed 's|echo "importing|PATH="$STUB_DIR/bin:$PATH" slowlog; echo "importing|' "$ROOT/fixed/$TASK/$SCRIPT" > "$SB/slow.sh"
  PATH="$SB/bin:$PATH" bash "$SB/slow.sh" "$SB/users.csv" &
  local pid=$!
  for _ in $(seq 1 50); do [ -d "$IMPORT_LOCK" ] && break; sleep 0.1; done
  [ -d "$IMPORT_LOCK" ]
  kill -TERM "$pid" 2>/dev/null || true
  wait "$pid" 2>/dev/null || true
  [ ! -e "$IMPORT_LOCK" ]
}
