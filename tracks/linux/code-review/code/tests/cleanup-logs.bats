# Task 01: each problem is shown on the original script and checked on the fixed one.
load helpers

TASK=cleanup-logs
SCRIPT=cleanup_logs.sh

setup() {
  new_sandbox
  # a stub rm: records its arguments and deletes nothing (the original must never run a real rm here)
  stub rm 'echo "rm $*" >> "$STUB_DIR/rm.log"'
  mkdir -p "$SB/logs/tmp"
  touch "$SB/logs/new.log"
  touch -d '10 days ago' "$SB/logs/old.log" "$SB/logs/old report.log" "$SB/logs/notes.txt"
  echo scratch > "$SB/logs/tmp/scratch.txt"
}

teardown() {
  teardown_sandbox
}

@test "original: without an argument the rm -rf target becomes /tmp/*" {
  run_script original $TASK $SCRIPT
  grep -q '^rm -rf /tmp/' "$SB/rm.log"
}

@test "fixed: without an argument it stops with a usage error and deletes nothing" {
  run_script fixed $TASK $SCRIPT
  [ "$status" -ne 0 ]
  [[ "$output" == *usage* ]]
  [ ! -e "$SB/rm.log" ]
}

@test "original: a file with a space in its name is never removed" {
  run_script original $TASK $SCRIPT "$SB/logs"
  grep -q '^rm old.log$' "$SB/rm.log"
  ! grep -q report "$SB/rm.log"
}

@test "original: a missing directory leaves the script in the current directory, and it cleans that one" {
  touch -d '10 days ago' "$SB/work/old.log"
  run_script original $TASK $SCRIPT "$SB/no-such-dir"
  grep -q '^rm old.log$' "$SB/rm.log"
}

@test "fixed: a missing directory is an error and the current directory is untouched" {
  touch -d '10 days ago' "$SB/work/old.log"
  run_script fixed $TASK $SCRIPT "$SB/no-such-dir"
  [ "$status" -eq 2 ]
  [ -e "$SB/work/old.log" ]
}

@test "original: the second argument is ignored" {
  run_script original $TASK $SCRIPT "$SB/logs" 30
  grep -q '^rm old.log$' "$SB/rm.log"
}

@test "fixed: removes old logs including names with spaces, keeps everything else" {
  run_script fixed $TASK $SCRIPT "$SB/logs"
  [ "$status" -eq 0 ]
  [ ! -e "$SB/logs/old.log" ]
  [ ! -e "$SB/logs/old report.log" ]
  [ -e "$SB/logs/new.log" ]
  [ -e "$SB/logs/notes.txt" ]
  [ -d "$SB/logs/tmp" ]
  [ -z "$(ls -A "$SB/logs/tmp")" ]
}

@test "fixed: DAYS changes the age limit" {
  run_script fixed $TASK $SCRIPT "$SB/logs" 30
  [ "$status" -eq 0 ]
  [ -e "$SB/logs/old.log" ]
}

@test "fixed: a non-numeric DAYS is rejected before anything is deleted" {
  run_script fixed $TASK $SCRIPT "$SB/logs" soon
  [ "$status" -eq 2 ]
  [ -e "$SB/logs/old.log" ]
}
