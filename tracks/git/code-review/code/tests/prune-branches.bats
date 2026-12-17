# Task 03: each problem is shown on the original script and checked on the fixed one.
load helpers

TASK=prune-branches
SCRIPT=prune_branches.sh

setup() {
  new_repo
  # feature/done: merged into main and pushed; develop and maintenance-fix point at main
  git checkout -q -b feature/done
  commit_file f.txt f "feature work"
  git checkout -q main
  git merge -q --no-ff feature/done -m "merge feature/done"
  git push -q origin main feature/done
  git branch develop
  git branch maintenance-fix
  # wip: not merged
  git checkout -q -b wip
  commit_file w.txt w "unfinished work"
  git checkout -q main
}

teardown() {
  teardown_sandbox
}

branch_exists() { git rev-parse --verify -q "refs/heads/$1" > /dev/null; }
remote_has() { [ -n "$(git ls-remote --heads origin "$1")" ]; }

@test "original: deletes develop; fixed: main and develop are protected" {
  run_script original $TASK $SCRIPT
  ! branch_exists develop

  git branch develop
  run_script fixed $TASK $SCRIPT
  [ "$status" -eq 0 ]
  branch_exists develop
  branch_exists main
}

@test "original: a branch with 'main' in its name is never cleaned; fixed: it is deleted" {
  run_script original $TASK $SCRIPT
  branch_exists maintenance-fix

  run_script fixed $TASK $SCRIPT
  ! branch_exists maintenance-fix
}

@test "original: on another branch it deletes what is merged into HEAD; fixed: only what is merged into main" {
  git checkout -q -b base
  commit_file b.txt b "base work"
  git checkout -q -b child
  commit_file c.txt c "child work"
  run_script original $TASK $SCRIPT
  ! branch_exists base

  git branch base HEAD~1
  run_script fixed $TASK $SCRIPT
  [ "$status" -eq 0 ]
  branch_exists base
  branch_exists child
}

@test "original: the '* ' marker and file names break the loop; fixed: clean run" {
  git checkout -q -b child
  commit_file c.txt c "child work"
  run_script original $TASK $SCRIPT
  [[ $output == *"not found"* ]]

  run_script fixed $TASK $SCRIPT
  [ "$status" -eq 0 ]
  [[ $output != *"error"* ]]
}

@test "original: --dry-run still deletes the remote branch; fixed: nothing changes" {
  run_script original $TASK $SCRIPT --dry-run
  branch_exists feature/done
  ! remote_has feature/done

  git push -q origin feature/done
  run_script fixed $TASK $SCRIPT --dry-run
  [ "$status" -eq 0 ]
  [[ $output == *"would delete feature/done"* ]]
  branch_exists feature/done
  remote_has feature/done
}

@test "original: force-deletes with -D; fixed: the safe -d" {
  stub_git
  run_script original $TASK $SCRIPT
  grep -q 'branch -D' "$SB/git.log"

  rm "$SB/git.log"
  run_script fixed $TASK $SCRIPT
  grep -q 'branch -d ' "$SB/git.log"
  ! grep -q 'branch -D' "$SB/git.log"
}

@test "fixed: merged branches disappear locally and on origin, unmerged ones stay" {
  run_script fixed $TASK $SCRIPT
  [ "$status" -eq 0 ]
  ! branch_exists feature/done
  ! remote_has feature/done
  ! branch_exists maintenance-fix
  branch_exists wip
  branch_exists develop
  [[ $output == *"deleting feature/done"* ]]
}
