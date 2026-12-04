---
title: "Квиз: Продвинутое тестирование"
lang: ru
track: python
kind: module
doc: quiz
slug: 13-testing-advanced
part: 2
tags: [testing,mocking,test-doubles,property-based-testing,hypothesis,integration-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2, Hypothesis 6.170"
status: draft
updated: 2026-12-04
---

# Квиз: Продвинутое тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `m = Mock(return_value=3)`. Что выведет `print(m(1), m.call_count)`?

- A) `Mock 1`
- B) `3 1`
- C) `1 1`
- D) `3 0`

<details><summary>Ответ</summary>

**B.** `return_value` возвращается при любом вызове.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `m = Mock(side_effect=[1, 2])`. Что вернут `m(), m()`?

- A) `1 1`
- B) `StopIteration`
- C) `1 2`
- D) `[1, 2] [1, 2]`

<details><summary>Ответ</summary>

**C.** Список — результаты по очереди.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Модуль `notify` делает `import smtplib`. Что патчить?

- A) `smtplib`
- B) `SMTP`
- C) `test_notify.SMTP`
- D) `notify.smtplib.SMTP`

<details><summary>Ответ</summary>

**D.** Там, где имя ищется.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что такое фейк?

- A) Упрощённая рабочая реализация зависимости
- B) Мок с `spec`
- C) Пропущенный тест
- D) Тест, который всегда проходит

<details><summary>Ответ</summary>

**A.** Например, словарь вместо БД.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что делает Hypothesis при падении теста?

- A) Ничего особенного
- B) Уменьшает контрпример до минимального
- C) Повторяет тест 100 раз
- D) Пропускает тест

<details><summary>Ответ</summary>

**B.** Shrinking.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что даёт `create_autospec(Cls, instance=True)`?

- A) Мок без атрибутов
- B) Фейк
- C) Мок с сигнатурами настоящего класса
- D) Настоящий объект

<details><summary>Ответ</summary>

**C.** Опечатки и неверные аргументы — ошибки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чем проверить, что асинхронный метод был дождан один раз?

- A) `assert_called_once()` у `Mock`
- B) `await_count == 0`
- C) Это невозможно
- D) `assert_awaited_once()` у `AsyncMock`

<details><summary>Ответ</summary>

**D.** Вызов без `await` не засчитывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `assume(b != 0)` в тесте Hypothesis?

- A) Отбрасывает неподходящий пример
- B) Проверяет условие как `assert`
- C) Задаёт пример
- D) Меняет стратегию

<details><summary>Ответ</summary>

**A.** Пример не считается ни успехом, ни ошибкой.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Как правильно организовать тест, требующий PostgreSQL?

- A) Удалить тест
- B) Маркер + фикстура, которая делает `skip` без сервиса
- C) Всегда падать без базы
- D) Мокать драйвер

<details><summary>Ответ</summary>

**B.** В CI база поднимается контейнером.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Лучший способ тестировать код со временем?

- A) Патчить `datetime.datetime.now`
- B) Не тестировать
- C) Передавать часы параметром
- D) `time.sleep` в тесте

<details><summary>Ответ</summary>

**C.** Фейковые часы детерминированы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Почему `m.was_called_with("y")` не падает?

- A) Проверка прошла
- B) Мок ленивый
- C) Нужен `-v`
- D) Это новый атрибут-мок, а не проверка

<details><summary>Ответ</summary>

**D.** Проверки начинаются с `assert_`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что вернёт ненастроенный `repo.find(42)` у `Mock`?

- A) Новый истинный `Mock`
- B) `None`
- C) `AttributeError`
- D) `False`

<details><summary>Ответ</summary>

**A.** Поможет `spec` или `seal`.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему `patch("datetime.datetime.now")` падает?

- A) Нужен `autospec`
- B) Атрибуты встроенного C-типа нельзя изменить
- C) Неверный путь
- D) `now` — свойство

<details><summary>Ответ</summary>

**B.** Патчите имя в тестируемом модуле.
→ [Экспертная теория](expert.ru.md)

</details>
