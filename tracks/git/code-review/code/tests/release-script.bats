# Task 02: each problem is shown on the original script and checked on the fixed one.
load helpers

TASK=release-script
SCRIPT=release.sh

setup() {
  new_repo
}

teardown() {
  teardown_sandbox
}

# diverge: the remote main and the local main each get a commit the other one lacks
diverge() {
  git clone -q "$SB/remote.git" "$SB/other"
  (cd "$SB/other" && echo remote > remote.txt && git add remote.txt && git commit -q -m "remote work" && git push -q origin main)
  commit_file local.txt local "local work"
}

@test "original: a forced push overwrites the remote main; fixed: refuses and changes nothing" {
  diverge
  remote_before=$(git ls-remote "$SB/remote.git" refs/heads/main | cut -f1)
  run_script original $TASK $SCRIPT 1.4.0
  [ "$(git ls-remote "$SB/remote.git" refs/heads/main | cut -f1)" = "$(git rev-parse HEAD)" ]
  [ "$(git ls-remote "$SB/remote.git" refs/heads/main | cut -f1)" != "$remote_before" ]
}

@test "fixed: diverged branches stop the release before any tag is created" {
  diverge
  remote_before=$(git ls-remote "$SB/remote.git" refs/heads/main | cut -f1)
  run_script fixed $TASK $SCRIPT 1.4.0
  [ "$status" -ne 0 ]
  [ "$(git ls-remote "$SB/remote.git" refs/heads/main | cut -f1)" = "$remote_before" ]
  [ -z "$(git tag)" ]
}

@test "original: unrelated local tags are pushed; fixed: only the release tag" {
  git tag wip-experiment
  run_script original $TASK $SCRIPT 1.4.0
  [[ $(git ls-remote --tags "$SB/remote.git") == *wip-experiment* ]]

  git push -q origin :refs/tags/wip-experiment :refs/tags/v1.4.0
  git tag -d v1.4.0 > /dev/null
  run_script fixed $TASK $SCRIPT 1.4.0
  [ "$status" -eq 0 ]
  [[ $(git ls-remote --tags "$SB/remote.git") != *wip-experiment* ]]
  [[ $(git ls-remote --tags "$SB/remote.git") == *refs/tags/v1.4.0* ]]
}

@test "original: a lightweight tag; fixed: an annotated tag with the message" {
  run_script original $TASK $SCRIPT 1.4.0
  [ "$(git cat-file -t v1.4.0)" = commit ]

  run_script fixed $TASK $SCRIPT 1.5.0
  [ "$(git cat-file -t v1.5.0)" = tag ]
  [[ $(git tag -n1 v1.5.0) == *"Release 1.5.0"* ]]
}

@test "original: no version creates the tag 'v'; fixed: rejects a missing or malformed version" {
  run_script original $TASK $SCRIPT
  [ "$(git tag)" = v ]

  git tag -d v > /dev/null
  run_script fixed $TASK $SCRIPT
  [ "$status" -ne 0 ]
  run_script fixed $TASK $SCRIPT 1.4
  [ "$status" -eq 2 ]
  run_script fixed $TASK $SCRIPT "1.4.0; echo hacked"
  [ "$status" -eq 2 ]
  [ -z "$(git tag)" ]
}

@test "original: releases from a feature branch with a dirty tree; fixed: refuses" {
  git checkout -q -b feature
  echo wip > untracked.txt
  run_script original $TASK $SCRIPT 1.4.0
  [ "$status" -eq 0 ]
  [[ $output == *"released 1.4.0"* ]]

  git tag -d v1.4.0 > /dev/null
  run_script fixed $TASK $SCRIPT 1.4.0
  [ "$status" -eq 1 ]
  [[ $output == *"only from main"* ]]
  [ -z "$(git tag)" ]
}

@test "fixed: a dirty tree on main is refused" {
  echo wip > untracked.txt
  run_script fixed $TASK $SCRIPT 1.4.0
  [ "$status" -eq 1 ]
  [[ $output == *"not clean"* ]]
}

@test "original: success is printed although the push failed; fixed: the error stops the script" {
  git remote set-url origin "$SB/missing.git"
  run_script original $TASK $SCRIPT 1.4.0
  [ "$status" -eq 0 ]
  [[ $output == *"released 1.4.0"* ]]

  git tag -d v1.4.0 > /dev/null
  run_script fixed $TASK $SCRIPT 1.4.0
  [ "$status" -ne 0 ]
  [[ $output != *"released"* ]]
}

@test "original: an existing tag does not stop the release; fixed: it does" {
  git tag -a v1.4.0 -m old
  run_script original $TASK $SCRIPT 1.4.0
  [[ $output == *"released 1.4.0"* ]]

  run_script fixed $TASK $SCRIPT 1.4.0
  [ "$status" -eq 1 ]
  [[ $output == *"tag exists"* ]]
}

@test "fixed: the happy path pushes main and the annotated tag" {
  run_script fixed $TASK $SCRIPT 1.4.0
  [ "$status" -eq 0 ]
  [[ $output == *"released 1.4.0"* ]]
  [ "$(git --git-dir="$SB/remote.git" cat-file -t v1.4.0)" = tag ]
}
