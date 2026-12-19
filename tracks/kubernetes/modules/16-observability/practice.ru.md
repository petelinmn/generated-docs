---
title: "Практикум: логи, события и метрики"
lang: ru
track: kubernetes
kind: module
doc: practice
slug: 16-observability
part: 3
tags: [kubernetes, logging, events, prometheus, grafana, fluent-bit, practice]
versions: "kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1, Helm 4.3.3, chart prometheus 30.0.0 (Prometheus v3.16.0), chart grafana 14.5.0 (Grafana 13.3.1), fluent-bit 4.1"
status: draft
updated: 2026-12-19
---

# Практикум: логи, события и метрики

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён; номера строк, время, UID и имена подов у вас будут другими.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, кластер kind `learn` из [практикума модуля 03](../03-local-cluster-and-kubectl/practice.ru.md) (одна нода `learn-control-plane`), Helm 4 из [практикума модуля 13](../13-helm/practice.ru.md), `curl`, доступ в интернет (чарты и образы). Команды с путями внутри контейнера или ноды начинаются с `MSYS_NO_PATHCONV=1`.

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl create namespace learn-16       # everything of this practicum lives here
mkdir -p /tmp/k8s16 && cd /tmp/k8s16    # all manifests below go here
```

```text
Switched to context "kind-learn".
namespace/learn-16 created
```

## Часть 1. kubectl logs

Три пода: `multi` с двумя контейнерами, `crash` падает сразу, `crash2` работает 8 секунд и падает.

```bash
cat > pods.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata: {name: multi, labels: {app: logdemo}}
spec:
  containers:
    - name: app
      image: busybox:1.37
      command: ["sh", "-c", "i=1; while true; do echo app line $i; i=$((i+1)); sleep 1; done"]
    - name: side
      image: busybox:1.37
      command: ["sh", "-c", "while true; do echo side-log; sleep 5; done"]
---
apiVersion: v1
kind: Pod
metadata: {name: crash, labels: {app: logdemo}}
spec:
  containers:
    - name: c
      image: busybox:1.37
      command: ["sh", "-c", "echo boot-$(date +%s); exit 1"]
---
apiVersion: v1
kind: Pod
metadata: {name: crash2}
spec:
  containers:
    - name: c
      image: busybox:1.37
      command: ["sh", "-c", "echo start-$(date +%s); sleep 8; echo dying; exit 1"]
EOF
kubectl -n learn-16 apply -f pods.yaml
sleep 25
kubectl -n learn-16 logs multi | head -3                       # no -c: the first container
kubectl -n learn-16 logs multi -c app --tail=2
kubectl -n learn-16 logs multi --all-containers --prefix --tail=2
kubectl -n learn-16 logs -l app=logdemo --tail=1 --prefix
kubectl -n learn-16 logs multi -c app --since=3s --timestamps
```

```text
Defaulted container "app" out of: app, side
app line 1
app line 2
app line 3
app line 24
app line 25
[pod/multi/app] app line 24
[pod/multi/app] app line 25
[pod/multi/side] side-log
[pod/multi/side] side-log
[pod/crash/c] boot-1797703777
[pod/multi/app] app line 25
2026-12-19T18:09:47.229644814Z app line 24
2026-12-19T18:09:48.232921848Z app line 25
2026-12-19T18:09:49.235768804Z app line 26
```

## Часть 2. Логи упавшего контейнера и события

Дождёмся момента, когда `crash2` снова запущен после падения, и сравним текущий и предыдущий экземпляры:

```bash
until kubectl -n learn-16 get pod crash2 --no-headers | grep -q ' Running '; do sleep 1; done
kubectl -n learn-16 get pod crash2 --no-headers
kubectl -n learn-16 logs crash2                 # the current instance
kubectl -n learn-16 logs crash2 --previous      # the previous one, with "dying"
```

```text
crash2   1/1   Running   2 (19s ago)   36s
start-1797703796
start-1797703772
dying
```

Под `crash` падает мгновенно и ждёт в `CrashLoopBackOff`:

```bash
kubectl -n learn-16 get pod crash --no-headers
kubectl -n learn-16 logs crash
kubectl -n learn-16 logs crash --previous       # may fail: old files are already removed
kubectl -n learn-16 events --for pod/crash --types=Warning
kubectl -n learn-16 get events --field-selector involvedObject.name=crash2,type=Normal \
  --sort-by=.lastTimestamp -o custom-columns=REASON:.reason,COUNT:.count
