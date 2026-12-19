---
title: "Practicum: ConfigMap and Secret"
lang: en
track: kubernetes
kind: module
doc: practice
slug: 07-config-and-secrets
part: 1
tags: [kubernetes, configmap, secret, environment-variables, volume, etcd, practice]
versions: "kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Practicum: ConfigMap and Secret

🌐 [Русский](practice.ru.md) · **English**

All the commands of the module are here in order: from an empty terminal to cleaning up. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, do not type them. Output is trimmed; pod names, dates and timings will differ on your machine.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, the kind cluster `learn` from the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md). Part 7 needs `openssl` (Git Bash and Ubuntu have it).

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl get nodes                       # the node learn-control-plane must be Ready
kubectl create namespace learn-07       # namespace for this module
mkdir -p /tmp/k8s07 && cd /tmp/k8s07    # all files below go here
```

```text
NAME                  STATUS   ROLES           AGE   VERSION
learn-control-plane   Ready    control-plane   47h   v1.34.0
namespace/learn-07 created
```

**Check:** the node is `Ready`, the namespace is created. If `learn-07` is left from a previous run, run "Cleaning up" first.

## Part 1. ConfigMap from values and files

```bash
echo 'server { listen 80; }' > nginx.conf
printf 'GREETING=hello\nLOG_LEVEL=debug\n' > app.env
kubectl -n learn-07 create configmap app-config --from-literal=MODE=prod --from-literal=TIMEOUT=30 --from-file=nginx.conf
kubectl -n learn-07 get cm app-config -o jsonpath='{.data}{"\n"}'    # file name becomes the key
kubectl -n learn-07 create configmap from-env --from-env-file=app.env
kubectl -n learn-07 get cm from-env -o jsonpath='{.data}{"\n"}'      # one key per line of the file
```

```text
configmap/app-config created
{"MODE":"prod","TIMEOUT":"30","nginx.conf":"server { listen 80; }\n"}
configmap/from-env created
{"GREETING":"hello","LOG_LEVEL":"debug"}
```

Two errors that kubectl catches by itself:

```bash
kubectl -n learn-07 create configmap mixed --from-env-file=app.env --from-literal=A=1
kubectl -n learn-07 create configmap badk --from-literal='bad key=1'
```

```text
error: from-env-file cannot be combined with from-file or from-literal
error: "bad key" is not a valid key name for a ConfigMap: a valid config key must consist of alphanumeric characters, '-', '_' or '.' (e.g. 'key.name',  or 'KEY_NAME',  or 'key-name', regex used for validation is '[-._a-zA-Z0-9]+')
```

## Part 2. Secret: base64 is not encryption

```bash
kubectl -n learn-07 create secret generic db --from-literal=username=admin --from-literal=password='S3cr3t!'
kubectl -n learn-07 get secret db -o jsonpath='{.data}{"\n"}'
kubectl -n learn-07 get secret db -o jsonpath='{.data.password}' | base64 -d; echo    # anyone who can read it
kubectl -n learn-07 describe secret db | sed -n '/^Data/,$p'                          # sizes only
```

```text
secret/db created
{"password":"UzNjcjN0IQ==","username":"YWRtaW4="}
S3cr3t!
Data
====
password:  7 bytes
username:  5 bytes
```

In a manifest `stringData` is handier: values in plain text, the API encodes them into `data` itself:

```bash
cat > db2.yaml <<'EOF'
apiVersion: v1
kind: Secret
metadata: {name: db2}
stringData:
  token: plain-text-in-manifest
