---
title: "Упражнения: основы безопасности и модель угроз"
lang: ru
track: application-security
kind: module
doc: exercises
slug: 01-security-basics
part: 1
tags: [security, application-security, threat-modeling, input-validation, stride]
versions: "OWASP Top 10:2025, .NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Упражнения: основы безопасности и модель угроз

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Разбор количества

**Задача:** принять строку с количеством товара: только целое от 1 до 100, без пробелов и знаков.

**Ожидаемый результат:**

```text
'3' -> True 3
'0' -> False 0
'101' -> False 0
' 5 ' -> False 0
'+5' -> False 0
'5e2' -> False 0
'١' -> False 0
'-1' -> False 0
```

<details><summary>Подсказка</summary>

Сначала формат разрешающим выражением, потом диапазон.

</details>

<details><summary>Решение</summary>

```csharp
using System.Text.RegularExpressions;

foreach (var input in new[] { "3", "0", "101", " 5 ", "+5", "5e2", "١", "-1" })
    Console.WriteLine($"'{input}' -> {Quantity.TryParse(input, out var q)} {q}");

static partial class Quantity
{
    [GeneratedRegex(@"\A[0-9]{1,3}\z")]
    private static partial Regex Digits();

    public static bool TryParse(string input, out int value)
    {
        value = 0;
        if (!Digits().IsMatch(input)) return false;
        var parsed = int.Parse(input, System.Globalization.CultureInfo.InvariantCulture);
        if (parsed is < 1 or > 100) return false;
        value = parsed;
        return true;
    }
}
```

Выражение ограничивает и алфавит, и длину, поэтому `int.Parse` не может переполниться.

</details>

## 2. 🟡 Проверка прав с отказом по умолчанию

**Задача:** функция `can_delete(user_id, document_id, load_owner)` разрешает удаление только владельцу. Отсутствующий документ и недоступное хранилище означают отказ.

**Ожидаемый результат:**

```text
True False False False
```

<details><summary>Подсказка</summary>

Обработай `ConnectionError` и результат `None`.

</details>

<details><summary>Решение</summary>

```python
def can_delete(user_id, document_id, load_owner):
    try:
        owner = load_owner(document_id)
    except ConnectionError:
        return False  # fail closed
    return owner is not None and owner == user_id

def broken(_):
    raise ConnectionError

print(can_delete("alice", 1, lambda _: "alice"), can_delete("bob", 1, lambda _: "alice"),
      can_delete("bob", 2, lambda _: None), can_delete("alice", 1, broken))
```

Единственный путь к `True` — успешная загрузка и совпадение владельца.

</details>

## 3. 🔴 Модель угроз вебхука

**Задача:** твой сервис принимает от платёжной системы уведомление «заказ оплачен». Составь по одной угрозе на каждую букву STRIDE и меру к ней.

**Ожидаемый результат:**

```text
6 rows: letter, threat, mitigation
```

<details><summary>Подсказка</summary>

Что будет, если уведомление подделать, изменить, прислать дважды?

</details>

<details><summary>Решение</summary>

| STRIDE | Угроза | Мера |
|---|---|---|
| S | поддельное уведомление | проверка подписи отправителя |
| T | изменённая сумма | подпись тела, сверка суммы с заказом |
| R | спор о получении | журнал с идентификатором события |
| I | данные заказа в логах | не писать лишние поля |
| D | поток запросов | лимиты, быстрый ответ, очередь |
| E | оплата чужого заказа | проверка связи платежа и заказа |

Повторную доставку закрывает идемпотентность: событие с уже обработанным идентификатором не выполняется снова.

</details>
