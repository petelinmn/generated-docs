# Helpers shared by the tests. Needs python with PyYAML (python -m pip install pyyaml); actionlint is optional.
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

native_path() {
  if command -v cygpath >/dev/null 2>&1; then cygpath -m "$1"; else printf '%s' "$1"; fi
}

PY=""
for candidate in python3 python py; do
  if command -v "$candidate" >/dev/null 2>&1 && "$candidate" -c "import yaml" >/dev/null 2>&1; then PY="$candidate"; break; fi
done

# check KIND TASK FILE "expression": the expression over the workflow must be true
check() {
  [ -n "$PY" ] || skip "python with PyYAML is not available (python -m pip install pyyaml)"
  "$PY" "$(native_path "$ROOT/tests/check.py")" "$(native_path "$ROOT/$1/$2/.github/workflows/$3")" "$4"
}

# lint KIND TASK FILE: actionlint output in $output, its status in $status
lint() {
  command -v actionlint >/dev/null 2>&1 || skip "actionlint is not installed"
  run actionlint -no-color "$(native_path "$ROOT/$1/$2/.github/workflows/$3")"
}
