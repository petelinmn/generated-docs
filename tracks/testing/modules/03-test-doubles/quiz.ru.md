---
title: "Квиз: тестовые дублёры"
lang: ru
track: testing
kind: module
doc: quiz
slug: 03-test-doubles
part: 1
tags: [test-doubles, mocking, stub, fake, spy]
status: draft
updated: 2026-12-16
---

# Квиз: тестовые дублёры

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое stub?

- A) Настоящая БД
- B) Пустой тест
- C) Дублёр с заготовленными ответами
- D) Дублёр, проверяющий вызовы

<details><summary>Ответ</summary>

**C.** Нужен, чтобы управлять входом.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 БД в памяти вместо настоящей — это?

- A) Dummy
- B) Mock
- C) Spy
- D) Fake

<details><summary>Ответ</summary>

**D.** Работающая упрощённая реализация.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как код получает зависимости в примере?

- A) Параметрами
- B) Из глобальных переменных
- C) Через `import` внутри функции
- D) Из файла

<details><summary>Ответ</summary>

**A.** Поэтому их легко заменить.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает spy?

- A) Удаляет данные
- B) Записывает вызовы
- C) Бросает исключения
- D) Ускоряет код

<details><summary>Ответ</summary>

**B.** Проверяют после действия.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что даёт `create_autospec`?

- A) Параллельный запуск
- B) Покрытие
- C) Ошибку при несуществующем методе
- D) Настоящие вызовы

<details><summary>Ответ</summary>

**C.** Сигнатуры берутся из настоящего объекта.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Почему тест `test_brittle` упал?

- A) Письмо не отправлено
- B) Нет заказа
- C) Ошибка импорта
- D) Проверял именованный аргумент

<details><summary>Ответ</summary>

**D.** Вызов был позиционным.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что лучше проверять?

- A) Наблюдаемое поведение
- B) Каждый внутренний вызов
- C) Порядок строк кода
- D) Имена переменных

<details><summary>Ответ</summary>

**A.** Тогда рефакторинг не ломает тесты.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как задать исключение в `Mock`?

- A) `assert_called`
- B) `side_effect`
- C) `return_value`
- D) `call_args`

<details><summary>Ответ</summary>

**B.** `return_value` вернул бы объект исключения.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что патчить после `from smtp import send` в `orders`?

- A) `send`
- B) Ничего нельзя
- C) `orders.send`
- D) `smtp.send`

<details><summary>Ответ</summary>

**C.** Имя уже скопировано в `orders`.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему NSubstitute не заменит обычный метод класса?

- A) Это запрещено лицензией
- B) Метод приватный всегда
- C) Нужен Python
- D) Прокси переопределяет только virtual и интерфейсы

<details><summary>Ответ</summary>

**D.** Ограничение динамических прокси.
→ [Экспертная](expert.ru.md)

</details>
