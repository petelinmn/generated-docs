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
updated: 2026-12-08
---

# Квиз: 06 · Директивы и пайпы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что выбирает селектор `[appHighlight]`?

- A) Все элементы
- B) Элементы с таким атрибутом
- C) Тег `appHighlight`
- D) Класс CSS

<details><summary>Ответ</summary>

**B.** Квадратные скобки — атрибут.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как передать параметр пайпу?

- A) `date(value, 'short')`
- B) `value | date = 'short'`
- C) `value | date: 'short'`
- D) `value | date('short')`

<details><summary>Ответ</summary>

**C.** Через двоеточие.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Пайп используется без импорта:

- A) Значение без изменений
- B) Работает для встроенных
- C) Ошибка в runtime
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**D.** Standalone-зависимости.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `arr.push(x)` и чистый пайп по `arr`:

- A) Не пересчитается
- B) Пересчитается
- C) Ошибка
- D) Пересчитается дважды

<details><summary>Ответ</summary>

**A.** Ссылка прежняя.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `{{ ok ? 'a' : 'b' | uppercase }}` при `ok = true` выведет:

- A) `B`
- B) `a`
- C) `A`
- D) `b`

<details><summary>Ответ</summary>

**B.** Пайп относится к `b`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `*appHasRole="'admin'"` — это:

- A) Пайп
- B) Блок `@if`
- C) `ng-template` с директивой
- D) Атрибут без шаблона

<details><summary>Ответ</summary>

**C.** Сокращённая запись.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Скрыть кнопку директивой по роли — это защита?

- A) Да
- B) Только в production
- C) Только с SSR
- D) Нет, проверять должен сервер

<details><summary>Ответ</summary>

**D.** Клиент подконтролен пользователю.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Вход host-директивы без перечисления в `inputs`:

- A) Снаружи недоступен
- B) Доступен под своим именем
- C) Вызывает ошибку
- D) Становится атрибутом

<details><summary>Ответ</summary>

**A.** Экспорт явный.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что делает `exportAs`?

- A) Делает глобальной
- B) Позволяет получить директиву через `#ref="имя"`
- C) Экспортирует из файла
- D) Переименовывает селектор

<details><summary>Ответ</summary>

**B.** Имя для шаблона.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Какие директивы помечены устаревшими?

- A) `NgTemplateOutlet`
- B) Все атрибутные
- C) `NgIf`, `NgForOf`, `NgSwitch`
- D) `NgClass`, `NgStyle`

<details><summary>Ответ</summary>

**C.** Заменены блоками.
→ [Экспертная теория](expert.ru.md)

</details>
