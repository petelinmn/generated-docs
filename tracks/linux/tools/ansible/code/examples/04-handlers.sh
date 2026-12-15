#!/usr/bin/env bash
# Example: a handler is lost after a failed task, and the next run does not bring it back.
#
# Module: linux/tools/ansible (advanced, expert)
# Run:    bash examples/04-handlers.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

echo '# the file changes, then a later task fails: the handler "Apply" never runs'
run 'ansible-playbook hf.yml -e version=1 -e break=true | grep -E "^(changed|fatal|ok)|RUNNING HANDLER" | cut -c1-70'
echo '# fixed and re-run: the file is already correct, nothing is "changed", so no notification'
run 'ansible-playbook hf.yml -e version=1 | grep -E "^(changed|ok|skipping)|RUNNING HANDLER|^web1"'