EOF
kubectl -n learn-07 apply -f db2.yaml
kubectl -n learn-07 get secret db2 -o jsonpath='{.type} {.data.token}{"\n"}'
```

```text
secret/db2 created
Opaque cGxhaW4tdGV4dC1pbi1tYW5pZmVzdA==
```

**Check:** the default type is `Opaque`. Such a manifest must not be kept in Git: the password is in plain text.

## Part 3. Variables and files in a pod

The pod takes values in three ways: `env` + `valueFrom`, `envFrom` and volumes. The third mount is a single key via `subPath`; part 4 needs it.

```bash
cat > app.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: app}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sh", "-c", "sleep 3600"]
      env:
        - name: APP_MODE
          valueFrom: {configMapKeyRef: {name: app-config, key: MODE}}
        - name: DB_PASSWORD
          valueFrom: {secretKeyRef: {name: db, key: password}}
      envFrom:
        - configMapRef: {name: from-env}
      volumeMounts:
        - {name: cfg, mountPath: /etc/cfg}
        - {name: sec, mountPath: /etc/sec, readOnly: true}
        - {name: cfg, mountPath: /etc/mode.txt, subPath: MODE}
  volumes:
    - name: cfg
      configMap: {name: app-config}
    - name: sec
      secret: {secretName: db}
EOF
kubectl -n learn-07 apply -f app.yaml
kubectl -n learn-07 wait --for=condition=Ready pod/app --timeout=60s
kubectl -n learn-07 exec app -- env | grep -E "^(APP_MODE|DB_PASSWORD|LOG_LEVEL|GREETING)="
```

```text
pod/app created
pod/app condition met
GREETING=hello
LOG_LEVEL=debug
APP_MODE=prod
DB_PASSWORD=S3cr3t!
```

Every key of a volume is a file, or rather a link to `..data/<key>`:

```bash
MSYS_NO_PATHCONV=1 kubectl -n learn-07 exec app -- ls -la /etc/cfg
MSYS_NO_PATHCONV=1 kubectl -n learn-07 exec app -- cat /etc/cfg/MODE /etc/sec/password; echo
MSYS_NO_PATHCONV=1 kubectl -n learn-07 exec app -- sh -c 'mount | grep -E " /etc/(cfg|sec) "'
```

```text
drwxrwxrwx    3 root     root          4096 Dec 19 17:00 .
drwxr-xr-x    1 root     root          4096 Dec 19 17:00 ..
drwxr-xr-x    2 root     root          4096 Dec 19 17:00 ..2026_12_19_17_00_05.225658652
lrwxrwxrwx    1 root     root            31 Dec 19 17:00 ..data -> ..2026_12_19_17_00_05.225658652
lrwxrwxrwx    1 root     root            11 Dec 19 17:00 MODE -> ..data/MODE
lrwxrwxrwx    1 root     root            14 Dec 19 17:00 TIMEOUT -> ..data/TIMEOUT
lrwxrwxrwx    1 root     root            17 Dec 19 17:00 nginx.conf -> ..data/nginx.conf
prodS3cr3t!
/dev/sde on /etc/cfg type ext4 (ro,relatime)
tmpfs on /etc/sec type tmpfs (ro,relatime,size=32697496k,noswap)
```

A Secret volume is an in-memory `tmpfs`: the secret is not written to the node disk. But a secret in a variable is visible in the process environment:

```bash
MSYS_NO_PATHCONV=1 kubectl -n learn-07 exec app -- sh -c 'cat /proc/1/environ | tr "\0" "\n" | grep DB_PASSWORD'
```

```text
DB_PASSWORD=S3cr3t!
```

## Part 4. Updating values

Change the ConfigMap and wait until the file in the volume changes (the loop checks every 5 seconds):

```bash
kubectl -n learn-07 patch cm app-config -p '{"data":{"MODE":"dev"}}'
start=$(date +%s)
while [ "$(MSYS_NO_PATHCONV=1 kubectl -n learn-07 exec app -- cat /etc/cfg/MODE)" != dev ]; do sleep 5; done
echo "volume updated after $(( $(date +%s) - start ))s"
MSYS_NO_PATHCONV=1 kubectl -n learn-07 exec app -- sh -c 'echo env=$APP_MODE file=$(cat /etc/cfg/MODE) subPath=$(cat /etc/mode.txt)'
```

```text
configmap/app-config patched
volume updated after 85s
env=prod file=dev subPath=prod
```

**Check:** the file in the volume was updated (after a minute or so: the kubelet sync period plus the cache), while the variable and the `subPath` file kept the old value. The application has to re-read the file itself.

## Part 5. Editing a ConfigMap does not restart pods

```bash
kubectl -n learn-07 create deployment web --image=alpine:3.22 -- sleep 3600
kubectl -n learn-07 rollout status deploy/web --timeout=60s
kubectl -n learn-07 set env deploy/web --from=configmap/app-config     # keys become env references
kubectl -n learn-07 rollout status deploy/web --timeout=60s
kubectl -n learn-07 get rs -l app=web --no-headers | wc -l             # ReplicaSets before
kubectl -n learn-07 patch cm app-config -p '{"data":{"MODE":"changed"}}'
sleep 5
kubectl -n learn-07 get rs -l app=web --no-headers | wc -l             # and after: the same
kubectl -n learn-07 exec deploy/web -- sh -c 'echo MODE=$MODE'
```

```text
deployment.apps/web created
deployment "web" successfully rolled out
Warning: key nginx.conf transferred to NGINX_CONF
deployment.apps/web env updated
deployment "web" successfully rolled out
2
configmap/app-config patched
2
MODE=dev
```

The pod template did not change: there is no new ReplicaSet, and the pod has the old value. A restart picks up the new one:

```bash
kubectl -n learn-07 rollout restart deploy/web
kubectl -n learn-07 rollout status deploy/web --timeout=60s
kubectl -n learn-07 exec deploy/web -- sh -c 'echo MODE=$MODE'
```

```text
deployment.apps/web restarted
deployment "web" successfully rolled out
MODE=changed
```

## Part 6. Immutable objects and missing references

```bash
kubectl -n learn-07 create configmap frozen --from-literal=a=1
kubectl -n learn-07 patch cm frozen -p '{"immutable":true}'
kubectl -n learn-07 patch cm frozen -p '{"data":{"a":"2"}}'      # data is locked
kubectl -n learn-07 patch cm frozen -p '{"immutable":false}'     # and so is the flag itself
```

```text
configmap/frozen created
configmap/frozen patched
The ConfigMap "frozen" is invalid: data: Forbidden: field is immutable when `immutable` is set
The ConfigMap "frozen" is invalid: immutable: Forbidden: field is immutable when `immutable` is set
```

Three pods with references: to a ConfigMap that does not exist, to a key that does not exist, and an optional reference:

```bash
cat > refs.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: missing}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sleep", "3600"]
      env:
        - name: X
          valueFrom: {configMapKeyRef: {name: nope, key: MODE}}
