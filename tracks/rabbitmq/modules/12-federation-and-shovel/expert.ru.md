---
title: "Federation и Shovel: экспертный уровень"
lang: ru
track: rabbitmq
kind: module
doc: expert
slug: 12-federation-and-shovel
part: 3
tags: [rabbitmq, shovel, federation, upstream, policy, shovel-status, multi-datacenter]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Federation и Shovel: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [overview](overview.ru.md) · [1. Основы](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Эксперт** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую](advanced.ru.md) теорию. «Проверено» означает наблюдалось на двух независимых брокерах RabbitMQ 4.4.1 в Docker.

## Справочник

### Shovel

| Элемент | Значение | Проверено |
|---|---|---|
| плагины | `rabbitmq_shovel`, `rabbitmq_shovel_management` | да |
| создание | `rabbitmqctl set_parameter shovel <имя> '<json>'` | да |
| источник | `src-uri`, `src-queue` или `src-exchange` (+ `src-exchange-key`), `src-prefetch-count` (1000), `src-delete-after`, `src-predeclared` | queue, exchange, `queue-length`, predeclared — да |
| приёмник | `dest-uri`, `dest-queue` или `dest-exchange` (+ `dest-exchange-key`), `dest-publish-properties`, `dest-add-forward-headers`, `dest-add-timestamp-header` | queue, заголовки, свойства — да |
| протоколы | `amqp091` (по умолчанию), `amqp10` (`src-address`, `dest-address`), `local` (с 4.2, в пределах кластера) | `amqp091`, `amqp10` на приёмнике — да |
| `ack-mode` | `on-confirm` (по умолчанию), `on-publish`, `no-ack` | все три переносят; гарантии — по документации |
| `reconnect-delay` | по умолчанию 1 с | да |
| состояние | `rabbitmqctl shovel_status`: `starting`, `running`, `terminated` (с причиной) | да |
| причины | `"failed to connect to source"`, `"failed to set up topology"` | да |
| управление | `clear_parameter shovel <имя>`, `restart_shovel <имя>` | `clear_parameter` — да |
| статический shovel | в `advanced.config`, нужен перезапуск узла; создание и удаление требуют перезапуска | по документации |

### Federation

| Элемент | Значение | Проверено |
|---|---|---|
| плагины | `rabbitmq_federation`, `rabbitmq_federation_management` | да |
| upstream | `set_parameter federation-upstream <имя> '{"uri": "…"}'` | да |
| набор upstream | `set_parameter federation-upstream-set <имя> '[{"upstream": "…"}]'`, неявный `all` | принят |
| политика | `set_policy <имя> "<шаблон>" '{"federation-upstream-set":"all"}' --apply-to exchanges\|queues` | да |
| ключи upstream | `uri`, `prefetch-count` (1000), `reconnect-delay` (1), `ack-mode`, `trust-user-id`, `max-hops` (1; только обменники), `expires`, `message-ttl`, `queue-type` | `uri`, `max-hops` — да |
| состояние | `rabbitmqctl federation_status`: `status`, `type`, `exchange`/`queue`, `uri`, `upstream` | да |
| обменники | однонаправленно; пара из двух — двунаправленно | да |
| очереди | потребитель на нижестоящей вытягивает сообщения | да |
| нельзя федерировать | обменник по умолчанию и `internal` | по документации |

### Что проверено на стенде

| Опыт | Результат |
|---|---|
| shovel `A.q.src → B.q.dst`, 5 сообщений в источнике | все 5 в приёмнике; `forwarded` 5 |
| ещё 3 сообщения | источник 0, приёмник 8; порядок сохранён |
| остановка источника | `starting` или `terminated` (`failed to connect to source`); после запуска источника shovel снова `running` (≈1 с при паузе 1 с) |
| перезапуск брокера-хозяина | shovel снова `running` |
| федеративный обменник | сообщение с `rmqa` в очередях обоих брокеров; с `rmqb` — только в своей |
| пара обменников | по одной копии, без петель |
| федеративная очередь | потребитель на `rmqb` получил 4 сообщения из `rmqa` |

## Внутреннее устройство

- **Shovel — клиент AMQP.** Он подключается к источнику и приёмнику как обычный потребитель и издатель и перекладывает сообщения; поэтому он работает через любые URI, доступные брокеру-хозяину.
- **Shovel живёт как параметр** (runtime parameter) на брокере-хозяине (в опыте — на `rmqb`).
- **Federation — это связь, создаваемая политикой:** политика по шаблону имени запускает связи с вышестоящими брокерами.
- **Оба плагина используют обычные AMQP-соединения** и права ([модуль 11](../11-security/expert.ru.md)).
- **Дублирование возможно:** при сбое между доставкой и подтверждением сообщение может прийти повторно.

- **Подтверждения и сбои:** при `on-confirm` shovel подтверждает источнику только после подтверждения приёмника; незавершённые сообщения возвращаются в очередь при остановке (по документации).
- **Федерация — связи по политике:** одна связь на пару «объект — upstream»; связь сдаётся, если источник не найден или политика больше не подходит; обменники федерируются через внутреннюю очередь на вышестоящем брокере (по документации).

## Подвохи

### 1. Shovel перемещает, а не копирует

После переноса сообщение исчезает из источника (проверено: `q.src` пуст).

### 2. Нужна топология на обоих концах

Shovel по умолчанию сам объявляет недостающие очереди на обоих концах (проверено); с `src-predeclared`/`dest-predeclared` он останавливается с причиной `"failed to set up topology"`. Обменники и привязки для федерации создавайте заранее.

### 3. Учётные данные в параметре

