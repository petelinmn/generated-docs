---
title: "Practicum: a local cluster and kubectl"
lang: en
track: kubernetes
kind: module
doc: practice
slug: 03-local-cluster-and-kubectl
part: 1
tags: [kubernetes, kind, kubectl, kubeconfig, namespace, manifest, practice]
versions: "kind v0.34 (node image kindest/node:v1.37.0), kubectl 1.36.1, Kubernetes 1.37.0"
status: draft
updated: 2026-12-17
---

# Practicum: a local cluster and kubectl

🌐 [Русский](practice.ru.md) · **English**

All commands of the module are here, in order, from an empty terminal to cleaning up. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in [exercises](exercises.en.md).

> How to read: run the blocks from top to bottom in one terminal. Lines after `#` are comments, do not type them. Output is trimmed; addresses and ages will differ on your machine.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash. Open it in the repository root. You need a running Docker Desktop, `kubectl` and `kind` (`kind` is for creating and deleting clusters, the rest works without it).

```bash
docker version --format 'client {{.Client.Version}} server {{.Server.Version}}'
kubectl version --client
kind version
```

A working folder for the files of the experiments (all manifests below are created in it) and the image `hello:multi` from [module 01](../01-containers/overview.en.md): without it the pod has nothing to run. If the image is already built, the build finishes at once.

```bash
docker build -t hello:multi tracks/kubernetes/modules/01-containers/code/examples/01-hello
mkdir -p /tmp/k8s03 && cd /tmp/k8s03     # all files below go here
```

## Part 1. The kind cluster

```bash
kind get clusters                    # expect the line: learn
docker ps --filter name=learn-control-plane --format '{{.Names}}'   # a node is a Docker container
```

If the `learn` cluster does not exist, create it (a few minutes the first time: the node image is downloaded). The command itself switches the current kubectl context to the new cluster:

```bash
kind create cluster --name learn     # skip it if `kind get clusters` already listed learn
kubectl get nodes -o wide
```

```text
NAME                  STATUS   ROLES           AGE   VERSION   INTERNAL-IP   OS-IMAGE                       CONTAINER-RUNTIME
learn-control-plane   Ready    control-plane   22s   v1.37.0   172.18.0.9    Debian GNU/Linux 13 (trixie)   containerd://2.3.4
```

**Check:** the node `learn-control-plane` is `Ready`. Listing and deleting clusters are at the end of the practicum, in the cleaning-up section.

## Part 2. kubeconfig and contexts

```bash
kubectl config get-contexts          # * marks the current one
kubectl config current-context       # expect: kind-learn
kubectl --context kind-learn get nodes   # run one command in a context without switching to it
```

```text
CURRENT   NAME             CLUSTER          AUTHINFO         NAMESPACE
          docker-desktop   docker-desktop   docker-desktop
*         kind-learn       kind-learn       kind-learn
```

> ⚠️ The current context is switched with `kubectl config use-context <name>`. Before a dangerous command (`delete`, `apply`), check `kubectl config current-context`.

```bash
kubectl config use-context kind-learn    # make sure the next parts run in kind-learn
```

## Part 3. Namespace

```bash
kubectl create namespace learn-03
kubectl -n learn-03 get pods             # -n picks the namespace for one command
```

```text
No resources found in learn-03 namespace.
```

To avoid typing `-n` every time, the default namespace can be stored in the context and restored afterwards:

```bash
kubectl config set-context kind-learn --namespace=learn-03
kubectl get pods                         # now means: kubectl -n learn-03 get pods
kubectl config set-context kind-learn --namespace=    # back to the default
```

## Part 4. The first manifest

Create the file `pod.yaml`: the description of a pod that runs the image `hello:multi`.

```bash
cat > pod.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata:
  name: hello
  labels:
    app: hello
spec:
  containers:
    - name: app
      image: hello:multi
      imagePullPolicy: IfNotPresent
      ports:
        - containerPort: 8080
EOF
```

