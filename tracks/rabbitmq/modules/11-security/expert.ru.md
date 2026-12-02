---
title: "Безопасность: экспертный уровень"
lang: ru
track: rabbitmq
kind: module
doc: expert
slug: 11-security
part: 3
tags: [rabbitmq, security, permissions, tls, access-control, user-tags, vhost]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Безопасность: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [overview](overview.ru.md) · [1. Основы](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Эксперт** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую](advanced.ru.md) теорию. «Проверено» означает наблюдалось на одном узле RabbitMQ 4.4.1 (Docker).

## Справочник

### Команды управления доступом

| Команда | Назначение | Проверено |
|---|---|---|
| `rabbitmqctl add_vhost` / `delete_vhost` | создать/удалить vhost | да |
| `rabbitmqctl add_user` / `delete_user` | пользователи | да |
| `rabbitmqctl change_password` | сменить пароль | да |
| `rabbitmqctl set_permissions -p <vhost> <user> <configure> <write> <read>` | права | да |
| `rabbitmqctl list_permissions -p <vhost>` / `list_users` | просмотр | да |
| `rabbitmqctl set_user_tags` | теги пользователя | да |
| `rabbitmqctl set_topic_permissions -p <vhost> <user> <exchange> <write> <read>`, `list_topic_permissions` | права на ключи маршрутизации topic-обменника | да |
| `rabbitmqctl clear_permissions`, `authenticate_user` | снять права; проверить пароль | да |
| `rabbitmqctl close_all_user_connections`, `set_vhost_limits`, `enable_vhost_protection_from_deletion` | закрыть соединения пользователя; лимиты vhost (`max-connections`, `max-queues`); защита vhost от удаления | по документации |

### Какие права нужны для операций

Проверено запуском (пользователи `alice` — всё под `^app\..*`, `bob` — только чтение `^app\.read$`):

```text
alice {'bind app.read to app.ex': 'ok', 'get from app.read': 'ok', 'purge app.read': 'ok', 'delete app.q': 'ok', 'passive declare app.read': 'ok'}
bob {'bind app.read to app.ex': 403, 'get from app.read': 'ok', 'purge app.read': 'ok', 'delete app.q': 403, 'passive declare app.read': 'ok'}
```

| Операция | Право (документация) | Проверено |
|---|---|---|
| `queue_bind` | `write` на очередь, `read` на обменник | `bob` без `write`: `403`, у `alice` ok |
| `basic_get`, `queue_purge` | `read` на очередь | `bob`: ok |
| `queue_delete` | `configure` на очередь | `bob`: `403` |
| пассивное `queue_declare` | с 4.3.1 любое из трёх прав | `bob` (только `read`): ok |
| привязка ключей topic-обменника | права на топики | см. ниже |

Права хранятся в кэше: изменение «может проявиться только после переподключения» (документация); в тесте после `clear_permissions` операции перестали разрешаться за секунду.

### Права на топики

```python
sh("rabbitmqctl", "add_user", "erin", "pw4")
sh("rabbitmqctl", "set_permissions", "-p", "shop", "erin", ".*", ".*", ".*")
sh("rabbitmqctl", "set_topic_permissions", "-p", "shop", "erin", "amq.topic", "^erin\\..*", "^erin\\..*")
print(sh("rabbitmqctl", "list_topic_permissions", "-p", "shop"))
erin = conn("erin", "pw4")
def topic_publish(key):
    ch = erin.channel()
    ch.basic_publish("amq.topic", key, b"x")
    time.sleep(0.5)
    return "channel open = " + str(ch.is_open)
print("publish erin.orders:", topic_publish("erin.orders"))
print("publish other.orders:", topic_publish("other.orders"))
print(sh("rabbitmqctl", "authenticate_user", "erin", "pw4").splitlines()[-1])
print(sh("rabbitmqctl", "authenticate_user", "erin", "bad").splitlines()[-1][:90])
```

```text
Listing topic permissions for vhost "shop" ...
user	exchange	write	read
erin	amq.topic	^erin\..*	^erin\..*
publish erin.orders: channel open = True
publish other.orders: channel open = False
Success
user 'erin' - invalid credentials
```

На topic-обменнике после обычной проверки `write` проверяется ещё и ключ маршрутизации. Если права на топики не заданы, разрешено всё.

### Результаты отказов (проверено)

