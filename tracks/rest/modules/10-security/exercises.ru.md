---
title: "Упражнения: 10 · Безопасность"
lang: ru
track: rest
kind: module
doc: exercises
slug: 10-security
part: 2
tags: [rest, api-security, authentication, authorization, cors]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Упражнения: 10 · Безопасность

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · **Упражнения**

> Решайте сами, прежде чем открывать подсказки. Упражнения 2 и 3 меняют сервер из [базовой теории](basics.ru.md).

## 1. 🟢 Коды ответа

**Задача:** назовите код: нет токена; токен покупателя на `DELETE /products/1`; чужой заказ.

<details><summary>Подсказка</summary>

Опознан ли клиент и надо ли скрывать объект?

</details>

<details><summary>Решение</summary>

`401`; `403` (товар виден всем, скрывать нечего); `404`.

</details>

## 2. 🟡 Закрыть счета

**Задача:** исправьте `/invoices/{id}`.

<details><summary>Подсказка</summary>

Сделайте как с заказами.

</details>

<details><summary>Решение</summary>

```python
            invoice = self.find(invoices, "/invoices/")
            if invoice is None or invoice["owner"] != user:
                return self.problem(404, "Not Found")
            return self.reply(200, invoice)
```

Алиса получает `200` на `/invoices/1` и `404` на `/invoices/2`.

</details>

## 3. 🔴 Одна точка проверки

**Задача:** замените `find` на функцию, которая сразу учитывает владельца.

<details><summary>Подсказка</summary>

Передайте пользователя параметром и возвращайте `None` для чужого.

</details>

<details><summary>Решение</summary>

```python
    def find_own(self, table, prefix, user):
        number = self.path.removeprefix(prefix)
        item = table.get(int(number)) if number.isdecimal() else None
        return item if item and item["owner"] == user else None
```

Все обращения к `orders` и `invoices` идут через неё, а старый `find` удаляется.

</details>
