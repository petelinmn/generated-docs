---
title: "Practicum: security"
lang: en
track: kubernetes
kind: module
doc: practice
slug: 17-security
part: 3
tags: [kubernetes, networkpolicy, security-context, pod-security-admission, validating-admission-policy, practice]
versions: "kind v0.30 (kindnet), Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Practicum: security

🌐 [Русский](practice.ru.md) · **English**

Here all the module's commands go in a row: from an empty terminal to cleaning up. The theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in the [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, you don't need to type them. The output is trimmed; pod UIDs and ReplicaSet hashes will differ for you.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, the kind cluster `learn` from the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md). The kind network plugin (kindnet) enforces NetworkPolicy. Commands with paths inside a container start with `MSYS_NO_PATHCONV=1`.

```bash
kubectl config use-context kind-learn        # work with the learn cluster, not another one
kubectl create namespace learn-17            # server and clients
kubectl create namespace learn-17-other      # a client from another namespace
kubectl label ns learn-17-other team=other
mkdir -p /tmp/k8s17 && cd /tmp/k8s17         # all manifests below go here
```

```text
Switched to context "kind-learn".
namespace/learn-17 created
namespace/learn-17-other created
namespace/learn-17-other labeled
```

## Part 1. Server, clients and an access check

```bash
cat > net.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: server, namespace: learn-17, labels: {app: server}}
spec:
  containers: [{name: c, image: nginx:1.29}]
---
apiVersion: v1
kind: Service
metadata: {name: server, namespace: learn-17}
spec:
  selector: {app: server}
  ports: [{port: 80}]
---
apiVersion: v1
kind: Pod
metadata: {name: client-ok, namespace: learn-17, labels: {role: frontend}}
spec:
  containers: [{name: c, image: busybox:1.37, command: ["sleep", "3600"]}]
---
apiVersion: v1
kind: Pod
metadata: {name: client-bad, namespace: learn-17, labels: {role: other}}
spec:
  containers: [{name: c, image: busybox:1.37, command: ["sleep", "3600"]}]
---
apiVersion: v1
kind: Pod
metadata: {name: outsider, namespace: learn-17-other, labels: {role: frontend}}
spec:
  containers: [{name: c, image: busybox:1.37, command: ["sleep", "3600"]}]
EOF
kubectl apply -f net.yaml
kubectl -n learn-17 wait --for=condition=Ready pod --all --timeout=90s
kubectl -n learn-17-other wait --for=condition=Ready pod/outsider --timeout=90s
```

The check functions live only in this terminal: `wget` with a 3-second timeout to the `server` Service.

```bash
check() {  # usage: check <namespace> <pod>
  if kubectl -n "$1" exec "$2" -- wget -q -T 3 -O /dev/null http://server.learn-17.svc 2>/dev/null
  then echo "$2 -> OK"; else echo "$2 -> BLOCKED"; fi
}
checkall() { check learn-17 client-ok; check learn-17 client-bad; check learn-17-other outsider; }
checkall
```

```text
client-ok -> OK
client-bad -> OK
outsider -> OK
```

**Check:** without policies the network is open to everyone.

## Part 2. default deny and an allowing policy

```bash
cat > deny.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: default-deny-ingress}
spec:
  podSelector: {}
  policyTypes: [Ingress]
EOF
kubectl -n learn-17 apply -f deny.yaml
sleep 3
checkall
```

```text
networkpolicy.networking.k8s.io/default-deny-ingress created
client-ok -> BLOCKED
client-bad -> BLOCKED
outsider -> BLOCKED
```

```bash
cat > allow.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: allow-frontend}
spec:
  podSelector: {matchLabels: {app: server}}
  policyTypes: [Ingress]
  ingress:
  - from:
    - podSelector: {matchLabels: {role: frontend}}
    ports: [{protocol: TCP, port: 80}]
EOF
kubectl -n learn-17 apply -f allow.yaml
sleep 3
checkall
kubectl -n learn-17 delete networkpolicy allow-frontend
```

```text
networkpolicy.networking.k8s.io/allow-frontend created
client-ok -> OK
client-bad -> BLOCKED
outsider -> BLOCKED
networkpolicy.networking.k8s.io "allow-frontend" deleted from learn-17 namespace
```

**Check:** policies add up: `default-deny` stayed, but `allow-frontend` opened the way for `role=frontend` from its own namespace.

## Part 3. "AND" versus "OR" in from

One element with two selectors:

```bash
cat > and.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: from-and}
spec:
  podSelector: {matchLabels: {app: server}}
  policyTypes: [Ingress]
  ingress:
  - from:
    - namespaceSelector: {matchLabels: {team: other}}
      podSelector: {matchLabels: {role: frontend}}
EOF
kubectl -n learn-17 apply -f and.yaml
sleep 3
echo "== AND"; checkall
kubectl -n learn-17 delete networkpolicy from-and
```

