---
title: "Practicum: Helm"
lang: en
track: kubernetes
kind: module
doc: practice
slug: 13-helm
part: 2
tags: [kubernetes, helm, chart, release, practice]
versions: "Helm 4.3.3, kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Practicum: Helm

🌐 [Русский](practice.ru.md) · **English**

Here all the module's commands go in a row: from an empty terminal to cleaning up. The theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in the [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, you don't need to type them. The output is trimmed; times, hashes and pod names will differ for you.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, the kind cluster `learn` from the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md). **Helm 4** is installed following the [instructions](https://helm.sh/docs/intro/install/) (on Windows, `winget install Helm.Helm`) and is in `PATH`.

```bash
kubectl config use-context kind-learn        # work with the learn cluster, not another one
helm version                                 # Helm 4 is required
kubectl create namespace learn-13            # releases of this practicum live here
mkdir -p /tmp/k8s13/mini/templates/tests && cd /tmp/k8s13
```

```text
Switched to context "kind-learn".
version.BuildInfo{Version:"v4.3.3", GitCommit:"cd79a89...", GitTreeState:"clean", GoVersion:"go1.27.4", KubeClientVersion:"v1.37"}
namespace/learn-13 created
```

## Part 1. The mini chart

Metadata, default values and named templates:

```bash
cat > mini/Chart.yaml <<'EOF'
apiVersion: v2
name: mini
description: Minimal web chart
type: application
version: 0.1.0
appVersion: "1.29"
EOF
cat > mini/values.yaml <<'EOF'
replicaCount: 2
image:
  repository: nginx
  tag: ""
  pullPolicy: IfNotPresent
service:
  type: ClusterIP
  port: 80
env: {}
resources: {}
EOF
cat > mini/templates/_helpers.tpl <<'EOF'
{{- define "mini.fullname" -}}
{{- printf "%s-%s" .Release.Name .Chart.Name | trunc 63 | trimSuffix "-" -}}
{{- end -}}
{{- define "mini.labels" -}}
app.kubernetes.io/name: {{ .Chart.Name }}
app.kubernetes.io/instance: {{ .Release.Name }}
{{- end -}}
EOF
```

Deployment, Service, the post-install text and the release test:

```bash
cat > mini/templates/deployment.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata:
  name: {{ include "mini.fullname" . }}
  labels:
    {{- include "mini.labels" . | nindent 4 }}
spec:
  replicas: {{ .Values.replicaCount }}
  selector:
    matchLabels:
      {{- include "mini.labels" . | nindent 6 }}
  template:
    metadata:
      labels:
        {{- include "mini.labels" . | nindent 8 }}
    spec:
      containers:
        - name: web
          image: "{{ required "image.repository is required" .Values.image.repository }}:{{ .Values.image.tag | default .Chart.AppVersion }}"
          imagePullPolicy: {{ .Values.image.pullPolicy }}
          ports:
            - containerPort: 80
          {{- with .Values.env }}
          env:
            {{- range $k, $v := . }}
            - name: {{ $k }}
              value: {{ $v | quote }}
            {{- end }}
          {{- end }}
          {{- with .Values.resources }}
          resources:
            {{- toYaml . | nindent 12 }}
          {{- end }}
EOF
cat > mini/templates/service.yaml <<'EOF'
apiVersion: v1
kind: Service
metadata:
  name: {{ include "mini.fullname" . }}
  labels:
    {{- include "mini.labels" . | nindent 4 }}
spec:
  type: {{ .Values.service.type }}
  selector:
    {{- include "mini.labels" . | nindent 4 }}
  ports:
    - port: {{ .Values.service.port }}
      targetPort: 80
EOF
cat > mini/templates/NOTES.txt <<'EOF'
Release {{ .Release.Name }} installed in {{ .Release.Namespace }}.
Service: {{ include "mini.fullname" . }}:{{ .Values.service.port }}
EOF
cat > mini/templates/tests/test.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata:
  name: {{ include "mini.fullname" . }}-test
  annotations:
    "helm.sh/hook": test
spec:
  restartPolicy: Never
  containers:
    - name: curl
      image: curlimages/curl:8.17.0
      command: ["curl", "-sf", "http://{{ include "mini.fullname" . }}:{{ .Values.service.port }}"]
EOF
```

Check the chart and render the manifests without a cluster:

```bash
helm lint mini
helm template rel mini --set env.A=1 --set resources.limits.cpu=100m
```

```text
==> Linting mini
[INFO] Chart.yaml: icon is recommended

1 chart(s) linted, 0 chart(s) failed
---
# Source: mini/templates/service.yaml
apiVersion: v1
kind: Service
metadata:
  name: rel-mini
...
---
# Source: mini/templates/deployment.yaml
...
  replicas: 2
...
          image: "nginx:1.29"
          imagePullPolicy: IfNotPresent
          ports:
            - containerPort: 80
          env:
            - name: A
              value: "1"
          resources:
            limits:
              cpu: 100m
---
# Source: mini/templates/tests/test.yaml
...
      command: ["curl", "-sf", "http://rel-mini:80"]
```

**Check:** the image comes from `appVersion` (`image.tag` is empty), the names are `<release>-<chart>`, the Service comes before the Deployment.

## Part 2. Release lifecycle

```bash
helm install web mini -n learn-13 --wait --timeout 90s
helm list -n learn-13
helm upgrade web mini -n learn-13 --set replicaCount=3 --set image.tag=1.28 --wait
helm history web -n learn-13
kubectl -n learn-13 get deploy web-mini -o jsonpath='{.spec.replicas} {.spec.template.spec.containers[0].image}{"\n"}'
```

```text
NAME: web
NAMESPACE: learn-13
STATUS: deployed
REVISION: 1
DESCRIPTION: Install complete
NOTES:
Release web installed in learn-13.
Service: web-mini:80
NAME	NAMESPACE	REVISION	UPDATED      	STATUS  	CHART     	APP VERSION
web 	learn-13 	1       	2026-12-19 ...	deployed	mini-0.1.0	1.29
Release "web" has been upgraded. Happy Helming!
...
REVISION	UPDATED     	STATUS    	CHART     	APP VERSION	DESCRIPTION
1       	Sat Dec 19 ...	superseded	mini-0.1.0	1.29       	Install complete
2       	Sat Dec 19 ...	deployed  	mini-0.1.0	1.29       	Upgrade complete
3 nginx:1.28
```

Which values were passed and which came out in the end:

```bash
helm get values web -n learn-13                  # only what the user set
helm get values web -n learn-13 -a               # computed values
```

```text
USER-SUPPLIED VALUES:
image:
  tag: "1.28"
replicaCount: 3
COMPUTED VALUES:
env: {}
image:
  pullPolicy: IfNotPresent
  repository: nginx
  tag: "1.28"
replicaCount: 3
resources: {}
service:
  port: 80
  type: ClusterIP
```

Rollback and the release test:

```bash
helm rollback web 1 -n learn-13 --wait
helm history web -n learn-13
kubectl -n learn-13 get deploy web-mini -o jsonpath='{.spec.replicas} {.spec.template.spec.containers[0].image}{"\n"}'
helm test web -n learn-13
```

```text
Rollback was a success! Happy Helming!
REVISION	UPDATED     	STATUS    	CHART     	APP VERSION	DESCRIPTION
1       	Sat Dec 19 ...	superseded	mini-0.1.0	1.29       	Install complete
2       	Sat Dec 19 ...	superseded	mini-0.1.0	1.29       	Upgrade complete
3       	Sat Dec 19 ...	deployed  	mini-0.1.0	1.29       	Rollback to 1
2 nginx:1.29
NAME: web
...
REVISION: 3
DESCRIPTION: Rollback to 1
TEST SUITE:     web-mini-test
Last Started:   Sat Dec 19 21:45:26 2026
Last Completed: Sat Dec 19 21:45:28 2026
Phase:          Succeeded
```

**Check:** the rollback created a new revision 3 instead of erasing revision 2; the test pod reached the Service.

## Part 3. Where Helm stores the release

```bash
kubectl -n learn-13 get secrets
kubectl -n learn-13 get secret sh.helm.release.v1.web.v3 -o jsonpath='{.metadata.labels}{"\n"}'
kubectl -n learn-13 get secret sh.helm.release.v1.web.v3 -o jsonpath='{.data.release}' | base64 -d | base64 -d | gunzip | head -c 80; echo
```

```text
NAME                        TYPE                 DATA   AGE
sh.helm.release.v1.web.v1   helm.sh/release.v1   1      11s
sh.helm.release.v1.web.v2   helm.sh/release.v1   1      9s
sh.helm.release.v1.web.v3   helm.sh/release.v1   1      5s
{"modifiedAt":"1797702325","name":"web","owner":"helm","status":"deployed","version":"3"}
{"name":"web","info":{"first_deployed":"2026-12-19T21:45:17.2021891+04:00","last
```

**Check:** each revision is a Secret; the data is base64 → base64 → gzip → JSON. Whoever reads Secrets in the namespace also reads the release values.

## Part 4. Values priority and --reuse-values

```bash
cat > v.yaml <<'EOF'
replicaCount: 5
env:
  FROM: file
EOF
helm template r mini -f v.yaml --set replicaCount=7 | grep -E 'replicas:|name: FROM' -A1 | grep -v '^--'
helm template r mini --set 'env.LIST=a\,b' | grep -A1 'name: LIST'   # escaped comma
```

```text
  replicas: 7
  selector:
            - name: FROM
              value: "file"
            - name: LIST
              value: "a,b"
```

`--set` beats `-f`, and `env.FROM` came from the file. Now upgrades without `--reuse-values` and with it:

```bash
helm upgrade web mini -n learn-13 --set replicaCount=4 >/dev/null
helm upgrade web mini -n learn-13 --set image.tag=1.28 >/dev/null
helm get values web -n learn-13                  # replicaCount=4 is gone
helm upgrade web mini -n learn-13 --reuse-values --set env.X=1 >/dev/null
helm get values web -n learn-13
```

```text
USER-SUPPLIED VALUES:
image:
  tag: "1.28"
USER-SUPPLIED VALUES:
env:
  X: 1
image:
  tag: "1.28"
```

**Check:** a plain `upgrade` forgot `replicaCount=4`, `--reuse-values` kept `image.tag` and added `env.X`.

## Part 5. Failed upgrade and --rollback-on-failure

```bash
helm upgrade web mini -n learn-13 --reuse-values --set image.tag=nonexistent-tag --wait --timeout 30s
helm history web -n learn-13 --max 2
```

```text
Error: UPGRADE FAILED: resource Deployment/learn-13/web-mini not ready. status: InProgress, message: Updated: 1/2
context deadline exceeded
REVISION	...	STATUS  	...	DESCRIPTION
6       	...	deployed	...	Upgrade complete
7       	...	failed  	...	Upgrade "web" failed: resource Deployment/learn-13/web-mini not ready. ...
```

The revision is `failed`, while the cluster already has a partly new template. With `--rollback-on-failure` (`--atomic` in Helm 3) Helm rolls back by itself:

```bash
helm upgrade web mini -n learn-13 --reuse-values --set image.tag=nonexistent-tag --rollback-on-failure --timeout 30s
helm history web -n learn-13 --max 3
kubectl -n learn-13 get deploy web-mini -o jsonpath='{.spec.template.spec.containers[0].image}{"\n"}'
```

```text
Error: UPGRADE FAILED: release web failed, and has been rolled back due to rollback-on-failure being set: resource Deployment/learn-13/web-mini not ready. ...
REVISION	...	STATUS  	...	DESCRIPTION
7       	...	failed  	...	Upgrade "web" failed: ...
8       	...	failed  	...	Upgrade "web" failed: ...
9       	...	deployed	...	Rollback to 6
nginx:1.28
```

**Check:** the release went back to the last successful revision 6, the image is `nginx:1.28` again.

## Part 6. Validating input values

```bash
cat > mini/values.schema.json <<'EOF'
{"$schema":"http://json-schema.org/draft-07/schema#","type":"object",
 "properties":{"replicaCount":{"type":"integer","minimum":1}}}
EOF
helm install bad mini -n learn-13 --set replicaCount=0       # expect: rejected by the schema
helm template x mini --set replicaCount=abc 2>&1 | tail -2
helm template x mini --set image.repository=                  # expect: the required message
helm list -n learn-13 -q                                      # "bad" was not installed
```

```text
Error: INSTALLATION FAILED: values don't meet the specifications of the schema(s) in the following chart(s):
mini:
- at '/replicaCount': minimum: got 0, want 1

- at '/replicaCount': got string, want integer

Error: execution error at (mini/templates/deployment.yaml:19:21): image.repository is required

Use --debug flag to render out invalid YAML
web
```

## Part 7. Hooks

A copy of the chart with a migration Job that runs before install and upgrade:

```bash
cp -r mini hooked
cat > hooked/templates/migrate-job.yaml <<'EOF'
apiVersion: batch/v1
kind: Job
metadata:
  name: {{ include "mini.fullname" . }}-migrate
  annotations:
    "helm.sh/hook": pre-install,pre-upgrade
    "helm.sh/hook-weight": "0"
    "helm.sh/hook-delete-policy": before-hook-creation,hook-succeeded
spec:
  template:
    spec:
      restartPolicy: Never
      containers:
        - name: migrate
          image: alpine:3.22
          command: ["sh", "-c", "echo migrating; sleep 5"]
EOF
helm install hk hooked -n learn-13 --wait --timeout 90s >/dev/null &   # install in the background
for t in 1 2 3 4 5 6 7 8 9 10; do                                     # and watch once a second
  echo "t=$t jobs=$(kubectl -n learn-13 get jobs -o jsonpath='{range .items[*]}{.metadata.name}:{.status.active}{end}')" \
       "deploy=$(kubectl -n learn-13 get deploy hk-mini -o jsonpath='{.status.readyReplicas}/{.spec.replicas}' 2>/dev/null)"
  sleep 1
done
wait
helm get hooks hk -n learn-13 | grep '^# Source'
kubectl -n learn-13 get jobs
helm uninstall hk -n learn-13
```

```text
t=1 jobs= deploy=
t=2 jobs=hk-mini-migrate:1 deploy=
...
t=6 jobs=hk-mini-migrate:1 deploy=
t=7 jobs= deploy=/2
t=8 jobs= deploy=/2
t=9 jobs= deploy=2/2
t=10 jobs= deploy=2/2
# Source: mini/templates/tests/test.yaml
# Source: mini/templates/migrate-job.yaml
No resources found in learn-13 namespace.
release "hk" uninstalled
```

**Check:** the Deployment appeared only after the Job finished; the Job was deleted (`hook-succeeded`) but is visible in `helm get hooks`.

## Part 8. Subchart and packaging

```bash
mkdir -p umbrella/charts && cp -r mini umbrella/charts/mini
cat > umbrella/Chart.yaml <<'EOF'
apiVersion: v2
name: umbrella
version: 0.2.0
dependencies:
  - name: mini
    version: 0.1.0
    repository: "file://charts/mini"
    condition: mini.enabled
EOF
cat > umbrella/values.yaml <<'EOF'
mini:
  enabled: true
  replicaCount: 1
EOF
helm dependency update umbrella
ls umbrella/charts
helm template u umbrella | grep -E "^# Source|replicas"
helm template u umbrella --set mini.enabled=false | wc -c   # subchart disabled: empty output
cat umbrella/Chart.lock
```

```text
Saving 1 charts
Deleting outdated charts
mini
mini-0.1.0.tgz
# Source: umbrella/charts/mini/templates/service.yaml
# Source: umbrella/charts/mini/templates/deployment.yaml
  replicas: 1
# Source: umbrella/charts/mini/templates/tests/test.yaml
1
dependencies:
- name: mini
  repository: file://charts/mini
  version: 0.1.0
digest: sha256:4187e554...
generated: "2026-12-19T21:47:17.2455954+04:00"
```

```bash
helm package mini
helm show values mini-0.1.0.tgz | head -2
```

```text
Successfully packaged chart and saved it to: .../k8s13/mini-0.1.0.tgz
replicaCount: 2
image:
```

**Check:** subchart values go under its name (`mini.replicaCount: 1`), `condition` turns the whole subchart off.

## Part 9. Server-side apply and manual edits

```bash
kubectl -n learn-13 scale deploy web-mini --replicas=9           # someone changes replicas by hand
kubectl -n learn-13 annotate deploy web-mini manual=yes
helm upgrade web mini -n learn-13 --reuse-values 2>&1 | grep Error   # expect: conflict
helm upgrade web mini -n learn-13 --reuse-values --force-conflicts >/dev/null
kubectl -n learn-13 get deploy web-mini -o jsonpath='replicas={.spec.replicas} manual={.metadata.annotations.manual}{"\n"}'
```

```text
deployment.apps/web-mini scaled
deployment.apps/web-mini annotated
Error: UPGRADE FAILED: conflict occurred while applying object learn-13/web-mini apps/v1, Kind=Deployment: Apply failed with 1 conflict: conflict with "kubectl.exe" with subresource "scale" using apps/v1: .spec.replicas
replicas=2 manual=yes
```

**Check:** Helm took `.spec.replicas` back only with `--force-conflicts` and left the foreign annotation alone. On Linux the field manager is called `kubectl`, not `kubectl.exe`.

## Part 10. Uninstalling the release

```bash
helm uninstall web -n learn-13 --keep-history
helm list -n learn-13 --uninstalled
helm uninstall web -n learn-13                   # now the history goes too
kubectl -n learn-13 get pods
```

```text
release "web" uninstalled
NAME	NAMESPACE	REVISION	UPDATED     	STATUS     	CHART     	APP VERSION
web 	learn-13 	11      	2026-12-19 ...	uninstalled	mini-0.1.0	1.29
release "web" uninstalled
NAME            READY   STATUS      RESTARTS   AGE
web-mini-test   0/1     Completed   0          2m9s
```

**Check:** the release objects are gone, but the test pod stayed: the `test` hook has no `hook-delete-policy`, so Helm does not delete it.

## Cleaning up

```bash
kubectl delete namespace learn-13                # the test pod and anything left
cd ~ && rm -rf /tmp/k8s13
kubectl get namespace learn-13                   # expect: NotFound
```

```text
namespace "learn-13" deleted
Error from server (NotFound): namespaces "learn-13" not found
```

## Related materials

- [Basic theory](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Previous practicum: [StatefulSet, DaemonSet, Job and CronJob](../12-workloads/practice.en.md)
