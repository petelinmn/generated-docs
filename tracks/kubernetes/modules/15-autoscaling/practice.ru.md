---
title: "Практикум: автомасштабирование"
lang: ru
track: kubernetes
kind: module
doc: practice
slug: 15-autoscaling
part: 3
tags: [kubernetes, hpa, metrics-server, autoscaling, practice]
versions: "metrics-server v0.9.1, kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1"
status: draft
updated: 2026-12-19
---

# Практикум: автомасштабирование

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён; проценты CPU, число реплик на каждом шаге, имена подов и время у вас будут другими. Весь практикум занимает около 20 минут, из них несколько минут — ожидание.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, кластер kind `learn` из [практикума модуля 03](../03-local-cluster-and-kubectl/practice.ru.md), доступ в интернет (манифест metrics-server и образ `registry.k8s.io/hpa-example`).

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl create namespace learn-15       # everything of this practicum lives here
mkdir -p /tmp/k8s15 && cd /tmp/k8s15    # all manifests below go here
```

```text
Switched to context "kind-learn".
namespace/learn-15 created
```

## Часть 1. metrics-server и kubectl top

metrics-server ставится в `kube-system` и регистрирует API `metrics.k8s.io`; это объекты уровня кластера, в конце практикума они удаляются тем же манифестом. В kind kubelet использует самоподписанный сертификат, поэтому добавляем `--kubelet-insecure-tls` (только для учебного кластера).

```bash
kubectl apply -f https://github.com/kubernetes-sigs/metrics-server/releases/download/v0.9.1/components.yaml
kubectl -n kube-system patch deploy metrics-server --type=json \
  -p '[{"op":"add","path":"/spec/template/spec/containers/0/args/-","value":"--kubelet-insecure-tls"}]'
kubectl -n kube-system rollout status deploy/metrics-server --timeout=180s
sleep 30                                         # the API becomes available a bit later
kubectl get apiservice v1beta1.metrics.k8s.io
kubectl top nodes
```

```text
serviceaccount/metrics-server created
...
apiservice.apiregistration.k8s.io/v1beta1.metrics.k8s.io created
deployment.apps/metrics-server patched
deployment "metrics-server" successfully rolled out
NAME                     SERVICE                      AVAILABLE   AGE
v1beta1.metrics.k8s.io   kube-system/metrics-server   True        66s
NAME                  CPU(cores)   CPU(%)   MEMORY(bytes)   MEMORY(%)
learn-control-plane   305m         1%       1246Mi          3%
```

**Проверка:** `AVAILABLE True`. Если сразу после установки видно `False (FailedDiscoveryCheck)`, подождите ещё полминуты.

## Часть 2. Приложение с requests

```bash
cat > php-apache.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata: {name: php-apache}
spec:
  selector: {matchLabels: {app: php-apache}}
  template:
    metadata: {labels: {app: php-apache}}
    spec:
      containers:
        - name: php-apache
          image: registry.k8s.io/hpa-example
          ports: [{containerPort: 80}]
          resources:
            limits: {cpu: 500m}
            requests: {cpu: 200m}
---
apiVersion: v1
kind: Service
metadata: {name: php-apache}
spec:
  selector: {app: php-apache}
  ports: [{port: 80}]
EOF
kubectl -n learn-15 apply -f php-apache.yaml
kubectl -n learn-15 rollout status deploy/php-apache --timeout=240s
sleep 40                                         # metrics appear about a minute after start
kubectl -n learn-15 top pod --containers
MSYS_NO_PATHCONV=1 kubectl get --raw /apis/metrics.k8s.io/v1beta1/namespaces/learn-15/pods; echo
```

```text
deployment.apps/php-apache created
service/php-apache created
deployment "php-apache" successfully rolled out
POD                          NAME         CPU(cores)   MEMORY(bytes)
php-apache-b9db54df7-hv8xm   php-apache   1m           9Mi
{"kind":"PodMetricsList","apiVersion":"metrics.k8s.io/v1beta1",...,"timestamp":"2026-12-19T17:55:52Z","window":"12.828s","containers":[{"name":"php-apache","usage":{"cpu":"52541n","memory":"9272Ki"}}]}]}
```

`MSYS_NO_PATHCONV=1` нужен и здесь: путь `/apis/...` Git Bash тоже превратил бы в путь Windows.

## Часть 3. Первый HPA и behavior

Окно стабилизации вниз уменьшено до 30 секунд, чтобы не ждать пять минут.

```bash
cat > hpa.yaml <<'EOF'
apiVersion: autoscaling/v2
kind: HorizontalPodAutoscaler
metadata: {name: php-apache}
spec:
  scaleTargetRef: {apiVersion: apps/v1, kind: Deployment, name: php-apache}
  minReplicas: 1
  maxReplicas: 5
  metrics:
    - type: Resource
      resource:
        name: cpu
        target: {type: Utilization, averageUtilization: 50}
  behavior:
    scaleDown: {stabilizationWindowSeconds: 30}
