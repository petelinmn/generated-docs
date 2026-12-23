---
title: "RabbitMQ в Kubernetes: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 14-kubernetes
part: 3
tags: [rabbitmq, kubernetes, cluster-operator, statefulset, cert-manager, persistent-volume]
versions: "RabbitMQ 4.4.2; Cluster Operator 2.23.3; cert-manager 1.22.0; Kubernetes 1.34 (kind); Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# RabbitMQ в Kubernetes: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [08 · Кластеризация](../08-clustering/basics.ru.md), [13 · Внутреннее устройство](../13-internals/basics.ru.md); базовое знакомство с [Kubernetes](../../../kubernetes/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Интернет-магазин переезжает с одной виртуальной машины в Kubernetes. Брокер обязан пережить перезапуск пода, у узла должно быть постоянное имя, а данные не должны исчезать вместе с контейнером. Кластер из [модуля 08](../08-clustering/basics.ru.md) собирали руками, а [модуль 13](../13-internals/basics.ru.md#каталог-данных) показал: имя узла входит в путь к данным. В Kubernetes обе задачи берёт на себя специальная программа — оператор.

Модуль отвечает на три вопроса:

1. **Как RabbitMQ устроен в Kubernetes**: какие объекты создаёт оператор и зачем каждый из них.
2. **Как поднять кластер и подключиться к нему** из программы.
3. **Что происходит с данными**, когда под перезапускается, кластер масштабируется или удаляется.

После модуля можно развернуть кластер из трёх узлов одним манифестом, проверить, что сообщения переживают перезапуск пода, и назвать операции, которые приводят к потере данных. Следующий шаг — [продвинутая теория](advanced.ru.md): конфигурация, обновления, ограничения.

## Как устроен RabbitMQ в Kubernetes

Аналогия: гостиница с администратором. Постояльцы (брокеры) просто живут в номерах, а администратор (оператор) следит, чтобы номера были подготовлены, ключи выданы, а у выехавшего гостя номер достался тому же человеку по тому же имени. Оператор — это программа внутри Kubernetes, которая управляет сложным приложением вместо человека: читает описание желаемого состояния и приводит кластер к нему.

Несколько терминов Kubernetes, которые нужны дальше:

- **Под (pod)** — запущенный контейнер (или несколько) со своим сетевым адресом. Под смертен: при сбое или переносе на другую машину его заменяет новый с другим адресом.
- **StatefulSet** — контроллер для приложений с состоянием. Даёт подам **стабильные имена** (`demo-server-0`, `-1`, `-2`) и прикрепляет к каждому свой том: после пересоздания под с тем же именем получает тот же том.
- **PersistentVolumeClaim (PVC)** — запрос пода на постоянный том для хранения; том живёт дольше пода.
- **Headless-сервис** — сервис без общего адреса: DNS отдаёт адреса самих подов, и каждый под получает собственное DNS-имя.
- **CRD (custom resource definition)** — расширение Kubernetes новым типом объектов. Оператор RabbitMQ добавляет тип `RabbitmqCluster`.
- **cert-manager** — компонент, который выпускает TLS-сертификаты; оператору нужен для защиты своего webhook (проверки манифестов при применении).

```mermaid
flowchart LR
    U[Вы: kubectl apply RabbitmqCluster] --> OP[Оператор]
    OP --> STS[StatefulSet demo-server]
    OP --> SVC[Сервис demo: 5672 / 15672 / 15692]
    OP --> HL[Headless-сервис demo-nodes]
    OP --> SEC[Секреты: default-user, erlang-cookie]
    STS --> P0[Под demo-server-0 + PVC]
    STS --> P1[Под demo-server-1 + PVC]
    STS --> P2[Под demo-server-2 + PVC]
    HL -.DNS-имена узлов.-> P0
```

