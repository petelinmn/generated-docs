---
title: "Квиз: 06 · Пакеты и модули"
lang: ru
track: golang
kind: module
doc: quiz
slug: 06-packages-and-modules
part: 1
tags: [golang, packages, modules, versioning, workspaces]
versions: "Go 1.27; golang.org/x/sync 0.25.0"
status: draft
updated: 2026-12-07
---

# Квиз: 06 · Пакеты и модули

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `go mod tidy`:

- A) Удаляет кэш
- B) Приводит `go.mod` в соответствие с импортами
- C) Обновляет всё до новейшего
- D) Форматирует код

<details><summary>Ответ</summary>

**B.** Версии без нужды не поднимаются.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `import _ "driver"`:

- A) Игнорирует пакет полностью
- B) Делает пакет приватным
- C) Только выполняет инициализацию пакета
- D) Импортирует все имена

<details><summary>Ответ</summary>

**C.** Нужен ради побочного эффекта.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какие файлы зависимостей коммитят?

- A) Только `go.mod`
- B) Кэш модулей
- C) Ни один
- D) `go.mod` и `go.sum`

<details><summary>Ответ</summary>

**D.** Суммы защищают от подмены.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 A требует x v1.2, B требует x v1.4, опубликована v1.9. Выберется:

- A) v1.4
- B) v1.9
- C) v1.2
- D) Обе v1.2 и v1.4

<details><summary>Ответ</summary>

**A.** Наибольшая из требуемых.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Пакеты `a` и `b` импортируют друг друга:

- A) Паника при старте
- B) Ошибка сборки
- C) Работает
- D) Предупреждение

<details><summary>Ответ</summary>

**B.** Циклы запрещены.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Где виден `x/internal/y`?

- A) Везде в репозитории
- B) Любому модулю
- C) Внутри дерева `x`
- D) Только в `x/internal`

<details><summary>Ответ</summary>

**C.** Корень — родитель `internal`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Для локальной работы над двумя модулями лучше:

- A) Копировать код
- B) Общий `go.sum`
- C) `vendor`
- D) `go.work`

<details><summary>Ответ</summary>

**D.** Не меняет `go.mod`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Тег опубликованной версии переписали:

- A) Проверка сумм обнаружит расхождение
- B) Все получат новое незаметно
- C) Прокси удалит модуль
- D) Ничего не проверяется

<details><summary>Ответ</summary>

**A.** Выпускают новую версию и `retract`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Приватный репозиторий компании требует:

- A) `retract`
- B) `GOPRIVATE`
- C) `GOFLAGS=-private`
- D) `internal/`

<details><summary>Ответ</summary>

**B.** Иначе запрос пойдёт в прокси и sumdb.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Мажорная версия 3 модуля:

- A) Не поддерживается
- B) Требует нового репозитория
- C) Имеет путь с `/v3`
- D) Заменяет v1 по тому же пути

<details><summary>Ответ</summary>

**C.** Импортная совместимость.
→ [Экспертная теория](expert.ru.md)

</details>
