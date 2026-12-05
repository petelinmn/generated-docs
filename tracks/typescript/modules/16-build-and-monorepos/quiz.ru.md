---
title: "Квиз: Сборка и монорепозитории"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 16-build-and-monorepos
part: 2
tags: [typescript,build,esbuild,project-references,composite,monorepo,npm-workspaces,tsc]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Квиз: Сборка и монорепозитории

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Проверяет ли esbuild типы TypeScript?

- A) Только `interface`
- B) Нет, он только стирает типы
- C) Да, как `tsc`
- D) Да, при флаге `--bundle`

<details><summary>Ответ</summary>

**B.** В примере esbuild собрал код с типовой ошибкой.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какая команда проверяет типы, не создавая файлов?

- A) `tsc -b`
- B) `tsc --showConfig`
- C) `tsc --noEmit`
- D) `tsc --init`

<details><summary>Ответ</summary>

**C.** Типичная проверка в CI.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Зачем указывать `rootDir` в TypeScript 7 при исходниках в `src/`?

- A) Для ускорения
- B) Чтобы включить `strict`
- C) Это не нужно
- D) Иначе ошибка TS5011

<details><summary>Ответ</summary>

**D.** Компилятор не угадывает корень.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что включает поле `workspaces` в `package.json`?

- A) Связывание пакетов репозитория
- B) Параллельные тесты
- C) Сборку TypeScript
- D) Публикацию

<details><summary>Ответ</summary>

**A.** `npm install` создаёт ссылки в `node_modules`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что обязан иметь проект, на который указывает `references`?

- A) Папку `dist` в Git
- B) `"composite": true`
- C) `"strict": false`
- D) `"noEmit": true`

<details><summary>Ответ</summary>

**B.** Иначе ошибка TS6306.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `tsc -b`, если в `core` есть ошибка, а `app` от него зависит?

- A) Игнорирует ошибку
- B) Удаляет `core`
- C) Сообщает ошибку и не собирает `app`
- D) Собирает `app` всё равно

<details><summary>Ответ</summary>

**C.** Сборка идёт в порядке зависимостей.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Откуда `app` берёт типы `@demo/core`?

- A) Из исходников `core/src`
- B) Из `@types/core`
- C) Из `package-lock.json`
- D) Из `.d.ts` в `dist` пакета `core`

<details><summary>Ответ</summary>

**D.** Условие `types` в `exports`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что такое `emitDeclarationOnly`?

- A) `tsc` пишет только `.d.ts`
- B) `tsc` пишет только `.js`
- C) Запрет деклараций
- D) Режим наблюдения

<details><summary>Ответ</summary>

**A.** Код в этом случае собирает сборщик.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему сборщик быстрее `tsc`, но не находит типовые ошибки?

- A) Нет разницы
- B) Разбирает файлы по отдельности и стирает типы без анализа
- C) Использует кэш типов
- D) Он ограничен `interface`

<details><summary>Ответ</summary>

**B.** Нет межфайлового анализа типов.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что делает `"files": []` в корневом `tsconfig.json` с `references`?

- A) Включает `strict`
- B) Запрещает `-b`
- C) Корень только перечисляет проекты и сам ничего не компилирует
- D) Отключает все проекты

<details><summary>Ответ</summary>

**C.** Это «решающий» файл.
→ [Экспертная теория](expert.ru.md)

</details>
