---
title: "Безопасность микросервисов"
lang: ru
track: microservices
kind: module
doc: overview
slug: 10-security
part: 2
levels: [1, 2, 3, 4]
tags: [security, authentication, authorization, jwt, zero-trust, mtls, secrets]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Безопасность микросервисов

🌐 **Русский** · [English](overview.en.md)

## Коротко

В микросервисах границ много: между клиентом и шлюзом, между сервисами, между сервисом и базой. Пользователя аутентифицируют один раз на входе и передают его удостоверение дальше в подписанном токене. Каждый сервис сам проверяет права, а доверие между сервисами строится на их собственной идентичности (mTLS), а не на положении во внутренней сети. Секреты хранят и ротируют отдельно от кода.

## Ключевые идеи

- Аутентификация (кто это) происходит на входе; авторизация (что ему можно) — в каждом сервисе.
- Токен подписан: подделку или изменение содержимого проверка подписи обнаруживает.
- Удостоверение пользователя передают дальше вместе с запросом (identity propagation).
- Нулевое доверие (zero trust): внутренняя сеть не считается безопасной, каждый вызов проверяется.
- mTLS даёт сервисам собственные удостоверения и шифрует трафик между ними.
- Секреты не хранятся в коде и образах: их выдаёт хранилище и ротирует.
- Минимальные права: сервис может вызывать только тех, кому необходимо.

## Минимальный пример

```python
# Token validation at the edge and identity propagation to internal services.
import hmac, hashlib, json, base64

SECRET = b"demo-secret"          # demo only: real systems use asymmetric keys from an identity provider

def b64(b): return base64.urlsafe_b64encode(b).decode().rstrip("=")
def unb64(s): return base64.urlsafe_b64decode(s + "=" * (-len(s) % 4))

def issue(claims):
    body = b64(json.dumps(claims).encode())
    sig = b64(hmac.new(SECRET, body.encode(), hashlib.sha256).digest())
    return f"{body}.{sig}"

def verify(token):
    body, sig = token.split(".")
    good = b64(hmac.new(SECRET, body.encode(), hashlib.sha256).digest())
    if not hmac.compare_digest(sig, good):
        raise PermissionError("bad signature")
    return json.loads(unb64(body))

def orders_service(user):                         # trusts the identity passed by the gateway
    return f"orders for {user['sub']} (role={user['role']})"

def gateway(token):
    try:
        user = verify(token)                      # authenticate once, at the edge
    except PermissionError as e:
        return f"401 {e}"
    return "200 " + orders_service(user)

t = issue({"sub": "ada", "role": "customer"})
print(gateway(t))
tampered = issue({"sub": "ada", "role": "customer"}).split(".")[0] + "." + "AAAA"
print(gateway(tampered))
forged_body = b64(json.dumps({"sub": "ada", "role": "admin"}).encode())
print(gateway(forged_body + "." + t.split(".")[1]))
```

Вывод:

```text
200 orders for ada (role=customer)
401 bad signature
401 bad signature
```

## Когда применять, а когда нет

- ✅ Несколько сервисов должны знать, кто пользователь: подписанный токен.
- ✅ Сервис хранит чувствительные данные: проверка прав внутри него.
- ❌ Не полагаться на периметр: «внутри сети все свои» — ошибка.
- ❌ Не хранить секреты в репозитории и переменных образа.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | токен, проверка подписи, авторизация, нулевое доверие на моделях |
| [2. Продвинутая](advanced.ru.md) | OAuth2/OIDC, JWT, service-to-service, mTLS, секреты |
| [3. Экспертная](expert.ru.md) | угрозы, ротация, подвохи JWT, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: наблюдаемость](../09-observability/overview.ru.md)
- Следующий модуль: [11 · Тестирование](../11-testing/overview.ru.md)
- [Идентификация и доступ](../../../identity/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [Безопасность инфраструктуры](../../../infrastructure-security/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
