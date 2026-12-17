# Task 01: each problem is shown on the original script and checked on the fixed one.
load helpers

TASK=pre-commit-secrets
HOOK=pre-commit
SECRET=AKIAABCDEFGHIJKLMNOP

setup() {
  new_repo
}

teardown() {
  teardown_sandbox
}

@test "original: a commit with a secret goes through (the hook only prints); fixed: rejected" {
  install_hook original $TASK $HOOK
  echo "key=$SECRET" > config.txt
  git add config.txt
  run git commit -m "add config"
  [ "$status" -eq 0 ]
  [ "$(git rev-list --count HEAD)" -eq 2 ]

  install_hook fixed $TASK $HOOK
  echo "key=$SECRET" > config2.txt
  git add config2.txt
  run git commit -m "add config again"
  [ "$status" -ne 0 ]
  [[ $output == *"secret in config2.txt"* ]]
  [ "$(git rev-list --count HEAD)" -eq 2 ]
}

@test "original: a secret removed from the working file after git add is not seen; fixed: the index is checked" {
  install_hook original $TASK $HOOK
  echo "key=$SECRET" > a.txt
  git add a.txt
  echo clean > a.txt
  run git commit -m "first"
  [[ $output != *"secret in a.txt"* ]]

  install_hook fixed $TASK $HOOK
  echo "key=$SECRET" > b.txt
  git add b.txt
  echo clean > b.txt
  run git commit -m "second"
  [ "$status" -ne 0 ]
  [[ $output == *"secret in b.txt"* ]]
}

@test "original: the opposite mistake: a clean staged file is blamed for the working copy" {
  install_hook original $TASK $HOOK
  echo clean > c.txt
  git add c.txt
  echo "key=$SECRET" > c.txt
  run git commit -m "third"
  [[ $output == *"secret in c.txt"* ]]

  install_hook fixed $TASK $HOOK
  echo clean > d.txt
  git add d.txt
  echo "key=$SECRET" > d.txt
  run git commit -m "fourth"
  [ "$status" -eq 0 ]
}

@test "original: a name with a space is split into two words and the secret is missed; fixed: found" {
  install_hook original $TASK $HOOK
  echo "key=$SECRET" > "my file.txt"
  git add "my file.txt"
  run git commit -m "spaces"
  [[ $output != *"secret in my file.txt"* ]]

  install_hook fixed $TASK $HOOK
  echo "key=$SECRET" > "other file.txt"
  git add "other file.txt"
  run git commit -m "spaces again"
  [ "$status" -ne 0 ]
  [[ $output == *"other file.txt"* ]]
}

@test "original: a deleted file makes grep complain; fixed: deletions are skipped" {
  commit_file old.txt "to be removed" "add old"
  install_hook original $TASK $HOOK
  git rm -q old.txt
  run git commit -m "remove old"
  [[ $output == *"No such file"* ]]

  commit_file old2.txt "to be removed too" "add old2"
  install_hook fixed $TASK $HOOK
  git rm -q old2.txt
  run git commit -m "remove old2"
  [ "$status" -eq 0 ]
  [[ $output != *"No such file"* ]]
}

@test "original: a 2 MB file is accepted; fixed: rejected as too big" {
  install_hook original $TASK $HOOK
  head -c 2097152 /dev/zero > big.bin
  git add big.bin
  run git commit -m "big"
  [ "$status" -eq 0 ]

  install_hook fixed $TASK $HOOK
  head -c 2097152 /dev/zero > big2.bin
  git add big2.bin
  run git commit -m "big again"
  [ "$status" -ne 0 ]
  [[ $output == *"too big"* ]]
  [[ $output == *"big2.bin"* ]]
}

@test "fixed: a binary file with a key is rejected and a clean commit passes" {
  install_hook fixed $TASK $HOOK
  printf '\000%s\000' "$SECRET" > blob.bin
  git add blob.bin
  run git commit -m "blob"
  [ "$status" -ne 0 ]
  [[ $output == *"secret in blob.bin"* ]]

  git reset -q
  commit_file notes.txt "nothing to see" "notes"
  [ "$(git rev-list --count HEAD)" -eq 2 ]
}
