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
updated: 2026-12-07
---

# Квиз: 05 · Внедрение зависимостей

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `inject()` в обработчике клика:

- A) Создаст новый экземпляр
- B) Бросает ошибку
- C) Работает
- D) Вернёт `null`

<details><summary>Ответ</summary>

**B.** Контекста нет.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Класс с `@Injectable()` без `providedIn` и провайдера:

- A) `undefined`
- B) Ошибка компиляции
- C) Ошибка при внедрении
- D) Создастся сам

<details><summary>Ответ</summary>

**C.** Нет провайдера.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как задать строку конфигурации?

- A) Интерфейс как токен
- B) `useClass: String`
- C) `@Service()`
- D) `InjectionToken` и `useValue`

<details><summary>Ответ</summary>

**D.** Нужен ключ в runtime.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `{ provide: X, useClass: Store }` при уже объявленном `Store`:

- A) Второй экземпляр
- B) Тот же
- C) Ошибка
- D) Замена `Store`

<details><summary>Ответ</summary>

**A.** Для псевдонима — `useExisting`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `providers` у компонента, компонент на странице дважды:

- A) Берётся корневой
- B) Два экземпляра сервиса
- C) Один
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Свой у каждого элемента.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `inject(T, { skipSelf: true })` начинает поиск:

- A) С корня
- B) Только в себе
- C) С родителя
- D) С себя

<details><summary>Ответ</summary>

**C.** Пропускает свой инжектор.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Спроецированный компонент и `viewProviders` обёртки:

- A) Видит
- B) Видит с `optional`
- C) Ошибка компиляции
- D) Не видит их

<details><summary>Ответ</summary>

**D.** Только своё представление.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Можно ли использовать интерфейс как токен?

- A) Нет, его нет в runtime
- B) Да
- C) Только с `useValue`
- D) Только в тестах

<details><summary>Ответ</summary>

**A.** Типы стираются.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Два сервиса внедряют друг друга:

- A) Работает лениво
- B) Ошибка циклической зависимости
- C) Бесконечный цикл
- D) Один получит `null`

<details><summary>Ответ</summary>

**B.** Angular обнаруживает цикл.
→ [Экспертная теория](expert.ru.md)

</details>