Идея в том, что кластер описывается одним объектом `RabbitmqCluster`: число реплик, ресурсы, размер тома, плагины. Всё остальное оператор создаёт и поддерживает сам. Имена узлов получаются из имён подов: `rabbit@demo-server-0.demo-nodes.learn-14` — имя пода, имя headless-сервиса и namespace. Они не меняются при перезапуске, поэтому узел находит свою папку с данными ([модуль 13](../13-internals/basics.ru.md#каталог-данных)).

## Подготовка

Нужны Docker, [kind](../../../kubernetes/overview.ru.md), `kubectl` и Python с `pika` ([модуль 01](../01-messaging-basics/basics.ru.md#подготовка)). Команды ниже выполняются в одноразовом кластере kind: оператор ставит CRD и кластерные права, на общем кластере их впервые не пробуют. Опыты идут в namespace `learn-14`.

Сначала cert-manager, затем оператор (версии зафиксированы: ссылки `latest` в рабочей системе недопустимы):

```bash
kubectl apply -f https://github.com/cert-manager/cert-manager/releases/download/v1.22.0/cert-manager.yaml
kubectl -n cert-manager rollout status deploy/cert-manager-webhook
kubectl apply -f https://github.com/rabbitmq/cluster-operator/releases/download/v2.23.3/cluster-operator.yml
kubectl -n rabbitmq-system rollout status deploy/rabbitmq-cluster-operator
```

Если оператор поставлен сразу после cert-manager, первое применение может закончиться ошибкой `x509: certificate signed by unknown authority`: cainjector ещё не внедрил сертификат в webhook. Подождите минуту и повторите последнюю пару команд: применение манифеста идемпотентно, под оператора после этого запускается.

Namespace и манифест кластера, файл `cluster.yaml`:

```yaml
apiVersion: rabbitmq.com/v1beta1
kind: RabbitmqCluster
metadata:
  name: demo
spec:
  replicas: 3
  image: rabbitmq:4.4.2-management
  resources:
    requests: {cpu: 100m, memory: 512Mi}
    limits: {memory: 512Mi}
  persistence:
    storage: 1Gi
```

Файл `k8s_utils.py` подключает Python-скрипты к кластеру через `kubectl port-forward`. Локальный порт 5673 выбран, чтобы не пересекаться с брокером `learn-rabbit` на 5672 ([модуль 01](../01-messaging-basics/basics.ru.md#подготовка)):

```python
"""Connection to the RabbitMQ cluster behind `kubectl port-forward`."""
import base64
import subprocess

import pika


def secret(key: str) -> str:
    # Read a key of the operator-generated secret and decode base64.
    out = subprocess.run(
        ["kubectl", "--context", "kind-learn", "-n", "learn-14", "get", "secret",
         "demo-default-user", "-o", f"jsonpath={{.data.{key}}}"],
        capture_output=True, text=True, check=True).stdout
    return base64.b64decode(out).decode()


def connect(port: int = 5673) -> pika.BlockingConnection:
    creds = pika.PlainCredentials(secret("username"), secret("password"))
    return pika.BlockingConnection(
        pika.ConnectionParameters("127.0.0.1", port, credentials=creds))
```

Контекст `kind-learn` — имя контекста кластера из окружения трека; при другом имени замените его.

## Первый кластер

Создайте namespace, примените манифест и дождитесь готовности всех реплик:

```bash
kubectl create namespace learn-14
kubectl -n learn-14 apply -f cluster.yaml
kubectl -n learn-14 wait rabbitmqcluster/demo --for=condition=AllReplicasReady --timeout=420s
kubectl -n learn-14 get rabbitmqcluster,sts,pods,svc,pvc,secret
```

Фрагмент вывода последней команды:

```text
NAME                                ALLREPLICASREADY   RECONCILESUCCESS   AGE
rabbitmqcluster.rabbitmq.com/demo   True               True               68s

statefulset.apps/demo-server   3/3   68s

pod/demo-server-0   1/1   Running   0   68s
pod/demo-server-1   1/1   Running   0   68s
pod/demo-server-2   1/1   Running   0   68s

service/demo         ClusterIP   10.96.219.49   <none>   5672/TCP,15672/TCP,15692/TCP
service/demo-nodes   ClusterIP   None           <none>   4369/TCP,25672/TCP

persistentvolumeclaim/persistence-demo-server-0   Bound   ...   1Gi   RWO   standard
persistentvolumeclaim/persistence-demo-server-1   Bound   ...   1Gi   RWO   standard
persistentvolumeclaim/persistence-demo-server-2   Bound   ...   1Gi   RWO   standard

secret/demo-default-user    Opaque   8
secret/demo-erlang-cookie   Opaque   1
```

Разбор:

- Один объект `RabbitmqCluster` превратился в StatefulSet `demo-server` с тремя подами: оператор создал их за ~70 секунд.
- Сервис `demo` (порты 5672 — AMQP, 15672 — management, 15692 — метрики Prometheus) — единый адрес для клиентов внутри кластера.
- Сервис `demo-nodes` с `None` в колонке адреса — headless: он нужен узлам, чтобы находить друг друга по DNS-именам.
- По одному PVC на под (`persistence-demo-server-N`): это каталог данных узла из [модуля 13](../13-internals/basics.ru.md#каталог-данных).
- Секрет `demo-default-user` хранит учётную запись, которую оператор сгенерировал при создании; `demo-erlang-cookie` — общий секрет узлов для связи друг с другом ([модуль 08](../08-clustering/basics.ru.md)).

Состояние кластера изнутри:

```bash
kubectl -n learn-14 exec demo-server-0 -c rabbitmq -- rabbitmq-diagnostics -q cluster_status
```

```text
Cluster name: demo
Disk Nodes
rabbit@demo-server-0.demo-nodes.learn-14
rabbit@demo-server-1.demo-nodes.learn-14
rabbit@demo-server-2.demo-nodes.learn-14

Running Nodes
rabbit@demo-server-0.demo-nodes.learn-14
rabbit@demo-server-1.demo-nodes.learn-14
rabbit@demo-server-2.demo-nodes.learn-14
```

Три узла, и у каждого имя из пода и headless-сервиса. Оператор записал в конфигурацию поиск соседей через API Kubernetes (`cluster_formation.peer_discovery_backend = rabbit_peer_discovery_k8s`) и режим `cluster_partition_handling = pause_minority` — тот самый, что описан в [модуле 08](../08-clustering/basics.ru.md): при разделении сети меньшинство приостанавливается.

## Доступ

Учётные данные оператор кладёт в секрет `demo-default-user`. Секрет содержит ключи `username`, `password`, `host`, `port`, `connection_string`, `provider`, `type` и `default_user.conf`. Логин и пароль у каждого кластера свои: они случайные.

Из кластера приложение подключается по имени сервиса `demo.learn-14.svc` и порту 5672, а логин и пароль берёт из этого секрета. С компьютера разработчика проще пробросить порт; контейнер `learn-rabbit` уже занимает 5672, поэтому локальный порт другой:

```bash
kubectl -n learn-14 port-forward pod/demo-server-1 5673:5672
```

Команда держит терминал: оставьте её работать в отдельном окне. Пробрасывается один под, а не сервис: `port-forward` на сервис выбирает под один раз и при его перезапуске обрывается.

## Данные переживают перезапуск пода

`publish.py` создаёт кворумную очередь ([модуль 07](../07-queue-types/basics.ru.md)) и публикует десять постоянных сообщений:

```python
"""Declare a quorum queue and publish 10 persistent messages."""
import pika

from k8s_utils import connect

conn = connect()
ch = conn.channel()
ch.confirm_delivery()  # wait for the broker's confirm for every message
ch.queue_declare("orders", durable=True, arguments={"x-queue-type": "quorum"})
for i in range(10):
    ch.basic_publish("", "orders", f"order-{i}".encode(),
                     pika.BasicProperties(delivery_mode=2))
ready = ch.queue_declare("orders", durable=True,
                         arguments={"x-queue-type": "quorum"}).method.message_count
print("published, ready =", ready)
conn.close()
```

`consume.py` читает всё, что есть в очереди:

```python
"""Read everything from the queue after the pod restart."""
from k8s_utils import connect

conn = connect()
ch = conn.channel()
bodies = []
while True:
    method, _, body = ch.basic_get("orders", auto_ack=True)
    if method is None:
        break
    bodies.append(body.decode())
print(len(bodies), bodies[:3], "...")
conn.close()
```

Порядок опыта: опубликовать, удалить под `demo-server-0`, дождаться готовности и прочитать.

```bash
python publish.py
kubectl -n learn-14 delete pod demo-server-0
kubectl -n learn-14 wait --for=condition=Ready pod/demo-server-0 --timeout=200s
python consume.py
```

Результат после перезапуска:

```text
10 ['order-0', 'order-1', 'order-2'] ...
```

Разбор:

- Все десять сообщений на месте. Кворумная очередь хранит копии на трёх узлах, и пока работают два из них (большинство), очередь доступна — именно поэтому подключались к `demo-server-1`, а не к удаляемому поду.
- Пересозданный под получил то же имя `demo-server-0` и тот же PVC. Его адрес мог измениться (в опыте — `10.244.0.50`), но имя узла осталось прежним, поэтому он вернулся в кластер как тот же узел и догнал очередь с остальных.
- Пока под пересоздавался (около минуты), команда `wait` блокировала терминал: узел поднимается не мгновенно. Команда `kubectl get pods` в это время показывала `Init:0/1` и затем `Running`.

Если подключаться к самому удаляемому поду, соединение оборвётся: клиент должен уметь переподключаться ([модуль 05](../05-reliability/basics.ru.md)).

## Масштабирование

Увеличить число узлов можно, изменив `replicas`:

```bash
kubectl -n learn-14 patch rabbitmqcluster demo --type merge -p '{"spec":{"replicas":5}}'
kubectl -n learn-14 wait rabbitmqcluster/demo --for=condition=AllReplicasReady --timeout=300s
```

Через две минуты `kubectl get pods` показывает пять подов (`demo-server-0 … -4`), а в `cluster_status` — по пять узлов в каждом разделе. Обратное действие оператор отказывается выполнять:

```bash
kubectl -n learn-14 patch rabbitmqcluster demo --type merge -p '{"spec":{"replicas":3}}'
kubectl -n learn-14 get events | grep -i scale
```

```text
Warning   UnsupportedOperation   rabbitmqcluster/demo   Cluster Scale down not supported; tried to scale cluster from 5 nodes to 3 nodes
```

Причина понятна по [модулю 08](../08-clustering/basics.ru.md): узел нельзя просто выключить, его очереди и данные нужно сначала переселить. StatefulSet остаётся на пяти репликах, пока вы не вернёте `replicas: 5` или не разберёте узлы вручную.

## Удаление кластера удаляет данные

```bash
kubectl -n learn-14 delete rabbitmqcluster demo
kubectl -n learn-14 get pods,pvc
```

После удаления объекта `RabbitmqCluster` поды и **тома PVC** переходят в состояние `Terminating`, а соответствующие тома выбранного класса хранения (с политикой `Delete`) освобождаются и удаляются. Вместе с ними исчезают сообщения и определения. Поэтому перед удалением экспортируйте определения и вычитайте нужные сообщения ([продвинутая теория](advanced.ru.md#устойчивость-и-удаление)).

Убрать за собой после модуля:

```bash
kubectl delete namespace learn-14
kubectl delete -f https://github.com/rabbitmq/cluster-operator/releases/download/v2.23.3/cluster-operator.yml
kubectl delete -f https://github.com/cert-manager/cert-manager/releases/download/v1.22.0/cert-manager.yaml
```

Остановите команду `port-forward` в её окне сочетанием Ctrl+C.

## Когда использовать

| Сценарий | Подходит? |
|---|---|
| Приложения уже в Kubernetes, нужен брокер рядом с ними | Подходит: оператор берёт на себя создание кластера, имена узлов и тома |
| Нужно воспроизводимое окружение: dev, staging, тест | Подходит: кластер описан одним манифестом |
| Критичный брокер, который администрирует отдельная команда на выделенных машинах | Спорно: можно и вне Kubernetes; выбирайте по процессам команды |
| Очень высокая нагрузка и жёсткие требования к задержке дисков | Осторожно: производительность зависит от класса хранения; проверьте под нагрузкой ([модуль 10](../10-performance/basics.ru.md)) |
| Один брокер для учёбы на ноутбуке | Не подходит: проще контейнер `docker run` из [модуля 01](../01-messaging-basics/basics.ru.md) |

| Критерий | Оператор (Cluster Operator) | Свой StatefulSet / Helm-чарт | Виртуальные машины |
|---|---|---|---|
| Создание кластера | один манифест `RabbitmqCluster` | вы сами пишете StatefulSet, сервисы, конфигурацию | вручную или скриптами |
| Имена узлов и тома | стабильные: делает оператор | на вашей ответственности | на вашей ответственности |
| Обновления версии | учитывают кворум очередей | нужно продумать самому | вручную |
| Уменьшение кластера | отклоняется | возможно, но опасно | вручную |
| Гибкость | в рамках полей CRD | любая | любая |

Для Kafka в Kubernetes аналог — оператор Strimzi: задача та же ([Kafka в Kubernetes](../../../kafka/modules/14-kubernetes/basics.ru.md)), а стабильные имена и тома нужны по тем же причинам.

## Попробуйте сами

<details>
<summary>1. Удалите под <code>demo-server-2</code> вместо <code>demo-server-0</code> и подключитесь к нему же через port-forward. Что произойдёт?</summary>

Туннель оборвётся вместе с подом: `port-forward` привязан к конкретному поду и сам не переподключается. После готовности нового пода команду нужно запустить заново. Данные не пропадут: кворумная очередь хранилась на трёх узлах.

</details>

<details>
<summary>2. Увеличьте <code>memory</code> в <code>resources</code> до 1Gi и примените манифест. Что делает оператор?</summary>

Оператор меняет шаблон StatefulSet, и поды пересоздаются по очереди (стратегия `RollingUpdate`), пока кластер остаётся доступным. Перед остановкой узла запускается проверка, что очереди сохранят кворум ([продвинутая теория](advanced.ru.md#остановка-и-обновление)).

</details>

<details>
<summary>3. Почему в опыте с перезапуском использовался <code>delivery_mode=2</code> и кворумная очередь, а не просто очередь?</summary>

Сообщение должно быть и постоянным, и лежать в долговечной очереди, иначе оно не восстановится после перезапуска ([модуль 03](../03-queues-and-delivery/basics.ru.md)). Кворумная очередь к тому же хранит копии на трёх узлах и остаётся доступной, пока жив большинство.

</details>

## Типичные ошибки новичков

- ❌ Применять манифест оператора без cert-manager → ✅ сначала cert-manager: без него не создаётся сертификат webhook и под оператора не стартует.
- ❌ Ссылки `latest` для установки в рабочей системе → ✅ фиксированные версии оператора и образа RabbitMQ.
- ❌ Подключаться через `port-forward` на сервис и ждать, что он переживёт перезапуск пода → ✅ клиентам внутри кластера адрес `demo.<namespace>.svc`, для отладки — туннель на конкретный под.
- ❌ Считать уменьшение `replicas` обратимым действием → ✅ оператор его отклоняет; планируйте размер заранее.
- ❌ Удалять `RabbitmqCluster` как обычный объект → ✅ это удаляет данные; сначала экспортировать определения и сообщения.
- ❌ Брать логин и пароль «guest/guest» → ✅ учётные данные генерируются и лежат в секрете `<имя>-default-user`.

## Итоги

- Оператор превращает один объект `RabbitmqCluster` в StatefulSet, сервисы, секреты и тома; ему нужен cert-manager.
- StatefulSet даёт подам стабильные имена и тома: узел возвращается под тем же именем к тем же данным ([модуль 13](../13-internals/basics.ru.md#каталог-данных)).
- Кворумная очередь и постоянные сообщения пережили удаление пода: все десять сообщений оказались на месте.
- Число реплик можно увеличить, а уменьшение оператор отклоняет событием `UnsupportedOperation`.
- Удаление `RabbitmqCluster` удаляет тома и данные; перед этим делают экспорт.

**Дальше:** базовый материал трека закончен. Конфигурация, плагины, обновления и устойчивость — в [продвинутой теории](advanced.ru.md), а проверить себя можно в [квизе](quiz.ru.md) и [упражнениях](exercises.ru.md).

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — конфигурация, обновления, масштабирование
- До этого: [08 · Кластеризация](../08-clustering/basics.ru.md), [13 · Внутреннее устройство](../13-internals/basics.ru.md)
- Аналог: [Kubernetes](../../../kubernetes/overview.ru.md)

## Источники

- [RabbitMQ Cluster Operator for Kubernetes](https://www.rabbitmq.com/kubernetes/operator/operator-overview)
- [Installing RabbitMQ Cluster Operator](https://www.rabbitmq.com/kubernetes/operator/install-operator)
- [Using RabbitMQ Cluster Operator](https://www.rabbitmq.com/kubernetes/operator/using-operator)
- [cert-manager: Installation](https://cert-manager.io/docs/installation/)
