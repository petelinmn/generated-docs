---
title: "Квиз: 08 · Тестирование"
lang: ru
track: django
kind: module
doc: quiz
slug: 08-testing
part: 2
tags: [django, testing, pytest, test-data, integration-tests]
versions: "Django 6.1, pytest-django 4.14, factory_boy 3.3; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 08 · Тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что происходит с базой после теста `TestCase`?

- A) удаляется целиком
- B) изменения откатываются
- C) остаётся как есть
- D) очищаются все таблицы

<details>
<summary>Ответ</summary>


**B.** Очистка таблиц — это `TransactionTestCase`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Для чего `SimpleTestCase`?

<details>
<summary>Ответ</summary>


Для проверок без базы: они мгновенны. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Уйдёт ли письмо из теста покупателю?

<details>
<summary>Ответ</summary>


Нет, попадёт в `mail.outbox`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что проверяет `assertContains`?

<details>
<summary>Ответ</summary>


Статус 200 и наличие текста. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Зачем проверять число заказов после неверной формы?

<details>
<summary>Ответ</summary>


Ответ 400 не доказывает, что ничего не записано. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что разрешает фикстура `db`?

<details>
<summary>Ответ</summary>


Обращение к базе с откатом после теста. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Зачем `Sequence` в фабрике?

<details>
<summary>Ответ</summary>


Уникальные значения для каждого объекта. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему `force_login`, а не `login`?

<details>
<summary>Ответ</summary>


Не тратит время на проверку хеша пароля. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 После ожидаемого `IntegrityError` тест падает на следующем запросе. Что делать?

<details>
<summary>Ответ</summary>


Обернуть ошибочное действие в `transaction.atomic()`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Проверяет ли `Client` CSRF?

<details>
<summary>Ответ</summary>


Нет, если не задать `enforce_csrf_checks=True`. → [Экспертная теория](expert.ru.md)


</details>
