---
title: "Квиз: Публикация библиотеки"
lang: ru
track: typescript
kind: recipe
doc: quiz
slug: library-publishing
part: 3
tags: [library-publishing,npm,package-exports,declaration-files,dual-package,esm,commonjs,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Квиз: Публикация библиотеки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что определяет поле `exports`?

- A) Скрипты
- B) Публичные точки входа пакета
- C) Список зависимостей
- D) Версию

<details><summary>Ответ</summary>

**B.** Остальное закрыто.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какая команда показывает состав пакета без публикации?

- A) `npm ls`
- B) `npm audit`
- C) `npm pack --dry-run`
- D) `npm publish`

<details><summary>Ответ</summary>

**C.** Файлы архива без загрузки.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает поле `files`?

- A) Задаёт точку входа
- B) Указывает тесты
- C) Включает `.d.ts`
- D) Ограничивает содержимое пакета

<details><summary>Ответ</summary>

**D.** `package.json` включается всегда.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какая опция `tsc` создаёт `.d.ts`?

- A) `declaration`
- B) `sourceMap`
- C) `noEmit`
- D) `allowJs`

<details><summary>Ответ</summary>

**A.** Рядом с JavaScript.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что даст импорт `mylib/dist/internal.js`, если его нет в `exports`?

- A) Предупреждение
- B) `ERR_PACKAGE_PATH_NOT_EXPORTED`
- C) Успешный импорт
- D) `undefined`

<details><summary>Ответ</summary>

**B.** Намеренная защита.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему `types` ставят перед `default`?

- A) Так требует npm
- B) Без разницы
- C) Условия проверяются по порядку
- D) Так быстрее

<details><summary>Ответ</summary>

**C.** `default` подходит всем.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как проверить типы пакета со стороны потребителя?

- A) Запустить тесты
- B) Проверить `package.json` глазами
- C) Нельзя
- D) Отдельный файл, импортирующий пакет по имени

<details><summary>Ответ</summary>

**D.** Ошибка типа видна благодаря `.d.ts`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что обязательно попадает в пакет?

- A) `package.json`
- B) `src/`
- C) `tsconfig.json`
- D) Тесты

<details><summary>Ответ</summary>

**A.** Остальное — по `files`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Для чего `.d.cts`?

- A) Для карт кода
- B) Декларации для CommonJS-потребителей
- C) Для Deno
- D) Для тестов

<details><summary>Ответ</summary>

**B.** Соответствует `.cjs`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 В чём риск двойной поставки?

- A) Потеря типов
- B) Невозможность публикации
- C) Две копии модуля с разным состоянием
- D) Более долгая сборка

<details><summary>Ответ</summary>

**C.** ESM и CommonJS загружают отдельные экземпляры.
→ [Экспертная теория](expert.ru.md)

</details>
