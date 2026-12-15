#!/usr/bin/env bash
# Example: serial and max_fail_percentage stop a bad release after the first node.
#
# Module: linux/tools/ansible (advanced)
# Run:    bash examples/06-rolling-update.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

run 'ansible-playbook roll.yml -e version=bad | grep -E "^(changed|fatal)|^web" | cut -c1-70'
run 'ansible web -a "cat {{ root }}/release" | sed "s|$WORK/||"'
