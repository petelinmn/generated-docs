---
title: "Practicum: Kustomize"
lang: en
track: kubernetes
kind: module
doc: practice
slug: 14-kustomize
part: 2
tags: [kubernetes, kustomize, overlay, patch, practice]
versions: "Kustomize v5.7.1 (bundled with kubectl 1.34.1), kind v0.30, Kubernetes 1.34.0"
status: draft
updated: 2026-12-19
---

# Practicum: Kustomize

🌐 [Русский](practice.ru.md) · **English**

Here all the module's commands go in a row: from an empty terminal to cleaning up. The theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in the [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, you don't need to type them. The output is trimmed; ReplicaSet hashes and paths will differ for you. ConfigMap hashes depend only on the content and will match.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, the kind cluster `learn` from the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md). Kustomize is built into kubectl (`kubectl kustomize`, the `-k` flag), you don't need to install it separately.

```bash
kubectl config use-context kind-learn        # work with the learn cluster, not another one
kubectl version --client                     # shows the bundled Kustomize version
kubectl create namespace learn-14-dev        # overlays do not create namespaces
kubectl create namespace learn-14-prod
mkdir -p /tmp/k8s14/app/base /tmp/k8s14/app/overlays/dev /tmp/k8s14/app/overlays/prod
cd /tmp/k8s14/app
```

```text
Switched to context "kind-learn".
Client Version: v1.34.1
Kustomize Version: v5.7.1
namespace/learn-14-dev created
namespace/learn-14-prod created
```

## Part 1. Base

```bash
cat > base/deployment.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 1
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: web
          image: nginx:1.28
          ports: [{containerPort: 80}]
EOF
cat > base/service.yaml <<'EOF'
apiVersion: v1
kind: Service
metadata:
  name: web
spec:
  selector: {app: web}
  ports: [{port: 80}]
EOF
cat > base/kustomization.yaml <<'EOF'
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
resources:
  - deployment.yaml
  - service.yaml
EOF
```

## Part 2. The dev overlay

```bash
cat > overlays/dev/kustomization.yaml <<'EOF'
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: learn-14-dev
namePrefix: dev-
labels:
  - pairs: {env: dev}
    includeSelectors: true
resources:
  - ../../base
EOF
kubectl kustomize overlays/dev                 # render only, nothing is sent to the cluster
```

```text
apiVersion: v1
kind: Service
metadata:
  labels:
    env: dev
  name: dev-web
  namespace: learn-14-dev
spec:
  ports:
  - port: 80
  selector:
    app: web
    env: dev
---
apiVersion: apps/v1
kind: Deployment
metadata:
  labels:
    env: dev
  name: dev-web
  namespace: learn-14-dev
spec:
  replicas: 1
  selector:
    matchLabels:
      app: web
      env: dev
...
      - image: nginx:1.28
        name: web
```

```bash
kubectl apply -k overlays/dev
kubectl -n learn-14-dev get deploy,svc -l env=dev
```

```text
service/dev-web created
deployment.apps/dev-web created
NAME                      READY   UP-TO-DATE   AVAILABLE   AGE
deployment.apps/dev-web   0/1     1            0           0s

NAME              TYPE        CLUSTER-IP    EXTERNAL-IP   PORT(S)   AGE
service/dev-web   ClusterIP   10.96.17.13   <none>        80/TCP    0s
```

**Check:** the `dev-` prefix, the namespace and the `env: dev` label (selectors included) were added; the base files did not change.

## Part 3. The prod overlay: replicas, image, patch and generator

The patch adds limits and wires in the ConfigMap that the generator creates:

```bash
cat > overlays/prod/resources-patch.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  template:
    spec:
      containers:
        - name: web
          resources:
            limits: {cpu: 200m, memory: 128Mi}
          envFrom:
            - configMapRef: {name: app-config}
EOF
cat > overlays/prod/kustomization.yaml <<'EOF'
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: learn-14-prod
namePrefix: prod-
labels:
  - pairs: {env: prod}
resources:
  - ../../base
replicas:
  - name: web
    count: 3
images:
  - name: nginx
    newTag: "1.29"
patches:
  - path: resources-patch.yaml
configMapGenerator:
  - name: app-config
    literals: [LOG_LEVEL=warn]
EOF
kubectl kustomize overlays/prod | grep -E "replicas|image:|name: prod-|cpu|memory"
kubectl kustomize overlays/prod | sed -n '/kind: Service/,/---/p' | grep -A2 selector
```

```text
  name: prod-app-config-dfk4bdbtkk
  name: prod-web
  name: prod-web
  replicas: 3
            name: prod-app-config-dfk4bdbtkk
        image: nginx:1.29
            cpu: 200m
            memory: 128Mi
  selector:
    app: web
```

