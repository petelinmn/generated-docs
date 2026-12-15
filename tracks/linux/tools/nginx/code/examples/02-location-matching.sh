#!/usr/bin/env bash
# Example: which location wins — exact, prefix, ^~ and regular expressions.
#
# Module: linux/tools/nginx (advanced)
# Run:    bash examples/02-location-matching.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

start_nginx 02-location.conf
for path in / /other /docs/a /docs/logo.png /static/logo.png /x.PNG /i.PHP; do
  run "curl -s http://127.0.0.1:8081$path"
done
