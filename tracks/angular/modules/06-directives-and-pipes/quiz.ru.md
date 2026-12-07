---
title: "Квиз: 06 · Директивы и пайпы"
lang: ru
track: angular
kind: module
doc: quiz
slug: 06-directives-and-pipes
part: 1
tags: [angular, directives, pipes]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Квиз: 06 · Директивы и пайпы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как передать параметр пайпу?

- A) `value | date = 'short'`
- B) `value | date: 'short'`
- C) `value | date('short')`
- D) `date(value, 'short')`

<details><summary>Ответ</summary>

**B.** Через двоеточие.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Пайп используется без импорта:

- A) Работает для встроенных
- B) Ошибка в runtime
- C) Ошибка компиляции
- D) Значение без изменений

<details><summary>Ответ</summary>

**C.** Standalone-зависимости.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `arr.push(x)` и чистый пайп по `arr`:

- A) Пересчитается
- B) Ошибка
- C) Пересчитается дважды
- D) Не пересчитается

<details><summary>Ответ</summary>

**D.** Ссылка прежняя.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `{{ ok ? 'a' : 'b' | uppercase }}` при `ok = true` выведет:

- A) `a`
- B) `A`
- C) `b`
- D) `B`

<details><summary>Ответ</summary>

**A.** Пайп относится к `b`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `*appHasRole="'admin'"` — это:

- A) Блок `@if`
- B) `ng-template` с директивой
- C) Атрибут без шаблона
- D) Пайп

<details><summary>Ответ</summary>

**B.** Сокращённая запись.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Скрыть кнопку директивой по роли — это защита?

- A) Только в production
- B) Только с SSR
- C) Нет, проверять должен сервер
- D) Да

<details><summary>Ответ</summary>

**C.** Клиент подконтролен пользователю.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Вход host-директивы без перечисления в `inputs`:

- A) Доступен под своим именем
- B) Вызывает ошибку
- C) Становится атрибутом
- D) Снаружи недоступен

<details><summary>Ответ</summary>

**D.** Экспорт явный.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Что делает `exportAs`?

- A) Позволяет получить директиву через `#ref="имя"`
- B) Экспортирует из файла
- C) Переименовывает селектор
- D) Делает глобальной

<details><summary>Ответ</summary>

**A.** Имя для шаблона.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Какие директивы помечены устаревшими?

- A) Все атрибутные
- B) `NgIf`, `NgForOf`, `NgSwitch`
- C) `NgClass`, `NgStyle`
- D) `NgTemplateOutlet`

<details><summary>Ответ</summary>

**B.** Заменены блоками.
→ [Экспертная теория](expert.ru.md)

</details>
