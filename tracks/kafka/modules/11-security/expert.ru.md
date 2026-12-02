---
title: "Безопасность: экспертный уровень"
lang: ru
track: kafka
kind: module
doc: expert
slug: 11-security
part: 3
tags: [kafka,security,tls,sasl,acl,authorization,quotas]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Безопасность: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую](advanced.ru.md) теорию. «Проверено» означает наблюдалось на одном брокере Apache Kafka 4.3.1; остальное — из документации Kafka 4.3.

## Справочник

### Слушатели

| Настройка | Смысл |
|---|---|
| `listeners` | `ИМЯ://хост:порт`, например `SECURE://:9094` |
| `advertised.listeners` | адрес, который брокер сообщает клиентам (проверено: `SECURE://localhost:9094`) |
| `listener.security.protocol.map` | протокол безопасности каждого слушателя: `PLAINTEXT`, `SSL`, `SASL_PLAINTEXT`, `SASL_SSL` |
| `inter.broker.listener.name` | слушатель для связи брокеров; без него берётся `security.inter.broker.protocol` (по умолчанию `PLAINTEXT`) |
| `controller.listener.names` | слушатели контроллеров; должны отличаться от слушателя связи брокеров |

В KRaft защита контроллеров задаётся тем же `listener.security.protocol.map` (в документации примеры с `SASL_SSL` на `CONTROLLER`). В стенде контроллер оставлен на `PLAINTEXT` и внутри контейнера.

### TLS

| Настройка | Смысл |
|---|---|
| `ssl.keystore.type`, `.location`, `.password`, `ssl.key.password` | хранилище ключа и сертификата брокера (PKCS12 — формат по умолчанию с Java 9; проверено) |
| `ssl.truststore.type`, `.location` | хранилище доверенных центров (проверено `PEM`); нужно и клиентам, и брокеру для внутреннего TLS |
| `ssl.client.auth` | `none` (проверено), `required` или `requested` (документация не советует `requested`) |
| `ssl.endpoint.identification.algorithm` | проверка имени хоста; включена по умолчанию, пустая строка отключает |
| `ssl.principal.mapping.rules` | правила превращения имени субъекта сертификата в принципал: `RULE:^CN=(.*?),OU=…$/$1/` |
| PEM-настройки | `ssl.keystore.key`, `ssl.keystore.certificate.chain`, `ssl.truststore.certificates` |

Имя принципала по сертификату по умолчанию — полное различимое имя (`CN=…,OU=…,O=…`).

### SASL

| Механизм | Где хранятся пароли | Проверено |
|---|---|---|
| `PLAIN` | в JAAS-конфигурации брокера (`user_<имя>="пароль"`); только поверх TLS | да |
| `SCRAM-SHA-256`, `SCRAM-SHA-512` | в метаданных кластера (`kafka-configs.sh --alter --add-config 'SCRAM-SHA-256=[iterations=8192,password=…]'`) | `SCRAM-SHA-256` — да |
| `OAUTHBEARER` | токены внешнего поставщика; несущие неподписанные токены — только для разработки | не проверялось |
| `GSSAPI` (Kerberos) | Kerberos; принципал сопоставляется `sasl.kerberos.principal.to.local.rules` | не проверялось |

Конфигурация брокера: `sasl.enabled.mechanisms`, `sasl.mechanism.inter.broker.protocol`, `listener.name.<имя>.<механизм>.sasl.jaas.config` (порядок поиска: эта настройка, затем `<имя>.KafkaServer`, затем `KafkaServer` в файле JAAS). Конфигурация клиента (librdkafka): `security.protocol`, `sasl.mechanism`, `sasl.username`, `sasl.password`, `ssl.ca.location`, `ssl.certificate.location`, `ssl.key.location`, `enable.ssl.certificate.verification`.

### Авторизатор и ACL

| Элемент | Значение |
|---|---|
| авторизатор KRaft | `authorizer.class.name=org.apache.kafka.metadata.authorizer.StandardAuthorizer` на всех узлах |
| без ACL | доступ только у суперпользователей (`super.users=User:a;User:b`) |
| `allow.everyone.if.no.acl.found` | `true` открывает ресурсы без ACL; ресурсы с ACL подчиняются им |
| ресурсы | `--topic`, `--group`, `--cluster`, `--transactional-id`, `--delegation-token`, `--user-principal` |
| шаблон | `--resource-pattern-type`: `literal` (по умолчанию), `prefixed`; для списка и удаления также `any`, `match` |
| операции | `Read`, `Write`, `Create`, `Delete`, `Alter`, `Describe`, `ClusterAction`, `DescribeConfigs`, `AlterConfigs`, `IdempotentWrite`, `CreateTokens`, `DescribeTokens`, `All` |
| принципал, хост | `--allow-principal`, `--deny-principal`, `--allow-host`, `--deny-host` (только IP, по умолчанию `*`) |
| сокращения | `--producer` (`Write`, `Describe`, `Create` на тему — проверено), `--consumer` (`Read`, `Describe` на тему и `Read` на группу; нужен `--group`), `--idempotent` |
| подключение | `--bootstrap-server` или `--bootstrap-controller`, `--command-config` |
| коды отказа | `TOPIC_AUTHORIZATION_FAILED`, `GROUP_AUTHORIZATION_FAILED`, `CLUSTER_AUTHORIZATION_FAILED`, `TRANSACTIONAL_ID_AUTHORIZATION_FAILED` |

