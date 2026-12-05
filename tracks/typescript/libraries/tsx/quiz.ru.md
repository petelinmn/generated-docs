---
title: "Квиз: tsx"
lang: ru
track: typescript
kind: library
doc: quiz
slug: tsx
part: 2
tags: [tsx,typescript,runner,esm,commonjs,esbuild]
versions: "tsx 4.23.15, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: tsx

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `tsx file.ts`?

- A) Публикует пакет
- B) Запускает файл без отдельной компиляции
- C) Проверяет типы
- D) Создаёт `dist/`

<details><summary>Ответ</summary>

**B.** Типы стираются.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что произойдёт с кодом, где `const n: number = "x"`?

- A) Зависнет
- B) Исправит тип
- C) tsx его запустит
- D) tsx выдаст ошибку типа

<details><summary>Ответ</summary>

**C.** Проверку делает `tsc`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какое расширение даёт CommonJS?

- A) `.mts`
- B) `.d.ts`
- C) `.tsx`
- D) `.cts`

<details><summary>Ответ</summary>

**D.** В нём `typeof require` — `function`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где находятся аргументы командной строки?

- A) `process.argv.slice(2)`
- B) `process.args`
- C) `import.meta.args`
- D) `env.ARGS`

<details><summary>Ответ</summary>

**A.** Как в Node.js.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что с `enum` в `node file.ts` и в tsx?

- A) Работает только в node
- B) Ошибка в node, работает в tsx
- C) Работает везде
- D) Ошибка везде

<details><summary>Ответ</summary>

**B.** Встроенное стирание типов не генерирует код.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как записать `paths` в TypeScript 7?

- A) Абсолютными путями диска
- B) Нельзя
- C) Относительно `tsconfig.json`, без `baseUrl`
- D) Только с `baseUrl`

<details><summary>Ответ</summary>

**C.** `baseUrl` удалён.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как подключить tsx к обычному `node`?

- A) `node --tsx file.ts`
- B) `node -r ts`
- C) Нельзя
- D) `node --import tsx file.ts`

<details><summary>Ответ</summary>

**D.** Загрузчик для хуков модулей.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чем заменить `enum` без потери типобезопасности?

- A) Объект `as const` и тип из его значений
- B) `any`
- C) `Symbol`
- D) Ничем

<details><summary>Ответ</summary>

**A.** Работает в любом режиме.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему tsx не заменяет сборку для публикации?

- A) Он медленнее `tsc` при проверке
- B) Потребители получают исходники без типов-деклараций и зависят от загрузчика
- C) Он не умеет ESM
- D) Он запрещён

<details><summary>Ответ</summary>

**B.** Публикуют JavaScript и `.d.ts`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что остаётся задачей `tsc --noEmit` при использовании tsx?

- A) Разрешение `paths`
- B) Стирание типов
- C) Проверка типов
- D) Запуск

<details><summary>Ответ</summary>

**C.** tsx только стирает типы.
→ [Экспертная теория](expert.ru.md)

</details>
