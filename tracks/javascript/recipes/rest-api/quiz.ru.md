---
title: "Квиз: REST API на Node.js"
lang: ru
track: javascript
kind: recipe
doc: quiz
slug: rest-api
part: 2
tags: [rest,http,fastify,validation,pagination,json-schema]
versions: "Node.js 24, Fastify 5.12.8"
status: draft
updated: 2026-12-04
---

# Квиз: REST API на Node.js

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой статус при успешном создании ресурса?

- A) 302
- B) 201
- C) 200
- D) 204

<details><summary>Ответ</summary>

**B.** Вместе с `Location`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой статус при удалении без тела ответа?

- A) 201
- B) 404
- C) 204
- D) 200 с телом

<details><summary>Ответ</summary>

**C.** 204 — No Content.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что вернуть для несуществующей задачи?

- A) 200 с `null`
- B) 500
- C) 204
- D) 404

<details><summary>Ответ</summary>

**D.** Ресурса нет.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как в тестах вызвать Fastify без сети?

- A) `app.inject()`
- B) `app.listen(80)`
- C) `curl`
- D) `app.test()`

<details><summary>Ответ</summary>

**A.** Запрос имитируется внутри процесса.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что происходит с лишним полем тела при `additionalProperties: false` в Fastify по умолчанию?

- A) Сервер падает
- B) Оно молча удаляется
- C) Запрос получает 400
- D) Оно сохраняется

<details><summary>Ответ</summary>

**B.** Так работает `removeAdditional` в Ajv Fastify; строгий отказ настраивается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Чем PUT отличается от POST по идемпотентности?

- A) POST идемпотентен, PUT нет
- B) Ни один
- C) PUT идемпотентен, POST нет
- D) Оба идемпотентны

<details><summary>Ответ</summary>

**C.** Повтор POST создаёт новый ресурс.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем верхняя граница `limit`?

- A) Ускорение сети
- B) Сортировка
- C) Кэш
- D) Защита от запроса всех записей

<details><summary>Ответ</summary>

**D.** Иначе клиент заберёт память сервера.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что вернёт клиенту необработанная ошибка в обработчике 500?

- A) Общее `internal error`
- B) Стек
- C) Пароль БД
- D) Ничего

<details><summary>Ответ</summary>

**A.** Детали идут в журнал.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `"true"` в теле стало `true`?

- A) Из-за `done`
- B) Ajv по умолчанию приводит типы
- C) Ошибка парсера
- D) Так задаёт JSON

<details><summary>Ответ</summary>

**B.** Строгость настраивается.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем курсорная пагинация лучше offset на больших наборах?

- A) Не требует индекса
- B) Быстрее сеть
- C) Стабильна при изменениях и не пропускает строки
- D) Проще

<details><summary>Ответ</summary>

**C.** `offset` вынуждает БД отбрасывать строки.
→ [Экспертная теория](expert.ru.md)

</details>
