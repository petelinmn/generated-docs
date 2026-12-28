---
title: "Kafka в Kubernetes: базовая теория"
lang: ru
track: kafka
kind: module
doc: basics
slug: 14-kubernetes
part: 3
tags: [kafka, kubernetes, strimzi, operator, statefulset]
versions: "Apache Kafka 4.3.1; Strimzi 1.4.0; Kubernetes 1.34 (kind)"
status: draft
updated: 2026-12-28
---

# Kafka в Kubernetes: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [07 · Репликация и доступность](../07-replication-and-availability/basics.ru.md), [11 · Безопасность](../11-security/basics.ru.md); знание основ [Kubernetes](../../../kubernetes/overview.ru.md) (под, том, namespace) · **Время:** ~2 ч

## О чём этот модуль

Приложения магазина уже работают в Kubernetes, и Kafka хочется держать рядом, под тем же управлением. Но Kafka — не обычное «безгосударственное» приложение: у каждого брокера своя личность (номер), свой диск с данными и адрес, который он сообщает клиентам. Если запустить брокеры как обычные поды, при перезапуске они потеряют диск или имя, и кластер развалится. Нужен способ описать кластер Kafka как объект Kubernetes и поручить программе-оператору следить за ним.

Модуль отвечает на вопросы:

1. **Почему Kafka трудно запускать в Kubernetes** и что для этого нужно?
2. **Что такое оператор Strimzi** и какие объекты он добавляет?
3. **Как описать кластер, тему и пользователя** манифестами и проверить, что права работают?

Опираться придётся на [репликацию](../07-replication-and-availability/basics.ru.md) (три брокера и `min.insync.replicas=2`) и [безопасность](../11-security/basics.ru.md) (TLS и права на тему и группу). После модуля вы развернёте трёхброкерный кластер в Kubernetes, создадите тему и пользователей манифестами и убедитесь, что брокер переживает перезапуск пода вместе с данными.

## Почему Kafka неудобна для Kubernetes

Обычный под в Kubernetes взаимозаменяем: упал — запустили новый, на другом узле, с чистым диском, под новым именем. Брокеру Kafka это не подходит:

