---
title: "Practicum: Canary and blue-green"
lang: en
track: kubernetes
kind: recipe
doc: practice
slug: canary-deployment
part: 2
tags: [canary,blue-green,service,deployment,traffic-splitting,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2027-01-02
---

# Practicum: Canary and blue-green

🌐 [Русский](practice.ru.md) · **English**

A new version runs next to the stable one, and each step changes the share of requests it gets. At the end the same switch is made all at once: blue-green.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

The kind cluster `learn` from the [module 03 practicum](../../modules/03-local-cluster-and-kubectl/practice.en.md) is needed.

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-rcan
mkdir -p /tmp/kr-canary && cd /tmp/kr-canary
# one template for both versions: arguments are the track, the page text and the replicas
version() { cat <<EOT
apiVersion: v1
kind: ConfigMap
metadata: {name: web-$1}
data:
  index.html: "$2\n"
---
apiVersion: apps/v1
kind: Deployment
metadata: {name: web-$1}
spec:
  replicas: $3
  selector:
    matchLabels: {app: web, track: $1}
  template:
    metadata:
      labels: {app: web, track: $1}
    spec:
      containers:
        - name: web
          image: nginx:1.29
          volumeMounts:
            - {name: html, mountPath: /usr/share/nginx/html}
          readinessProbe:
            httpGet: {path: /, port: 80}
            periodSeconds: 1
      volumes:
        - name: html
          configMap: {name: web-$1}
EOT
}
version stable v1 4 > stable.yaml
version canary v2 1 > canary.yaml
grep -E 'track|replicas|index' stable.yaml canary.yaml
```

```text
Switched to context "kind-learn".
namespace/learn-rcan created
stable.yaml:  index.html: "v1\n"
stable.yaml:  replicas: 4
stable.yaml:    matchLabels: {app: web, track: stable}
stable.yaml:      labels: {app: web, track: stable}
canary.yaml:  index.html: "v2\n"
canary.yaml:  replicas: 1
canary.yaml:    matchLabels: {app: web, track: canary}
canary.yaml:      labels: {app: web, track: canary}
```

## Part 1. The stable version and the Service

The Service selector has no `track` label, so pods of both versions will match it.

```bash
cat > service.yaml <<'EOT'
apiVersion: v1
kind: Service
metadata: {name: web}
spec:
  selector: {app: web}
  ports: [{port: 80}]
---
apiVersion: v1
kind: Pod
metadata: {name: client}
spec:
  terminationGracePeriodSeconds: 0
  containers:
    - {name: client, image: "alpine:3.22", command: ["sleep", "infinity"]}
EOT
kubectl -n learn-rcan apply -f stable.yaml -f service.yaml
kubectl -n learn-rcan rollout status deployment/web-stable --timeout=180s | tail -1
kubectl -n learn-rcan wait --for=condition=ready pod/client --timeout=60s
ask() { kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c; }
ask
```

```text
configmap/web-stable created
deployment.apps/web-stable created
service/web created
pod/client created
deployment "web-stable" successfully rolled out
pod/client condition met
    200 v1
```

**Check:** all 200 answers are `v1`.

## Part 2. One fifth of the requests

```bash
kubectl -n learn-rcan apply -f canary.yaml
kubectl -n learn-rcan rollout status deployment/web-canary --timeout=120s | tail -1
sleep 3; ask
kubectl -n learn-rcan get pods -l app=web -L track --no-headers | awk '{print $NF}' | sort | uniq -c
```

```text
configmap/web-canary created
deployment.apps/web-canary created
deployment "web-canary" successfully rolled out
    164 v1
     36 v2
      1 canary
      4 stable
```

**Check:** the new version is one pod out of five, and its share is about 20 %. The exact number differs each time: the pod for a connection is chosen at random.

## Part 3. The decision: look at errors

A canary exists to compare versions. Here the number of error responses in the logs of each version is compared; a real cluster does it with metrics.

```bash
errors() { for t in stable canary; do echo "$t: $(kubectl -n learn-rcan logs -l app=web,track=$t --tail=-1 | grep -cE '" [45][0-9][0-9] ') errors, $(kubectl -n learn-rcan logs -l app=web,track=$t --tail=-1 | grep -c '" 200 ') ok"; done; }
errors
```

```text
stable: 0 errors, 399 ok
canary: 0 errors, 42 ok
```

Readiness probe requests are logged too, so there are more successful answers than the client sent.

## Part 4. One half and a rollback

```bash
kubectl -n learn-rcan scale deployment/web-canary --replicas=4
kubectl -n learn-rcan rollout status deployment/web-canary --timeout=120s | tail -1
sleep 3; ask                                                 # about 50/50
kubectl -n learn-rcan scale deployment/web-canary --replicas=0
sleep 5; ask                                                 # only v1 again
```

```text
deployment.apps/web-canary scaled
deployment "web-canary" successfully rolled out
    104 v1
     96 v2
deployment.apps/web-canary scaled
    200 v1
```

**Check:** the rollback is zero replicas of the new version: the stable pods did not change all this time.

## Part 5. Blue-green

Both versions run at full size, and the Service picks one by the `track` label.

```bash
kubectl -n learn-rcan scale deployment/web-canary --replicas=4
kubectl -n learn-rcan rollout status deployment/web-canary --timeout=120s | tail -1
switch() { kubectl -n learn-rcan patch service web -p '{"spec":{"selector":{"app":"web","track":"'$1'"}}}'; sleep 3; ask; }
switch stable
switch canary
switch stable                                                # the way back is the same command
```

```text
deployment.apps/web-canary scaled
deployment "web-canary" successfully rolled out
service/web patched
    200 v1
service/web patched
    200 v2
service/web patched
    200 v1
```

**Check:** after each switch only one version answers.

## Cleaning up

```bash
kubectl delete namespace learn-rcan
cd ~ && rm -rf /tmp/kr-canary
```

```text
namespace "learn-rcan" deleted
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