```

```text
crash   0/1   CrashLoopBackOff   2 (17s ago)   31s
boot-1797703777
boot-1797703777
LAST SEEN          TYPE      REASON    OBJECT      MESSAGE
5s (x3 over 29s)   Warning   BackOff   Pod/crash   Back-off restarting failed container c in pod crash_learn-16(27d86bc1-...)
REASON      COUNT
Scheduled   <none>
Pulled      2
Created     2
Started     2
```

**Проверка:** `--previous` показывает вывод предыдущего экземпляра. Если он вернул `unable to retrieve container logs`, kubelet уже удалил старые файлы: смотрите обычный `logs` и события.

## Часть 3. Где логи на ноде

```bash
POD_UID=$(kubectl -n learn-16 get pod multi -o jsonpath='{.metadata.uid}')
MSYS_NO_PATHCONV=1 docker exec learn-control-plane ls -l /var/log/pods/learn-16_multi_$POD_UID/app/
MSYS_NO_PATHCONV=1 docker exec learn-control-plane tail -2 /var/log/pods/learn-16_multi_$POD_UID/app/0.log
MSYS_NO_PATHCONV=1 docker exec learn-control-plane ls -l /var/log/containers | grep multi | sed 's/.* multi/multi/'
MSYS_NO_PATHCONV=1 kubectl get --raw /api/v1/nodes/learn-control-plane/proxy/configz | grep -o '"containerLog[A-Za-z]*":[^,]*'
```

```text
total 4
-rw-r----- 1 root root 2326 Dec 19 18:10 0.log
2026-12-19T18:10:07.289352768Z stdout F app line 44
2026-12-19T18:10:08.292611176Z stdout F app line 45
multi_learn-16_app-1f2a70c0....log -> /var/log/pods/learn-16_multi_08f47426-bd2d-4942-a3ce-46bfde89c249/app/0.log
multi_learn-16_side-968e5003....log -> /var/log/pods/learn-16_multi_08f47426-bd2d-4942-a3ce-46bfde89c249/side/0.log
"containerLogMaxSize":"10Mi"
"containerLogMaxFiles":5
"containerLogMaxWorkers":1
"containerLogMonitorInterval":"10s"
```

**Проверка:** формат строки CRI — время, поток, метка `F`/`P`, текст; ротация задана настройками kubelet.

## Часть 4. Агент логов: fluent-bit в DaemonSet

```bash
cat > fb.yaml <<'EOF'
apiVersion: v1
kind: ConfigMap
metadata: {name: fb-config}
data:
  fluent-bit.conf: |
    [SERVICE]
        Flush 1
        Parsers_File parsers.conf
    [INPUT]
        Name tail
        Path /var/log/containers/multi_learn-16_*.log
        Parser cri
        Tag kube.*
        Read_from_Head true
    [OUTPUT]
        Name stdout
        Match *
        Format json_lines
  parsers.conf: |
    [PARSER]
        Name cri
        Format regex
        Regex ^(?<time>[^ ]+) (?<stream>stdout|stderr) (?<logtag>[^ ]*) (?<log>.*)$
        Time_Key time
        Time_Format %Y-%m-%dT%H:%M:%S.%L%z
---
apiVersion: apps/v1
kind: DaemonSet
metadata: {name: fb}
spec:
  selector: {matchLabels: {app: fb}}
  template:
    metadata: {labels: {app: fb}}
    spec:
      containers:
      - name: fb
        image: fluent/fluent-bit:4.1
        args: ["-c", "/cfg/fluent-bit.conf"]
        volumeMounts:
        - {name: cfg, mountPath: /cfg}
        - {name: varlog, mountPath: /var/log, readOnly: true}
      volumes:
      - {name: cfg, configMap: {name: fb-config}}
      - {name: varlog, hostPath: {path: /var/log}}
EOF
kubectl -n learn-16 apply -f fb.yaml
kubectl -n learn-16 rollout status ds/fb --timeout=180s
sleep 5
kubectl -n learn-16 get ds fb
kubectl -n learn-16 logs ds/fb | grep -E '"log":"(app line|side-log)' | head -3
```

```text
configmap/fb-config created
daemonset.apps/fb created
daemon set "fb" successfully rolled out
NAME   DESIRED   CURRENT   READY   UP-TO-DATE   AVAILABLE   NODE SELECTOR   AGE
fb     1         1         1       1            1           <none>          24s
{"date":1797703764.159908,"stream":"stdout","logtag":"F","log":"app line 1"}
{"date":1797703765.162491,"stream":"stdout","logtag":"F","log":"app line 2"}
{"date":1797703766.16575,"stream":"stdout","logtag":"F","log":"app line 3"}
```

**Проверка:** агент прочитал файлы ноды с начала и разобрал формат CRI. В нашем кластере одна нода без taint, поэтому под один; в кластере с отдельным control-plane под на нём не появится без `tolerations`.

## Часть 5. Prometheus

Репозиторий чартов добавляется в настройки Helm пользователя; в конце практикума мы его удалим.

```bash
helm repo add prometheus-community https://prometheus-community.github.io/helm-charts
helm repo update
helm install prom prometheus-community/prometheus --version 30.0.0 -n learn-16 \
  --set alertmanager.enabled=false --set prometheus-pushgateway.enabled=false \
  --set server.persistentVolume.enabled=false --wait --timeout 10m | grep STATUS
