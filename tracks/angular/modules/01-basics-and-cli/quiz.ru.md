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
updated: 2026-12-08
---

# Квиз: 01 · Основы и CLI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что запускает приложение?

- A) `TestBed`
- B) `bootstrapApplication`
- C) `new App()`
- D) `ng generate`

<details><summary>Ответ</summary>

**B.** Вызывается в `main.ts`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Компонент `Badge` нужен в шаблоне `Card`. Что сделать?

- A) Добавить в `providers`
- B) Ничего
- C) Добавить `Badge` в `imports` у `Card`
- D) Только импортировать файл

<details><summary>Ответ</summary>

**C.** Standalone-зависимости.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `{{ name() }}` — зачем скобки?

- A) Это вызов пайпа
- B) Синтаксис всех выражений
- C) Для экранирования
- D) Это чтение сигнала

<details><summary>Ответ</summary>

**D.** Сигнал — функция.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где лежат статические файлы, копируемые как есть?

- A) `public/`
- B) `src/app/`
- C) `dist/`
- D) `node_modules/`

<details><summary>Ответ</summary>

**A.** Так настроено в `assets`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `ng generate pipe money` в версии 22 создаст:

- A) `money.component.ts`
- B) `money-pipe.ts`
- C) `money.pipe.ts`
- D) `pipes/money.ts`

<details><summary>Ответ</summary>

**B.** Стиль 2025.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `--dry-run`?

- A) Создаёт без тестов
- B) Откатывает
- C) Показывает изменения без записи
- D) Запускает тесты

<details><summary>Ответ</summary>

**C.** Предпросмотр.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Тег незнакомого компонента в шаблоне:

- A) Пустой элемент без сообщений
- B) Ошибка только в production
- C) Автоимпорт
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**D.** Строгая проверка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Какую конфигурацию по умолчанию использует `serve`?

- A) `development`
- B) `production`
- C) `test`
- D) Никакую

<details><summary>Ответ</summary>

**A.** Так в `angular.json`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Бюджет начального бандла в новом проекте (ошибка):

- A) 100 кБ
- B) 1 МБ
- C) 500 кБ
- D) 5 МБ

<details><summary>Ответ</summary>

**B.** 500 кБ — предупреждение.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Где объявляли компоненты в старых проектах?

- A) В `angular.json`
- B) В `index.html`
- C) В `NgModule`
- D) В `main.ts`

<details><summary>Ответ</summary>

**C.** До standalone.
→ [Экспертная теория](expert.ru.md)

</details>
