---
title: "Квиз: 05 · Внедрение зависимостей"
lang: ru
track: angular
kind: module
doc: quiz
slug: 05-dependency-injection
part: 1
tags: [angular, dependency-injection, services]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Квиз: 05 · Внедрение зависимостей

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Два компонента внедряют `@Service()`-класс. Они получат:

- A) Ошибку
- B) Один экземпляр
- C) Два экземпляра
- D) Копию при каждом чтении

<details><summary>Ответ</summary>

**B.** Корневой синглтон.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `inject()` в обработчике клика:

- A) Вернёт `null`
- B) Создаст новый экземпляр
- C) Бросает ошибку
- D) Работает

<details><summary>Ответ</summary>

**C.** Контекста нет.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Класс с `@Injectable()` без `providedIn` и провайдера:

- A) Создастся сам
- B) `undefined`
- C) Ошибка компиляции
- D) Ошибка при внедрении

<details><summary>Ответ</summary>

**D.** Нет провайдера.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как задать строку конфигурации?

- A) `InjectionToken` и `useValue`
- B) Интерфейс как токен
- C) `useClass: String`
- D) `@Service()`

<details><summary>Ответ</summary>

**A.** Нужен ключ в runtime.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `{ provide: X, useClass: Store }` при уже объявленном `Store`:

- A) Замена `Store`
- B) Второй экземпляр
- C) Тот же
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Для псевдонима — `useExisting`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `providers` у компонента, компонент на странице дважды:

- A) Ошибка
- B) Берётся корневой
- C) Два экземпляра сервиса
- D) Один

<details><summary>Ответ</summary>

**C.** Свой у каждого элемента.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `inject(T, { skipSelf: true })` начинает поиск:

- A) С себя
- B) С корня
- C) Только в себе
- D) С родителя

<details><summary>Ответ</summary>

**D.** Пропускает свой инжектор.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Спроецированный компонент и `viewProviders` обёртки:

- A) Не видит их
- B) Видит
- C) Видит с `optional`
- D) Ошибка компиляции

<details><summary>Ответ</summary>

**A.** Только своё представление.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Можно ли использовать интерфейс как токен?

- A) Только в тестах
- B) Нет, его нет в runtime
- C) Да
- D) Только с `useValue`

<details><summary>Ответ</summary>

**B.** Типы стираются.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Два сервиса внедряют друг друга:

- A) Один получит `null`
- B) Работает лениво
- C) Ошибка циклической зависимости
- D) Бесконечный цикл

<details><summary>Ответ</summary>

**C.** Angular обнаруживает цикл.
→ [Экспертная теория](expert.ru.md)

</details>