**Check:** the `app-config` reference was replaced by the hashed name, and the `env: prod` label without `includeSelectors` did not get into the Service selector.

```bash
kubectl apply -k overlays/prod
kubectl -n learn-14-prod rollout status deploy/prod-web --timeout=120s
kubectl -n learn-14-prod get deploy prod-web -o jsonpath='{.spec.template.spec.containers[0].envFrom}{"\n"}'
kubectl -n learn-14-prod exec deploy/prod-web -- printenv LOG_LEVEL
```

```text
configmap/prod-app-config-dfk4bdbtkk created
service/prod-web created
deployment.apps/prod-web created
...
deployment "prod-web" successfully rolled out
[{"configMapRef":{"name":"prod-app-config-dfk4bdbtkk"}}]
warn
```

## Part 4. New content means a new name

```bash
sed -i 's/LOG_LEVEL=warn/LOG_LEVEL=debug/' overlays/prod/kustomization.yaml
kubectl diff -k overlays/prod | grep -E '^[-+] ' | grep -E 'name: prod-app|LOG_LEVEL'
kubectl apply -k overlays/prod
kubectl -n learn-14-prod rollout status deploy/prod-web --timeout=120s | tail -1
kubectl -n learn-14-prod get rs,configmap
kubectl -n learn-14-prod exec deploy/prod-web -- printenv LOG_LEVEL
```

```text
-            name: prod-app-config-dfk4bdbtkk
+            name: prod-app-config-47668c6k28
+  LOG_LEVEL: debug
+  name: prod-app-config-47668c6k28
configmap/prod-app-config-47668c6k28 created
service/prod-web unchanged
deployment.apps/prod-web configured
deployment "prod-web" successfully rolled out
NAME                                  DESIRED   CURRENT   READY   AGE
replicaset.apps/prod-web-69497d5c8d   3         3         3       6s
replicaset.apps/prod-web-75bf679c66   0         0         0       14s

NAME                                   DATA   AGE
configmap/kube-root-ca.crt             1      22s
configmap/prod-app-config-47668c6k28   1      6s
configmap/prod-app-config-dfk4bdbtkk   1      14s
debug
```

**Check:** changing the value gave a new ConfigMap name, a new pod template and a rolling update. The old ConfigMap stayed: `apply -k` deletes nothing.

## Part 5. Other patches and their errors

From here on we only render manifests, no cluster needed. The experiments live next to `app` in the `lab` folder.

```bash
cd /tmp/k8s14
mkdir -p lab/json lab/svc lab/badpath lab/ghost
cat > lab/json/kustomization.yaml <<'EOF'
resources: [../../app/base]
patches:
  - target: {kind: Deployment, name: web}
    patch: |-
      - op: replace
        path: /spec/replicas
        value: 5
      - op: add
        path: /spec/template/spec/containers/0/env
        value: [{name: MODE, value: json6902}]
EOF
kubectl kustomize lab/json | grep -E 'replicas|MODE' -A1
```

```text
  replicas: 5
  selector:
--
        - name: MODE
          value: json6902
```

The patch target comes from `target`, not from the name inside the patch:

```bash
cat > lab/svc/kustomization.yaml <<'EOF'
resources: [../../app/base]
patches:
  - target: {kind: Service}
    patch: |-
      apiVersion: v1
      kind: Service
      metadata:
        name: ignored
      spec:
        type: NodePort
EOF
kubectl kustomize lab/svc | grep -E 'name: web|type:'
```

```text
  name: web
  type: NodePort
  name: web
        name: web
```

A patch from a missing file and a patch of a missing object:

```bash
printf 'resources: [../../app/base]\npatches:\n  - path: nope.yaml\n' > lab/badpath/kustomization.yaml
kubectl kustomize lab/badpath                  # expect: error
cat > lab/ghost/kustomization.yaml <<'EOF'
resources: [../../app/base]
patches:
  - patch: |-
      apiVersion: apps/v1
      kind: Deployment
      metadata: {name: ghost}
      spec: {replicas: 2}
EOF
kubectl kustomize lab/ghost                    # expect: error
```

```text
error: trouble configuring builtin PatchTransformer with config: `
path: nope.yaml
`: failed to get the patch file from path(nope.yaml): evalsymlink failure on '...\lab\badpath\nope.yaml' : ... The system cannot find the file specified.
error: no resource matches strategic merge patch "Deployment.v1.apps/ghost.[noNs]": no matches for Id Deployment.v1.apps/ghost.[noNs]; failed to find unique target for patch Deployment.v1.apps/ghost.[noNs]
```

## Part 6. Generators without a hash

