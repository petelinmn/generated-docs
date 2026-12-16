---
title: "Квиз: контрактные и API-тесты"
lang: ru
track: testing
kind: module
doc: quiz
slug: 07-contract-and-api-tests
part: 2
tags: [contract-testing, api-testing, pact, openapi, consumer-driven-contracts]
status: draft
updated: 2026-12-16
---

# Квиз: контрактные и API-тесты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что описывает контракт?

- A) Структуру базы
- B) Покрытие
- C) Что потребитель ждёт от поставщика
- D) Как деплоить

<details><summary>Ответ</summary>

**C.** Формат обмена.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Мешает ли лишнее поле `note` контракту из примера?

- A) Да, тест падает
- B) Только в CI
- C) Только для POST
- D) Нет

<details><summary>Ответ</summary>

**D.** Дополнительные поля разрешены.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что сломает потребителя?

- A) Переименование `status`
- B) Новое поле
- C) Более быстрый ответ
- D) Новый эндпоинт

<details><summary>Ответ</summary>

**A.** Поле исчезло.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Кто проверяет контракт Pact в итоге?

- A) Браузер
- B) Поставщик
- C) Пользователь
- D) База данных

<details><summary>Ответ</summary>

**B.** Он воспроизводит взаимодействия.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что даёт Pact Broker?

- A) Балансирует нагрузку
- B) Мокает DNS
- C) Хранит контракты и результаты
- D) Запускает базу

<details><summary>Ответ</summary>

**C.** И отвечает на `can-i-deploy`.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Новое обязательное поле в запросе?

- A) Совместимо
- B) Не влияет
- C) Ускоряет
- D) Ломает старых клиентов

<details><summary>Ответ</summary>

**D.** Они его не присылают.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Инструмент проверки совместимости protobuf?

- A) `buf breaking`
- B) `pytest -k`
- C) `npm audit`
- D) `kubectl diff`

<details><summary>Ответ</summary>

**A.** Сравнивает схемы.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что значит consumer-driven?

- A) Нет схемы
- B) Требования задаёт потребитель
- C) Сервер решает всё
- D) Тестирует клиент вручную

<details><summary>Ответ</summary>

**B.** Проверяется то, что реально нужно.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему `additionalProperties: false` у потребителя плох?

- A) Ускоряет валидацию
- B) Запрещает типы
- C) Любое новое поле ломает тест
- D) Не поддерживается JSON

<details><summary>Ответ</summary>

**C.** Теряется расширяемость.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что контракт не проверяет?

- A) Имена полей
- B) Типы
- C) Коды ответов
- D) Бизнес-правила и производительность

<details><summary>Ответ</summary>

**D.** Это задача других тестов.
→ [Экспертная](expert.ru.md)

</details>
