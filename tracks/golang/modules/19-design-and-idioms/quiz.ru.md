---
title: "Квиз: 19 · Проектирование и идиомы"
lang: ru
track: golang
kind: module
doc: quiz
slug: 19-design-and-idioms
part: 3
tags: [golang, project-layout, api-design, dependency-injection, idioms]
versions: "Go 1.27"
status: draft
updated: 2026-12-07
---

# Квиз: 19 · Проектирование и идиомы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Хорошее имя пакета:

- A) `models_v2`
- B) `billing`
- C) `utils`
- D) `common`

<details><summary>Ответ</summary>

**B.** Имя говорит, что пакет даёт.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Пакет `internal/x` может импортировать:

- A) Только `main`
- B) Только тесты
- C) Код внутри родительского каталога `internal`
- D) Любой модуль

<details><summary>Ответ</summary>

**C.** Это проверяет компилятор.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `var e *MyErr; return e` из функции с результатом `error`:

- A) Равно `nil`
- B) Паника сразу
- C) Ошибка компиляции
- D) Не равно `nil`

<details><summary>Ответ</summary>

**D.** Тип в интерфейсе задан.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `x, err := f()` внутри `if` при внешних `x`, `err`:

- A) Объявляет новые переменные
- B) Присваивает внешним
- C) Ошибка компиляции
- D) Паника

<details><summary>Ответ</summary>

**A.** Это затенение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `defer f.Close()` в цикле по тысяче файлов:

- A) Ошибка компиляции
- B) Файлы открыты до конца функции
- C) Закрываются на каждой итерации
- D) Не закрываются никогда

<details><summary>Ответ</summary>

**B.** Вынесите тело в функцию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Нулевое значение `sync.Mutex`:

- A) Заблокирован
- B) Паникует при `Lock`
- C) Готовый свободный мьютекс
- D) Требует `New`

<details><summary>Ответ</summary>

**C.** Пример полезного нулевого значения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Библиотечная функция получила неверный ввод:

- A) Вызвать `os.Exit`
- B) Вызвать `log.Fatal`
- C) Молча исправить
- D) Вернуть ошибку

<details><summary>Ответ</summary>

**D.** Решает вызывающий.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Добавление метода в экспортированный интерфейс:

- A) Ломает чужие реализации
- B) Всегда безопасно
- C) Ломает только тесты
- D) Невозможно

<details><summary>Ответ</summary>

**A.** Им не хватит метода.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Официальное руководство по структуре модуля:

- A) Его нет
- B) go.dev/doc/modules/layout
- C) Популярный репозиторий project-layout
- D) Каталог `pkg` обязателен

<details><summary>Ответ</summary>

**B.** Сторонние шаблоны — не стандарт.
→ [Экспертная теория](expert.ru.md)

</details>
