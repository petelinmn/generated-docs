#!/usr/bin/env bats
# Tests for the runnable examples of kubernetes/07-config-and-secrets.
# Run from the code/ folder: bats tests

load helpers

teardown_file() {
  kubectl --context "$KUBE_CONTEXT" delete namespace learn-07 --ignore-not-found --wait=true --timeout=180s >/dev/null 2>&1 || true
}

@test "manifests are valid for Kubernetes $K8S_VERSION" {
  require_tool kubeconform
  run validate "$EXAMPLES"/*.yaml "$SOLUTIONS"/*.yaml
  echo "$output"
  [ "$status" -eq 0 ]
}

@test "01: ConfigMap values must be strings" {
  require_cluster
  kubectl --context "$KUBE_CONTEXT" create namespace learn-07 --dry-run=client -o yaml | kubectl --context "$KUBE_CONTEXT" apply -f - >/dev/null
  run bash -c "sed 's/TIMEOUT: \"30\"/TIMEOUT: 30/' '$EXAMPLES/01-config.yaml' | kubectl --context '$KUBE_CONTEXT' -n learn-07 apply --dry-run=server -f - 2>&1"
  echo "$output"
  [ "$status" -ne 0 ]
  echo "$output"
}

@test "02: literals, files, env files; base64; size limit" {
  require_cluster
  run bash "$EXAMPLES/02-create-from-sources.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *'"MODE":"prod"'*'"TIMEOUT":"30"'*'"nginx.conf":"server { listen 80; }\n"'* ]]
  [[ "$output" == *'{"GREETING":"hello","LOG_LEVEL":"debug"}'* ]]
  [[ "$output" == *"from-env-file cannot be combined with from-file or from-literal"* ]]
  [[ "$output" == *"UzNjcjN0IQ=="*"S3cr3t!"* ]]
  [[ "$output" =~ password:\ +7\ bytes ]]
  [[ "$output" == *"Too long: "* ]]
}

@test "04: env, /proc/1/environ, symlinked files, tmpfs for secrets" {
  require_cluster
  run bash "$EXAMPLES/04-inside-the-pod.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *$'APP_MODE=prod\nDB_PASSWORD=S3cr3t!\nGREETING=hello\nLOG_LEVEL=debug'* ]]
  [ "$(grep -c '^DB_PASSWORD=S3cr3t!$' <<<"$output")" -eq 2 ]
  [[ "$output" == *"MODE -> ..data/MODE"* ]]
  [[ "$output" == *"/etc/sec tmpfs"* ]]
}

@test "06: only the volume file follows a ConfigMap edit" {
  require_cluster
  run bash "$EXAMPLES/06-update-propagation.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"volume file: dev"* ]]
  [[ "$output" == *"env:         prod"* ]]
  [[ "$output" == *"subPath:     prod"* ]]
}

@test "07: immutable is enforced; a ConfigMap edit creates no ReplicaSet" {
  require_cluster
  run bash "$EXAMPLES/07-immutable-and-rollout.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"field is immutable when \`immutable\` is set"* ]]
  [[ "$output" =~ RS\ count\ before=([0-9]+)\ after=([0-9]+) ]]
  [ "${BASH_REMATCH[1]}" = "${BASH_REMATCH[2]}" ]
  [[ "$output" == *"MODE=prod"* ]]
}

@test "08: missing ConfigMap and key block the pod, optional does not" {
  require_cluster
  bash "$SOLUTIONS/04-missing.sh" >/dev/null   # applies 08-missing-refs.yaml; checked in solutions.bats
  run kubectl --context "$KUBE_CONTEXT" -n learn-07 get pod badkey -o jsonpath='{.status.containerStatuses[0].state.waiting.reason}'
  echo "$output"
  [ "$output" = CreateContainerConfigError ]
}

@test "09: items and defaultMode 0400" {
  require_cluster
  source "$EXAMPLES/common.sh"
  fresh_objects
  fresh_pod "$EXAMPLES/09-items-and-modes.yaml"
  run k -n learn-07 exec modes -- sh -c 'ls -lL /etc/sec/nested; ls /etc/sec'
  echo "$output"
  [[ "$output" == *"-r--------"*"pw.txt"* ]]
  [ "${lines[-1]}" = nested ]
}

@test "10: Secret types and their required keys" {
  require_cluster
  require_tool openssl
  run bash "$EXAMPLES/10-secret-types.sh"
  echo "$output"
  [ "$status" -eq 0 ]
  [[ "$output" == *"kubernetes.io/dockerconfigjson"* ]]
  [[ "$output" == *'"registry.example.com"'* ]]
  [[ "$output" == *$'\nkubernetes.io/tls\n'* ]]
  [[ "$output" == *"data[tls.crt]: Required value"* ]]
  [[ "$output" == *"data[username]: Required value, data[password]: Required value"* ]]
  [[ "$output" == *"data[ssh-privatekey]: Required value"* ]]
  [[ "$output" == *"metadata.annotations[kubernetes.io/service-account.name]: Required value"* ]]
  [[ "$output" =~ bootstrap\.kubernetes\.io/token\ +secret/probe ]]
}