---
apiVersion: v1
kind: Pod
metadata: {name: badkey}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sleep", "3600"]
      env:
        - name: X
          valueFrom: {configMapKeyRef: {name: app-config, key: nokey}}
---
apiVersion: v1
kind: Pod
metadata: {name: optional}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sleep", "3600"]
      env:
        - name: X
          valueFrom: {configMapKeyRef: {name: nope, key: MODE, optional: true}}
EOF
kubectl -n learn-07 apply -f refs.yaml
sleep 10
kubectl -n learn-07 get pods missing badkey optional
kubectl -n learn-07 describe pod missing | grep -m1 'Error:'
kubectl -n learn-07 describe pod badkey | grep -m1 'Error:'
```

```text
NAME       READY   STATUS                       RESTARTS   AGE
missing    0/1     CreateContainerConfigError   0          11s
badkey     0/1     CreateContainerConfigError   0          11s
optional   1/1     Running                      0          11s
  Warning  Failed     10s (x2 over 10s)  kubelet            Error: configmap "nope" not found
  Warning  Failed     10s (x2 over 10s)  kubelet            Error: couldn't find key nokey in ConfigMap learn-07/app-config
```

Create the missing object, and the pod starts by itself:

```bash
kubectl -n learn-07 create configmap nope --from-literal=MODE=late
sleep 15
kubectl -n learn-07 get pod missing
```

```text
configmap/nope created
NAME      READY   STATUS    RESTARTS   AGE
missing   1/1     Running   0          26s
```

## Part 7. File modes, binary data, Secret types

One key at its own path with mode `0400`:

```bash
cat > modes.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: modes}
spec:
  terminationGracePeriodSeconds: 1
  containers:
    - name: c
      image: alpine:3.22
      command: ["sleep", "3600"]
      volumeMounts:
        - {name: sec, mountPath: /etc/sec, readOnly: true}
  volumes:
    - name: sec
      secret:
        secretName: db
        defaultMode: 0400
        items:
          - {key: password, path: nested/pw.txt}