Apply the manifest. The cluster does not know the local image, so the pod will not start: the kubelet goes for the image to Docker Hub. Wait about 15 seconds and look at the reason.

```bash
kubectl -n learn-03 apply -f pod.yaml
kubectl -n learn-03 get pod hello                  # repeat after ~15 s
kubectl -n learn-03 describe pod hello | tail -4   # the events at the end
```

```text
pod/hello created
NAME    READY   STATUS         RESTARTS   AGE
hello   0/1     ErrImagePull   0          12s
 ...
 Warning  Failed  kubelet  Failed to pull image "hello:multi": failed to resolve reference "docker.io/library/hello:multi": pull access denied, repository does not exist or may require authorization
```

Load the image into the node and re-create the pod:

```bash
kind load docker-image hello:multi --name learn
kubectl -n learn-03 delete pod hello --now
kubectl -n learn-03 apply -f pod.yaml
kubectl -n learn-03 wait --for=condition=Ready pod/hello --timeout=60s
```

```text
pod "hello" deleted
pod/hello created
pod/hello condition met
```

## Part 5. Basic commands on this pod

```bash
kubectl -n learn-03 logs hello                       # stdout of the container
kubectl -n learn-03 get pod hello -o wide            # IP and node
kubectl -n learn-03 port-forward pod/hello 18090:8080 > /dev/null &   # forward a port in the background
PF=$!
sleep 2
curl -s localhost:18090                              # the pod answers on your machine
kill $PF
```

```text
listening on :8080
NAME    READY   STATUS    IP            NODE
hello   1/1     Running   10.244.0.18   learn-control-plane
Hello from hello
```

