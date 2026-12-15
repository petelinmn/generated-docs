#!/usr/bin/env bash
# Example: file modes written as numbers, and booleans passed with -e.
#
# Module: linux/tools/ansible (expert)
# Run:    bash examples/05-type-gotchas.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

run 'ansible-playbook mode.yml | grep -E "^web1"'
run 'stat -c "%a %n" "$WORK/web1/mode-str" "$WORK/web1/mode-int" | sed "s|$WORK/web1/||"'
echo '# -e feature=false is the string "false": a conditional on a string is an error (core 2.19+)'
run 'ansible-playbook bool.yml -e feature=false | grep -iE "ERROR|Conditional" | cut -c1-120'
echo '# JSON syntax gives a real boolean'
run 'ansible-playbook bool.yml -e "{\"feature\": false}" | grep -E "^skipping"'
