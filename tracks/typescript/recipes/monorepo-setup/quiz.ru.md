---
title: "Квиз: Монорепозиторий"
lang: ru
track: typescript
kind: recipe
doc: quiz
slug: monorepo-setup
part: 3
tags: [monorepo,npm-workspaces,project-references,composite,tsc-build,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, npm 11"
status: draft
updated: 2026-12-04
---

# Квиз: Монорепозиторий

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какое поле `package.json` объявляет пакеты монорепозитория npm?

- A) `modules`
- B) `workspaces`
- C) `packages`
- D) `projects`

<details><summary>Ответ</summary>

**B.** Например, `["packages/*"]`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что содержит корневой `tsconfig.json` монорепозитория?

- A) Скрипты
- B) Зависимости
- C) Только ссылки на проекты
- D) Все исходники

<details><summary>Ответ</summary>

**C.** `"files": []` и `references`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как наследовать общие настройки?

- A) `import` в `tsconfig`
- B) Копированием
- C) Нельзя
- D) `extends` в `tsconfig.json`

<details><summary>Ответ</summary>

**D.** `tsconfig.base.json`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какая команда собирает граф проектов?

- A) `tsc -b`
- B) `tsc -p`
- C) `tsc --watch`
- D) `tsc --noEmit`

<details><summary>Ответ</summary>

**A.** Build mode.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что случится при повторном `tsc -b`, если ничего не менялось?

- A) Очистка
- B) Ничего не пересобирается
- C) Пересобирается всё
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Проекты актуальны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что удаляет `tsc -b --clean`?

- A) `node_modules`
- B) `package.json`
- C) Результат сборки проектов графа
- D) Исходники

<details><summary>Ответ</summary>

**C.** `dist` и `.tsbuildinfo`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что читает зависимый проект из собранного?

- A) Исходники `.ts`
- B) Тесты
- C) Карты кода
- D) Файлы `.d.ts`

<details><summary>Ответ</summary>

**D.** Поэтому нужен `declaration`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что нужно после добавления нового пакета в `workspaces`?

- A) `npm install`
- B) Ничего
- C) `npm publish`
- D) Перезагрузка

<details><summary>Ответ</summary>

**A.** Он создаёт ссылки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Допустимы ли циклические ссылки между проектами?

- A) Только в `composite`
- B) Нет
- C) Да
- D) Только в двух проектах

<details><summary>Ответ</summary>

**B.** Граф должен быть ациклическим.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Когда нужны Nx или Turborepo?

- A) Для установки npm
- B) Для типов
- C) Для кэша и параллелизма в больших репозиториях
- D) Всегда

<details><summary>Ответ</summary>

**C.** Малым хватает `tsc -b`.
→ [Экспертная теория](expert.ru.md)

</details>
