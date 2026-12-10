#!/usr/bin/env bats
# Tests for the exercise solutions of kubernetes/05-deployments.
# Run from the code/ folder: bats tests   (exercise 4 waits ~45 s on purpose)

load helpers

teardown_file() {
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-05 --ignore-not-found --wait=true --timeout=180s >/dev/null 2>&1 || true
}

@test "exercise 1: ReplicaSet named by the template hash; scale keeps the same ReplicaSet" {
  require_cluster
  run bash "$SOLUTIONS/01-first-deployment.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" =~ replicaset.apps/web-([a-z0-9]+)\ .*\ ([a-z0-9]+)$'\n' ]]
  after="${output#*== after scale}"
  [ "$(grep -c 'web-' <<<"$after")" -eq 1 ]
  [[ "$after" =~ nginx:1\.28\ +5\ +5\ +5 ]]
}

@test "exercise 2: update creates a second ReplicaSet, undo returns to 1.28" {
  require_cluster
  run bash "$SOLUTIONS/02-update-and-undo.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  after_set="${output#*== after set image}"; after_set="${after_set%%== after undo*}"
  [[ "$after_set" =~ nginx:1\.28\ +0\  ]]
  [[ "$after_set" =~ nginx:1\.29\ +3\ +3\ +3 ]]
  after_undo="${output#*== after undo}"
  [[ "$after_undo" =~ nginx:1\.28\ +3\ +3\ +3 ]]
  [[ "$after_undo" =~ nginx:1\.29\ +0\  ]]
  [ "${lines[-1]}" = nginx:1.28 ]
}

@test "exercise 3: one new pod first, an old one goes only after it is ready" {
  require_cluster
  run bash "$SOLUTIONS/03-rolling-trace.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  old=$(head -1 <<<"$output" | cut -d' ' -f1)
  new=$(grep -v "^$old " <<<"$output" | head -1 | cut -d' ' -f1)
  [ -n "$new" ]
  # The first change of the new ReplicaSet is desired=1 (surge 1) ...
  [[ "$(grep "^$new " <<<"$output" | head -1)" == "$new desired=1 "* ]]
  # ... and the old one shrinks to 2 only after a new pod is ready.
  first_new_ready=$(grep -n "^$new .*ready=1$" <<<"$output" | head -1 | cut -d: -f1)
  first_old_shrink=$(grep -n "^$old desired=2 " <<<"$output" | head -1 | cut -d: -f1)
  [ "$first_new_ready" -lt "$first_old_shrink" ]
  [[ "$output" == *"$new desired=3 current=3 ready=3"* ]]
  [[ "$output" == *"$old desired=0 current=0 ready=0"* ]]
}

@test "exercise 4: stuck rollout looks ready, then ProgressDeadlineExceeded" {
  require_cluster
  run bash "$SOLUTIONS/04-stuck-rollout.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" =~ \ *3\ +1\ +3 ]]   # READY 3, UP-TO-DATE 1, AVAILABLE 3
  [[ "$output" == *'error: deployment "web" exceeded its progress deadline'* ]]
  [[ "$output" == *"Available=True (MinimumReplicasAvailable)"* ]]
  [[ "$output" == *"Progressing=False (ProgressDeadlineExceeded)"* ]]
  [[ "${lines[-1]}" == *'successfully rolled out'* ]]
}

@test "exercise 5: pause batches changes; Recreate empties the old ReplicaSet first" {
  require_cluster
  run bash "$SOLUTIONS/05-pause-and-recreate.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  paused="${output#*== paused}"; paused="${paused%%== resumed*}"
  [ "$(grep -c 'web-' <<<"$paused")" -eq 1 ]
  resumed="${output#*== resumed}"; resumed="${resumed%%== Recreate*}"
  [ "$(grep -c 'web-' <<<"$resumed")" -eq 2 ]
  trace="${output#*== Recreate trace}"
  old_gone=$(grep -n '^nginx:1.29 desired=0 current=0' <<<"$trace" | head -1 | cut -d: -f1)
  new_up=$(grep -n '^nginx:1.28 desired=[1-9]' <<<"$trace" | head -1 | cut -d: -f1)
  [ -n "$old_gone" ] && [ -n "$new_up" ]
  [ "$old_gone" -lt "$new_up" ]
}
