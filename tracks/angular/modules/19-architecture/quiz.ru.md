---
title: "Квиз: 19 · Архитектура приложения"
lang: ru
track: angular
kind: module
doc: quiz
slug: 19-architecture
part: 3
tags: [angular, architecture, dependency-injection, style-guide]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Квиз: 19 · Архитектура приложения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая структура соответствует style guide?

- A) `utils/`, `helpers/`
- B) `cart/`, `orders/`, `shared/`
- C) `components/`, `services/`, `pipes/`
- D) Всё в `app/`

<details><summary>Ответ</summary>

**B.** По функциональности.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Презентационный компонент:

- A) Меняет глобальный стор
- B) Читает маршрут
- C) Получает входы и испускает выходы
- D) Сам делает HTTP-запросы

<details><summary>Ответ</summary>

**C.** Так он переиспользуем.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где лежит тест `cart-store.ts`?

- A) В общей папке `tests`
- B) Внутри самого файла
- C) В `e2e/`
- D) Рядом, `cart-store.spec.ts`

<details><summary>Ответ</summary>

**D.** Так советует style guide.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Чем может служить абстрактный класс в DI?

- A) Токеном и типом
- B) Только типом
- C) Только токеном
- D) Ничем

<details><summary>Ответ</summary>

**A.** Интерфейс исчезает при компиляции.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `providers: [provideRouter(...)]`-подобная функция в компоненте:

- A) Работает только в разработке
- B) Ошибка компиляции
- C) Работает
- D) Игнорируется

<details><summary>Ответ</summary>

**B.** `EnvironmentProviders`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `provideAppInitializer` выполняет функцию:

- A) При уничтожении
- B) Только в тестах
- C) При запуске приложения
- D) При каждой навигации

<details><summary>Ответ</summary>

**C.** Инициализация.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что сделает свой `ErrorHandler` с ошибкой в обработчике клика?

- A) Не увидит
- B) Остановит приложение
- C) Повторит клик
- D) Получит её

<details><summary>Ответ</summary>

**D.** Единая точка.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Раздел `orders` импортирует из `cart`. Что лучше?

- A) Вынести общее в `shared`
- B) Скопировать код
- C) Импортировать и наоборот
- D) Объединить всё в один раздел

<details><summary>Ответ</summary>

**A.** Зависимости в одну сторону.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Почему `@angular/core` — peer-зависимость библиотеки?

- A) Это необязательно и ни на что не влияет
- B) Чтобы не появилась вторая копия
- C) Чтобы ускорить сборку
- D) Чтобы скрыть версию

<details><summary>Ответ</summary>

**B.** Две копии ломают приложение.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Когда библиотека оправдана?

- A) Когда больше трёх компонентов
- B) Для тестов
- C) Код нужен нескольким приложениям
- D) В каждом новом проекте

<details><summary>Ответ</summary>

**C.** Иначе только издержки.
→ [Экспертная теория](expert.ru.md)

</details>
