# Helpers shared by the tests. Needs python with PyYAML (python -m pip install pyyaml) and kubeconform.
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

# native_path: a path that python and kubeconform understand (a Windows path in Git Bash, unchanged elsewhere)
native_path() {
  if command -v cygpath >/dev/null 2>&1; then cygpath -m "$1"; else printf '%s' "$1"; fi
}

PY=""
for candidate in python3 python py; do
  if command -v "$candidate" >/dev/null 2>&1 && "$candidate" -c "import yaml" >/dev/null 2>&1; then PY="$candidate"; break; fi
done

require_python() {
  [ -n "$PY" ] || skip "python with PyYAML is not available (python -m pip install pyyaml)"
}

# check KIND TASK "expression": the expression over the manifest must be true
check() {
  require_python
  "$PY" "$(native_path "$ROOT/tests/check.py")" "$(native_path "$ROOT/$1/$2/manifest.yaml")" "$3"
}

# schema_valid KIND TASK: the manifest is valid for the Kubernetes API schemas
schema_valid() {
  command -v kubeconform >/dev/null 2>&1 || skip "kubeconform is not installed"
  kubeconform -strict -summary "$(native_path "$ROOT/$1/$2/manifest.yaml")"
}
