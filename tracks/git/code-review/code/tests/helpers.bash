# Helpers shared by the tests. Every test works in a throwaway repository with a local bare "remote": nothing outside it is touched.
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

# new_repo: $SB with work/ (a repository on main with one commit pushed to origin), remote.git/ (the bare origin), bin/ (stubs)
new_repo() {
  SB="$(mktemp -d)"
  mkdir -p "$SB/bin" "$SB/home"
  export HOME="$SB/home"
  export GIT_CONFIG_GLOBAL="$SB/home/.gitconfig"
  export GIT_CONFIG_NOSYSTEM=1
  export STUB_DIR="$SB"
  git config --global user.name Reviewer
  git config --global user.email reviewer@example.com
  git config --global init.defaultBranch main
  git config --global core.autocrlf false
  git init -q --bare "$SB/remote.git"
  git init -q "$SB/work"
  cd "$SB/work"
  echo hello > README.md
  git add README.md
  git commit -q -m init
  git remote add origin "$SB/remote.git"
  git push -q -u origin main
}

teardown_sandbox() {
  cd "$ROOT"
  [ -z "${SB:-}" ] || rm -rf "$SB"
}

# commit_file NAME TEXT MESSAGE: creates the file and commits it
commit_file() {
  printf '%s\n' "$2" > "$1"
  git add -- "$1"
  git commit -q -m "$3"
}

# stub_git: a `git` that logs its arguments to $SB/git.log and then runs the real one
stub_git() {
  local real
  real="$(command -v git)"
  printf '#!/bin/sh\necho "$*" >> "$STUB_DIR/git.log"\nexec "%s" "$@"\n' "$real" > "$SB/bin/git"
  chmod +x "$SB/bin/git"
}

# install_hook KIND TASK NAME: puts the script into .git/hooks
install_hook() {
  cp "$ROOT/$1/$2/$3" .git/hooks/"$3"
  chmod +x .git/hooks/"$3"
}

# run_script KIND TASK SCRIPT args...: runs the script in the repository
run_script() {
  local kind="$1" task="$2" script="$3"
  shift 3
  run env PATH="$SB/bin:$PATH" bash "$ROOT/$kind/$task/$script" "$@"
}
