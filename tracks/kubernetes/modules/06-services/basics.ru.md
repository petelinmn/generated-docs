---
title: "Service и сеть: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 06-services
part: 1
tags: [service, clusterip, dns, endpointslice, load-balancing, port-forward]
versions: "Kubernetes 1.37.0 (kind v0.34, CoreDNS, kube-proxy iptables), kubectl 1.36.1"
status: draft
updated: 2026-12-24
---

# Service и сеть: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/) · [6. Тесты](code/tests/)

**Пререквизиты:** [05 · Deployment и ReplicaSet](../05-deployments/overview.ru.md) · **Время:** ~2 ч

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Все примеры выполнены в kind (Kubernetes 1.37.0), namespace `learn-06`: `kubectl create namespace learn-06`.

## О чём этот модуль

[Модуль 05](../05-deployments/basics.ru.md) научил запускать несколько реплик приложения, но у каждой свой IP-адрес, и он меняется при каждой замене Pod'а. Клиентам нужен постоянный адрес и распределение трафика между живыми репликами. Эту задачу решает Service.

К концу модуля читатель умеет:

- описать Service и связать его с Pod'ами через `selector` и `targetPort`;
- объяснить, как кластер находит Service по DNS-имени;
- читать EndpointSlice, чтобы понять, кто стоит за Service;
- найти причину, если Service не отвечает: опечатка в селекторе, неверный порт, неготовые Pod'ы.

## Зачем это нужно

Под получает IP при создании и теряет его при удалении. Если приложение A обращается к приложению B по IP пода, всё сломается при первой же выкатке. Service решает это: у него постоянный адрес и имя, а за ним скрываются актуальные поды.

## Приложение для опытов

**Код:** [`examples/01-app.yaml`](code/examples/01-app.yaml)

Deployment на 3 реплики. Каждый под отвечает своим именем хоста, поэтому видно, какой экземпляр ответил:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  replicas: 3
  selector: {matchLabels: {app: web}}
  template:
    metadata: {labels: {app: web}}
    spec:
      containers:
        - name: nginx
          image: nginx:1.29
          ports:
            - {name: http, containerPort: 80}
          command: ["sh", "-c", "echo \"hello from $(hostname)\" > /usr/share/nginx/html/index.html; exec nginx -g 'daemon off;'"]
---
apiVersion: v1
kind: Pod
metadata: {name: client}
spec:
  containers:
    - {name: c, image: alpine:3.22, command: ["sleep", "3600"]}
```

Здесь порт контейнера назван `http`: на имя можно ссылаться из Service. Под `client` нужен, чтобы обращаться к Service изнутри кластера.

## Манифест Service

**Код:** [`examples/02-service.yaml`](code/examples/02-service.yaml)

```yaml
apiVersion: v1
kind: Service
metadata:
  name: web
spec:
  selector:
    app: web
  ports:
    - name: http
      port: 80
      targetPort: http
```

- `selector` — метки подов, на которые идёт трафик (должны совпадать с метками шаблона пода).
- `port` — порт самого Service.
- `targetPort` — порт контейнера (число или имя порта).
- Тип по умолчанию — `ClusterIP`.

```text
$ kubectl -n learn-06 get svc web -o wide
NAME   TYPE        CLUSTER-IP     EXTERNAL-IP   PORT(S)   AGE   SELECTOR
web    ClusterIP   10.96.37.242   <none>        80/TCP    1s    app=web
```

ClusterIP `10.96.37.242` взят из диапазона `10.96.0.0/16` (`--service-cluster-ip-range` у API server в kind, [модуль 02](../02-architecture/expert.ru.md#конвейер-запроса)).

## Endpoints: какие поды за Service

Kubernetes ведёт для Service список адресов готовых подов:

```text
$ kubectl -n learn-06 get endpointslices -l kubernetes.io/service-name=web
NAME        ADDRESSTYPE   PORTS   ENDPOINTS                             AGE
web-574j6   IPv4          80      10.244.0.34,10.244.0.35,10.244.0.33   1s
$ kubectl -n learn-06 get endpoints web
Warning: v1 Endpoints is deprecated in v1.33+; use discovery.k8s.io/v1 EndpointSlice
NAME   ENDPOINTS                                      AGE
web    10.244.0.33:80,10.244.0.34:80,10.244.0.35:80   1s
```

Это IP трёх подов. Объект `Endpoints` устарел (предупреждение в выводе), актуальный объект — `EndpointSlice`. Если endpoints пусты, у Service нет подходящих готовых подов.

## Балансировка

**Код:** [`examples/03-balancing-and-dns.sh`](code/examples/03-balancing-and-dns.sh)

Десять запросов из пода `client` по имени Service:

```text
$ for i in $(seq 1 10); do kubectl -n learn-06 exec client -- wget -qO- -T 3 http://web; done | sort | uniq -c
      3 hello from web-8678fd4948-5p9dp
      2 hello from web-8678fd4948-7xm64
      5 hello from web-8678fd4948-hb7n7