kubectl -n learn-16 get pods -l app.kubernetes.io/instance=prom
```

```text
"prometheus-community" has been added to your repositories
...
STATUS: deployed
NAME                                       READY   STATUS    RESTARTS   AGE
prom-kube-state-metrics-84d7ccb995-mdrdt   1/1     Running   0          34s
prom-prometheus-node-exporter-x5wtd        1/1     Running   0          34s
prom-prometheus-server-5c5df8c56b-47m2g    2/2     Running   0          34s
```

Первая установка может идти несколько минут: образы Prometheus загружаются долго. Если `--wait` всё же упёрся в таймаут, дождитесь готовности пода (`kubectl -n learn-16 wait --for=condition=Ready pod -l app.kubernetes.io/component=server --timeout=10m`), удалите релиз (`helm uninstall prom -n learn-16 --wait`) и повторите `helm install`.

## Часть 6. Метрики приложения

Под с `busybox httpd` отдаёт метрику одним и тем же текстом по двум адресам: `/metrics` и `/metrics.txt`. Аннотации говорят Prometheus, где её искать.

```bash
cat > metricsapp.yaml <<'EOF'
apiVersion: v1
kind: Pod
metadata:
  name: metricsapp
  annotations:
    prometheus.io/scrape: "true"
    prometheus.io/port: "8080"
    prometheus.io/path: "/metrics"
spec:
  containers:
    - name: web
      image: busybox:1.37
      command: ["sh", "-c"]
      args:
        - |
          mkdir -p /www
          printf '# HELP demo_orders_total Orders processed.\n# TYPE demo_orders_total counter\ndemo_orders_total{shop="a"} 42\n' > /www/metrics
          cp /www/metrics /www/metrics.txt
          exec httpd -f -p 8080 -h /www
EOF
kubectl -n learn-16 apply -f metricsapp.yaml
kubectl -n learn-16 wait --for=condition=Ready pod/metricsapp --timeout=60s
sleep 75                                         # scrape_interval in this chart is 1 minute
kubectl -n learn-16 port-forward svc/prom-prometheus-server 9090:80 >/dev/null 2>&1 &
sleep 3
curl -s -G localhost:9090/api/v1/query --data-urlencode 'query=sum by (job)(up)'; echo
curl -s 'localhost:9090/api/v1/targets?scrapePool=kubernetes-pods' | grep -oE '"(health|lastError)":"[^"]*"'
```

```text
pod/metricsapp created
pod/metricsapp condition met
{"status":"success","data":{"resultType":"vector","result":[{"metric":{"job":"kubernetes-service-endpoints"},"value":[...,"5"]},{"metric":{"job":"prometheus"},"value":[...,"1"]},{"metric":{"job":"kubernetes-api-servers"},"value":[...,"1"]},{"metric":{"job":"kubernetes-nodes"},"value":[...,"1"]},{"metric":{"job":"kubernetes-nodes-cadvisor"},"value":[...,"1"]},{"metric":{"job":"kubernetes-pods"},"value":[...,"0"]}]}}
"lastError":"non-compliant scrape target sending blank Content-Type and no fallback_scrape_protocol specified for target"
"health":"down"
```

Цель `down`: Prometheus 3 требует заголовок `Content-Type`, а `httpd` не ставит его для файла без расширения. Для `metrics.txt` он есть:

```bash
MSYS_NO_PATHCONV=1 kubectl -n learn-16 exec metricsapp -- wget -S -qO- http://localhost:8080/metrics 2>&1 | grep -i content-type
MSYS_NO_PATHCONV=1 kubectl -n learn-16 exec metricsapp -- wget -S -qO- http://localhost:8080/metrics.txt 2>&1 | grep -i content-type
MSYS_NO_PATHCONV=1 kubectl -n learn-16 annotate pod metricsapp prometheus.io/path=/metrics.txt --overwrite
kubectl -n learn-16 get pod metricsapp -o jsonpath='{.metadata.annotations.prometheus\.io/path}{"\n"}'
```

```text
  Content-type: text/plain
