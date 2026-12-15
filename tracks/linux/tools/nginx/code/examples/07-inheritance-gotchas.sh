#!/usr/bin/env bash
# Example: directives that are replaced instead of extended, and return before deny.
#
# Module: linux/tools/nginx (expert)
# Run:    bash examples/07-inheritance-gotchas.sh
set -euo pipefail
# shellcheck source=lib.sh
source "$(dirname "${BASH_SOURCE[0]}")/lib.sh"

confs=(07-headers.conf 07-return-deny.conf)
# add_header_inherit appeared in nginx 1.29.3; older versions would reject the file
version="$(nginx -v 2>&1 | sed 's|.*/||')"
if [ "$(printf '%s\n1.29.3\n' "$version" | sort -V | head -n 1)" = "1.29.3" ]; then confs+=(07-inherit-merge.conf); fi
start_nginx "${confs[@]}"
echo '# add_header: a location with its own add_header drops the inherited ones'
for p in a b; do run "curl -sI http://127.0.0.1:8086/$p | grep ^X- | tr -d '\r' | xargs"; done
if [[ " ${confs[*]} " == *07-inherit-merge.conf* ]]; then
  run "curl -sI http://127.0.0.1:8092/c | grep ^X- | tr -d '\r' | xargs"
else
  echo "# add_header_inherit needs nginx 1.29.3+ (this is $version): skipped"
fi
echo '# without "always" a header is not added to an error response'
run 'curl -sI http://127.0.0.1:8086/err | grep ^X- | tr -d "\r"'
echo '# proxy_set_header behaves the same way'
run 'curl -s http://127.0.0.1:8091/a'
run 'curl -s http://127.0.0.1:8091/b'
echo '# return runs in the rewrite phase, before the access phase where deny lives'
run 'curl -s http://127.0.0.1:8090/closed/x'
run 'curl -s -o /dev/null -w "%{http_code}\n" http://127.0.0.1:8090/files/x'