```

Запросы разошлись по трём подам неравномерно (3, 2 и 5): выбор пода случайный, а не по кругу. При большем числе запросов распределение выравнивается.

## DNS: как найти Service по имени

**Код:** [`examples/03-balancing-and-dns.sh`](code/examples/03-balancing-and-dns.sh)

CoreDNS даёт каждому Service имя `<сервис>.<namespace>.svc.cluster.local`. Все четыре формы работают из пода в том же namespace:

```text
web -> hello from web-8678fd4948-7xm64
web.learn-06 -> hello from web-8678fd4948-7xm64
web.learn-06.svc -> hello from web-8678fd4948-hb7n7
web.learn-06.svc.cluster.local -> hello from web-8678fd4948-hb7n7
```

Короткое имя `web` работает благодаря настройкам DNS пода:

```text
$ kubectl -n learn-06 exec client -- cat /etc/resolv.conf
search learn-06.svc.cluster.local svc.cluster.local cluster.local
nameserver 10.96.0.10
options ndots:5
```

`nameserver 10.96.0.10` — это ClusterIP самого CoreDNS, `search` — список суффиксов, которые подставляются к короткому имени. Из **другого** namespace короткое имя не сработает: нужен `web.learn-06` (подробности — в [экспертной теории](expert.ru.md#подвох-короткое-имя-работает-только-в-своём-namespace)).

```text
$ kubectl -n learn-06 exec client -- nslookup web.learn-06.svc.cluster.local
Name:	web.learn-06.svc.cluster.local
Address: 10.96.37.242
```

## Стабильный адрес

Удалим все поды Deployment: их IP сменятся, ClusterIP — нет.

```text
$ kubectl -n learn-06 get svc web -o jsonpath='{.spec.clusterIP}{"\n"}'
10.96.37.242
$ kubectl -n learn-06 delete pod -l app=web --now
$ kubectl -n learn-06 get svc web -o jsonpath='{.spec.clusterIP}{"\n"}'
10.96.37.242
$ kubectl -n learn-06 get endpoints web
NAME   ENDPOINTS                                      AGE
web    10.244.0.39:80,10.244.0.40:80,10.244.0.41:80   63s
```

Адрес Service остался прежним, а endpoints обновились (были `.33`, `.34`, `.35`, стали `.39`, `.40`, `.41`).

## Доступ с вашей машины: port-forward

ClusterIP виден только внутри кластера. Для опытов используйте проброс порта к Service:

```text
$ kubectl -n learn-06 port-forward svc/web 18080:80 &
$ curl -s localhost:18080
hello from web-8678fd4948-5tgw5
```

`port-forward` на Service выбирает один из подов и соединяет вас с ним; это отладочный инструмент, не способ публикации приложения.

## Сценарий: Service не отвечает

Команда магазина развернула Deployment `web` (2 реплики) и Service `web`, но клиентский Pod получает отказ. Файл содержит две ошибки сразу: в селекторе Service опечатка (`webb` вместо `web`) и неверный `targetPort: 8080` (nginx слушает порт 80, помеченный в Pod'е именем `http`):

```yaml
apiVersion: v1
kind: Service
metadata: {name: web}
spec:
  selector: {app: webb}          # typo
  ports:
    - {name: http, port: 80, targetPort: 8080}   # wrong port
