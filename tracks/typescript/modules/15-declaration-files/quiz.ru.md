---
title: "Квиз: Файлы деклараций"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 15-declaration-files
part: 2
tags: [typescript,declaration-files,d-ts,definitelytyped,module-augmentation,declaration-merging,ambient-declarations]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Файлы деклараций

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что содержит файл `.d.ts`?

- A) Конфигурацию компилятора
- B) Только типы, без реализации
- C) Скомпилированный JavaScript
- D) Тесты

<details><summary>Ответ</summary>

**B.** Он описывает форму кода.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какая ошибка возникает при импорте JavaScript-модуля без деклараций?

- A) TS2345
- B) TS1484
- C) TS7016
- D) TS2322

<details><summary>Ответ</summary>

**C.** «Could not find a declaration file for module».
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где публикуются типы для пакетов без собственных деклараций?

- A) `types-имя`
- B) В `package-lock.json`
- C) В `node_modules/.bin`
- D) `@types/имя`

<details><summary>Ответ</summary>

**D.** Проект DefinitelyTyped.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какое объявление создаёт глобальное имя, доступное и как `globalThis.NAME`?

- A) `declare var NAME`
- B) `declare const NAME`
- C) `declare let NAME`
- D) `declare type NAME`

<details><summary>Ответ</summary>

**A.** `const` и `let` не попадают в `globalThis`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `declare module "*.svg"`?

- A) Ничего
- B) Описывает все импорты, подходящие под шаблон
- C) Подключает SVG к сборке
- D) Создаёт файл

<details><summary>Ответ</summary>

**B.** Типы для ресурсов бандлера.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как добавить поле в интерфейс из другого модуля?

- A) Изменить `node_modules`
- B) Невозможно
- C) `declare module "путь" { interface X { … } }` в файле-модуле
- D) Переопределить `type X`

<details><summary>Ответ</summary>

**C.** Интерфейсы сливаются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что произойдёт при двух `interface Box` с разными полями в одной области?

- A) Ошибка дублирования
- B) Второй проигнорируется
- C) Первый проигнорируется
- D) Они сольются в один

<details><summary>Ответ</summary>

**D.** Это слияние деклараций.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `skipLibCheck: true`?

- A) Пропускает проверку файлов `.d.ts`
- B) Пропускает сборку
- C) Отключает `strict`
- D) Удаляет декларации

<details><summary>Ответ</summary>

**A.** Ускоряет проверку, скрывая ошибки деклараций.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему имя из `globals.d.ts` недоступно, если в файле есть `import type …`?

- A) Нужен `skipLibCheck`
- B) Файл стал модулем, а не скриптом
- C) Импорт стирает объявления
- D) Это ошибка компилятора

<details><summary>Ответ</summary>

**B.** Глобалы тогда объявляют в `declare global`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Проверяет ли компилятор, что `.d.ts` соответствует реальному JavaScript?

- A) Да, при `declaration`
- B) Да, при `skipLibCheck: false`
- C) Нет
- D) Да, при `strict`

<details><summary>Ответ</summary>

**C.** Расхождение проявится только во время выполнения.
→ [Экспертная теория](expert.ru.md)

</details>