EOF
kubectl -n learn-15 apply -f hpa.yaml
sleep 40
kubectl -n learn-15 get hpa php-apache
kubectl -n learn-15 describe hpa php-apache | sed -n '/^Behavior/,/^Deployment pods/p'
```

```text
horizontalpodautoscaler.autoscaling/php-apache created
NAME         REFERENCE               TARGETS       MINPODS   MAXPODS   REPLICAS   AGE
php-apache   Deployment/php-apache   cpu: 0%/50%   1         5         1          40s
Behavior:
  Scale Up:
    Stabilization Window: 0 seconds
    Select Policy: Max
    Policies:
      - Type: Pods     Value: 4    Period: 15 seconds
      - Type: Percent  Value: 100  Period: 15 seconds
  Scale Down:
    Stabilization Window: 30 seconds
    Select Policy: Max
    Policies:
      - Type: Percent  Value: 100  Period: 15 seconds
Deployment pods:       1 current / 1 desired
```

**Проверка:** заданное `scaleDown` дополнено умолчаниями, у `scaleUp` окно 0.

## Часть 4. Нагрузка: вверх и вниз

```bash
kubectl -n learn-15 run load --image=busybox:1.37 --restart=Never -- \
  sh -c "while sleep 0.01; do wget -q -O- http://php-apache >/dev/null; done"
for t in 15 30 45 60 75 90 105 120; do
  sleep 15
  echo "t=$t $(kubectl -n learn-15 get hpa php-apache -o jsonpath='cpu={.status.currentMetrics[0].resource.current.averageUtilization}%/50% replicas={.status.currentReplicas}')"
done
kubectl -n learn-15 describe hpa php-apache | grep -E 'resource cpu|Deployment pods|ScalingLimited|SuccessfulRescale'
```

```text
pod/load created
t=15 cpu=91%/50% replicas=1
t=30 cpu=198%/50% replicas=2
t=45 cpu=120%/50% replicas=4
t=60 cpu=68%/50% replicas=5
t=75 cpu=62%/50% replicas=5
t=90 cpu=54%/50% replicas=5
t=105 cpu=62%/50% replicas=5
t=120 cpu=56%/50% replicas=5
  resource cpu on pods  (as a percentage of request):  56% (113m) / 50%
Deployment pods:       5 current / 5 desired
  ScalingLimited  True    TooManyReplicas   the desired replica count is more than the maximum replica count
  Normal  SuccessfulRescale  110s  horizontal-pod-autoscaler  New size: 2; reason: cpu resource utilization (percentage of request) above target
  Normal  SuccessfulRescale  95s   horizontal-pod-autoscaler  New size: 4; reason: cpu resource utilization (percentage of request) above target
  Normal  SuccessfulRescale  80s   horizontal-pod-autoscaler  New size: 5; reason: cpu resource utilization (percentage of request) above target
```

Процент считается от `requests` (200m): 113m — это 56%. Реплик хотелось бы больше, но потолок — 5 (`TooManyReplicas`). Шаги зависят от того, как быстро растёт нагрузка: при резком скачке HPA может сразу поднять число до максимума. Убираем нагрузку:

```bash
kubectl -n learn-15 delete pod load --now
for t in 15 30 45 60 75 90; do
  sleep 15
  echo "t=$t $(kubectl -n learn-15 get hpa php-apache -o jsonpath='replicas={.status.currentReplicas}')"
