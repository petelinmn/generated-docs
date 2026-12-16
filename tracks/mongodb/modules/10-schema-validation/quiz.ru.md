---
title: "Квиз: валидация схемы и её эволюция"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 10-schema-validation
part: 2
tags: [mongodb, schema-validation, json-schema, schema-versioning, migration]
status: draft
updated: 2026-12-16
---

# Квиз: валидация схемы и её эволюция

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чем задают правила?

- A) Только индексом
- B) Триггером SQL
- C) Нельзя
- D) `validator` с `$jsonSchema`

<details><summary>Ответ</summary>

**D.** Правила на коллекцию.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Когда проверяется документ?

- A) При вставке и обновлении
- B) При чтении
- C) Раз в сутки
- D) Никогда

<details><summary>Ответ</summary>

**A.** Не при чтении.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что возвращает сервер при нарушении?

- A) Перезапускается
- B) Ошибку 121 с деталями
- C) Молча принимает
- D) Удаляет

<details><summary>Ответ</summary>

**B.** `Document failed validation`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что значит `required`?

- A) Поле индексируется
- B) Поле скрыто
- C) Поле должно присутствовать
- D) Поле уникально

<details><summary>Ответ</summary>

**C.** Тип задаёт `bsonType`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что даёт `moderate`?

- A) Отключает всё
- B) Проверяет только чтение
- C) Удваивает правила
- D) Не проверяет обновления уже неподходящих

<details><summary>Ответ</summary>

**D.** Мягкий переход.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что делает `warn`?

- A) Принимает и пишет в лог
- B) Отклоняет
- C) Удаляет
- D) Мигрирует

<details><summary>Ответ</summary>

**A.** Для наблюдения.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как найти несоответствующие?

- A) Нельзя
- B) Запрос `$nor` с `$jsonSchema`
- C) Только вручную
- D) Через индекс

<details><summary>Ответ</summary>

**B.** Правила как фильтр.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как переименовать поле массово?

- A) `drop`
- B) Индекс
- C) Обновление конвейером
- D) `renameCollection`

<details><summary>Ответ</summary>

**C.** `$set` и `$unset`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему `additionalProperties: false` опасен?

- A) Замедляет чтение
- B) Отключает индексы
- C) Безопасен всегда
- D) Отклонит `_id`, если он не описан

<details><summary>Ответ</summary>

**D.** Опишите `_id`.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Порядок ломающего изменения?

- A) Читать обе формы, писать новую, мигрировать, удалить старую
- B) Сразу удалить старую
- C) Сначала миграция, потом код
- D) Выключить проверки

<details><summary>Ответ</summary>

**A.** Без простоя.
→ [Экспертная](expert.ru.md)

</details>