| Ситуация | Код | Что закрывается |
|---|---|---|
| неверный пароль / неизвестный пользователь | `403 ACCESS_REFUSED` | соединение |
| нет прав на vhost | `530 NOT_ALLOWED` | соединение |
| нет `configure` на ресурс | `403 ACCESS_REFUSED` | канал |
| нет `write` на обменник | канал закрыт | канал |
| обычный AMQP на TLS-порт | `IncompatibleProtocolError` | соединение |

### Теги и доступ к управлению

| Тег пользователя | Доступ к `/api/overview` (проверено) |
|---|---|
| `monitoring` | 200 |
| нет тегов | 401 |
| `administrator` (`guest`) | 200 |

### Значения по умолчанию, считанные с брокера

| Параметр | Значение |
|---|---|
| `loopback_users` | `[]` в образе (`loopback_users.guest = false` в `10-defaults.conf`); у самого брокера по умолчанию `guest` ограничен `localhost` (проверено: с `true` вход с хоста отклонён) |
| `max_message_size` | 16777216 (16 МиБ), максимум 512 МиБ (документация); сообщение 1 МБ принято, 17 МиБ — закрыт канал, соединение осталось (проверено) |

```python
c = conn("guest", "guest")
ch = c.channel()
ch.queue_declare("big", durable=True)
ch.basic_publish("", "big", b"x" * 1_000_000)
time.sleep(0.5)
print("1 MB:", ch.is_open, "| queued =", ch.queue_declare("big", passive=True).method.message_count)
ch.basic_publish("", "big", b"x" * (17 * 1024 * 1024))
time.sleep(1.5)
print("17 MiB: channel open =", ch.is_open, "| connection open =", c.is_open)
```

```text
1 MB: True | queued = 1
17 MiB: channel open = False | connection open = True
```

## Внутреннее устройство

- **Права проверяются по имени ресурса** регулярным выражением; пустое выражение `^$` ничего не разрешает.
- **Обменник по умолчанию называется `amq.default`:** публикация в очередь через него требует `write` на это имя (проверено).
- **Отказ в публикации не возвращается вызову:** канал закрывается асинхронно (проверено).
- **Одинаковый ответ на неверный пароль и неизвестного пользователя** не раскрывает, какие учётные записи существуют.
- **TLS-слушатель — отдельный порт** (5671), AMQP-порт остаётся, если его не отключить (проверено списком слушателей).

- **Источники аутентификации** (`auth_backends`): по умолчанию `internal`; есть LDAP, OAuth 2 и HTTP, их можно выстраивать цепочкой (первый положительный ответ окончателен), а аутентификацию и авторизацию — разделять. Эти варианты здесь не настраивались. Механизмы входа по умолчанию — `PLAIN`, `AMQPLAIN`, `ANONYMOUS`; чек-лист для продакшена отключает анонимный вход.
- **Лимиты и тип очереди по умолчанию:** vhost можно ограничить по числу соединений и очередей и задать ему тип очередей по умолчанию (по документации).

## Подвохи

### 1. Слишком широкие права

Права `.* .* .*` отдают пользователю весь vhost. Давайте минимум.

### 2. Публикация в очередь требует права на `amq.default`

Без него канал закрывается молча (проверено).

### 3. Отказ в публикации не бросает исключение

Асинхронная публикация: видно только закрытие канала.

### 4. `guest` в образе открыт снаружи

`loopback_users` пуст в учебном образе: такой пользователь в рабочей системе — дыра.

### 5. Python отвергает CA без `keyUsage`

Строгая проверка сертификатов в Python: `CA cert does not include key usage extension` (проверено).

### 6. TLS без проверки — не защита

Отключив проверку сертификата, вы получите шифрование без уверенности, с кем говорите.

### 7. Пустые права ничего не разрешают

Пустое выражение `^$` не совпадает ни с одним именем (проверено на `configure` и `write` у `bob`). При этом пользователь с записью прав на vhost подключается к нему, даже если все три выражения пустые: `bob` соединялся с `shop` (проверено).

## Компромиссы и альтернативы

| Выбор | Плюсы | Минусы |
|---|---|---|
| Один vhost на приложение | изоляция и простые права | больше vhost-ов |
| Общий vhost | проще | права сложнее, риск конфликтов имён |
| Пароли в брокере | просто | нужна ротация |
| Внешний источник (LDAP/OAuth) | единая учётная система | отдельная настройка; здесь не проверялась |
| TLS на брокере | шифрование, проверка сервера | управление сертификатами |
| TLS на прокси/балансировщике | удобно | нешифрованный участок внутри |

