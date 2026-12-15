#!/usr/bin/env bash
# Example: the same playbook twice, then a dry run with a diff.
#
# Module: linux/tools/ansible (basics)
# Run:    bash examples/01-idempotency.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

echo '# first run: everything is created (changed=3 per node, with the handler)'
run 'ansible-playbook site.yml | grep -E "^(changed|ok)|PLAY RECAP|^web"'
echo '# second run: nothing to do, the handler does not run'
run 'ansible-playbook site.yml | grep -E "^(changed|ok)|PLAY RECAP|^web"'
echo '# --check --diff shows what would change, and changes nothing'
run 'ansible-playbook site.yml -e http_port=9090 --check --diff --limit web1 | sed -n "/Render config/,/^changed/p" | sed "s|$WORK/||; /^+++/d; /^---/d"'
run 'cat "$WORK/web1/etc/app/app.conf"'