```text
networkpolicy.networking.k8s.io/from-and created
== AND
client-ok -> BLOCKED
client-bad -> BLOCKED
outsider -> OK
networkpolicy.networking.k8s.io "from-and" deleted from learn-17 namespace
```

Two elements (an extra `-` before `podSelector`):

```bash
cat > or.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: from-or}
spec:
  podSelector: {matchLabels: {app: server}}
  policyTypes: [Ingress]
  ingress:
  - from:
    - namespaceSelector: {matchLabels: {team: other}}
    - podSelector: {matchLabels: {role: frontend}}
EOF
kubectl -n learn-17 apply -f or.yaml
sleep 3
echo "== OR"; checkall
```

```text
networkpolicy.networking.k8s.io/from-or created
== OR
client-ok -> OK
client-bad -> BLOCKED
outsider -> OK
```

**Check:** with "AND" only `outsider` got through (both conditions), with "OR" `client-ok` did too.

## Part 4. Egress and DNS

```bash
cat > egress-deny.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: client-egress}
spec:
  podSelector: {matchLabels: {role: frontend}}
  policyTypes: [Egress]
EOF
kubectl -n learn-17 apply -f egress-deny.yaml
sleep 3
check learn-17 client-ok
kubectl -n learn-17 exec client-ok -- nslookup server.learn-17.svc.cluster.local
```

```text
networkpolicy.networking.k8s.io/client-egress created
client-ok -> BLOCKED
;; connection timed out; no servers could be reached

command terminated with exit code 1
```

All outgoing traffic is closed, DNS included. Allow CoreDNS and the server (the same policy, a new version):

```bash
cat > egress-allow.yaml <<'EOF'
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata: {name: client-egress}
spec:
  podSelector: {matchLabels: {role: frontend}}
  policyTypes: [Egress]
  egress:
  - to:
    - namespaceSelector: {matchLabels: {kubernetes.io/metadata.name: kube-system}}
      podSelector: {matchLabels: {k8s-app: kube-dns}}
    ports: [{protocol: UDP, port: 53}, {protocol: TCP, port: 53}]
  - to:
    - podSelector: {matchLabels: {app: server}}
    ports: [{protocol: TCP, port: 80}]
EOF
kubectl -n learn-17 apply -f egress-allow.yaml
sleep 3
check learn-17 client-ok
kubectl -n learn-17 delete networkpolicy --all   # back to an open network
```

```text
networkpolicy.networking.k8s.io/client-egress configured
client-ok -> OK
networkpolicy.networking.k8s.io "client-egress" deleted from learn-17 namespace
networkpolicy.networking.k8s.io "default-deny-ingress" deleted from learn-17 namespace
networkpolicy.networking.k8s.io "from-or" deleted from learn-17 namespace
```

## Part 5. securityContext

A container by default:

```bash
MSYS_NO_PATHCONV=1 kubectl -n learn-17 exec client-ok -- sh -c 'id; grep -E "CapEff|Seccomp:" /proc/1/status; touch /x && echo rootfs-writable'
MSYS_NO_PATHCONV=1 kubectl -n learn-17 exec client-ok -- ls /var/run/secrets/kubernetes.io/serviceaccount
```

```text
uid=0(root) gid=0(root) groups=0(root),10(wheel)
CapEff:	00000000a80425fb
Seccomp:	2
rootfs-writable
ca.crt
namespace
token
```

A hardened pod (and without a ServiceAccount token):

```bash
cat > secure.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: secure}
spec:
  automountServiceAccountToken: false
  securityContext:
    runAsNonRoot: true
    runAsUser: 10001
    runAsGroup: 10001
    fsGroup: 10001
    seccompProfile: {type: RuntimeDefault}
  containers:
  - name: c
    image: busybox:1.37
    command: ["sleep","3600"]
    securityContext:
      allowPrivilegeEscalation: false
      readOnlyRootFilesystem: true
      capabilities: {drop: [ALL]}
    volumeMounts: [{name: tmp, mountPath: /tmp}]
  volumes: [{name: tmp, emptyDir: {}}]
EOF
kubectl -n learn-17 apply -f secure.yaml
kubectl -n learn-17 wait --for=condition=Ready pod/secure --timeout=60s
kubectl -n learn-17 exec secure -- id
MSYS_NO_PATHCONV=1 kubectl -n learn-17 exec secure -- sh -c 'touch /x; touch /tmp/ok && echo tmp-writable'
MSYS_NO_PATHCONV=1 kubectl -n learn-17 exec secure -- sh -c 'grep -E "CapEff|NoNewPrivs|Seccomp:" /proc/1/status'
MSYS_NO_PATHCONV=1 kubectl -n learn-17 exec secure -- ls /var/run/secrets/kubernetes.io/serviceaccount
```

