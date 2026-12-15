# shellcheck shell=bash
# Shared helpers: a two-node "cluster" in a temporary directory, no SSH and no root needed.
# Source it from a script; it is not run on its own.
#
# Needs: ansible-core (ansible, ansible-playbook).
# Both nodes use ansible_connection=local. Each one has its own root directory
# ($WORK/web1, $WORK/web2), so a path like /etc/app/app.conf from the text becomes
# {{ root }}/etc/app/app.conf. Nothing outside $WORK is changed.

CODE_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT

export ANSIBLE_NOCOLOR=1
export ANSIBLE_PYTHON_INTERPRETER=auto_silent
export ANSIBLE_HOST_KEY_CHECKING=False
export ANSIBLE_INVENTORY="$WORK/inv/inventory.ini"
export ANSIBLE_LOCAL_TEMP="$WORK/tmp"
export ANSIBLE_REMOTE_TEMP="$WORK/tmp"
export ANSIBLE_RETRY_FILES_ENABLED=False

mkdir -p "$WORK/inv" "$WORK/tmp"
cat > "$WORK/inv/inventory.ini" <<INV
[web]
web1 ansible_connection=local root=$WORK/web1
web2 ansible_connection=local root=$WORK/web2

[web:vars]
http_port=8080
INV
mkdir -p "$WORK/web1" "$WORK/web2"

# Playbooks are run from their own folder so that templates/ is found.
cd "$CODE_DIR/examples/playbooks" || exit 1

run() {
  printf '$ %s\n' "$1"
  eval "$1" 2>&1 || true
}
must() {
  printf '$ %s\n' "$1"
  eval "$1" 2>&1
}
check() {
  if [ "$1" = "$2" ]; then echo "OK: $3"; else echo "FAIL: $3 (got '$1', want '$2')" >&2; exit 1; fi
}

# recap HOST — the "changed=N" number of a host from the last ansible-playbook output.
recap() { sed -n "s/^$1 .*changed=\([0-9]*\).*/\1/p" | tail -n 1; }
