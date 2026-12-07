---
title: "Квиз: 01 · Основы и CLI"
lang: ru
track: angular
kind: module
doc: quiz
slug: 01-basics-and-cli
part: 1
tags: [angular, components, cli, bootstrapping]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Квиз: 01 · Основы и CLI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Компонент `Badge` нужен в шаблоне `Card`. Что сделать?

- A) Ничего
- B) Добавить `Badge` в `imports` у `Card`
- C) Только импортировать файл
- D) Добавить в `providers`

<details><summary>Ответ</summary>

**B.** Standalone-зависимости.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `{{ name() }}` — зачем скобки?

- A) Синтаксис всех выражений
- B) Для экранирования
- C) Это чтение сигнала
- D) Это вызов пайпа

<details><summary>Ответ</summary>

**C.** Сигнал — функция.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где лежат статические файлы, копируемые как есть?

- A) `src/app/`
- B) `dist/`
- C) `node_modules/`
- D) `public/`

<details><summary>Ответ</summary>

**D.** Так настроено в `assets`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `ng generate pipe money` в версии 22 создаст:

- A) `money-pipe.ts`
- B) `money.pipe.ts`
- C) `pipes/money.ts`
- D) `money.component.ts`

<details><summary>Ответ</summary>

**A.** Стиль 2025.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что делает `--dry-run`?

- A) Откатывает
- B) Показывает изменения без записи
- C) Запускает тесты
- D) Создаёт без тестов

<details><summary>Ответ</summary>

**B.** Предпросмотр.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Тег незнакомого компонента в шаблоне:

- A) Ошибка только в production
- B) Автоимпорт
- C) Ошибка компиляции
- D) Пустой элемент без сообщений

<details><summary>Ответ</summary>

**C.** Строгая проверка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Какую конфигурацию по умолчанию использует `serve`?

- A) `production`
- B) `test`
- C) Никакую
- D) `development`

<details><summary>Ответ</summary>

**D.** Так в `angular.json`.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Бюджет начального бандла в новом проекте (ошибка):

- A) 1 МБ
- B) 500 кБ
- C) 5 МБ
- D) 100 кБ

<details><summary>Ответ</summary>

**A.** 500 кБ — предупреждение.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Где объявляли компоненты в старых проектах?

- A) В `index.html`
- B) В `NgModule`
- C) В `main.ts`
- D) В `angular.json`

<details><summary>Ответ</summary>

**B.** До standalone.
→ [Экспертная теория](expert.ru.md)

</details>
