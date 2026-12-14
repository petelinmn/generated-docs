---
title: "Квиз: бизнес-логика и гонки"
lang: ru
track: application-security
kind: module
doc: quiz
slug: 12-business-logic-and-races
part: 3
tags: [security, application-security, race-condition, business-logic, idempotency]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Квиз: бизнес-логика и гонки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где вычислять итоговую цену?

- A) в браузере
- B) на сервере по своим данным
- C) в cookie
- D) в адресе

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код?

```python
print(sum(500 * q for q in [3, -2]))
```

<details><summary>Ответ</summary>

```text
500
```

Без проверки диапазона отрицательное количество уменьшает сумму. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как запретить доставку неоплаченного заказа?

<details><summary>Ответ</summary>

Проверять на сервере допустимость перехода состояний. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Найди ошибку

```python
if get_balance(user) >= amount:
    subtract(user, amount)
```

<details><summary>Ответ</summary>

Гонка между проверкой и изменением. Нужен условный `UPDATE` или блокировка. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что гарантирует «не больше одного» надёжнее всего?

- A) проверка `SELECT` перед `INSERT`
- B) уникальный индекс
- C) кнопка, выключаемая после нажатия
- D) `lock` в приложении

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Зачем ключ идемпотентности?

<details><summary>Ответ</summary>

Чтобы повтор запроса не выполнял действие второй раз. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что проверяет `WHERE id = 1 AND balance >= 80`?

<details><summary>Ответ</summary>

Что средств хватает в момент изменения; по числу изменённых строк узнают результат. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Помогает ли `lock` при нескольких экземплярах? Выбери верное

- A) да
- B) нет

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что выведет `unchecked(500 * 8_589_935)` для `int`?

<details><summary>Ответ</summary>

```text
204
```

→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что такое write skew?

<details><summary>Ответ</summary>

Транзакции меняют разные строки на основе общего устаревшего условия. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Почему деньги не хранят в `float`?

<details><summary>Ответ</summary>

Двоичная дробь не представляет десятичные суммы точно. → [Экспертная теория](expert.ru.md)

</details>
