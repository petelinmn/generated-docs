---
title: "Practicum: Zero-downtime deployment"
lang: en
track: kubernetes
kind: recipe
doc: practice
slug: zero-downtime-deploy
part: 2
tags: [rolling-update,readiness-probe,pod-disruption-budget,graceful-shutdown,deployment,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2027-01-02
---

# Practicum: Zero-downtime deployment

🌐 [Русский](practice.ru.md) · **English**

A pod that sends requests non-stop shows how many of them are lost during an update. At first many are lost, then the settings are fixed and no errors remain.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

The kind cluster `learn` from the [module 03 practicum](../../modules/03-local-cluster-and-kubectl/practice.en.md) is needed.

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-rzd
mkdir -p /tmp/kr-zero && cd /tmp/kr-zero
cat > service.yaml <<'EOT'
apiVersion: v1
kind: Service
metadata: {name: web}
spec:
  selector: {app: web}
  ports: [{port: 80}]
EOT
cat > load.yaml <<'EOT'
apiVersion: v1
kind: Pod
metadata: {name: load}
spec:
  terminationGracePeriodSeconds: 0
  containers:
    - name: load
      image: alpine:3.22
      command: ["sh", "-c", "while true; do if wget -q -T 1 -O /dev/null http://web/ 2>/dev/null; then echo ok; else echo fail; fi; sleep 0.1; done"]
EOT
ls
```

```text
Switched to context "kind-learn".
namespace/learn-rzd created
load.yaml
service.yaml
```

## Part 1. An update that loses requests

The server in the example starts listening 5 seconds after the start, like a real application with a long initialization. There is no readiness probe.

```bash
cat > bad.yaml <<'EOT'
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  replicas: 3
  strategy:
    rollingUpdate: {maxSurge: 1, maxUnavailable: 1}
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      containers:
        - name: web
          image: nginx:1.28
          command: ["sh", "-c", "sleep 5; exec nginx -g 'daemon off;'"]
EOT
kubectl -n learn-rzd apply -f service.yaml -f bad.yaml
kubectl -n learn-rzd rollout status deployment/web --timeout=180s | tail -1
sleep 8                                                      # let nginx really start listening
```

```text
service/web created
deployment.apps/web created
deployment "web" successfully rolled out
```

```bash
count() { kubectl -n learn-rzd logs load | sort | uniq -c; }
start_load() { kubectl -n learn-rzd delete pod load --ignore-not-found >/dev/null; kubectl -n learn-rzd apply -f load.yaml >/dev/null; kubectl -n learn-rzd wait --for=condition=ready pod/load --timeout=60s >/dev/null; sleep 3; }
start_load; count                                            # before the update: no errors
kubectl -n learn-rzd set image deployment/web web=nginx:1.29
kubectl -n learn-rzd rollout status deployment/web --timeout=180s | tail -1
sleep 8; count
```

```text
     39 ok
deployment.apps/web image updated
deployment "web" successfully rolled out
     36 fail
     99 ok
```

**Check:** after the update there are `fail` lines, although `rollout status` reported success: Kubernetes took a pod as ready as soon as its process started.

## Part 2. An update without losses

There are three fixes: `readinessProbe` holds traffic back until the pod answers, `maxUnavailable: 0` keeps old pods until the new ones are ready, and `preStop` gives time to remove the pod from the Service.

```bash
cat > good.yaml <<'EOT'
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  replicas: 3
  minReadySeconds: 3
  strategy:
    rollingUpdate: {maxSurge: 1, maxUnavailable: 0}
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      terminationGracePeriodSeconds: 30
      containers:
        - name: web
          image: nginx:1.28
          command: ["sh", "-c", "sleep 5; exec nginx -g 'daemon off;'"]
          readinessProbe:
            httpGet: {path: /, port: 80}
            periodSeconds: 1
          lifecycle:
            preStop:
              exec: {command: ["sleep", "5"]}
EOT
kubectl -n learn-rzd apply -f good.yaml
kubectl -n learn-rzd rollout status deployment/web --timeout=180s | tail -1
sleep 8
start_load
kubectl -n learn-rzd set image deployment/web web=nginx:1.29
kubectl -n learn-rzd rollout status deployment/web --timeout=180s | tail -1
sleep 8; count
```

```text
deployment.apps/web configured
deployment "web" successfully rolled out
deployment.apps/web image updated
deployment "web" successfully rolled out
    380 ok
```

**Check:** the counter holds only `ok`.

## Part 3. An update that failed

There is no image with this tag. The new pod never becomes ready, and the old ones keep working.

```bash
kubectl -n learn-rzd set image deployment/web web=nginx:does-not-exist
kubectl -n learn-rzd rollout status deployment/web --timeout=20s 2>&1 | tail -1
kubectl -n learn-rzd get deployment web
kubectl -n learn-rzd get pods -l app=web --no-headers | awk '{print $3}' | sort | uniq -c
kubectl -n learn-rzd rollout undo deployment/web 2>/dev/null
kubectl -n learn-rzd rollout status deployment/web --timeout=120s | tail -1
count
```

```text
deployment.apps/web image updated
error: timed out waiting for the condition
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
web    3/3     1            3           <age>
      1 ImagePullBackOff
      3 Running
deployment.apps/web rolled back
deployment "web" successfully rolled out
    586 ok
```

**Check:** `READY 3/3` throughout the failed update, and the counter still has no `fail`.

## Part 4. Planned node maintenance

`kubectl drain` evicts pods through the eviction API, and a PodDisruptionBudget limits how many can go at once. To spare the only node, the eviction request is sent directly.

```bash
kubectl -n learn-rzd create poddisruptionbudget web --selector=app=web --min-available=3
sleep 3; kubectl -n learn-rzd get pdb web
evict() { P=$(kubectl -n learn-rzd get pod -l app=web -o jsonpath='{.items[0].metadata.name}'); echo '{"apiVersion":"policy/v1","kind":"Eviction","metadata":{"name":"'$P'","namespace":"learn-rzd"}}' | kubectl create --raw /api/v1/namespaces/learn-rzd/pods/$P/eviction -f -; echo; }
evict
kubectl -n learn-rzd patch pdb web -p '{"spec":{"minAvailable":2}}'
sleep 3; evict
```

```text
poddisruptionbudget.policy/web created
NAME   MIN AVAILABLE   MAX UNAVAILABLE   ALLOWED DISRUPTIONS   AGE
web    3               N/A               0                     <age>
Error from server (TooManyRequests): Cannot evict pod as it would violate the pod's disruption budget.
poddisruptionbudget.policy/web patched
{"kind":"Status","apiVersion":"v1","metadata":{},"status":"Success","code":201}
```

**Check:** with `minAvailable: 3` the eviction is refused, with `2` it is allowed.

## Cleaning up

```bash
kubectl delete namespace learn-rzd
cd ~ && rm -rf /tmp/kr-zero
```

```text
namespace "learn-rzd" deleted
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
