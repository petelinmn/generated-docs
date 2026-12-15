#!/usr/bin/env bash
# Example: ad-hoc commands (command vs shell) and where a variable value comes from.
#
# Module: linux/tools/ansible (basics, advanced)
# Run:    bash examples/02-adhoc-and-precedence.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

echo '# the default module is command: there is no shell, so ">" is just text'
run 'ansible web1 -a "echo hi > $WORK/x"'
run 'ansible web1 -m shell -a "echo hi > $WORK/x"'
run 'cat "$WORK/x"'

echo '# variable precedence: group_vars < host_vars < -e'
mkdir -p "$WORK/inv/group_vars" "$WORK/inv/host_vars"
echo 'color: from-group_vars-all' > "$WORK/inv/group_vars/all.yml"
echo 'color: from-group_vars-web' > "$WORK/inv/group_vars/web.yml"
echo 'color: from-host_vars'      > "$WORK/inv/host_vars/web2.yml"
run 'ansible-playbook prec.yml | grep msg'
run 'ansible-playbook prec.yml -e color=from-extra | grep msg'