```bash
mkdir -p lab/gen
cat > lab/gen/kustomization.yaml <<'EOF'
generatorOptions:
  disableNameSuffixHash: true
configMapGenerator:
  - name: plain
    literals: [A=1]
secretGenerator:
  - name: creds
    literals: [password=s3cret]
EOF
kubectl kustomize lab/gen
```

```text
apiVersion: v1
data:
  A: "1"
kind: ConfigMap
metadata:
  name: plain
---
apiVersion: v1
data:
  password: czNjcmV0
kind: Secret
metadata:
  name: creds
type: Opaque
```

**Check:** the names have no hash; the Secret holds plain base64 of `s3cret`.

## Part 7. Replacements and components

The Service port is copied into a Deployment environment variable:

```bash
mkdir -p lab/repl
cat > lab/repl/deployment.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  selector: {matchLabels: {app: web}}
  template:
    metadata: {labels: {app: web}}
    spec:
      containers:
        - name: web
          image: nginx:1.29
          env: [{name: SVC_PORT, value: placeholder}]
EOF
cp app/base/service.yaml lab/repl/
cat > lab/repl/kustomization.yaml <<'EOF'
resources: [deployment.yaml, service.yaml]
replacements:
  - source: {kind: Service, name: web, fieldPath: spec.ports.0.port}
    targets:
      - select: {kind: Deployment, name: web}
        fieldPaths: [spec.template.spec.containers.0.env.0.value]
EOF
kubectl kustomize lab/repl | grep -A1 'name: SVC_PORT'
```

```text
        - name: SVC_PORT
          value: "80"
```

A component adds an annotation to any Deployment it is plugged into:

```bash
mkdir -p lab/comp-metrics lab/withcomp
cat > lab/comp-metrics/kustomization.yaml <<'EOF'
apiVersion: kustomize.config.k8s.io/v1alpha1
kind: Component
patches:
  - target: {kind: Deployment}
    patch: |-
      - op: add
        path: /metadata/annotations
        value: {prometheus.io/scrape: "true"}
EOF
cat > lab/withcomp/kustomization.yaml <<'EOF'
resources: [../../app/base]
components: [../comp-metrics]
EOF
kubectl kustomize lab/withcomp | grep -B1 -A2 annotations
```

```text
metadata:
  annotations:
    prometheus.io/scrape: "true"
  name: web
```

## Part 8. Load restrictions and a missing namespace

A reference to a single file outside the folder is forbidden; a reference to a folder with `kustomization.yaml` is allowed.

```bash
mkdir -p lab/escape lab/nons
printf 'resources: [../../app/base/service.yaml]\n' > lab/escape/kustomization.yaml
kubectl kustomize lab/escape 2>&1 | cut -c1-120                       # expect: security error
kubectl kustomize lab/escape 2>&1 | grep -o "is not in or below '[^']*'"
kubectl kustomize --load-restrictor=LoadRestrictionsNone lab/escape | grep -E 'kind|name'   # check disabled
printf 'namespace: learn-14-missing\nresources: [../../app/base]\n' > lab/nons/kustomization.yaml
kubectl apply -k lab/nons                                             # expect: NotFound
```

```text
error: accumulating resources: accumulation err='accumulating resources from '../../app/base/service.yaml': security; fi
is not in or below '...\k8s14\lab\escape'
kind: Service
  name: web
Error from server (NotFound): error when creating "lab/nons": namespaces "learn-14-missing" not found
Error from server (NotFound): error when creating "lab/nons": namespaces "learn-14-missing" not found
```

**Check:** Kustomize does not create the namespace by itself; don't disable the load check without a reason.

## Cleaning up

```bash
cd /tmp/k8s14/app
kubectl delete -k overlays/prod
kubectl -n learn-14-prod get configmap           # the old generated ConfigMap is still there
kubectl delete -k overlays/dev
kubectl delete namespace learn-14-dev learn-14-prod
cd ~ && rm -rf /tmp/k8s14
kubectl get namespace learn-14-dev learn-14-prod # expect: NotFound
```

```text
configmap "prod-app-config-47668c6k28" deleted from learn-14-prod namespace
service "prod-web" deleted from learn-14-prod namespace
deployment.apps "prod-web" deleted from learn-14-prod namespace
NAME                         DATA   AGE
kube-root-ca.crt             1      49s
prod-app-config-dfk4bdbtkk   1      41s
service "dev-web" deleted from learn-14-dev namespace
deployment.apps "dev-web" deleted from learn-14-dev namespace
namespace "learn-14-dev" deleted
namespace "learn-14-prod" deleted
Error from server (NotFound): namespaces "learn-14-dev" not found
Error from server (NotFound): namespaces "learn-14-prod" not found
```

## Related materials

- [Basic theory](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Previous practicum: [Helm](../13-helm/practice.en.md)