done
kubectl -n learn-15 delete hpa php-apache
```

```text
pod "load" deleted from learn-15 namespace
t=15 replicas=5
t=30 replicas=5
t=45 replicas=5
t=60 replicas=4
t=75 replicas=1
t=90 replicas=1
horizontalpodautoscaler.autoscaling "php-apache" deleted from learn-15 namespace
```

**Проверка:** вниз реплики пошли примерно через минуту: метрике нужно остыть, плюс окно 30 секунд.

## Часть 5. Несколько метрик и ошибки HPA

Два Deployment: `d2` с `requests` и `nor` без них. HPA для них создаём короткой командой.

```bash
cat > d2.yaml <<'EOF'
apiVersion: apps/v1
kind: Deployment
metadata: {name: d2}
spec:
  selector: {matchLabels: {app: d2}}
  template:
    metadata: {labels: {app: d2}}
    spec:
      containers:
        - name: nginx
          image: nginx:1.29
          resources:
            requests: {cpu: 50m}
---
apiVersion: apps/v1
kind: Deployment
metadata: {name: nor}
spec:
  selector: {matchLabels: {app: nor}}
  template:
    metadata: {labels: {app: nor}}
    spec:
      containers:
        - name: nginx
          image: nginx:1.29
EOF
kubectl -n learn-15 apply -f d2.yaml
kubectl -n learn-15 autoscale deploy d2 --min=1 --max=3 --cpu=60%
kubectl -n learn-15 get hpa d2 -o jsonpath='{.spec.metrics}{"\n"}'
kubectl -n learn-15 autoscale deploy nor --min=1 --max=3 --cpu=50%
```

```text
deployment.apps/d2 created
deployment.apps/nor created
horizontalpodautoscaler.autoscaling/d2 autoscaled
[{"resource":{"name":"cpu","target":{"averageUtilization":60,"type":"Utilization"}},"type":"Resource"}]
horizontalpodautoscaler.autoscaling/nor autoscaled
```

HPA по двум метрикам для `php-apache` и HPA с `minReplicas: 0`:

```bash
cat > multi.yaml <<'EOF'
apiVersion: autoscaling/v2
kind: HorizontalPodAutoscaler
metadata: {name: multi}
spec:
  scaleTargetRef: {apiVersion: apps/v1, kind: Deployment, name: php-apache}
  minReplicas: 1
  maxReplicas: 4
  metrics:
    - type: Resource
      resource: {name: cpu, target: {type: Utilization, averageUtilization: 50}}
    - type: Resource
      resource: {name: memory, target: {type: AverageValue, averageValue: 100Mi}}
EOF
kubectl -n learn-15 apply -f multi.yaml
sleep 45
kubectl -n learn-15 get hpa multi nor
kubectl -n learn-15 describe hpa nor | grep ScalingActive
cat > zero.yaml <<'EOF'
apiVersion: autoscaling/v2
kind: HorizontalPodAutoscaler
metadata: {name: zero}
spec:
  scaleTargetRef: {apiVersion: apps/v1, kind: Deployment, name: nor}
  minReplicas: 0
  maxReplicas: 3
  metrics:
    - type: Resource
      resource: {name: cpu, target: {type: Utilization, averageUtilization: 50}}
EOF
kubectl -n learn-15 apply -f zero.yaml           # expect: rejected
```

```text
horizontalpodautoscaler.autoscaling/multi created
NAME    REFERENCE               TARGETS                              MINPODS   MAXPODS   REPLICAS   AGE
multi   Deployment/php-apache   cpu: 0%/50%, memory: 12116Ki/100Mi   1         4         1          45s
nor     Deployment/nor          cpu: <unknown>/50%                   1         3         1          53s
  ScalingActive  False   FailedGetResourceMetric  the HPA was unable to compute the replica count: failed to get cpu utilization: missing request for cpu in container nginx of Pod nor-86856b4c9-cs68q