```text
pod/secure created
pod/secure condition met
uid=10001 gid=10001 groups=10001
touch: /x: Read-only file system
tmp-writable
CapEff:	0000000000000000
NoNewPrivs:	1
Seccomp:	2
ls: /var/run/secrets/kubernetes.io/serviceaccount: No such file or directory
command terminated with exit code 1
```

`runAsNonRoot` for an image that runs as root, and swapping capabilities:

```bash
cat > nonroot.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: nonroot-fail}
spec:
  containers:
  - name: c
    image: nginx:1.29
    securityContext: {runAsNonRoot: true}
EOF
cat > caps.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: capsdemo}
spec:
  containers:
  - name: c
    image: busybox:1.37
    command: ["sleep","3600"]
    securityContext:
      capabilities: {drop: [NET_RAW], add: [NET_ADMIN]}
EOF
kubectl -n learn-17 apply -f nonroot.yaml -f caps.yaml
kubectl -n learn-17 wait --for=condition=Ready pod/capsdemo --timeout=60s
kubectl -n learn-17 get pod nonroot-fail
kubectl -n learn-17 describe pod nonroot-fail | grep 'Error:'
MSYS_NO_PATHCONV=1 kubectl -n learn-17 exec capsdemo -- sh -c 'grep CapEff /proc/1/status; ping -c1 -W1 127.0.0.1'
kubectl -n learn-17 exec client-ok -- ping -c1 -W1 127.0.0.1 | head -2
```

```text
pod/nonroot-fail created
pod/capsdemo created
pod/capsdemo condition met
NAME           READY   STATUS                       RESTARTS   AGE
nonroot-fail   0/1     CreateContainerConfigError   0          2s
  Warning  Failed     1s (x2 over 2s)  kubelet            Error: container has runAsNonRoot and image will run as root (pod: "nonroot-fail_learn-17(e67b0889-...)", container: c)
CapEff:	00000000a80415fb
PING 127.0.0.1 (127.0.0.1): 56 data bytes
ping: permission denied (are you root?)
command terminated with exit code 1
PING 127.0.0.1 (127.0.0.1): 56 data bytes
64 bytes from 127.0.0.1: seq=0 ttl=64 time=0.040 ms
```

**Check:** `secure` has zero capabilities and a read-only root; without `NET_RAW` `ping` does not work, and `NET_ADMIN` added a bit to `CapEff`.

## Part 6. Pod Security Admission

```bash
kubectl create namespace learn-17-psa
kubectl label ns learn-17-psa \
  pod-security.kubernetes.io/enforce=baseline \
  pod-security.kubernetes.io/warn=restricted \
  pod-security.kubernetes.io/audit=restricted
kubectl -n learn-17-psa run priv --image=nginx:1.29 \
  --overrides='{"spec":{"containers":[{"name":"priv","image":"nginx:1.29","securityContext":{"privileged":true}}]}}'
kubectl -n learn-17-psa run hostnet --image=nginx:1.29 --overrides='{"spec":{"hostNetwork":true}}'
kubectl -n learn-17-psa apply -f caps.yaml       # NET_ADMIN is not allowed by baseline
kubectl -n learn-17-psa run plain --image=nginx:1.29
kubectl -n learn-17-psa apply -f secure.yaml     # meets restricted: no warning
```

```text
namespace/learn-17-psa created
namespace/learn-17-psa labeled
Error from server (Forbidden): pods "priv" is forbidden: violates PodSecurity "baseline:latest": privileged (container "priv" must not set securityContext.privileged=true)
Error from server (Forbidden): pods "hostnet" is forbidden: violates PodSecurity "baseline:latest": host namespaces (hostNetwork=true)
Error from server (Forbidden): error when creating "caps.yaml": pods "capsdemo" is forbidden: violates PodSecurity "baseline:latest": non-default capabilities (container "c" must not include "NET_ADMIN" in securityContext.capabilities.add)
Warning: would violate PodSecurity "restricted:latest": allowPrivilegeEscalation != false (container "plain" must set securityContext.allowPrivilegeEscalation=false), unrestricted capabilities (container "plain" must set securityContext.capabilities.drop=["ALL"]), runAsNonRoot != true (pod or container "plain" must set securityContext.runAsNonRoot=true), seccompProfile (pod or container "plain" must set securityContext.seccompProfile.type to "RuntimeDefault" or "Localhost")
pod/plain created
pod/secure created
```

A Deployment and tightening `enforce` to `restricted`:

```bash
kubectl -n learn-17-psa create deployment dep --image=nginx:1.29
kubectl -n learn-17-psa rollout status deploy/dep --timeout=60s
kubectl label ns learn-17-psa pod-security.kubernetes.io/enforce=restricted --overwrite
kubectl -n learn-17-psa rollout restart deploy/dep
sleep 5
kubectl -n learn-17-psa get rs
kubectl -n learn-17-psa get events --field-selector reason=FailedCreate -o custom-columns=MSG:.message | head -2 | cut -c1-160
kubectl -n learn-17-psa get deploy dep -o jsonpath='{range .status.conditions[*]}{.type}={.status} {end}{"\n"}'
```