Права на операции (выдержка из таблицы документации): `Produce` требует `Write` на тему; `Fetch` — `Read` на тему; фолловер репликации — `ClusterAction` на кластер; `OffsetCommit` — `Read` на группу и тему. Административные запросы пересылаются контроллеру через первый слушатель из `controller.listener.names` и авторизуются там.

### Квоты

| Ключ | Смысл |
|---|---|
| `producer_byte_rate` | байт/с на запись (проверено: 1000000) |
| `consumer_byte_rate` | байт/с на чтение |
| `request_percentage` | доля времени потоков запросов |
| сущности | `users`, `clients` или их пара; `--entity-default` задаёт значение по умолчанию |
| по умолчанию | лимита нет |

## Внутреннее устройство

- **Принципал определяется слушателем:** при `SASL` это имя из аутентификации, при `SSL` — субъект сертификата (с правилами сопоставления), при `PLAINTEXT` — `User:ANONYMOUS` (проверено: контроллер).
- **Авторизатор проверяет каждый запрос** и хранит правила в метаданных кластера; поэтому `kafka-acls.sh` действует без перезапуска (проверено).
- **Запрещающее правило проверяется раньше** разрешающих (проверено: запрет побеждает).
- **Квота работает задержкой ответов:** брокер сообщает клиенту время ожидания, и клиент ждёт.
- **Метаданные видны по `Describe`:** без права тема в списке отсутствует (проверено).
- **TLS отключает zero-copy** (документация), поэтому шифрование стоит процессора брокера ([модуль 10](../10-performance/expert.ru.md)).

## Подвохи

### 1. Контроллер без защиты и авторизатор

`CLUSTER_AUTHORIZATION_FAILED` при старте: у `User:ANONYMOUS` нет прав (проверено). В рабочей системе защитите слушатель контроллера.

### 2. Брокеру нужен truststore

Для внутреннего слушателя с TLS брокер — клиент самого себя: без `ssl.truststore.*` запуск падает с `PKIX path building failed` (проверено).

### 3. Причина отказа не видна в коде ошибки

Неверный пароль, неверный центр сертификации и закрытое соединение — всё `_TRANSPORT`; детали в `error_cb` и журнале (проверено).

### 4. Права на тему без права на группу

Потребитель получает `GROUP_AUTHORIZATION_FAILED` (проверено).

### 5. Запрет сильнее разрешения

Одно `DENY` перекрывает любые `ALLOW` (проверено); ищите запреты, если доступ пропал.

### 6. Отключённая проверка сертификата «работает»

`enable.ssl.certificate.verification=False` подключил клиента к адресу вне сертификата (проверено), и это именно та опасность, которую проверка предотвращает.

### 7. Квота не режет первые мегабайты

Первые 3 МБ при квоте 1 МБ/с прошли без задержки, дальше скорость сошла к лимиту (проверено); тест «залить 1 МБ и замерить» квоту не покажет.

## Компромиссы и альтернативы

| Выбор | Плюсы | Минусы |
|---|---|---|
| SASL/PLAIN | просто | пароль в конфигурации брокера, только с TLS |
| SASL/SCRAM | пароли не хранятся в открытом виде, учётные записи без перезапуска | свой источник учётных записей |
| OAUTHBEARER | внешний поставщик и срок жизни токенов | нужна инфраструктура токенов; здесь не проверялся |
| mTLS (клиентские сертификаты) | сильная аутентификация, принципал по сертификату | выпуск и ротация сертификатов; здесь не проверялся |
| ACL по `prefixed` | мало правил для семейств тем | широкий охват при неудачном префиксе |
| TLS на брокере | шифрование, проверка сервера | нагрузка на процессор, без zero-copy |

## Вопросы с собеседований

<details><summary>1. Из чего состоит безопасность Kafka?</summary>

Шифрование (TLS), аутентификация (SASL: PLAIN, SCRAM, OAUTHBEARER, GSSAPI) и авторизация (авторизатор и ACL); отдельно квоты ограничивают нагрузку.

