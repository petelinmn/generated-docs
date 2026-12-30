---
title: "Квиз: Полнотекстовый поиск и расширения"
lang: ru
track: postgresql
kind: module
doc: quiz
slug: 08a-full-text-search-and-extensions
part: 2
tags: [postgresql, full-text-search, pg-trgm, extensions, gin-index]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# Квиз: Полнотекстовый поиск и расширения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает `to_tsvector('english', ...)` со словом «The»?

<details><summary>Ответ</summary>

Отбрасывает как стоп-слово.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какую функцию взять для ввода пользователя?

- A) `to_tsquery`
- B) `websearch_to_tsquery`
- C) `to_tsvector`
- D) `ts_rank`

<details><summary>Ответ</summary>

**B.**

</details>

## 3. 🟢 Оператор совпадения?

<details><summary>Ответ</summary>

`@@`.

</details>

## 4. 🟢 Зачем `setweight`?

<details><summary>Ответ</summary>

Чтобы совпадения в разных полях весили по-разному.

</details>

## 5. 🟡 Найдётся ли `teapto` полнотекстовым поиском?

<details><summary>Ответ</summary>

Нет: нужны триграммы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное

- [ ] A) `pg_trgm` может ускорить `ILIKE '%abc%'`.
- [ ] B) `CREATE EXTENSION` действует на весь кластер.
- [ ] C) Порог `%` по умолчанию 0.3.
- [ ] D) `citext` меняет сохранённый регистр.

<details><summary>Ответ</summary>

**A, C.**

</details>

## 7. 🟡 Что запрещает `EXCLUDE USING gist (room WITH =, during WITH &&)`?

<details><summary>Ответ</summary>

Две брони одной комнаты с пересекающимся временем.

</details>

## 8. 🟡 Найдите ошибку: `WHERE to_tsvector(name) @@ ...` при индексе по `to_tsvector('english', name)`.

<details><summary>Ответ</summary>

Выражение не совпадает с индексным — индекс не используется.

</details>

## 9. 🔴 Что вернёт `websearch_to_tsquery('english','a & (b')`?

<details><summary>Ответ</summary>

`'b'`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Какой индекс упорядочит по расстоянию триграмм?

<details><summary>Ответ</summary>

GiST с `gist_trgm_ops`.

</details>
