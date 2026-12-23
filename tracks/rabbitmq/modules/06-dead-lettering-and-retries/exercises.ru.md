---
title: "Упражнения: dead-lettering и повторы"
lang: ru
track: rabbitmq
kind: module
doc: exercises
slug: 06-dead-lettering-and-retries
part: 2
tags: [rabbitmq, dead-letter-exchange, x-death, retry]
status: verified
updated: 2026-12-01
---

# Упражнения: dead-lettering и повторы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения запускались на RabbitMQ 4.4.2 с pika 1.5.2. Помощники — из [подготовки](basics.ru.md#подготовка): `from rabbit_utils import channel as ch, get, show`. Удаляйте созданные очереди и обменники.

## 1. 🟢 Отклонённое сообщение

**Задача:** создайте рабочую очередь `work` с DLX `dlx` (ключ `dead`) и очередь `dead`. Опубликуйте сообщение, получите и отклоните его (`requeue=False`), затем прочитайте из `dead` и выведите причину из `x-death`.

**Ожидаемый результат:** причина `rejected`, очередь `work`, ключ маршрутизации `dead`.

<details><summary>Подсказка</summary>

`x-dead-letter-exchange` и `x-dead-letter-routing-key` — аргументы очереди `work`.

</details>

<details><summary>Решение</summary>

См. код в [базовой теории](basics.ru.md#настройка).

</details>

## 2. 🟢 Нет DLX

**Задача:** повторите упражнение 1 для очереди **без** DLX и выведите её глубину после `reject`.

**Ожидаемый результат:** `0`.

<details><summary>Подсказка</summary>

Не забудьте подождать 0,3 с перед `queue_declare(passive=True)`.

</details>

<details><summary>Решение</summary>

См. [базовую теорию](basics.ru.md#без-dlx-сообщение-исчезает).

</details>

## 3. 🟡 Причины

**Задача:** заставьте сообщение «умереть» двумя другими способами: по TTL очереди 200 мс и по `x-max-length: 1`. Выведите причины.

**Ожидаемый результат:** `expired` и `maxlen`; при `maxlen` в DLX попадает сообщение `first`.

<details><summary>Подсказка</summary>

Очередь с `x-max-length: 1` и двумя публикациями вытесняет первое.

</details>

<details><summary>Решение</summary>

См. [базовую теорию](basics.ru.md#другие-причины).

</details>

## 4. 🟡 Повтор с задержкой

**Задача:** соберите очереди `main` (DLX `rx`, ключ `retry`) и `retry` (TTL 300 мс, DLX по умолчанию, ключ `main`) и `parking`. Потребитель отклоняет сообщение, пока число отказов не достигнет трёх, затем перекладывает его в `parking`. Выведите моменты попыток.

**Ожидаемый результат:** четыре попытки с интервалом около 0,3 с, одно сообщение в `parking`.

<details><summary>Подсказка</summary>

Число отказов — `count` записи `x-death` с очередью `main`.

</details>

<details><summary>Решение</summary>

См. код в [продвинутой теории](advanced.ru.md#повтор-с-задержкой).

</details>

## 5. 🔴 DLX без маршрута

**Задача:** объявите очередь с `x-dead-letter-exchange: "nowhere"` (обменника нет), отклоните в ней сообщение и выведите глубину и состояние канала. Предложите, как заметить такую потерю в проде.

**Ожидаемый результат:** глубина `0`, канал открыт.

<details><summary>Подсказка</summary>

Брокер не сообщает об ошибке; нужен внешний сигнал.

</details>

<details><summary>Решение</summary>

Проверка показала: `orphan DLX depth: 0 open: True`. Заметить потерю можно, создавая топологию (DLX, очередь разбора и привязку) при старте приложения и сверяя числа: опубликовано, подтверждено, обработано, в очереди разбора. Подробнее — [продвинутая теория](advanced.ru.md#dlx-без-маршрута).

</details>
