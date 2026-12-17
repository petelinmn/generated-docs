#!/usr/bin/env bash
# Usage: cleanup_logs.sh LOG_DIR [DAYS]   (DAYS defaults to 7)
set -euo pipefail

dir=${1:?usage: cleanup_logs.sh LOG_DIR [DAYS]}
days=${2:-7}

[[ -d $dir ]] || { echo "not a directory: $dir" >&2; exit 2; }
[[ $days =~ ^[0-9]+$ ]] || { echo "DAYS must be a number: $days" >&2; exit 2; }

find "$dir" -maxdepth 1 -type f -name '*.log' -mtime "+$days" -delete

if [[ -d $dir/tmp ]]; then
  find "$dir/tmp" -mindepth 1 -delete
fi
