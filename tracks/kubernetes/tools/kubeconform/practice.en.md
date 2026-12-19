---
title: "Practicum: kubeconform"
lang: en
track: kubernetes
kind: library
doc: practice
slug: kubeconform
part: 2
tags: [kubeconform, validation, json-schema, ci, practice]
versions: "kubeconform 0.8.0, kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Practicum: kubeconform

🌐 [Русский](practice.ru.md) · **English**

Here all the material's commands go in a row: from an empty terminal to cleaning up. The theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in the [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, you don't need to type them. The output is trimmed. kubeconform downloads schemas from GitHub, so you need internet access; the cluster is needed only in part 7.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash; for part 7, the kind cluster `learn` from the [module 03 practicum](../../modules/03-local-cluster-and-kubectl/practice.en.md). The tool goes into a temporary folder (one of the two commands):

```bash
mkdir -p /tmp/kc/bin && cd /tmp/kc
# Linux / WSL
curl -sSL https://github.com/yannh/kubeconform/releases/download/v0.8.0/kubeconform-linux-amd64.tar.gz | tar -xz -C /tmp/kc/bin kubeconform
# Git Bash on Windows
curl -sSL -o kc.zip https://github.com/yannh/kubeconform/releases/download/v0.8.0/kubeconform-windows-amd64.zip && unzip -o -q kc.zip kubeconform.exe -d /tmp/kc/bin
```

```bash
export PATH=/tmp/kc/bin:$PATH        # only for this terminal
kubeconform -v
```

```text
v0.8.0
```

The original manifest and three broken copies of it:

```bash
cat > good.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 2
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: web
          image: nginx:1.29
EOF
sed 's/replicas: 2/replicas: "2"/' good.yaml > badtype.yaml                                # wrong type
sed 's/image: nginx:1.29/image: nginx:1.29\n          imagePullPolcy: Always/' good.yaml > typo.yaml   # unknown field
sed 's/labels: {app: web}/labels: {app: api}/' good.yaml > mismatch.yaml                  # selector != labels
grep -n 'replicas\|Polcy\|labels' badtype.yaml typo.yaml mismatch.yaml
```

```text
badtype.yaml:6:  replicas: "2"
badtype.yaml:11:      labels: {app: web}
typo.yaml:6:  replicas: 2
typo.yaml:11:      labels: {app: web}
typo.yaml:16:          imagePullPolcy: Always
mismatch.yaml:6:  replicas: 2
mismatch.yaml:11:      labels: {app: api}
```

## Part 1. Checking a file

```bash
kubeconform good.yaml; echo "exit=$?"           # silent on success
kubeconform -summary good.yaml
kubeconform -verbose -summary good.yaml
kubeconform badtype.yaml; echo "exit=$?"
```

```text
exit=0
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
good.yaml - Deployment web is valid
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
badtype.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercontent.com/yannh/kubernetes-json-schema/master/master-standalone/deployment-apps-v1.json#' - at '/spec/replicas': got string, want null or integer
exit=1
```

## Part 2. Directories, stdin and Kustomize

```bash
mkdir -p manifests
cp good.yaml manifests/a-good.yaml
cp badtype.yaml manifests/b-bad.yaml
sed 's/name: web/name: web2/' good.yaml > manifests/c-good.yaml
kubeconform -summary manifests; echo "exit=$?"
cat good.yaml | kubeconform -summary -          # "-" means stdin
printf 'resources: [good.yaml]\n' > kustomization.yaml
kubectl kustomize . | kubeconform -summary -    # check what Kustomize renders
```

```text
manifests\b-bad.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercontent.com/yannh/kubernetes-json-schema/master/master-standalone/deployment-apps-v1.json#' - at '/spec/replicas': got string, want null or integer
Summary: 3 resources found in 3 files - Valid: 2, Invalid: 1, Errors: 0, Skipped: 0
exit=1
Summary: 1 resource found parsing stdin - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
Summary: 1 resource found parsing stdin - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

On Windows the path in the output uses `\`, on Linux it is `manifests/b-bad.yaml`.

## Part 3. Strict mode and the Kubernetes version

A typo in a field name is invisible without `-strict`:

```bash
kubeconform typo.yaml; echo "exit=$?"
kubeconform -strict typo.yaml; echo "exit=$?"
kubeconform -kubernetes-version 1.34.0 -strict -summary good.yaml
```

```text
exit=0
typo.yaml - Deployment web is invalid: problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercontent.com/yannh/kubernetes-json-schema/master/master-standalone-strict/deployment-apps-v1.json#' - at '/spec/template/spec/containers/0': additional properties 'imagePullPolcy' not allowed
exit=1
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

The schemas are taken for the given version. The `extensions/v1beta1` API for Ingress was removed in 1.22:

```bash
cat > old.yaml <<'EOF'
apiVersion: extensions/v1beta1
kind: Ingress
metadata: {name: old}
spec:
  backend: {serviceName: web, servicePort: 80}
EOF
kubeconform -kubernetes-version 1.21.0 -summary old.yaml
kubeconform -kubernetes-version 1.22.0 -summary old.yaml
kubeconform -kubernetes-version 1.99.0 -summary good.yaml       # no such version
```

```text
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
old.yaml - Ingress old failed validation: could not find schema for Ingress
Summary: 1 resource found in 1 file - Valid: 0, Invalid: 0, Errors: 1, Skipped: 0
good.yaml - Deployment web failed validation: could not find schema for Deployment
Summary: 1 resource found in 1 file - Valid: 0, Invalid: 0, Errors: 1, Skipped: 0
```

A removed API and a nonexistent version give the same `could not find schema`: the message does not say what exactly is wrong.