The image is built on `scratch`: it has no `sh`, so `exec` fails just like `docker exec` in [module 01](../01-containers/expert.en.md#gotcha-a-scratch-image-has-no-shell):

```bash
kubectl -n learn-03 exec hello -- sh
```

```text
error: Internal error occurred: ... OCI runtime exec failed: exec failed: unable to start container process: exec: "sh": executable file not found in $PATH
```

Labels and selectors:

```bash
kubectl -n learn-03 label pod hello tier=backend
kubectl -n learn-03 get pods -l app=hello,tier=backend --show-labels
kubectl -n learn-03 get pods -l 'tier in (frontend)'     # no match
```

```text
NAME    READY   STATUS    RESTARTS   AGE   LABELS
hello   1/1     Running   0          1s    app=hello,tier=backend
No resources found in learn-03 namespace.
```

## Part 6. create and apply

`create` creates an object imperatively and fails if it exists; `apply` declaratively brings the object to the manifest and is safe to repeat.

```bash
kubectl -n learn-03 delete pod hello --now
kubectl -n learn-03 create -f pod.yaml     # created
kubectl -n learn-03 create -f pod.yaml     # AlreadyExists
kubectl -n learn-03 apply -f pod.yaml      # a warning: no last-applied annotation, then configured
kubectl -n learn-03 apply -f pod.yaml      # unchanged
```

```text
pod/hello created
Error from server (AlreadyExists): error when creating "pod.yaml": pods "hello" already exists
Warning: resource pods/hello is missing the kubectl.kubernetes.io/last-applied-configuration annotation which is required by kubectl apply. ...
pod/hello configured
pod/hello unchanged
```

## Part 7. diff and dry-run

Change the port in a copy of the manifest and look at the difference without applying it. The server rejects the change because most fields of a running pod cannot be changed:

```bash
sed 's/8080/8081/' pod.yaml > pod2.yaml
kubectl -n learn-03 diff -f pod2.yaml
kubectl create deployment demo --image=nginx:1.29 --dry-run=client -o yaml   # prints a manifest, creates nothing
```

```text
The Pod "hello" is invalid: spec: Forbidden: pod updates may not change fields other than `spec.containers[*].image`, ...
@@ -104,7 +104,7 @@
-     "ContainerPort": 8080,
+     "ContainerPort": 8081,
apiVersion: apps/v1
kind: Deployment
...
```

## Part 8. explain and output formats

Create a Deployment `demo` of two pods and print data in different ways:

```bash
kubectl -n learn-03 create deployment demo --image=nginx:1.29 --replicas=2
kubectl -n learn-03 rollout status deploy/demo
kubectl explain deployment.spec.strategy.rollingUpdate | head -12      # field reference from the API schema
kubectl -n learn-03 get pods -o jsonpath='{range .items[*]}{.metadata.name}{"\t"}{.status.podIP}{"\n"}{end}'
kubectl -n learn-03 get pods -o custom-columns=NAME:.metadata.name,IMAGE:.spec.containers[0].image,NODE:.spec.nodeName
kubectl get ns learn-03 -o go-template='{{.metadata.name}}{{"\n"}}'
```

```text
GROUP:      apps
KIND:       Deployment
VERSION:    v1

FIELD: rollingUpdate <RollingUpdateDeployment>
...
demo-5c7d8c66b4-4mk2x   10.244.0.5
demo-5c7d8c66b4-xz9qt   10.244.0.7
NAME                    IMAGE        NODE
demo-5c7d8c66b4-4mk2x   nginx:1.29   learn-control-plane
demo-5c7d8c66b4-xz9qt   nginx:1.29   learn-control-plane
learn-03
```

Deleting by selector (everything with the label `app=demo`; the Deployment would re-create pods, so delete the Deployment itself):

```bash
kubectl -n learn-03 delete deployment -l app=demo
kubectl -n learn-03 get pods
```

## Part 9. Several kubeconfig files

Export the kubeconfig of one cluster to a file and merge it with the main one through `KUBECONFIG`. The path separator is `:` in Linux and WSL, `;` in Git Bash on Windows. The command `kind get kubeconfig` needs `kind`.

```bash
kind get kubeconfig --name learn > kc-learn.yaml
# run ONE of the two lines, for your shell:
KUBECONFIG="kc-learn.yaml:$HOME/.kube/config" kubectl config get-contexts -o name     # Linux / WSL: separator ':'
KUBECONFIG="kc-learn.yaml;$USERPROFILE/.kube/config" kubectl config get-contexts -o name   # Git Bash on Windows: separator ';'
```

## Part 10 (optional). A multi-node cluster

A second cluster of three nodes. It needs noticeably more Docker resources; it is deleted at the end of the practicum. The file `kind-multi.yaml`:

```bash
cat > kind-multi.yaml <<'EOF'
kind: Cluster
apiVersion: kind.x-k8s.io/v1alpha4
nodes:
  - role: control-plane
  - role: worker
  - role: worker
EOF
kind create cluster --name learn-multi --config kind-multi.yaml --wait 120s
kubectl --context kind-learn-multi get nodes       # workers may be NotReady for a few seconds
kubectl config use-context kind-learn              # create switched the context: go back
```

```text
NAME                        STATUS   ROLES           AGE   VERSION
learn-multi-control-plane   Ready    control-plane   26s   v1.37.0
learn-multi-worker          Ready    <none>          11s   v1.37.0
learn-multi-worker2         Ready    <none>          11s   v1.37.0
```

## Cleaning up

```bash
kubectl config use-context kind-learn              # deleting a cluster can leave kubectl without a current context
kubectl config current-context                     # must be kind-learn
kubectl delete namespace learn-03                  # removes the pod and everything else in it
kind delete cluster --name learn-multi             # only if you did part 10
cd ~ && rm -rf /tmp/k8s03
```

To delete the main cluster as well: `kind delete cluster --name learn` (other modules of the track use it, so do it only when you are done).

The experiments of the expert theory (kubectl versions, plugins, gotchas) are repeated with the commands in the [expert file](expert.en.md) itself. Next: the [exercises](exercises.en.md) and the [quiz](quiz.en.md).
