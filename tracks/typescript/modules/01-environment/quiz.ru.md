---
title: "Квиз: Окружение и инструменты"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 01-environment
part: 1
tags: [typescript,tsc,tsconfig,strict,type-stripping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Окружение и инструменты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `tsc --noEmit`?

- A) Удаляет вывод
- B) Проверяет типы и не создаёт файлов
- C) Создаёт только `.d.ts`
- D) Запускает программу

<details><summary>Ответ</summary>

**B.** Запуск — отдельный шаг (`node`, `tsx`).
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что остаётся от аннотаций типов в выводе `tsc`?

- A) Проверки в рантайме
- B) Метаданные для `typeof`
- C) Ничего: они стираются
- D) Комментарии с типами

<details><summary>Ответ</summary>

**C.** Типы существуют только при компиляции.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Проверяет ли `node app.ts` типы?

- A) Да, как `tsc`
- B) Только в строгом режиме
- C) Только для `interface`
- D) Нет, только стирает их

<details><summary>Ответ</summary>

**D.** Node.js заменяет аннотации пробелами без проверки.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какое значение `strict` по умолчанию в TypeScript 7.0?

- A) `true`
- B) `false`
- C) Зависит от `target`
- D) Включено только в `--init`

<details><summary>Ответ</summary>

**A.** Раньше значение по умолчанию было `false`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Почему `node enum.ts` падает?

- A) Нужно расширение `.mts`
- B) `enum` порождает код, а Node.js умеет только стирать
- C) В `enum` ошибка типов
- D) Не хватает `tsconfig.json`

<details><summary>Ответ</summary>

**B.** Выход: `--experimental-transform-types`, `tsx` или объект `as const`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `erasableSyntaxOnly`?

- A) Стирает `.d.ts`
- B) Отключает проверку типов
- C) Запрещает синтаксис, требующий генерации кода
- D) Удаляет неиспользуемые типы

<details><summary>Ответ</summary>

**C.** Ошибка TS1294 на `enum`, свойствах-параметрах, `namespace` с кодом.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что произойдёт при `import { User } from "./types.ts"`, если `User` — интерфейс, и запуске `node main.ts`?

- A) Всё работает: импорт стирается
- B) Ошибка компиляции `tsc`
- C) Предупреждение
- D) Ошибка запуска: модуль не экспортирует `User`

<details><summary>Ответ</summary>

**D.** Нужно `import { type User }` или `import type`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что даёт `tsc a.ts` в папке с `tsconfig.json` в 7.0?

- A) Ошибку TS5112: нужен `--ignoreConfig`
- B) Компиляцию с настройками по умолчанию
- C) Компиляцию по `tsconfig.json`
- D) Запуск файла

<details><summary>Ответ</summary>

**A.** Раньше `tsconfig.json` молча игнорировался.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Создаёт ли `tsc` `.js` при ошибке типов?

- A) Только без `outDir`
- B) Да, пока не включён `noEmitOnError`
- C) Нет, никогда
- D) Только со `strict`

<details><summary>Ответ</summary>

**B.** Код возврата при этом ненулевой.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему без `types` не находится `node:fs`?

- A) `node:` — не поддерживаемый префикс
- B) Нужен `moduleResolution: classic`
- C) В 7.0 `types` по умолчанию `[]`
- D) `@types/node` не установлен всегда

<details><summary>Ответ</summary>

**C.** Решение: `"types": ["node"]`.
→ [Экспертная теория](expert.ru.md)

</details>