```text
Warning: would violate PodSecurity "restricted:latest": allowPrivilegeEscalation != false (container "nginx" ...)
deployment.apps/dep created
deployment "dep" successfully rolled out
Warning: existing pods in namespace "learn-17-psa" violate the new PodSecurity enforce level "restricted:latest"
Warning: dep-78f6c69b9c-vzj8f (and 1 other pod): allowPrivilegeEscalation != false, unrestricted capabilities, runAsNonRoot != true, seccompProfile
namespace/learn-17-psa labeled
Warning: would violate PodSecurity "restricted:latest": ...
deployment.apps/dep restarted
NAME             DESIRED   CURRENT   READY   AGE
dep-69cf96f7fb   1         0         0       6s
dep-78f6c69b9c   1         1         1       22s
MSG
Error creating: pods "dep-69cf96f7fb-6bhng" is forbidden: violates PodSecurity "restricted:latest": allowPrivilegeEscalation != false (container "nginx" must se
Available=True Progressing=True ReplicaFailure=True
```

Check a tightening in advance without changing anything:

```bash
kubectl label --dry-run=server --overwrite ns learn-17 pod-security.kubernetes.io/enforce=restricted
kubectl get ns learn-17 --show-labels           # the label was not set
```

```text
Warning: existing pods in namespace "learn-17" violate the new PodSecurity enforce level "restricted:latest"
Warning: capsdemo (and 3 other pods): allowPrivilegeEscalation != false, unrestricted capabilities, runAsNonRoot != true, seccompProfile
Warning: nonroot-fail: allowPrivilegeEscalation != false, unrestricted capabilities, seccompProfile
namespace/learn-17 labeled (server dry run)
NAME       STATUS   AGE     LABELS
learn-17   Active   2m16s   kubernetes.io/metadata.name=learn-17
```

**Check:** `enforce` rejects pods, not controllers: the Deployment and the new ReplicaSet were created, but the ReplicaSet has no pods (`ReplicaFailure=True`).

## Part 7. ValidatingAdmissionPolicy

The policy and the binding are cluster-level objects; the binding limits the effect to the `learn-17` namespace.

```bash
cat > vap.yaml <<'EOF'
apiVersion: admissionregistration.k8s.io/v1
kind: ValidatingAdmissionPolicy
metadata: {name: no-latest-17}
spec:
  failurePolicy: Fail
  matchConstraints:
    resourceRules:
    - apiGroups: [""]
      apiVersions: ["v1"]
      operations: ["CREATE","UPDATE"]
      resources: ["pods"]
  validations:
  - expression: "object.spec.containers.all(c, !c.image.endsWith(':latest'))"
    message: "image tag :latest is not allowed"
---
apiVersion: admissionregistration.k8s.io/v1
kind: ValidatingAdmissionPolicyBinding
metadata: {name: no-latest-17}
spec:
  policyName: no-latest-17
  validationActions: [Deny]
  matchResources:
    namespaceSelector: {matchLabels: {kubernetes.io/metadata.name: learn-17}}
EOF
kubectl apply -f vap.yaml
sleep 3
kubectl -n learn-17 run lat --image=nginx:latest          # expect: denied
kubectl -n learn-17 run notlat --image=nginx:1.29
kubectl -n learn-17-other run lat --image=nginx:latest    # another namespace: allowed
```

```text
validatingadmissionpolicy.admissionregistration.k8s.io/no-latest-17 created
validatingadmissionpolicybinding.admissionregistration.k8s.io/no-latest-17 created
The pods "lat" is invalid: : ValidatingAdmissionPolicy 'no-latest-17' with binding 'no-latest-17' denied request: image tag :latest is not allowed
pod/notlat created
pod/lat created
```

## Cleaning up

```bash
kubectl delete -f vap.yaml                       # cluster-scoped: remove explicitly
kubectl delete namespace learn-17 learn-17-other learn-17-psa
cd ~ && rm -rf /tmp/k8s17
kubectl get ns | grep learn-17                   # expect: nothing
kubectl get validatingadmissionpolicy            # expect: No resources found
```

```text
validatingadmissionpolicy.admissionregistration.k8s.io "no-latest-17" deleted
validatingadmissionpolicybinding.admissionregistration.k8s.io "no-latest-17" deleted
namespace "learn-17" deleted
namespace "learn-17-other" deleted
namespace "learn-17-psa" deleted
No resources found
```

## Related materials

- [Basic theory](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Previous practicum: [logs, events and metrics](../16-observability/practice.en.md)
