---
title: "Упражнения: токены и JWT"
lang: ru
track: identity
kind: module
doc: exercises
slug: 04-tokens-and-jwt
part: 1
tags: [jwt, jws, access-token, refresh-token, token-validation, alg-none, jwks, revocation, clock-skew]
status: draft
updated: 2026-12-15
---

# Упражнения: токены и JWT

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Прочитать нагрузку

Возьмите строку `eyJzdWIiOiJhZGEiLCJleHAiOjE5MDB9` и получите утверждения без ключа.

<details><summary>Подсказка</summary>

Base64url, добавьте выравнивание `=`.

</details>

<details><summary>Решение</summary>

```python
import base64, json
p = "eyJzdWIiOiJhZGEiLCJleHAiOjE5MDB9"
print(json.loads(base64.urlsafe_b64decode(p + "=" * (-len(p) % 4))))
```

```text
{'sub': 'ada', 'exp': 1900}
```

Нагрузка читается без ключа: секретов в JWT быть не должно.

</details>

## 2. Дыры в проверке

Проверяющий делает `jwt.decode(token, key)` и берёт алгоритм из заголовка, не сверяет `aud`. Назовите три атаки.

<details><summary>Подсказка</summary>

Алгоритм, ключ, получатель.

</details>

<details><summary>Решение</summary>

1) `alg=none` — токен без подписи. 2) Подмена алгоритма: `HS256` с публичным ключом как секретом. 3) Токен, выпущенный для другого сервиса, принимается (нет проверки `aud`). Исправление: белый список алгоритмов, ключ привязан к алгоритму, проверка `iss`, `aud`, `exp`.

</details>

## 3. Допуск по времени

Токен выдан на 15 минут. При какой задержке относительно `exp` он будет принят с `ClockSkew` по умолчанию?

<details><summary>Подсказка</summary>

Допуск прибавляется к `exp`.

</details>

<details><summary>Решение</summary>

До 5 минут после `exp` (то есть токен фактически живёт 20 минут). Проверено: `expired, skew: valid, sub=ada`. Для коротких токенов задайте `ClockSkew` явно.

</details>

## 4. Ротация

Клиент получил `r1`, обновил его в `r2`, а вор предъявил `r1`. Что произойдёт с `r2`?

<details><summary>Подсказка</summary>

Семейство токенов.

</details>

<details><summary>Решение</summary>

Повторное предъявление `r1` признаётся кражей, семейство отзывается; `r2` тоже перестаёт работать (`legit after replay: unknown or revoked`), клиент входит заново.

</details>