```

Диагностика идёт от Service к Pod'ам:

```text
$ kubectl -n learn-s06 get endpointslices -l kubernetes.io/service-name=web
NAME        ADDRESSTYPE   PORTS     ENDPOINTS   AGE
web-tv2pv   IPv4          <unset>   <unset>     2s
$ kubectl -n learn-s06 exec client -- wget -qO- -T 3 http://web
wget: can't connect to remote host (10.96.48.223): Connection refused
$ kubectl -n learn-s06 describe svc web | grep -E "Selector|Endpoints|TargetPort"
Selector:                 app=webb
TargetPort:               8080/TCP
Endpoints:
```

После исправления селектора на `app: web`:

```text
$ kubectl -n learn-s06 get endpointslices -l kubernetes.io/service-name=web
NAME        ADDRESSTYPE   PORTS   ENDPOINTS                 AGE
web-tv2pv   IPv4          8080    10.244.0.26,10.244.0.27   13s
$ kubectl -n learn-s06 exec client -- wget -qO- -T 3 http://web
wget: can't connect to remote host (10.96.48.223): Connection refused
```

После исправления порта на `targetPort: http` (по имени порта контейнера):

```text
$ kubectl -n learn-s06 get endpointslices -l kubernetes.io/service-name=web --no-headers
web-tv2pv   IPv4   80   10.244.0.26,10.244.0.27   1m
$ kubectl -n learn-s06 exec client -- wget -qO- -T 3 http://web | grep -o "<title>.*</title>"
<title>Welcome to nginx!</title>
```

### Разбор

- С опечаткой в селекторе список адресов пуст (`<unset>`): под селектор не подходит ни один Pod. Ошибка на стороне клиента — `Connection refused`. Пустой `ENDPOINTS` — первый признак неверного `selector`.
- После исправления селектора адреса появились, но соединение всё ещё отказано: трафик идёт на порт 8080, который никто не слушает. Это другая причина тех же симптомов: об этом говорит колонка `PORTS` (`8080`).
- Указание `targetPort: http` ссылается на имя порта в Pod'е и избавляет от рассинхронизации номеров: при смене порта контейнера Service менять не нужно.
- Правило диагностики: `get endpointslices` (есть ли адреса и какие порты) → `describe svc` (селектор, порты) → `get pods --show-labels` (совпадают ли метки) → вызов из Pod'а в кластере.

## Неготовые Pod'ы

Service отправляет трафик только готовым Pod'ам. Проверка: у Deployment добавлена проба готовности с несуществующим путём `/nope`. Через несколько секунд новый Pod `0/1 Running`, а срез адресов отмечает его признаком готовности:

```text
$ kubectl -n learn-s06 get endpointslices -l kubernetes.io/service-name=web \
    -o jsonpath='{range .items[0].endpoints[*]}{.addresses[0]} ready={.conditions.ready}{"\n"}{end}'