EOF
kubectl -n learn-07 apply -f modes.yaml
kubectl -n learn-07 wait --for=condition=Ready pod/modes --timeout=60s
MSYS_NO_PATHCONV=1 kubectl -n learn-07 exec modes -- sh -c 'ls -lL /etc/sec/nested; ls /etc/sec'
```

```text
-r--------    1 root     root             7 Dec 19 17:02 pw.txt
nested
```

kubectl puts a binary file into `binaryData`:

```bash
printf 'b:ya\x16\xa4\xd5k?t\xfa?9\x16\xb2\x1e' > bin.dat
kubectl -n learn-07 create configmap bin --from-file=bin.dat
kubectl -n learn-07 get cm bin -o jsonpath='{.binaryData}{"\n"}'
```

```text
configmap/bin created
{"bin.dat":"Yjp5YRak1Ws/dPo/ORayHg=="}
```

Secret types and the check of their keys:

```bash
kubectl -n learn-07 create secret docker-registry regcred --docker-server=registry.example.com --docker-username=u --docker-password=p
kubectl -n learn-07 get secret regcred -o jsonpath='{.type}{"\n"}'
kubectl -n learn-07 get secret regcred -o jsonpath='{.data.\.dockerconfigjson}' | base64 -d; echo
MSYS_NO_PATHCONV=1 openssl req -x509 -newkey rsa:2048 -nodes -keyout tls.key -out tls.crt -days 1 -subj "/CN=demo" 2>/dev/null
kubectl -n learn-07 create secret tls demo-tls --cert=tls.crt --key=tls.key
kubectl -n learn-07 create secret generic bad --type=kubernetes.io/tls --from-literal=a=b    # rejected
```

```text
secret/regcred created
kubernetes.io/dockerconfigjson
{"auths":{"registry.example.com":{"username":"u","password":"p","auth":"dTpw"}}}
secret/demo-tls created
error: failed to create secret Secret "bad" is invalid: [data[tls.crt]: Required value, data[tls.key]: Required value]
```

## Part 8. Under the hood: etcd, RBAC and size

Read the Secret straight from etcd (the certificates are on the node):

```bash
MSYS_NO_PATHCONV=1 kubectl -n kube-system exec etcd-learn-control-plane -- etcdctl \
  --cacert=/etc/kubernetes/pki/etcd/ca.crt --cert=/etc/kubernetes/pki/etcd/server.crt --key=/etc/kubernetes/pki/etcd/server.key \
  get /registry/secrets/learn-07/db --print-value-only | tr -c '[:print:]' '.' | grep -o 'password\.\..*admin'
MSYS_NO_PATHCONV=1 docker exec learn-control-plane sh -c 'grep -c encryption-provider-config /etc/kubernetes/manifests/kube-apiserver.yaml'
```

```text
password..S3cr3t!....username..admin
0
```

**Check:** the password is stored in etcd in plain text (not even base64), and encryption is not enabled in the API server (0 matches).

The right to read Secrets and the object size limit:

```bash
kubectl -n learn-07 auth can-i get secrets --as=system:serviceaccount:learn-07:default
head -c 1100000 /dev/zero | tr '\0' 'a' > big.txt          # a file of ~1.05 MiB
kubectl -n learn-07 create configmap big --from-file=big.txt
```

```text
no
error: failed to create configmap: ConfigMap "big" is invalid: []: Too long: may not be more than 1048576 bytes
```

## Cleaning up

```bash
kubectl delete namespace learn-07     # ConfigMaps, Secrets, pods and the Deployment
cd ~ && rm -rf /tmp/k8s07             # tls.key is a private key: do not keep it around
kubectl get namespace learn-07        # expect: NotFound
```

```text
namespace "learn-07" deleted
Error from server (NotFound): namespaces "learn-07" not found
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Previous practicum: [Service](../06-services/practice.en.md)
