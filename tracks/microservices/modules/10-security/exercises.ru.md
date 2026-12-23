---
title: "Упражнения: Безопасность микросервисов"
lang: ru
track: microservices
kind: module
doc: exercises
slug: 10-security
part: 2
tags: [security, authentication, authorization, jwt, zero-trust, mtls, secrets]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Упражнения: Безопасность микросервисов

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Запрет по умолчанию

**Задача:** Реализуйте функцию `allowed(role, action)` по таблице: `admin` может всё, `customer` только `read`. Всё, чего нет в таблице, запрещено.

**Ожидаемый результат:**

admin delete: True, customer read: True, customer delete: False, guest read: False

<details><summary>Подсказка</summary>

Храните словарь роль -> множество действий; для неизвестной роли возвращайте пустое множество.

</details>

<details><summary>Решение</summary>

```python
RULES = {"admin": {"read", "write", "delete"}, "customer": {"read"}}

def allowed(role, action):
    return action in RULES.get(role, set())

print("admin delete:", allowed("admin", "delete"), end=", ")
print("customer read:", allowed("customer", "read"), end=", ")
print("customer delete:", allowed("customer", "delete"), end=", ")
print("guest read:", allowed("guest", "read"))
```

```text
admin delete: True, customer read: True, customer delete: False, guest read: False
```

Неизвестная роль получает пустое множество прав: запрет по умолчанию.

</details>

## 2. 🟡 Проверка срока и аудитории

**Задача:** Расширьте проверку токена: после подписи проверяйте `exp` (в секундах) и `aud`. Для просроченного и чужого токена выведите причину.

**Ожидаемый результат:**

ok | expired | wrong audience

<details><summary>Подсказка</summary>

Сравните `exp` с текущим временем `now` (передайте его параметром) и `aud` с ожидаемой аудиторией.

</details>

<details><summary>Решение</summary>

```python
def check(claims, now, audience):
    if claims["exp"] <= now:
        return "expired"
    if claims["aud"] != audience:
        return "wrong audience"
    return "ok"

now = 1000
print(check({"exp": 2000, "aud": "orders"}, now, "orders"), end=" | ")
print(check({"exp": 500, "aud": "orders"}, now, "orders"), end=" | ")
print(check({"exp": 2000, "aud": "payment"}, now, "orders"))
```

```text
ok | expired | wrong audience
```

Текущее время передаётся параметром: проверка детерминирована и легко тестируется.

</details>

## 3. 🔴 Что хранить в токене

**Задача:** Команда хочет положить в JWT полный профиль пользователя и все права на два года. Назовите проблемы и предложите решение.

<details><summary>Подсказка</summary>

Подумайте об отзыве, размере токена и утечке.

</details>

<details><summary>Решение</summary>

Проблемы: токен нельзя отозвать до истечения, при утечке доступ открыт два года; профиль в токене устаревает и раздувает каждый запрос; полный набор прав даёт каждому сервису в цепочке слишком много. Решение: токен доступа короткоживущий (минуты) с refresh-токеном, в токене только идентификатор и узкая область действия (scope), остальное сервисы получают по идентификатору, а права проверяют на своей стороне.

</details>
