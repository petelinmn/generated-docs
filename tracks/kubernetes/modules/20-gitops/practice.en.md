---
title: "Practicum: GitOps and Argo CD"
lang: en
track: kubernetes
kind: module
doc: practice
slug: 20-gitops
part: 3
tags: [gitops, argocd, application, sync, self-heal, drift, practice]
versions: "kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1, Argo CD v3.6.7"
status: draft
updated: 2026-12-19
---

# Practicum: GitOps and Argo CD

🌐 [Русский](practice.ru.md) · **English**

Here all the module's commands go in a row: from an empty terminal to cleaning up. The theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in the [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, you don't need to type them. The output is trimmed; times, pod hashes and IPs will differ for you. The manifests come from the public repository `argoproj/argocd-example-apps`, you need no repository of your own; your `HEAD` commit may be newer.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, the kind cluster `learn` from the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md), internet access (to GitHub). Argo CD is installed into the `argocd` namespace together with three CRDs and ClusterRoles — at the end we remove everything with the same manifest.

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
mkdir -p /tmp/k8s20 && cd /tmp/k8s20    # Application manifests go here
kubectl create namespace argocd
kubectl apply -n argocd --server-side \
  -f https://raw.githubusercontent.com/argoproj/argo-cd/v3.6.7/manifests/install.yaml | tail -2
