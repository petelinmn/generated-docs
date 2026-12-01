---
title: "Квиз: rabbitmqctl"
lang: ru
track: rabbitmq
kind: library
doc: quiz
slug: rabbitmqctl
part: 2
tags: [rabbitmq,rabbitmqctl,rabbitmq-diagnostics,rabbitmqadmin,policy,permissions]
versions: "RabbitMQ 4.4.1; rabbitmqadmin 2.35.0"
status: draft
updated: 2026-12-01
---

# Квиз: rabbitmqctl

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 В каком порядке задаются выражения в `set_permissions`?

- A) configure, read, write
- B) configure, write, read
- C) read, write, configure
- D) write, read, configure

<details><summary>Ответ</summary>

**B.** Перестановка write и read — частая причина `ACCESS_REFUSED`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой ключ выбирает виртуальный хост?

- A) `-n`
- B) `-h`
- C) `-p`
- D) `-v`

<details><summary>Ответ</summary>

**C.** `-n` выбирает узел, а не vhost.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что может новый пользователь без прав?

- A) Всё
- B) Только читать
- C) Только в `/`
- D) Ни к одному vhost не обратиться

<details><summary>Ответ</summary>

**D.** Права нужно выдать явно для каждого vhost.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что нужно `rabbitmqctl` для связи с узлом?

- A) Совпадающий Erlang cookie
- B) Пароль `guest`
- C) Плагин management
- D) TLS-сертификат всегда

<details><summary>Ответ</summary>

**A.** Пароли пользователей нужны HTTP API, а не `rabbitmqctl`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Две политики подходят очереди. Что применится?

- A) Ни одна
- B) Одна, с большим приоритетом
- C) Обе, объединённые
- D) Первая созданная

<details><summary>Ответ</summary>

**B.** Политики не объединяются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Чего нет в экспорте определений?

- A) Привязок
- B) Политик
- C) Сообщений
- D) Пользователей

<details><summary>Ответ</summary>

**C.** Это копия топологии, а не данных.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой вывод разбирать в скрипте?

- A) Таблицу `pretty_table`
- B) Журнал узла
- C) Веб-страницу UI
- D) `--formatter json`

<details><summary>Ответ</summary>

**D.** Таблица содержит оформление и управляющие символы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как работает `rabbitmqadmin` 2.x?

- A) Через HTTP API
- B) Через AMQP
- C) Читает файлы данных
- D) Через cookie

<details><summary>Ответ</summary>

**A.** Ему нужны пользователь и пароль, а не cookie.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `list_queues -p typo` с несуществующим vhost…

- A) Создаст vhost
- B) Пустой список и код 0
- C) Ошибка и код 64
- D) Покажет `/`

<details><summary>Ответ</summary>

**B.** Проверяйте существование vhost отдельно (`list_vhosts`).
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что делает `rabbitmqctl reset`?

- A) Сбрасывает метрики
- B) Меняет пароль
- C) Возвращает узел в начальное состояние, теряя данные
- D) Перезапускает без потерь

<details><summary>Ответ</summary>

**C.** Перезапуск без потерь — это `stop_app` и `start_app`.
→ [Экспертная теория](expert.ru.md)

</details>