pod/metricsapp annotated
/metrics.txt
```

Первая команда ничего не вывела: заголовка нет. `MSYS_NO_PATHCONV=1` перед `annotate` обязателен: без него Git Bash запишет в аннотацию `/C:/Program Files/Git/metrics.txt`, и Prometheus получит 404.

```bash
sleep 80
curl -s 'localhost:9090/api/v1/targets?scrapePool=kubernetes-pods' | grep -oE '"(scrapeUrl|health)":"[^"]*"'
curl -s -G localhost:9090/api/v1/query --data-urlencode 'query=demo_orders_total' | grep -oE '"(job|pod|shop)":"[^"]*"|"42"'
```

```text
"scrapeUrl":"http://10.244.0.230:8080/metrics.txt"
"health":"up"
"job":"kubernetes-pods"
"pod":"metricsapp"
"shop":"a"
"42"
```

## Часть 7. PromQL

```bash
q() { curl -s -G localhost:9090/api/v1/query --data-urlencode "query=$1"; echo; }   # helper
q 'count(kube_node_status_condition{condition="Ready",status="true"} == 1)'
q 'kube_pod_container_status_restarts_total{namespace="learn-16",pod="crash2"}' | grep -oE '"(container|pod)":"[^"]*"|"value":\[[^]]*\]'
q 'sum by (pod)(rate(container_cpu_usage_seconds_total{namespace="learn-16",container!=""}[5m]))'
q 'rate(container_cpu_usage_seconds_total{namespace="learn-16",pod="multi",container="app"}[1m])'
kill %1                                          # stop the Prometheus port-forward
```

```text
{"status":"success","data":{"resultType":"vector","result":[{"metric":{},"value":[1797704441.073,"1"]}]}}
"container":"c"
"pod":"crash2"
"value":[1797704441.147,"6"]
{"status":"success","data":{"resultType":"vector","result":[{"metric":{"pod":"multi"},"value":[...,"0.002115024806366818"]},{"metric":{"pod":"fb-7vjmj"},"value":[...,"0.0007625417951188186"]},...,{"metric":{"pod":"metricsapp"},"value":[...,"0.00011016499999999997"]}]}}
{"status":"success","data":{"resultType":"vector","result":[]}}
```

**Проверка:** одна готовая нода; у `crash2` растёт счётчик перезапусков; `rate()` с окном `[1m]` при опросе раз в минуту пуст: в окне меньше двух сэмплов.

## Часть 8. Grafana

```bash
helm repo add grafana-community https://grafana-community.github.io/helm-charts
helm repo update
cat > gvals.yaml <<'EOF'
adminPassword: learn-only        # practice cluster only
persistence: {enabled: false}
datasources:
  datasources.yaml:
    apiVersion: 1
    datasources:
    - name: Prometheus
      type: prometheus
      url: http://prom-prometheus-server.learn-16.svc
      access: proxy
      isDefault: true
EOF
helm install graf grafana-community/grafana --version 14.5.0 -n learn-16 -f gvals.yaml --wait --timeout 10m | grep STATUS
kubectl -n learn-16 port-forward svc/graf-grafana 3300:80 >/dev/null 2>&1 &
sleep 3
curl -s localhost:3300/api/health; echo
curl -s -u admin:learn-only localhost:3300/api/datasources; echo
```

```text
STATUS: deployed
{
  "database": "ok",
  "version": "13.3.1",
  "commit": "da3aa3ff574e7dbbf808c66b6daa744defed0441"
}
[{"id":1,"uid":"PBFA97CFB590B2093","orgId":1,"name":"Prometheus","type":"prometheus",...,"url":"http://prom-prometheus-server.learn-16.svc",...,"isDefault":true,"jsonData":{},"readOnly":true}]
```

Тот же запрос через Grafana (она проксирует его в Prometheus):

```bash
DS_UID=$(curl -s -u admin:learn-only localhost:3300/api/datasources | grep -o '"uid":"[^"]*"' | cut -d'"' -f4)
curl -s -u admin:learn-only "localhost:3300/api/datasources/proxy/uid/$DS_UID/api/v1/query?query=demo_orders_total" | grep -oE '"pod":"[^"]*"|"42"'
kill %1                                          # stop the Grafana port-forward
```

```text
"pod":"metricsapp"
"42"
```

Интерфейс Grafana открывается в браузере по адресу `http://localhost:3300` (логин `admin`, пароль `learn-only`), пока работает `port-forward`.

## Убрать за собой

```bash
jobs                                             # expect: no port-forward left
helm uninstall graf prom -n learn-16
kubectl delete namespace learn-16                # pods, DaemonSet, ConfigMap
helm repo remove prometheus-community grafana-community
cd ~ && rm -rf /tmp/k8s16
kubectl get namespace learn-16                   # expect: NotFound
```

```text
release "graf" uninstalled
release "prom" uninstalled
namespace "learn-16" deleted
"prometheus-community" has been removed from your repositories
"grafana-community" has been removed from your repositories
Error from server (NotFound): namespaces "learn-16" not found
```

Если `rm` пишет `Device or resource busy`, где-то ещё работает `port-forward`, запущенный из этой папки: остановите его (`kill %1` или закройте терминал) и повторите.

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- Предыдущий практикум: [автомасштабирование](../15-autoscaling/practice.ru.md)