The HorizontalPodAutoscaler "zero" is invalid:
* spec.minReplicas: Invalid value: 0: must be greater than or equal to 1
* spec.metrics: Forbidden: must specify at least one Object or External metric to support scaling to zero replicas
```

**Проверка:** без `requests` цель `<unknown>`; HPA только с Resource-метриками не опускается до нуля.

## Часть 6. Окно стабилизации по умолчанию и два HPA на одну цель

У HPA `d2` нет `behavior`, значит окно вниз — по умолчанию. Вручную поднимем реплики до 3 и запомним время:

```bash
kubectl -n learn-15 scale deploy d2 --replicas=3
date +%T
```

```text
deployment.apps/d2 scaled
21:59:51
```

Пока ждём, добавим второй HPA на тот же `d2`, посмотрим условие и удалим его:

```bash
cat > custom.yaml <<'EOF'
apiVersion: autoscaling/v2
kind: HorizontalPodAutoscaler
metadata: {name: custom}
spec:
  scaleTargetRef: {apiVersion: apps/v1, kind: Deployment, name: d2}
  minReplicas: 1
  maxReplicas: 3
  metrics:
    - type: Pods
      pods:
        metric: {name: http_requests_per_second}
        target: {type: AverageValue, averageValue: "10"}
EOF
kubectl -n learn-15 apply -f custom.yaml
sleep 30
kubectl -n learn-15 describe hpa d2 | grep ScalingActive
kubectl -n learn-15 delete hpa custom
```

```text
horizontalpodautoscaler.autoscaling/custom created
  ScalingActive   False   AmbiguousSelector   pods by selector app=d2 are controlled by multiple HPAs: [learn-15/d2 learn-15/custom]
horizontalpodautoscaler.autoscaling "custom" deleted from learn-15 namespace
```

Теперь следим за `d2` (до шести минут):

```bash
for i in $(seq 1 18); do
  echo "$(date +%T) $(kubectl -n learn-15 get deploy d2 -o jsonpath='replicas={.spec.replicas}')"
  sleep 20
done
```

```text
22:00:44 replicas=3
...
22:04:43 replicas=3
22:05:03 replicas=3
22:05:23 replicas=1
22:05:44 replicas=1
```

**Проверка:** нагрузки нет, но HPA держал 3 реплики около пяти минут (окно по умолчанию 300 секунд) и только потом вернул `minReplicas`. Пока на `d2` было два HPA, оба не работали.

## Часть 7. Метрика Pods без адаптера

Метрики типа `Pods`, `Object` и `External` приходят из custom/external metrics API, а адаптера в кластере нет. Направим тот же HPA `custom` на `nor` (его HPA удаляем, чтобы не было двух на одну цель):

```bash
kubectl -n learn-15 delete hpa nor
sed -i 's/name: d2}/name: nor}/' custom.yaml
kubectl -n learn-15 apply -f custom.yaml
sleep 30
kubectl -n learn-15 get hpa custom
kubectl -n learn-15 describe hpa custom | grep ScalingActive
```

```text
horizontalpodautoscaler.autoscaling "nor" deleted from learn-15 namespace
horizontalpodautoscaler.autoscaling/custom created
NAME     REFERENCE        TARGETS        MINPODS   MAXPODS   REPLICAS   AGE
custom   Deployment/nor   <unknown>/10   1         3         1          30s
  ScalingActive  False   FailedGetPodsMetric  the HPA was unable to compute the replica count: unable to get metric http_requests_per_second: unable to fetch metrics from custom metrics API: no custom metrics API (custom.metrics.k8s.io) registered
```

## Убрать за собой

metrics-server удаляем тем же манифестом, что ставили: иначе в `kube-system` и среди APIService останутся его объекты.

```bash
kubectl delete namespace learn-15
kubectl delete -f https://github.com/kubernetes-sigs/metrics-server/releases/download/v0.9.1/components.yaml
cd ~ && rm -rf /tmp/k8s15
kubectl get namespace learn-15                   # expect: NotFound
kubectl top nodes                                # expect: Metrics API not available
```

```text
namespace "learn-15" deleted
serviceaccount "metrics-server" deleted from kube-system namespace
...
apiservice.apiregistration.k8s.io "v1beta1.metrics.k8s.io" deleted
Error from server (NotFound): namespaces "learn-15" not found
error: Metrics API not available
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- Предыдущий практикум: [Kustomize](../14-kustomize/practice.ru.md)
