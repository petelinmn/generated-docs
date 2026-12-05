---
title: "Квиз: Модули и tsconfig"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 08-modules-and-tsconfig
part: 1
tags: [typescript,modules,esm,commonjs,tsconfig,module-resolution,verbatim-module-syntax,project-references]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Модули и tsconfig

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой путь нужно написать в `.ts`-файле при `module: nodenext`, чтобы импортировать `util.ts`?

- A) `util`
- B) `./util.js`
- C) `./util.ts`
- D) `./util`

<details><summary>Ответ</summary>

**B.** Расширение выходного файла.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что происходит с `import type { T } from "./a.js"` при компиляции?

- A) Загружает модуль во время выполнения
- B) Вызывает ошибку
- C) Стирается из JavaScript
- D) Превращается в `require`

<details><summary>Ответ</summary>

**C.** Типовые импорты не попадают в вывод.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что по умолчанию в TypeScript 7 делает `strict`?

- A) Выключен
- B) Включается только в `--init`
- C) Работает только для классов
- D) Включён без настройки

<details><summary>Ответ</summary>

**D.** Неявный `any` даёт ошибку без `tsconfig`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как увидеть итоговую конфигурацию с учётом `extends`?

- A) `tsc --showConfig`
- B) `tsc --init`
- C) `tsc --version`
- D) `tsc --listFiles`

<details><summary>Ответ</summary>

**A.** `--showConfig` печатает итоговую конфигурацию.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что определяет формат `.ts`-файла при `nodenext`?

- A) Первая строка файла
- B) Поле `type` ближайшего `package.json`
- C) Опция `target`
- D) Имя папки

<details><summary>Ответ</summary>

**B.** Для `.mts`/`.cts` формат задан расширением.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что даёт `verbatimModuleSyntax`?

- A) Включает бандлинг
- B) Преобразует ESM в CommonJS
- C) Требует `import type` для типов и сохраняет остальные импорты
- D) Удаляет все импорты

<details><summary>Ответ</summary>

**C.** Так однофайловые транспайлеры знают, что стирать.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Переписывает ли `tsc` `@lib/util.js` из `paths` в относительный путь в выходном файле?

- A) Да, всегда
- B) Да, при `outDir`
- C) Да, при `declaration`
- D) Нет

<details><summary>Ответ</summary>

**D.** Псевдонимы должен понимать сборщик или загрузчик.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что вернёт `a[5]` для `number[]` при `noUncheckedIndexedAccess`?

- A) `number | undefined`
- B) `number`
- C) `never`
- D) `unknown`

<details><summary>Ответ</summary>

**A.** Опция добавляет `undefined` к элементам.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что произойдёт при `import "./nothing.js"` на несуществующий файл в TypeScript 7.0.2?

- A) Файл создаётся автоматически
- B) Ошибка TS2882
- C) Ничего: побочные импорты не проверяются
- D) Предупреждение во время выполнения

<details><summary>Ответ</summary>

**B.** `noUncheckedSideEffectImports` включена по умолчанию.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что произойдёт с `moduleResolution: "node10"` в TypeScript 7?

- A) Заменяется на `bundler`
- B) Игнорируется
- C) Ошибка: значение удалено
- D) Работает как раньше

<details><summary>Ответ</summary>

**C.** TS5108: Option has been removed.
→ [Экспертная теория](expert.ru.md)

</details>
