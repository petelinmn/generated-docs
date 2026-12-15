#!/usr/bin/env bash
# Example: loop, register, changed_when and when.
#
# Module: linux/tools/ansible (basics, advanced)
# Run:    bash examples/03-loop-and-register.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

must 'ansible-playbook site.yml >/dev/null'
run 'ansible-playbook loop.yml | grep -E "^(ok|changed|skipping)|msg"'
echo '# a repeat run: the loop reports ok, the read-only command never counts as a change'
run 'ansible-playbook loop.yml | grep -E "^web"'