## Part 4. CRD resources

```bash
cat > cert.yaml <<'EOF'
apiVersion: cert-manager.io/v1
kind: Certificate
metadata: {name: web}
spec:
  secretName: web-tls
  dnsNames: [web.example.test]
  issuerRef: {name: selfsigned, kind: Issuer}
EOF
kubeconform cert.yaml; echo "exit=$?"
kubeconform -ignore-missing-schemas -summary cert.yaml
CAT='https://raw.githubusercontent.com/datreeio/CRDs-catalog/main/{{.Group}}/{{.ResourceKind}}_{{.ResourceAPIVersion}}.json'
kubeconform -summary -schema-location default -schema-location "$CAT" cert.yaml
sed 's/secretName: web-tls/secretName: 42/' cert.yaml > cert-bad.yaml
kubeconform -summary -schema-location default -schema-location "$CAT" cert-bad.yaml
```

```text
cert.yaml - Certificate web failed validation: could not find schema for Certificate
exit=1
Summary: 1 resource found in 1 file - Valid: 0, Invalid: 0, Errors: 0, Skipped: 1
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
cert-bad.yaml - Certificate web is invalid: problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercontent.com/datreeio/CRDs-catalog/main/cert-manager.io/certificate_v1.json#' - at '/spec/secretName': got number, want string
Summary: 1 resource found in 1 file - Valid: 0, Invalid: 1, Errors: 0, Skipped: 0
```

`-ignore-missing-schemas` turns "not checked" into `Skipped` instead of an error, while a CRD schema catalog really checks the object.

## Part 5. Skipping, rejecting, ignoring files

```bash
{ cat good.yaml; echo '---'; cat cert.yaml; } > mixed.yaml
kubeconform -skip Certificate -summary mixed.yaml
kubeconform -reject Deployment -summary mixed.yaml; echo "exit=$?"
mkdir -p proj/legacy
cp good.yaml proj/app.yaml
cp badtype.yaml proj/legacy/old-app.yaml
kubeconform -summary proj 2>&1 | tail -1
kubeconform -ignore-filename-pattern 'legacy' -summary proj; echo "exit=$?"
```

```text
Summary: 2 resources found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 1
mixed.yaml - Deployment web failed validation: prohibited resource kind Deployment
mixed.yaml - Certificate web failed validation: could not find schema for Certificate
Summary: 2 resources found in 1 file - Valid: 0, Invalid: 0, Errors: 2, Skipped: 0
exit=1
Summary: 2 resources found in 2 files - Valid: 1, Invalid: 1, Errors: 0, Skipped: 0
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
exit=0
```

## Part 6. Output formats and stopping on an error

```bash
kubeconform -output json badtype.yaml | head -12
kubeconform -output tap good.yaml badtype.yaml; echo "exit=$?"
```

```text
{
  "resources": [
    {
      "filename": "badtype.yaml",
      "kind": "Deployment",
      "name": "web",
      "version": "apps/v1",
      "status": "statusInvalid",
      "msg": "problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercontent.com/yannh/kubernetes-json-schema/master/master-standalone/deployment-apps-v1.json#' - at '/spec/replicas': got string, want null or integer",
      "validationErrors": [
        {
          "path": "/spec/replicas",
TAP version 13
not ok 1 - badtype.yaml (apps/v1/Deployment//web): problem validating schema. Check JSON formatting: jsonschema validation failed with 'https://raw.githubusercontent.com/yannh/kubernetes-json-schema/master/master-standalone/deployment-apps-v1.json#' - at '/spec/replicas': got string, want null or integer
ok 2 - good.yaml (apps/v1/Deployment//web)
1..2
exit=1
```

Files are checked in parallel, so the order of the lines need not match the order of the arguments. `-exit-on-error` stops at the first error found:

```bash
kubeconform -strict -summary badtype.yaml typo.yaml 2>&1 | cut -c1-80
kubeconform -strict -exit-on-error -summary badtype.yaml typo.yaml 2>&1 | cut -c1-80
```

```text
typo.yaml - Deployment web is invalid: problem validating schema. Check JSON for
badtype.yaml - Deployment web is invalid: problem validating schema. Check JSON
Summary: 2 resources found in 2 files - Valid: 0, Invalid: 2, Errors: 0, Skipped
typo.yaml - Deployment web is invalid: problem validating schema. Check JSON for
Summary: 1 resource found in 1 file - Valid: 0, Invalid: 1, Errors: 0, Skipped:
```

## Part 7. The schema cache and the limits of checking

```bash
mkdir -p cache
kubeconform -cache ./cache good.yaml
ls cache | wc -l                     # one schema file, named by a hash of its URL
```

```text
1
```

kubeconform checks each object against a schema, but not the API server's rules across fields. A selector that does not match the labels passes the schema, while the server rejects it:

```bash
kubeconform -summary mismatch.yaml
kubectl --context kind-learn apply --dry-run=server -f mismatch.yaml; echo "exit=$?"
kubectl --context kind-learn apply --dry-run=server -f good.yaml     # nothing is created
```

```text
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
The Deployment "web" is invalid: spec.template.metadata.labels: Invalid value: {"app":"api"}: `selector` does not match template `labels`
exit=1
deployment.apps/web created (server dry run)
```

## Cleaning up

Nothing was created in the cluster (`--dry-run=server`); delete the folder with the tool, the manifests and the cache:

```bash
cd ~ && rm -rf /tmp/kc
```

A new terminal brings back the old `PATH`.

## Related materials

- [Basic theory](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Kustomize: [module 14 practicum](../../modules/14-kustomize/practice.en.md); CRDs: [module 19 practicum](../../modules/19-crd-and-operators/practice.en.md)
