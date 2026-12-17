# Task 02: each problem is shown on the original file and checked on the fixed one.
load helpers

PY=""
for candidate in python3 python py; do
  if command -v "$candidate" >/dev/null 2>&1 && "$candidate" -c "" >/dev/null 2>&1; then PY="$candidate"; break; fi
done

setup() {
  docker compose version >/dev/null 2>&1 || skip "docker compose is not available"
  [ -n "$PY" ] || skip "python is not available"
  new_context
}

teardown() {
  rm -rf "$CTX"
}

# config KIND: the resolved configuration as JSON on stdout
config() {
  docker compose -f "$(native_path "$ROOT/$1/compose-with-database/compose.yaml")" config --format json
}

check() {  # check KIND "python expression over c"
  config "$1" | "$PY" -c "import json, sys; c = json.load(sys.stdin); assert $2"
}

@test "original: the password is written in the file and works without any variable" {
  check original "c['services']['db']['environment']['POSTGRES_PASSWORD'] == 'example123'"
  grep -q example123 "$ROOT/original/compose-with-database/compose.yaml"
}

@test "fixed: no password in the file, and without the variable the stack does not start" {
  ! grep -q example123 "$ROOT/fixed/compose-with-database/compose.yaml"
  run env -u POSTGRES_PASSWORD docker compose -f "$(native_path "$ROOT/fixed/compose-with-database/compose.yaml")" config
  [ "$status" -ne 0 ]
  [[ "$output" == *"set POSTGRES_PASSWORD"* ]]
}

@test "fixed: the password comes from the environment" {
  export POSTGRES_PASSWORD=from-env
  check fixed "c['services']['db']['environment']['POSTGRES_PASSWORD'] == 'from-env'"
  check fixed "'from-env@db' in c['services']['web']['environment']['DATABASE_URL']"
}

@test "original: the database image is latest; fixed: a concrete version" {
  check original "c['services']['db']['image'].endswith(':latest')"
  export POSTGRES_PASSWORD=x
  check fixed "c['services']['db']['image'].split(':')[1][0].isdigit()"
}

@test "original: the database port is open to the whole network" {
  check original "all('host_ip' not in p for p in c['services']['db']['ports'])"
}

@test "fixed: the database port is bound to the loopback, the web port stays open" {
  export POSTGRES_PASSWORD=x
  check fixed "[p['host_ip'] for p in c['services']['db']['ports']] == ['127.0.0.1']"
  check fixed "all('host_ip' not in p for p in c['services']['web']['ports'])"
}

@test "original: the database has no volume, so the data is lost with the container" {
  check original "'volumes' not in c['services']['db']"
}

@test "fixed: the data directory is on a named volume" {
  export POSTGRES_PASSWORD=x
  check fixed "any(v['type'] == 'volume' and v['source'] == 'db-data' and v['target'] == '/var/lib/postgresql/data' for v in c['services']['db']['volumes'])"
}

@test "original: web waits only for the start of the db container" {
  check original "c['services']['web']['depends_on']['db']['condition'] == 'service_started'"
}

@test "fixed: web waits until the database is healthy" {
  export POSTGRES_PASSWORD=x
  check fixed "c['services']['web']['depends_on']['db']['condition'] == 'service_healthy'"
  check fixed "'healthcheck' in c['services']['db']"
}

@test "original: nothing restarts the services; fixed: both restart" {
  check original "'restart' not in c['services']['web']"
  export POSTGRES_PASSWORD=x
  check fixed "c['services']['web']['restart'] == 'unless-stopped' and c['services']['db']['restart'] == 'unless-stopped'"
}