URI с паролем хранится в параметре брокера; используйте отдельного пользователя с минимумом прав и TLS (в выводе брокер скрывает пароль).

### 4. Состояние terminated

Shovel восстановился после возвращения источника (проверено). Видимое состояние во время простоя — `starting` или `terminated` (в разных прогонах по-разному). Без мониторинга времени вне `running` вы не узнаете о простое.

### 5. Федерация по умолчанию однонаправленная

Вышестоящий → нижестоящий: публикация на нижестоящем остаётся там (проверено). Для обратного направления нужны upstream и политика на обоих брокерах; пара с `max-hops` 1 доставила каждое сообщение по одному разу в обе очереди (проверено).

### 6. Дубликаты

Приёмник должен быть идемпотентным ([модуль 05](../05-reliability/expert.ru.md)).

### 7. `guest` для связи

В учебном образе работает, но в рабочей системе недопустим.

## Компромиссы и альтернативы

| Выбор | Плюсы | Минусы |
|---|---|---|
| Shovel | простой перенос очередь→очередь, любые протоколы | перемещает, нет «общей» топологии |
| Federation | общий обменник между брокерами | настройка политик, односторонность по умолчанию |
| Кластер | единая система | не для WAN |
| Репликация данных на уровне приложения | полный контроль | больше кода |

## Вопросы с собеседований

<details><summary>1. Чем Shovel отличается от Federation?</summary>

Shovel перекладывает сообщения из источника в приёмник (перемещает); Federation распространяет опубликованные сообщения вышестоящих обменников на нижестоящие.

→ [Основы](basics.ru.md#зачем-соединять-брокеры)

</details>

<details><summary>2. Подвох: shovel копирует или перемещает?</summary>

Перемещает: из источника сообщения удаляются.

→ [Подвох 1](#1-shovel-перемещает-а-не-копирует)

</details>

<details><summary>3. Почему не растянуть кластер между дата-центрами?</summary>

Кластер рассчитан на быструю надёжную сеть; для WAN используют независимые брокеры и Shovel/Federation.

→ [Основы](basics.ru.md#зачем-соединять-брокеры)

</details>

<details><summary>4. Как создать динамический shovel?</summary>

`rabbitmqctl set_parameter shovel <имя> '{"src-protocol":…,"src-uri":…,"src-queue":…,"dest-protocol":…,"dest-uri":…,"dest-queue":…}'`.

→ [Основы](basics.ru.md#shovel-из-очереди-в-очередь)

</details>

<details><summary>5. Что происходит с shovel при отказе источника?</summary>

Состояние `terminated` с причиной `failed to connect to source` или `starting`; после возвращения источника shovel восстановился.

→ [Продвинутая теория](advanced.ru.md#сбой-источника)

</details>

<details><summary>6. Как настроить федерацию обменника?</summary>

Параметр `federation-upstream` с URI и политика с `federation-upstream-set` по шаблону имён обменников.

→ [Основы](basics.ru.md#federation-общий-обменник)

</details>

<details><summary>7. Подвох: сообщение, опубликованное на нижестоящем брокере, попадёт на вышестоящий?</summary>

Нет: по умолчанию федерация идёт от вышестоящего к нижестоящему (проверено); для обратного направления нужны upstream и политика на другом брокере.

→ [Подвох 5](#5-федерация-по-умолчанию-однонаправленная)

</details>

<details><summary>8. Как проверить состояние связей?</summary>

`rabbitmqctl shovel_status` и `rabbitmqctl federation_status`.

→ [Продвинутая теория](advanced.ru.md#управление-shovel)

</details>

<details><summary>9. Какие гарантии доставки у shovel?</summary>

Минимум один раз: возможны дубликаты, нужен идемпотентный приёмник.

→ [Подвох 6](#6-дубликаты)

</details>

<details><summary>10. Подвох: можно ли использовать `guest` в URI связи?</summary>

В учебном образе работает, в рабочей системе нельзя: отдельный пользователь и TLS.

→ [Подвох 7](#7-guest-для-связи)

</details>

<details><summary>11. Что нужно создать заранее?</summary>

Очереди/обменники и привязки на обоих брокерах.

→ [Подвох 2](#2-нужна-топология-на-обоих-концах)

</details>

<details><summary>12. Когда выбрать Federation, а когда Shovel?</summary>

Federation — общий обменник и распространение публикаций; Shovel — перенос очередей и интеграция разных систем.

→ [Основы](basics.ru.md#shovel-или-federation)

</details>

## Шпаргалка

```text
shovel     : set_parameter shovel NAME '{src-uri,src-queue,dest-uri,dest-queue,...}' ; shovel_status ; clear_parameter shovel NAME
federation : set_parameter federation-upstream UP '{"uri":"amqp://..."}' ; set_policy P "^pat" '{"federation-upstream-set":"all"}' --apply-to exchanges ; federation_status
moves vs copies : shovel MOVES a queue's messages ; federation propagates exchange publishes downstream
```

- Независимые брокеры, отдельный пользователь, TLS, идемпотентный приёмник.
- Следите за состоянием связей.

## Связанные материалы

- Предыдущий уровень: [продвинутая теория](advanced.ru.md)
- Раньше: [11 · Безопасность](../11-security/expert.ru.md)
- Дальше: [13 · Внутреннее устройство](../13-internals/overview.ru.md)

## Источники

- [Shovel Plugin](https://www.rabbitmq.com/docs/shovel)
- [Federation Plugin](https://www.rabbitmq.com/docs/federation)
- [Dynamic Shovels](https://www.rabbitmq.com/docs/shovel-dynamic)