## Вопросы с собеседований

<details><summary>1. Из чего состоят права доступа в RabbitMQ?</summary>

Из трёх регулярных выражений (`configure`, `write`, `read`) на пару «пользователь — vhost»; сопоставляются с именем ресурса.

→ [Основы](basics.ru.md#три-уровня-доступа)

</details>

<details><summary>2. Подвох: брокер отвечает на неверный пароль и неизвестного пользователя по-разному?</summary>

Нет: одинаково (`403 ACCESS_REFUSED`), чтобы не раскрывать существование пользователя.

→ [Основы](basics.ru.md#что-происходит-при-отказе)

</details>

<details><summary>3. Что произойдёт при нарушении прав на `configure`?</summary>

Канал закроется с `403 ACCESS_REFUSED`; соединение остаётся.

→ [Основы](basics.ru.md#права-на-операции)

</details>

<details><summary>4. Подвох: пользователь с правом `write` на `^app\..*` публикует в очередь через `""`. Получится?</summary>

Нет: нужен `write` на `amq.default`; канал закроется.

→ [Подвох 2](#2-публикация-в-очередь-требует-права-на-amqdefault)

</details>

<details><summary>5. Как узнать об отказе в публикации?</summary>

По закрытию канала (асинхронно); исключения в вызове не будет.

→ [Подвох 3](#3-отказ-в-публикации-не-бросает-исключение)

</details>

<details><summary>6. Зачем vhost?</summary>

Изолированное пространство имён с отдельными ресурсами и правами.

→ [Основы](basics.ru.md#три-уровня-доступа)

</details>

<details><summary>7. Что делают теги пользователя?</summary>

Определяют доступ к плагину управления: `monitoring` — чтение API, без тегов — отказ (401).

→ [Основы](basics.ru.md#теги-и-управление)

</details>

<details><summary>8. Подвох: пользователь `guest` безопасен?</summary>

Нет: удалите его или смените пароль; в учебном образе он доступен снаружи.

→ [Основы](basics.ru.md#пользователь-guest)

</details>

<details><summary>9. Как включить TLS на брокере?</summary>

Слушатель `listeners.ssl.default = 5671` и `ssl_options.*` (CA, сертификат, ключ); клиент проверяет сертификат и имя хоста.

→ [Продвинутая теория](advanced.ru.md#настройка-брокера)

</details>

<details><summary>10. Подвох: клиент подключился по TLS без проверки сертификата. Защищено ли соединение?</summary>

Зашифровано, но подмена сервера возможна: проверка обязательна.

→ [Подвох 6](#6-tls-без-проверки--не-защита)

</details>

<details><summary>11. Почему Python отверг учебный CA?</summary>

В нём не было расширения `keyUsage`; строгая проверка требует его.

→ [Подвох 5](#5-python-отвергает-ca-без-keyusage)

</details>

<details><summary>12. Что делать после смены пароля пользователя?</summary>

Старый пароль перестаёт приниматься для новых соединений, но открытые соединения остаются (проверено): закройте их `close_all_user_connections`; удаление пользователя закрывает их само.

→ [Продвинутая теория](advanced.ru.md#смена-пароля-и-отзыв-доступа)

</details>

## Шпаргалка

```text
vhost + user + permissions (configure/write/read regexes on resource names)
403 ACCESS_REFUSED : bad login or no configure/write (channel) ; 530 NOT_ALLOWED : no vhost access (connection)
publish to a queue via "" needs write on amq.default
TLS: listeners.ssl.default=5671 + ssl_options.{cacertfile,certfile,keyfile}; client verifies CA and host name
```

- Минимальные права, свой vhost, свои учётные записи.
- TLS с проверкой; секреты — не в репозитории.

## Связанные материалы

- Предыдущий уровень: [продвинутая теория](advanced.ru.md)
- Раньше: [10 · Управление потоком и производительность](../10-performance/expert.ru.md)
- Следующий модуль: [12 · Federation и Shovel](../12-federation-and-shovel/overview.ru.md)

## Источники

- [Authentication, Authorisation, Access Control](https://www.rabbitmq.com/docs/access-control)
- [TLS Support](https://www.rabbitmq.com/docs/ssl)
- [Virtual Hosts](https://www.rabbitmq.com/docs/vhosts)