- **Личность.** У брокера есть номер (`node.id`), под которым он числится в кластере и в списках реплик партиций ([модуль 07](../07-replication-and-availability/basics.ru.md)). После перезапуска он должен вернуться с тем же номером.
- **Данные.** Диск брокера хранит журналы партиций ([модуль 13](../13-internals/basics.ru.md)). Потеря диска — это повторная репликация всех партиций. Диск должен пережить перезапуск пода: нужны постоянные тома (PersistentVolume).
- **Адрес.** Клиент после подключения идёт к брокерам по адресам, которые они сами объявили (advertised listeners). У каждого брокера должен быть стабильный адрес, достижимый для клиентов.
- **Порядок перезапуска.** Нельзя перезапускать брокеры одновременно: должно хватать синхронных реплик ([`min.insync.replicas`](../07-replication-and-availability/basics.ru.md#acks-и-mininsyncreplicas)).

Для таких приложений в Kubernetes есть StatefulSet (набор подов с постоянными именами и томами), но настроить вручную сертификаты, ACL, обновления и перезапуск по очереди — сложно. Эту работу берёт на себя **оператор** — программа, которая запускается в кластере и приводит его в соответствие с описанием. Для Kafka самый распространённый — **Strimzi** (открытый проект).

Аналогия — управляющая компания дома. Вы подаёте заявку («три брокера по 100 ГБ, шифрование включено»), а управляющая сама заселяет, чинит и обновляет жильцов по очереди, не выселяя всех сразу.

```mermaid
flowchart TB
    U[Вы: манифесты YAML] --> API[Kubernetes API]
    API --> O[Оператор Strimzi<br/>следит за ресурсами Kafka]
    O --> B[Брокеры: 3 пода<br/>с постоянными томами]
    O --> C[Контроллеры: 3 пода<br/>с постоянными томами]
    O --> E[Entity Operator]
    E --> TO[Topic Operator:<br/>KafkaTopic → темы]
    E --> UO[User Operator:<br/>KafkaUser → пользователи, ACL]
```

Strimzi добавляет в Kubernetes новые типы объектов (CRD, [пользовательские ресурсы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)):

| Ресурс | Что описывает |
|---|---|
| `Kafka` | кластер: версия Kafka, listeners, авторизация, настройки |
| `KafkaNodePool` | группа узлов с одной ролью (брокеры или контроллеры), числом реплик и томами |
| `KafkaTopic` | тема: партиции, реплики, настройки |
| `KafkaUser` | пользователь: способ входа и права (ACL) |

## Адреса брокеров

Прежде чем разворачивать кластер, стоит понять главный источник проблем с доступом. Клиент подключается к **bootstrap-адресу**, получает метаданные кластера и дальше обращается к брокерам по тем адресам, которые они объявили:

`advertised.py`:

```python
from confluent_kafka.admin import AdminClient

admin = AdminClient({"bootstrap.servers": "localhost:9092"})
metadata = admin.list_topics(timeout=10)
for broker in metadata.brokers.values():
    print("broker", broker.id, "advertises", f"{broker.host}:{broker.port}")
```

```text
broker 1 advertises localhost:9092
```

Брокер из [модуля 01](../01-kafka-basics/basics.ru.md#подготовка) объявил `localhost:9092`: для клиента на той же машине это верно. Если бы он объявил внутренний адрес, который клиенту недоступен, подключение к bootstrap-адресу прошло бы, а запись и чтение зависли бы на обращении к брокеру. Это самая частая ошибка при доступе к Kafka извне кластера Kubernetes; Strimzi даёт для этого разные типы слушателей ([продвинутая теория](advanced.ru.md)). В этом модуле клиенты работают внутри кластера.

## Подготовка

Нужны кластер Kubernetes (в примерах — учебный kind-кластер, контекст `kind-learn`; см. [Kubernetes](../../../kubernetes/overview.ru.md)) и `kubectl`. Все ресурсы создаются в отдельном namespace:

```bash
kubectl create namespace learn-14
```

```text
namespace/learn-14 created
```

## Установка Strimzi

Манифест оператора скачивается из релиза Strimzi; в нём namespace по умолчанию заменяется на свой. Оператор ставится в namespace `learn-14` и следит за ним же. В рабочей среде всегда ставьте конкретный релиз, а не `latest`:

```bash
curl -sL https://github.com/strimzi/strimzi-kafka-operator/releases/download/1.4.0/strimzi-cluster-operator-1.4.0.yaml \
  | sed 's/namespace: .*/namespace: learn-14/' | kubectl create -f - -n learn-14
kubectl wait deployment/strimzi-cluster-operator --for=condition=Available --timeout=240s -n learn-14
```

```text
...
customresourcedefinition.apiextensions.k8s.io/kafkabridges.kafka.strimzi.io created
deployment.apps/strimzi-cluster-operator condition met
```

Создались определения новых типов объектов (CRD), роли доступа и deployment оператора. Оператор версии 1.4.0 поддерживает Kafka 4.3.0, 4.3.1, 4.3.2 и 4.4.0 (список образов в настройках его deployment); для выбранной в примерах версии Kafka 4.3.1 образ — `quay.io/strimzi/kafka:1.4.0-kafka-4.3.1`.

## Кластер

Кластер описывают тремя объектами в одном файле `cluster.yaml`: два пула узлов и сам `Kafka`.

```yaml
apiVersion: kafka.strimzi.io/v1
kind: KafkaNodePool
metadata:
  name: controller
  labels:
    strimzi.io/cluster: my-cluster
spec:
  replicas: 3
  roles: [controller]
  storage:
    type: jbod
    volumes:
      - id: 0
        type: persistent-claim
        size: 1Gi
        kraftMetadata: shared
---
apiVersion: kafka.strimzi.io/v1
kind: KafkaNodePool
metadata:
  name: broker
  labels:
    strimzi.io/cluster: my-cluster
spec:
  replicas: 3
  roles: [broker]
  storage:
    type: jbod
    volumes:
      - id: 0
        type: persistent-claim
        size: 5Gi
        kraftMetadata: shared
---
apiVersion: kafka.strimzi.io/v1
kind: Kafka
metadata:
  name: my-cluster
spec:
  kafka:
    version: 4.3.1
    metadataVersion: 4.3-IV0
    listeners:
      - name: tls
        port: 9093
        type: internal
        tls: true
        authentication:
          type: tls
    authorization:
      type: simple
    config:
      default.replication.factor: 3
      min.insync.replicas: 2
      offsets.topic.replication.factor: 3
      transaction.state.log.replication.factor: 3
      transaction.state.log.min.isr: 2
  entityOperator:
    topicOperator: {}
    userOperator: {}
```

Разбор манифеста:

- `KafkaNodePool` описывает группу узлов **одной роли**: три **контроллера** (хранят метаданные кластера, образуют кворум, [модуль 07](../07-replication-and-availability/basics.ru.md)) и три **брокера** (хранят данные). Метка `strimzi.io/cluster: my-cluster` связывает пул с кластером. Размеры томов в примере учебные (1 ГБ и 5 ГБ); в рабочей системе брокерам дают сотни гигабайт.
- `storage: jbod` с `persistent-claim` — у каждого пода постоянный том (PersistentVolumeClaim); он переживает перезапуск пода.
- `Kafka` задаёт версию, один внутренний слушатель `tls` на порту 9093 с шифрованием и входом по сертификату клиента, авторизацию `simple` (ACL, [модуль 11](../11-security/basics.ru.md)) и настройки надёжности: три реплики, `min.insync.replicas: 2`.
- `entityOperator` включает два помощника: Topic Operator и User Operator (ниже).

Применение и проверка:

```bash
kubectl apply -f cluster.yaml -n learn-14
kubectl wait kafka/my-cluster --for=condition=Ready --timeout=600s -n learn-14
kubectl get kafka,kafkanodepool,pods -n learn-14
```

```text
kafka.kafka.strimzi.io/my-cluster   True    4.3.1   4.3-IV0
kafkanodepool.kafka.strimzi.io/broker       3   ["broker"]       [0,1,2]
kafkanodepool.kafka.strimzi.io/controller   3   ["controller"]   [3,4,5]
my-cluster-broker-0                         1/1   Running
my-cluster-broker-1                         1/1   Running
my-cluster-broker-2                         1/1   Running
my-cluster-controller-3                     1/1   Running
my-cluster-controller-4                     1/1   Running
my-cluster-controller-5                     1/1   Running
my-cluster-entity-operator-…                2/2   Running
strimzi-cluster-operator-…                  1/1   Running
```

(Вывод сокращён: часть колонок опущена.) Разбор:

- Кластер `Ready=True`, Kafka 4.3.1. Первый запуск занимает несколько минут: скачивается образ Kafka (около 450 МБ).
- Брокеры получили номера 0, 1, 2, контроллеры — 3, 4, 5: у каждого пода постоянное имя и номер.
- Entity Operator — под из двух контейнеров (Topic Operator и User Operator).

## Темы и пользователи

Тему и пользователей описывают такими же манифестами, а операторы приводят кластер в соответствие.

`topic.yaml`:

```yaml
apiVersion: kafka.strimzi.io/v1
kind: KafkaTopic
metadata:
  name: orders
  labels:
    strimzi.io/cluster: my-cluster
spec:
  partitions: 12
  replicas: 3
  config:
    retention.ms: 604800000
```

`user.yaml` — пользователи `billing` (служба доставки читает заказы) и `shop` (магазин пишет):

```yaml
apiVersion: kafka.strimzi.io/v1
kind: KafkaUser
metadata:
  name: billing
  labels:
    strimzi.io/cluster: my-cluster
spec:
  authentication:
    type: tls
  authorization:
    type: simple
    acls:
      - resource: {type: topic, name: orders}
        operations: [Read, Describe]
      - resource: {type: group, name: billing}
        operations: [Read]
---
apiVersion: kafka.strimzi.io/v1
kind: KafkaUser
metadata:
  name: shop
  labels:
    strimzi.io/cluster: my-cluster
spec:
  authentication:
    type: tls
  authorization:
    type: simple
    acls:
      - resource: {type: topic, name: orders}
        operations: [Write, Describe]
```

```bash
kubectl apply -f topic.yaml -f user.yaml -n learn-14
kubectl get kafkatopic,kafkauser -n learn-14
kubectl get secret billing shop -n learn-14
```

```text
kafkatopic.kafka.strimzi.io/orders   my-cluster   12   3   True
kafkauser.kafka.strimzi.io/billing   my-cluster   tls   simple   True
kafkauser.kafka.strimzi.io/shop      my-cluster   tls   simple   True
NAME      TYPE     DATA   AGE
billing   Opaque   5      20s
shop      Opaque   5      20s
```

Тема создана с 12 партициями и 3 репликами, пользователи готовы. Для каждого `KafkaUser` User Operator выпустил **сертификат клиента** и положил его в секрет с тем же именем (ключи — `user.crt`, `user.key`, хранилище `user.p12` и пароль к нему `user.password`). Пользователь Kafka называется по полю в сертификате: `CN=billing`. Права соответствуют [модулю 11](../11-security/basics.ru.md): `billing` читает тему и группу, `shop` пишет в тему. Менять эти же темы и права в обход ресурсов не стоит: оператор вернёт значения из манифеста.

## Проверка прав

Запустим вспомогательный под с образом Kafka, в который смонтированы секреты пользователей и сертификат центра сертификации кластера (секрет `my-cluster-cluster-ca-cert`), и настроим для каждого пользователя файл клиента.

`client-pod.yaml`:

```yaml
apiVersion: v1
kind: Pod
metadata:
  name: client
spec:
  containers:
    - name: kafka
      image: quay.io/strimzi/kafka:1.4.0-kafka-4.3.1
      command: [sleep, "3600"]
      volumeMounts:
        - {name: billing, mountPath: /certs/billing, readOnly: true}
        - {name: shop, mountPath: /certs/shop, readOnly: true}
        - {name: ca, mountPath: /certs/ca, readOnly: true}
  volumes:
    - name: billing
      secret: {secretName: billing}
    - name: shop
      secret: {secretName: shop}
    - name: ca
      secret: {secretName: my-cluster-cluster-ca-cert}
```

```bash
kubectl apply -f client-pod.yaml -n learn-14
kubectl wait pod/client --for=condition=Ready --timeout=120s -n learn-14
kubectl exec -n learn-14 client -- sh -c '
for u in billing shop; do cat > /tmp/$u.properties <<EOF
security.protocol=SSL
ssl.truststore.type=PEM
ssl.truststore.location=/certs/ca/ca.crt
ssl.keystore.type=PKCS12
ssl.keystore.location=/certs/$u/user.p12
ssl.keystore.password=$(cat /certs/$u/user.password)
EOF
done
B=my-cluster-kafka-bootstrap:9093
echo "--- shop writes"; printf "order-1\norder-2\n" | /opt/kafka/bin/kafka-console-producer.sh --bootstrap-server $B --command-config /tmp/shop.properties --topic orders 2>&1 | grep -i "error\|exception" | head -2; echo done
echo "--- billing reads"; /opt/kafka/bin/kafka-console-consumer.sh --bootstrap-server $B --command-config /tmp/billing.properties --topic orders --group billing --from-beginning --timeout-ms 10000 2>&1 | grep -v "^\[\|KIP-848" | head -5
echo "--- billing writes"; echo order-3 | /opt/kafka/bin/kafka-console-producer.sh --bootstrap-server $B --command-config /tmp/billing.properties --topic orders 2>&1 | grep -i "exception" | head -2
echo "--- shop reads"; /opt/kafka/bin/kafka-console-consumer.sh --bootstrap-server $B --command-config /tmp/shop.properties --topic orders --group billing --from-beginning --timeout-ms 8000 2>&1 | grep -i "exception" | head -2
'
```

```text
--- shop writes
done
--- billing reads
order-1
order-2
org.apache.kafka.common.errors.TimeoutException
--- billing writes
org.apache.kafka.common.errors.ClusterAuthorizationException: Cluster authorization failed.
--- shop reads
org.apache.kafka.common.errors.GroupAuthorizationException: Not authorized to access group: billing
```

Разбор:

- Адрес `my-cluster-kafka-bootstrap:9093` — имя сервиса Kubernetes, который создал оператор: bootstrap-адрес внутри кластера.
- `shop` записал два заказа; `billing` прочитал оба (`order-1`, `order-2`). Последний `TimeoutException` — не отказ: консольный потребитель завершился по `--timeout-ms`, когда новых записей не появилось.
- `billing` не может писать: отказ `ClusterAuthorizationException`. Производитель по умолчанию идемпотентный ([модуль 05](../05-delivery-semantics/basics.ru.md)), и ему требуется право на запись в какую-либо тему; у `billing` его нет.
- `shop` не может читать группой `billing`: `GroupAuthorizationException`. Прав на чтение у `shop` нет ни на тему, ни на группу.

То есть права из манифестов `KafkaUser` действуют так же, как ACL, выданные вручную в [модуле 11](../11-security/basics.ru.md).

## Перезапуск брокера

Удалим под брокера 1 и посмотрим, что произойдёт:

```bash
kubectl delete pod my-cluster-broker-1 -n learn-14
kubectl get pods -n learn-14 | grep broker-1
kubectl get pvc -n learn-14 | grep broker-1
```

```text
pod "my-cluster-broker-1" deleted from learn-14 namespace
my-cluster-broker-1   0/1   ContainerCreating
my-cluster-broker-1   1/1   Running   (через ~50 секунд)
data-0-my-cluster-broker-1   Bound
```

Под вернулся **с тем же именем и тем же томом** `data-0-my-cluster-broker-1`: брокер сохранил личность и данные, после чего догнал реплики. Тема остаётся доступной: потребитель `billing`, запущенный снова, продолжил чтение с зафиксированной позиции. Тем временем два других брокера обслуживали партиции (`min.insync.replicas: 2`).

## Когда использовать

| Сценарий | Подходит ли Kafka в Kubernetes |
|---|---|
| Остальные системы уже в Kubernetes, команда знает Kubernetes | да: Strimzi даёт единый способ управления |
| Нужен кластер для разработки и тестов | да, в виде небольшого кластера |
| Критичные данные, нет опыта эксплуатации Kafka и Kubernetes | осторожно: рассмотрите управляемую Kafka у облачного провайдера |
| Очень высокая нагрузка на диск и сеть | да, но с выделенными узлами и быстрыми томами ([продвинутая теория](advanced.ru.md)) |

| Критерий | Strimzi в Kubernetes | Управляемая Kafka (облако) | Брокеры на виртуальных машинах |
|---|---|---|---|
| Кто эксплуатирует | вы, оператор автоматизирует | провайдер | вы, вручную или своей автоматизацией |
| Обновления, сертификаты | оператор, по очереди | провайдер | вручную |
| Стоимость | узлы и тома | плата за сервис | узлы |
| Контроль и настройка | полный | ограниченный | полный |

Сравнение даёт ориентиры по документации продуктов, а не измерения. Аналогичный подход к другому хранилищу — [OpenSearch в Kubernetes](../../../opensearch/modules/14-kubernetes/overview.ru.md).

## Убрать за собой

```bash
kubectl delete pod client -n learn-14
kubectl delete -f cluster.yaml -f topic.yaml -f user.yaml -n learn-14
kubectl delete pvc --all -n learn-14
curl -sL https://github.com/strimzi/strimzi-kafka-operator/releases/download/1.4.0/strimzi-cluster-operator-1.4.0.yaml \
  | sed 's/namespace: .*/namespace: learn-14/' | kubectl delete -f - -n learn-14
kubectl delete namespace learn-14
```

Тома брокеров не удаляются вместе с кластером, поэтому нужен `kubectl delete pvc --all`. Команда с манифестом оператора удаляет оператор и его CRD.

## Попробуйте сами

<details>
<summary>1. Что произойдёт, если выдать <code>billing</code> право <code>Write</code> на тему <code>orders</code> и повторить запись?</summary>

Запись пройдёт: отказ был из-за отсутствия права на запись. После добавления права в `acls` манифеста `KafkaUser` и повторного `kubectl apply` User Operator обновит ACL, перезапускать брокеры не нужно.

</details>

<details>
<summary>2. Что будет с данными, если удалить под брокера?</summary>

Данные сохранятся: том (PersistentVolumeClaim) живёт отдельно от пода, новый под с тем же именем подключит тот же том. Данные теряются при удалении тома.

</details>

<details>
<summary>3. Почему в манифесте три контроллера, а не один?</summary>

Контроллеры образуют кворум и хранят метаданные кластера. Три узла переживают отказ одного (большинство — два из трёх); один узел — точка отказа для всего кластера ([модуль 07](../07-replication-and-availability/basics.ru.md)).

</details>

## Типичные ошибки новичков

- ❌ Запускать брокеры обычным Deployment без постоянных томов → ✅ оператор или StatefulSet с PersistentVolumeClaim.
- ❌ Ставить оператор по `latest` в рабочей среде → ✅ фиксировать релиз и обновлять сознательно.
- ❌ Менять темы и ACL в обход `KafkaTopic` и `KafkaUser` → ✅ оператор вернёт значения из манифеста; меняйте манифест.
- ❌ Обращаться к брокерам снаружи по внутреннему адресу → ✅ слушатель с нужным типом доступа ([продвинутая теория](advanced.ru.md)).
- ❌ Оставлять тома после удаления кластера → ✅ удалять PersistentVolumeClaim отдельно.
- ❌ Выдавать клиенту право только на тему без права на группу → ✅ оба ([модуль 11](../11-security/basics.ru.md)).

## Итоги

- Брокеру Kafka нужны личность, постоянный диск и стабильный адрес: поэтому в Kubernetes его запускают через оператор, а не обычным Deployment.
- Strimzi добавляет ресурсы `Kafka`, `KafkaNodePool`, `KafkaTopic` и `KafkaUser`; Topic Operator и User Operator синхронизируют темы и пользователей.
- Кластер описывается манифестом: роли и число узлов, тома, версия, listeners, авторизация, настройки репликации.
- Для каждого `KafkaUser` оператор выпускает сертификат и кладёт его в секрет; права из манифеста работают как обычные ACL.
- Перезапущенный под брокера возвращается с тем же именем и томом, кластер переживает это без потери данных.
- Версии оператора и Kafka фиксируют; тома удаляют отдельно.

**Дальше:** типы слушателей для доступа снаружи, хранилище, распределение по зонам и безопасное обновление — в [продвинутой теории](advanced.ru.md). Следующие шаги по треку — рецепты из [дорожной карты](../../overview.ru.md): повторы у потребителя, конвейер exactly-once, паттерн outbox.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — типы listeners, хранилище, зоны, безопасный перезапуск
- Раньше: [07 · Репликация и доступность](../07-replication-and-availability/basics.ru.md), [11 · Безопасность](../11-security/basics.ru.md), [13 · Внутреннее устройство](../13-internals/basics.ru.md)
- Дорожная карта: [трек Kafka](../../overview.ru.md)
- Kubernetes: [хранилище](../../../kubernetes/modules/08-storage/overview.ru.md), [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
- Аналог: [OpenSearch в Kubernetes](../../../opensearch/modules/14-kubernetes/overview.ru.md)

## Источники

- [Strimzi supported versions](https://strimzi.io/downloads/)
- [Strimzi quickstart](https://strimzi.io/quickstarts/)
- [Persistent cluster example 1.4.0](https://github.com/strimzi/strimzi-kafka-operator/blob/1.4.0/examples/kafka/kafka-persistent.yaml)
- [Deploying and managing Strimzi](https://strimzi.io/docs/operators/latest/deploying)