10.244.0.26 ready=true
10.244.0.27 ready=true
10.244.0.29 ready=false
```

Шесть запросов подряд от клиента завершились успешно: неготовый Pod `10.244.0.29` трафика не получал, а старые две реплики продолжали отвечать. Старый объект `Endpoints` показывает то же разделение полями `addresses` и `notReadyAddresses`. Поэтому Pod, который не прошёл проверку готовности, не ломает сервис — это защита, на которой держатся безопасные обновления ([модуль 11](../11-probes-and-resources/basics.ru.md)).

## Когда что использовать

| Задача | Тип | Почему |
|---|---|---|
| вызовы между сервисами внутри кластера | `ClusterIP` (по умолчанию) | стабильный виртуальный адрес и DNS-имя |
| доступ снаружи для отладки | `kubectl port-forward` | временно, без публикации |
| простой доступ снаружи на порт узла | `NodePort` | открывает порт на каждом узле |
| публичный адрес в облаке | `LoadBalancer` | облако создаёт балансировщик |
| HTTP-маршрутизация по хостам и путям | Ingress или Gateway API ([модуль 09](../09-ingress-and-gateway-api/basics.ru.md)) | один вход для многих сервисов |
| прямой доступ к каждому Pod'у (StatefulSet) | headless Service (`clusterIP: None`) | DNS возвращает адреса Pod'ов |
| внешний сервис под внутренним именем | `ExternalName` | CNAME на внешний адрес |

Сравнение: в Docker Compose сервисы находят друг друга по имени во внутренней сети, но живут на одном хосте. Service в Kubernetes даёт то же на уровне кластера и добавляет балансировку и учёт готовности. Облачные балансировщики и service mesh (Istio, Linkerd) строятся поверх этой модели ([трек microservices](../../../microservices/overview.ru.md)).

## Попробуйте сами

1. Намеренно сделайте опечатку в `selector` Service. Что покажут `get endpointslices` и вызов клиента?
2. Исправьте селектор, но оставьте неверный `targetPort`. Какой симптом и где его причина?
3. Добавьте к Deployment проверку готовности с несуществующим путём. Получит ли неготовый Pod трафик?
4. Почему `ping web` из Pod'а не работает, а `wget` работает?

<details>
<summary>Ответы</summary>

1. `ENDPOINTS <unset>` и `Connection refused`: под селектор не подходит ни один Pod.
2. Адреса есть (колонка `PORTS` показывает `8080`), но вызов тоже даёт `Connection refused`: на порту 8080 в контейнере никто не слушает. Причина — неверный `targetPort`.
3. Нет: в срезе адресов он отмечен `ready=false`, а запросы идут только к двум готовым Pod'ам.
4. ClusterIP — виртуальный адрес: он существует только как правила перенаправления TCP/UDP-портов Service, ICMP-ответа (ping) нет, а соединение на порт 80 перенаправляется на Pod.

</details>

## Ошибки новичка

- ❌ Обращаться к подам по IP → ✅ использовать имя Service: IP пода меняется.
- ❌ Пинговать ClusterIP → ✅ это виртуальный адрес: `ping` теряет 100% пакетов (проверяйте порт, например `wget` или `nc`).
- ❌ Опечатка в `selector` или неверный `targetPort` → ✅ соединение отклоняется (`Connection refused`); проверьте `get endpoints`.
- ❌ Ждать, что короткое имя работает из другого namespace → ✅ использовать `сервис.namespace`.
- ❌ Выставлять приложение наружу через ClusterIP → ✅ нужен NodePort, LoadBalancer или Ingress.

## Итоги

- Service даёт группе Pod'ов постоянный адрес и DNS-имя `<service>.<namespace>.svc.cluster.local`.
- Pod'ы выбираются по `selector`; `port` — порт Service, `targetPort` — порт контейнера (число или имя).
- Список адресов Service — EndpointSlice: пустой список указывает на опечатку в селекторе, чужой порт — на неверный `targetPort`.
- Трафик получают только готовые Pod'ы; неготовые отмечены `ready=false`.
- ClusterIP виден только в кластере; наружу трафик выводят NodePort, LoadBalancer или Ingress.

**Дальше:** приложениям нужны настройки и секреты, которые не зашиваются в образ. [Модуль 07](../07-config-and-secrets/basics.ru.md) показывает ConfigMap и Secret и способы передачи их в Pod.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — NodePort, LoadBalancer, headless, поломки
- Предыдущий модуль: [05 · Deployment и ReplicaSet](../05-deployments/overview.ru.md)
- Компоненты сети: [02 · Архитектура Kubernetes](../02-architecture/overview.ru.md)
- Фундамент: [трек Linux](../../../linux/overview.ru.md)

## Источники

- [Service](https://kubernetes.io/docs/concepts/services-networking/service/)
- [EndpointSlices](https://kubernetes.io/docs/concepts/services-networking/endpoint-slices/)
- [DNS for Services and Pods](https://kubernetes.io/docs/concepts/services-networking/dns-pod-service/)
- [Connecting Applications with Services](https://kubernetes.io/docs/tutorials/services/connect-applications-service/)
- [Use Port Forwarding to Access Applications](https://kubernetes.io/docs/tasks/access-application-cluster/port-forward-access-application-cluster/)