kubectl -n argocd wait --for=condition=Available deploy --all --timeout=600s   # about 1-2 min: images are pulled
kubectl -n argocd rollout status sts/argocd-application-controller --timeout=300s
kubectl -n argocd get pods
kubectl get crd | grep argoproj | awk '{print $1}'
```

```text
Switched to context "kind-learn".
namespace/argocd created
networkpolicy.networking.k8s.io/argocd-repo-server-network-policy serverside-applied
networkpolicy.networking.k8s.io/argocd-server-network-policy serverside-applied
deployment.apps/argocd-applicationset-controller condition met
deployment.apps/argocd-dex-server condition met
deployment.apps/argocd-notifications-controller condition met
deployment.apps/argocd-redis condition met
deployment.apps/argocd-repo-server condition met
deployment.apps/argocd-server condition met
partitioned roll out complete: 1 new pods have been updated...
NAME                                                READY   STATUS    RESTARTS   AGE
argocd-application-controller-0                     1/1     Running   0          83s
argocd-applicationset-controller-5f846bcd56-gtdzd   1/1     Running   0          83s
argocd-dex-server-588cf778d7-t996r                  1/1     Running   0          83s
argocd-notifications-controller-6565c6fc46-v6l7m    1/1     Running   0          83s
argocd-redis-788c64995c-h4728                       1/1     Running   0          83s
argocd-repo-server-5457977c44-fk69b                 1/1     Running   0          83s
argocd-server-8c58596c4-4hp7c                       1/1     Running   0          83s
applications.argoproj.io
applicationsets.argoproj.io
appprojects.argoproj.io
```

The version is pinned in the URL (`v3.6.7`) instead of taken from the `stable` branch: that keeps the install reproducible. `--server-side` is needed because the Argo CD CRDs are too large for the `last-applied-configuration` annotation.

## Part 1. The first Application and a manual sync

```bash
cat > app.yaml <<'EOF'
apiVersion: argoproj.io/v1alpha1
kind: Application
metadata: {name: guestbook, namespace: argocd}
spec:
  project: default
  source:
    repoURL: https://github.com/argoproj/argocd-example-apps.git
    targetRevision: HEAD
    path: guestbook
  destination: {server: https://kubernetes.default.svc, namespace: learn-20}
  syncPolicy:
    syncOptions: [CreateNamespace=true]
EOF
kubectl apply -f app.yaml
sleep 15                                         # Argo CD clones the repository and compares
kubectl -n argocd get app guestbook
kubectl -n argocd get app guestbook -o jsonpath='{range .status.resources[*]}{.kind}/{.name} {.status}{"\n"}{end}'
kubectl -n argocd get app guestbook -o jsonpath='{.status.sync.revision}{"\n"}'
kubectl get ns learn-20                          # expect: NotFound, nothing applied yet
```

```text
application.argoproj.io/guestbook created
NAME        SYNC STATUS   HEALTH STATUS
guestbook   OutOfSync     Missing
Service/guestbook-ui OutOfSync
Deployment/guestbook-ui OutOfSync
8088f4c0d970abb09e250248cc97e35623447cb5
Error from server (NotFound): namespaces "learn-20" not found
```

A sync without the CLI is a write to the `operation` field. First without options:

```bash
kubectl -n argocd patch app guestbook --type=merge -p '{"operation":{"sync":{}}}'
sleep 8
kubectl -n argocd get app guestbook -o jsonpath='{.status.operationState.phase}{" | "}{.status.operationState.message}{"\n"}'
```

```text
application.argoproj.io/guestbook patched
Failed | one or more objects failed to apply, reason: namespaces "learn-20" not found
```

`CreateNamespace=true` from `syncPolicy` did not get into the manual operation: an operation has its own `syncOptions`. Give the option explicitly:

```bash
kubectl -n argocd patch app guestbook --type=merge -p '{"operation":{"sync":{"syncOptions":["CreateNamespace=true"]}}}'
sleep 3
kubectl -n argocd get app guestbook
kubectl -n learn-20 rollout status deploy/guestbook-ui --timeout=300s
kubectl -n argocd get app guestbook
kubectl -n argocd get app guestbook -o jsonpath='{.status.operationState.syncResult.resources[*].message}{"\n"}'
kubectl -n learn-20 get deploy guestbook-ui -o jsonpath='{.metadata.annotations.argocd\.argoproj\.io/tracking-id}{"\n"}'
```

```text
application.argoproj.io/guestbook patched
NAME        SYNC STATUS   HEALTH STATUS
guestbook   Synced        Progressing
Waiting for deployment "guestbook-ui" rollout to finish: 0 of 1 updated replicas are available...
deployment "guestbook-ui" successfully rolled out
NAME        SYNC STATUS   HEALTH STATUS
guestbook   Synced        Healthy
namespace/learn-20 created service/guestbook-ui created deployment.apps/guestbook-ui created
guestbook:apps/Deployment:learn-20/guestbook-ui
```

**Check:** `Synced` + `Healthy`; Argo CD recognises "its" objects by the `tracking-id` annotation.

## Part 2. Drift and self-heal

```bash
kubectl -n learn-20 scale deploy guestbook-ui --replicas=3      # manual change: drift
sleep 20
kubectl -n argocd get app guestbook
kubectl -n argocd get app guestbook -o jsonpath='{range .status.resources[?(@.status=="OutOfSync")]}{.kind}/{.name}{"\n"}{end}'
kubectl -n learn-20 get deploy guestbook-ui -o jsonpath='{.spec.replicas}{"\n"}'
```

```text
deployment.apps/guestbook-ui scaled
NAME        SYNC STATUS   HEALTH STATUS
guestbook   OutOfSync     Healthy
Deployment/guestbook-ui
3
```

Auto-sync without `selfHeal` does not fix drift: this Git revision is already applied. With `selfHeal` it does:

```bash
kubectl -n argocd patch app guestbook --type=merge -p '{"spec":{"syncPolicy":{"automated":{"selfHeal":false}}}}'
sleep 20
kubectl -n argocd get app guestbook --no-headers
kubectl -n learn-20 get deploy guestbook-ui -o jsonpath='{.spec.replicas}{"\n"}'
kubectl -n argocd patch app guestbook --type=merge -p '{"spec":{"syncPolicy":{"automated":{"selfHeal":true}}}}'
for i in $(seq 1 10); do sleep 2; r=$(kubectl -n learn-20 get deploy guestbook-ui -o jsonpath='{.spec.replicas}'); echo "t=$((i*2)) replicas=$r"; [ "$r" = 1 ] && break; done
kubectl -n argocd get app guestbook --no-headers
```

```text
application.argoproj.io/guestbook patched
guestbook   OutOfSync   Healthy
3
application.argoproj.io/guestbook patched
t=2 replicas=1
guestbook   Synced   Healthy
```

Now manual edits live for seconds, and a deleted object comes back:

```bash
kubectl -n learn-20 scale deploy guestbook-ui --replicas=5
for i in $(seq 1 10); do sleep 2; r=$(kubectl -n learn-20 get deploy guestbook-ui -o jsonpath='{.spec.replicas}'); echo "t=$((i*2)) replicas=$r"; [ "$r" = 1 ] && break; done
kubectl -n learn-20 delete svc guestbook-ui
sleep 6
kubectl -n learn-20 get svc                      # a new Service with a new ClusterIP
```

```text
deployment.apps/guestbook-ui scaled
t=2 replicas=1
service "guestbook-ui" deleted from learn-20 namespace
NAME           TYPE        CLUSTER-IP      EXTERNAL-IP   PORT(S)   AGE
guestbook-ui   ClusterIP   10.96.152.102   <none>        80/TCP    2s
```

Drift is only a difference in what Git describes. An extra annotation and an unrelated object do not create it:

```bash
kubectl -n learn-20 annotate deploy guestbook-ui note=manual
kubectl -n learn-20 create configmap extra --from-literal=a=1
sleep 15
kubectl -n argocd get app guestbook --no-headers
kubectl -n learn-20 get deploy guestbook-ui -o jsonpath='{.metadata.annotations.note}{"\n"}'
kubectl -n learn-20 get cm extra --no-headers
```

```text
deployment.apps/guestbook-ui annotated
configmap/extra created
guestbook   Synced   Healthy
manual
extra   1     15s
```

## Part 3. Helm as the source

```bash
cat > helm-app.yaml <<'EOF'
apiVersion: argoproj.io/v1alpha1
kind: Application
metadata: {name: helm-guestbook, namespace: argocd}
spec:
  project: default
  source:
    repoURL: https://github.com/argoproj/argocd-example-apps.git
    targetRevision: HEAD
    path: helm-guestbook
    helm:
      parameters: [{name: replicaCount, value: "2"}]
  destination: {server: https://kubernetes.default.svc, namespace: learn-20}
  syncPolicy:
    automated: {prune: true, selfHeal: true}
EOF
kubectl apply -f helm-app.yaml
sleep 5
kubectl -n learn-20 rollout status deploy/helm-guestbook --timeout=300s
kubectl -n argocd get app
kubectl -n argocd get app helm-guestbook -o jsonpath='{.status.sourceType}{"\n"}'
kubectl -n learn-20 get deploy
kubectl -n learn-20 get secret -l owner=helm     # Argo CD runs helm template, no release is stored
```

```text
application.argoproj.io/helm-guestbook created
deployment "helm-guestbook" successfully rolled out
NAME             SYNC STATUS   HEALTH STATUS
guestbook        Synced        Healthy
helm-guestbook   Synced        Healthy
Helm
NAME             READY   UP-TO-DATE   AVAILABLE   AGE
guestbook-ui     1/1     1            1           2m33s
helm-guestbook   2/2     2            2           4s
No resources found in learn-20 namespace.
```

A change to the application `spec` is a new desired state, and auto-sync applies it right away:

```bash
kubectl -n argocd patch app helm-guestbook --type=json -p '[{"op":"replace","path":"/spec/source/helm/parameters/0/value","value":"3"}]'
for i in $(seq 1 15); do sleep 2; r=$(kubectl -n learn-20 get deploy helm-guestbook -o jsonpath='{.spec.replicas}'); [ "$r" = 3 ] && { echo "t=$((i*2)) replicas=$r"; break; }; done
kubectl -n argocd get app helm-guestbook -o jsonpath='{range .status.history[*]}{.id} replicaCount={.source.helm.parameters[0].value}{"\n"}{end}'
```

```text
application.argoproj.io/helm-guestbook patched
t=2 replicas=3
0 replicaCount=2
1 replicaCount=3
```

## Part 4. Kustomize and prune

The `kustomize-guestbook` directory adds the `kustomize-` prefix. Change the prefix in the application: the old objects drop out of the desired state.

```bash
cat > kust-app.yaml <<'EOF'
apiVersion: argoproj.io/v1alpha1
kind: Application
metadata: {name: kust-guestbook, namespace: argocd}
spec:
  project: default
  source:
    repoURL: https://github.com/argoproj/argocd-example-apps.git
    targetRevision: HEAD
    path: kustomize-guestbook
  destination: {server: https://kubernetes.default.svc, namespace: learn-20}
  syncPolicy:
    automated: {prune: false, selfHeal: true}
EOF
kubectl apply -f kust-app.yaml
sleep 10
kubectl -n argocd get app kust-guestbook -o jsonpath='{.status.sourceType} {.status.sync.status}{"\n"}'
kubectl -n argocd patch app kust-guestbook --type=merge -p '{"spec":{"source":{"kustomize":{"namePrefix":"k2-"}}}}'
sleep 10
kubectl -n learn-20 get deploy
kubectl -n argocd get app kust-guestbook
kubectl -n argocd get app kust-guestbook -o jsonpath='{range .status.resources[?(@.requiresPruning==true)]}{.kind}/{.name} requiresPruning{"\n"}{end}'
```

```text
application.argoproj.io/kust-guestbook created
Kustomize Synced
application.argoproj.io/kust-guestbook patched
NAME                     READY   UP-TO-DATE   AVAILABLE   AGE
guestbook-ui             1/1     1            1           3m13s
helm-guestbook           3/3     3            3           44s
k2-guestbook-ui          1/1     1            1           9s
kustomize-guestbook-ui   1/1     1            1           20s
NAME             SYNC STATUS   HEALTH STATUS
kust-guestbook   OutOfSync     Healthy
Service/kustomize-guestbook-ui requiresPruning
Deployment/kustomize-guestbook-ui requiresPruning
```

With `prune: false` the new objects were created, while the old ones stayed and are marked `requiresPruning`. Turn `prune` on:

```bash
kubectl -n argocd patch app kust-guestbook --type=merge -p '{"spec":{"syncPolicy":{"automated":{"prune":true}}}}'
sleep 40
kubectl -n learn-20 get deploy                   # kustomize-guestbook-ui is still here
kubectl -n argocd get app kust-guestbook -o jsonpath='{.status.sync.status} | {.status.operationState.message}{"\n"}'
```

```text
application.argoproj.io/kust-guestbook patched
NAME                     READY   UP-TO-DATE   AVAILABLE   AGE
guestbook-ui             1/1     1            1           4m4s
helm-guestbook           3/3     3            3           95s
k2-guestbook-ui          1/1     1            1           60s
kustomize-guestbook-ui   1/1     1            1           71s
OutOfSync | successfully synced (all tasks run)
```

The gotcha: a policy change does not create a new operation — this revision with this `source` is already synced. Remove the leftovers with a manual operation with `prune`:

```bash
kubectl -n argocd patch app kust-guestbook --type=merge -p '{"operation":{"sync":{"prune":true}}}'
sleep 6
kubectl -n learn-20 get deploy,svc
kubectl -n argocd get app kust-guestbook --no-headers
```

```text
application.argoproj.io/kust-guestbook patched
NAME                              READY   UP-TO-DATE   AVAILABLE   AGE
deployment.apps/guestbook-ui      1/1     1            1           4m14s
deployment.apps/helm-guestbook    3/3     3            3           105s
deployment.apps/k2-guestbook-ui   1/1     1            1           70s

NAME                      TYPE        CLUSTER-IP      EXTERNAL-IP   PORT(S)   AGE
service/guestbook-ui      ClusterIP   10.96.152.102   <none>        80/TCP    2m17s
service/helm-guestbook    ClusterIP   10.96.206.39    <none>        80/TCP    105s
service/k2-guestbook-ui   ClusterIP   10.96.66.111    <none>        80/TCP    70s
kust-guestbook   Synced   Healthy
```

## Part 5. Errors: no directory, no namespace

```bash
cat > broken.yaml <<'EOF'
apiVersion: argoproj.io/v1alpha1
kind: Application
metadata: {name: broken, namespace: argocd}
spec:
  project: default
  source:
    repoURL: https://github.com/argoproj/argocd-example-apps.git
    targetRevision: HEAD
    path: no-such-dir
  destination: {server: https://kubernetes.default.svc, namespace: learn-20b}
  syncPolicy:
    automated: {}
EOF
kubectl apply -f broken.yaml
sleep 10
kubectl -n argocd get app broken
kubectl -n argocd get app broken -o jsonpath='{range .status.conditions[*]}{.type}: {.message}{"\n"}{end}'
```

```text
application.argoproj.io/broken created
NAME     SYNC STATUS   HEALTH STATUS
broken   Unknown       Healthy
ComparisonError: Failed to load target state: failed to generate manifest for source 1 of 1: rpc error: code = Unknown desc = no-such-dir: app path does not exist
```

`Unknown` means Argo CD could not build the desired state, so there is nothing to compare with. Fix the path; the `learn-20b` namespace still does not exist, and `CreateNamespace` is not set:

```bash
kubectl -n argocd patch app broken --type=merge -p '{"spec":{"source":{"path":"guestbook"}}}'
sleep 12
kubectl -n argocd get app broken -o jsonpath='{.status.operationState.phase} | {.status.operationState.message}{"\n"}'
kubectl -n argocd get app broken -o jsonpath='{.status.operationState.operation.retry}{"\n"}'
kubectl create namespace learn-20b
sleep 40
kubectl -n argocd get app broken
kubectl -n learn-20b get deploy
```

```text
application.argoproj.io/broken patched
Running | one or more objects failed to apply, reason: namespaces "learn-20b" not found. Retrying attempt #2 at 2026-12-19T18:56:03Z.
{"limit":5}
namespace/learn-20b created
NAME     SYNC STATUS   HEALTH STATUS
broken   Synced        Healthy
NAME           READY   UP-TO-DATE   AVAILABLE   AGE
guestbook-ui   1/1     1            1           21s
```

In Argo CD v3.6.7 the automatic operation got `retry.limit: 5` (it is not in `spec.syncPolicy`) and was retried with pauses; the next attempt after the namespace was created succeeded. The manual operation from part 1 was not retried like that.

## Part 6. Deleting an Application

```bash
kubectl -n argocd delete app helm-guestbook      # no finalizer
sleep 5
kubectl -n learn-20 get deploy                   # helm-guestbook is still running
kubectl -n argocd patch app guestbook --type=merge -p '{"metadata":{"finalizers":["resources-finalizer.argocd.argoproj.io"]}}'
kubectl -n argocd delete app guestbook           # with the finalizer: cascade
kubectl -n learn-20 get deploy,svc
kubectl -n argocd get app
```

```text
application.argoproj.io "helm-guestbook" deleted from argocd namespace
NAME              READY   UP-TO-DATE   AVAILABLE   AGE
guestbook-ui      1/1     1            1           5m50s
helm-guestbook    3/3     3            3           3m21s
k2-guestbook-ui   1/1     1            1           2m46s
Warning: metadata.finalizers: "resources-finalizer.argocd.argoproj.io": prefer a domain-qualified finalizer name including a path (/) to avoid accidental conflicts with other finalizer writers
application.argoproj.io/guestbook patched
application.argoproj.io "guestbook" deleted from argocd namespace
NAME                              READY   UP-TO-DATE   AVAILABLE   AGE
deployment.apps/helm-guestbook    3/3     3            3           3m24s
deployment.apps/k2-guestbook-ui   1/1     1            1           2m49s

NAME                      TYPE        CLUSTER-IP     EXTERNAL-IP   PORT(S)   AGE
service/helm-guestbook    ClusterIP   10.96.206.39   <none>        80/TCP    3m24s
service/k2-guestbook-ui   ClusterIP   10.96.66.111   <none>        80/TCP    2m49s
NAME             SYNC STATUS   HEALTH STATUS
broken           Synced        Healthy
kust-guestbook   Synced        Healthy
```

**Check:** without the finalizer the `helm-guestbook` resources became orphans and keep running; with the finalizer `guestbook-ui` was deleted together with the application.

## Part 7. The argocd CLI in core mode

`--core` mode talks to the Kubernetes API directly, without logging in to `argocd-server`. It takes the namespace from the current kubectl context, so we switch it to `argocd` (and switch back at the end).

Installing the CLI (one of the two commands):

```bash
# Linux / WSL
curl -sSL -o argocd https://github.com/argoproj/argo-cd/releases/download/v3.6.7/argocd-linux-amd64 && chmod +x argocd && sudo mv argocd /usr/local/bin/
# Git Bash on Windows
mkdir -p ~/bin && curl -sSL -o ~/bin/argocd.exe https://github.com/argoproj/argo-cd/releases/download/v3.6.7/argocd-windows-amd64.exe
```

```bash
argocd version --client --short
kubectl config set-context --current --namespace=argocd
argocd app list --core
argocd app get kust-guestbook --core
```

```text
argocd: v3.6.7+803c55c
Context "kind-learn" modified.
NAME                   CLUSTER                         NAMESPACE  PROJECT  STATUS  HEALTH   SYNCPOLICY  CONDITIONS  REPO                                                 PATH                 TARGET
argocd/broken          https://kubernetes.default.svc  learn-20b  default  Synced  Healthy  Auto        <none>      https://github.com/argoproj/argocd-example-apps.git  guestbook            HEAD
argocd/kust-guestbook  https://kubernetes.default.svc  learn-20   default  Synced  Healthy  Auto-Prune  <none>      https://github.com/argoproj/argocd-example-apps.git  kustomize-guestbook  HEAD
Name:               argocd/kust-guestbook
...
Source:
- Repo:             https://github.com/argoproj/argocd-example-apps.git
  Target:           HEAD
  Path:             kustomize-guestbook
  Name Prefix:      k2-
Sync Policy:        Automated (Prune)
Sync Status:        Synced to HEAD (8088f4c)
Health Status:      Healthy

GROUP  KIND        NAMESPACE  NAME                    STATUS     HEALTH   HOOK  MESSAGE
apps   Deployment  learn-20   kustomize-guestbook-ui  Succeeded  Pruned         pruned
       Service     learn-20   k2-guestbook-ui         Synced     Healthy
apps   Deployment  learn-20   k2-guestbook-ui         Synced     Healthy
```

Unlike a manual write to `operation`, `argocd app sync` takes `syncOptions` from the policy. A copy of the first application with the `learn-20c` namespace, which does not exist:

```bash
sed -e 's/name: guestbook, namespace: argocd/name: cli-guestbook, namespace: argocd/' \
    -e 's/namespace: learn-20}/namespace: learn-20c}/' app.yaml > cli-app.yaml
kubectl apply -f cli-app.yaml
sleep 8
argocd app sync cli-guestbook --core | tail -5
```

```text
application.argoproj.io/cli-guestbook created

GROUP  KIND        NAMESPACE  NAME          STATUS   HEALTH   HOOK  MESSAGE
       Namespace              learn-20c     Running  Synced         namespace/learn-20c created
       Service     learn-20c  guestbook-ui  Synced   Healthy        service/guestbook-ui created
apps   Deployment  learn-20c  guestbook-ui  Synced   Healthy        deployment.apps/guestbook-ui created
```

Drift shows up as a diff (exit code 1 means there are differences), and every sync lands in the history:

```bash
kubectl -n learn-20c scale deploy guestbook-ui --replicas=2
sleep 5
argocd app diff cli-guestbook --core; echo "exit=$?"
argocd app sync cli-guestbook --core > /dev/null
kubectl -n learn-20c get deploy guestbook-ui --no-headers
argocd app history cli-guestbook --core
```

```text
deployment.apps/guestbook-ui scaled

===== apps/Deployment learn-20c/guestbook-ui ======
106c106
<   replicas: 2
---
>   replicas: 1
exit=1
guestbook-ui   1/1   1     1     29s
SOURCE  https://github.com/argoproj/argocd-example-apps.git
ID      DATE                           REVISION
0       2026-12-19 22:57:30 +0400 +04  HEAD (8088f4c)
1       2026-12-19 22:57:57 +0400 +04  HEAD (8088f4c)
```

## Cleaning up

Delete the applications before Argo CD: without the controller nobody removes the finalizer from an application. The install manifest removes both the CRDs and the ClusterRoles.

```bash
kubectl -n argocd delete app --all
kubectl delete namespace learn-20 learn-20b learn-20c
kubectl delete -n argocd -f https://raw.githubusercontent.com/argoproj/argo-cd/v3.6.7/manifests/install.yaml | tail -1
kubectl delete namespace argocd
kubectl config set-context --current --namespace=   # back to the default namespace
cd ~ && rm -rf /tmp/k8s20
kubectl get crd                                      # expect: No resources found
```

```text
application.argoproj.io "broken" deleted from argocd namespace
application.argoproj.io "cli-guestbook" deleted from argocd namespace
application.argoproj.io "kust-guestbook" deleted from argocd namespace
namespace "learn-20" deleted
namespace "learn-20b" deleted
namespace "learn-20c" deleted
networkpolicy.networking.k8s.io "argocd-server-network-policy" deleted from argocd namespace
namespace "argocd" deleted
Context "kind-learn" modified.
No resources found
```

If you installed the CLI, remove it: `sudo rm /usr/local/bin/argocd` (Linux) or `rm ~/bin/argocd.exe` (Git Bash).

## Related materials

- [Basic theory](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Kustomize and Helm by hand: [module 14 practicum](../14-kustomize/practice.en.md), [module 13 practicum](../13-helm/practice.en.md)
- Previous practicum: [CRDs and operators](../19-crd-and-operators/practice.en.md)