→ [Основы](basics.ru.md#три-вопроса-безопасности)

</details>

<details><summary>2. Что такое слушатель и чем `SASL_SSL` отличается от `SSL`?</summary>

Слушатель — адрес с протоколом безопасности. `SSL` шифрует, `SASL_SSL` шифрует и требует вход по SASL.

→ [Основы](basics.ru.md#три-вопроса-безопасности)

</details>

<details><summary>3. Подвох: SASL/PLAIN безопасен, потому что требует пароль. Верно?</summary>

Нет: пароль идёт открытым текстом, поэтому PLAIN допустим только поверх TLS.

→ [Справочник](#sasl)

</details>

<details><summary>4. Что произойдёт с клиентом без ACL при включённом авторизаторе?</summary>

Он подключится (если аутентификация прошла), но не увидит темы и получит `TOPIC_AUTHORIZATION_FAILED` при записи.

→ [Основы](basics.ru.md#acl-первые-правила)

</details>

<details><summary>5. Какие права нужны потребителю?</summary>

`Read` на тему и `Read` на группу (плюс `Describe` на тему); сокращение `--consumer --group`.

→ [Основы](basics.ru.md#чтение-тема-и-группа)

</details>

<details><summary>6. Подвох: есть и разрешение, и запрет `Read` для одного пользователя. Что победит?</summary>

Запрет.

→ [Продвинутая теория](advanced.ru.md#запрещающие-правила-и-шаблоны)

</details>

<details><summary>7. Как выдать права на все темы с префиксом?</summary>

`--resource-pattern-type prefixed` с префиксом в `--topic`.

→ [Продвинутая теория](advanced.ru.md#запрещающие-правила-и-шаблоны)

</details>

<details><summary>8. Чем SCRAM лучше PLAIN?</summary>

Пароли не лежат в конфигурации брокера открытым текстом, учётные записи создаются командой без перезапуска; SCRAM всё равно нужно использовать с TLS.

→ [Продвинутая теория](advanced.ru.md#scram)

</details>

<details><summary>9. Подвох: клиент получил `_TRANSPORT`. Как понять, в чём дело?</summary>

Читать текст из `error_cb` и журнал брокера: неверный пароль, сертификат и закрытое соединение выглядят одинаково по коду.

→ [Подвох 3](#3-причина-отказа-не-видна-в-коде-ошибки)

</details>

<details><summary>10. Что делает проверка имени хоста и когда её можно отключить?</summary>

Сверяет адрес с `subjectAltName` сертификата и защищает от подмены сервера. Отключать можно только ради разовой диагностики.

→ [Продвинутая теория](advanced.ru.md#проверка-сертификата)

</details>

<details><summary>11. Как работают квоты?</summary>

Брокер замедляет ответы клиенту, превысившему лимит (`producer_byte_rate`, `consumer_byte_rate`, `request_percentage`) для пользователя или клиента.

→ [Продвинутая теория](advanced.ru.md#квоты)

</details>

<details><summary>12. Подвох: брокер с авторизатором не стартует с `CLUSTER_AUTHORIZATION_FAILED` от контроллера. Причина?</summary>

Контроллер на слушателе без аутентификации имеет принципал `User:ANONYMOUS` без прав; нужно защитить слушатель или (только в лаборатории) сделать принципал суперпользователем.

→ [Продвинутая теория](advanced.ru.md#подвохи-лабораторного-стенда)

</details>

## Шпаргалка

```text
listener : SECURE://:9094 + listener.security.protocol.map=SECURE:SASL_SSL ; keep controllers protected too
authn    : SASL SCRAM-SHA-256 (kafka-configs --add-config 'SCRAM-SHA-256=[password=..]') ; PLAIN only over TLS
authz    : StandardAuthorizer + super.users ; kafka-acls --add --allow-principal User:x --producer|--consumer --topic T --group G
errors   : TOPIC_/GROUP_/CLUSTER_AUTHORIZATION_FAILED (denied) ; _TRANSPORT (auth/TLS/protocol - read the text)
client   : security.protocol sasl.mechanism sasl.username sasl.password ssl.ca.location (verification stays on)
quotas   : kafka-configs --alter --add-config producer_byte_rate=N --entity-type users --entity-name U
```

- Запрет сильнее разрешения; потребителю нужна и группа.
- Проверку сертификата не отключают.

## Связанные материалы

- Предыдущий уровень: [продвинутая теория](advanced.ru.md)
- Раньше: [10 · Производительность](../10-performance/expert.ru.md)
- Следующий модуль: [Дорожная карта трека](../../overview.ru.md)

## Источники

- [Apache Kafka: Listener configuration](https://kafka.apache.org/43/security/listener-configuration/)
- [Apache Kafka: Encryption and authentication using SSL](https://kafka.apache.org/43/security/encryption-and-authentication-using-ssl/)
- [Apache Kafka: Authentication using SASL](https://kafka.apache.org/43/security/authentication-using-sasl/)
- [Apache Kafka: Authorization and ACLs](https://kafka.apache.org/43/security/authorization-and-acls/)
