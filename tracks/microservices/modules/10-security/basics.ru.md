---
title: "Безопасность микросервисов: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 10-security
part: 2
tags: [security, authentication, authorization, jwt, zero-trust, mtls, secrets]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Безопасность микросервисов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В монолите защита — на входе приложения. В микросервисах запрос проходит цепочку сервисов ([05 · Шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md), [03 · Взаимодействие сервисов](../03-communication/overview.ru.md)), и вопрос «кто это и что ему можно?» возникает в каждом. Модуль объясняет, как установить личность один раз, передать её дальше и не доверять внутренней сети. К концу модуля читатель умеет:

- объяснить различие аутентификации и авторизации;
- проверить подписанный токен и увидеть, как ловится подделка;
- проверять права в сервисе, а не только на шлюзе;
- описать нулевое доверие и роль mTLS.

Из прошлых модулей нужны шлюз и вход в систему ([05 · Шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md)), вызовы между сервисами ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)) и журналы запросов ([09 · Наблюдаемость](../09-observability/overview.ru.md)).

## Аутентификация и авторизация

Аналогия: офис с пропусками. На проходной проверяют личность и выдают пропуск (аутентификация). Дальше каждая дверь решает, пускать ли владельца именно этого пропуска (авторизация).

- **Аутентификация** (authentication) — кто обращается.
- **Авторизация** (authorization) — что этому субъекту разрешено.

В микросервисах личность проверяют **один раз на входе** (шлюз), а права — **в каждом сервисе**, который владеет данными.

```mermaid
flowchart LR
    C[Клиент + токен] --> GW[Шлюз: проверка токена]
    GW -->|удостоверение| O[Заказы: проверка прав]
    O -->|удостоверение| P[Оплата: проверка прав]
```

## Подписанный токен

После входа клиент получает **токен** — строку с утверждениями о нём (`sub` — кто, `role` — роль) и подписью. Подпись создаёт сервер выдачи ключом; любое изменение содержимого ломает подпись. Распространённый формат — **JWT** (JSON Web Token).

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

### Разбор

- Корректный токен прошёл проверку: `200 orders for ada (role=customer)`. Шлюз проверил подпись один раз и передал в `orders_service` готовое удостоверение.
- Первая подделка заменила подпись (`401 bad signature`).
- Вторая изменила содержимое: роль `customer` на `admin`, подпись осталась от старого тела. Проверка нашла несоответствие (`401 bad signature`). Это и есть смысл подписи: содержимое нельзя изменить незаметно.
- В примере подпись — общий секрет (HMAC) только для наглядности. В реальных системах токены подписывает провайдер идентификации (асимметричным ключом), а сервисы проверяют подпись открытым ключом и не могут сами выпускать токены.
- Сравнение подписей выполняется функцией постоянного времени (`compare_digest`), чтобы время проверки не выдавало информацию о подписи.

## Авторизация в каждом сервисе

Шлюз знает общие правила, но не знает, чей заказ запрашивают. Только сервис заказов может решить, можно ли `bob` читать заказ `ada`.

```python
# Authorization per service: the service checks the permission itself, not only the gateway.
def can(user, action, resource):
    if user["role"] == "admin":
        return True
    if action == "read" and resource["owner"] == user["sub"]:
        return True
    return False

order = {"id": 1, "owner": "ada"}
for user in ({"sub": "ada", "role": "customer"}, {"sub": "bob", "role": "customer"}, {"sub": "eve", "role": "admin"}):
    print(f"{user['sub']:4} read order 1 -> {can(user, 'read', order)}")
print("bob  delete order 1 ->", can({"sub": "bob", "role": "customer"}, "delete", order))
```

Вывод:

```text
ada  read order 1 -> True
bob  read order 1 -> False
eve  read order 1 -> True
bob  delete order 1 -> False
```

### Разбор

- Владелец читает свой заказ (`ada ... True`), чужой клиент — нет (`bob ... False`), администратор — да.
- Удаление запрещено клиенту, даже владельцу: правило явно перечисляет, что можно, всё остальное запрещено (**запрет по умолчанию**).
- Если полагаться только на шлюз, обращение к сервису в обход шлюза (из скомпрометированного соседа) пройдёт без проверки.

## Нулевое доверие

Старая идея: внутри сети все свои. Если злоумышленник проник в один сервис, он свободно ходит по остальным. **Нулевое доверие** (zero trust) считает внутреннюю сеть небезопасной: каждый вызов аутентифицируется и авторизуется. Сервисы удостоверяют друг друга сертификатами; трафик шифруется. Протокол с сертификатами обеих сторон называют **mTLS** (mutual TLS).

```python
# Zero trust inside the network: a service accepts calls only from allowed callers (mTLS identity model).
ALLOW = {"payment": {"orders"}, "stock": {"orders"}, "orders": {"gateway"}}

def call(caller, callee):
    if caller not in ALLOW.get(callee, set()):
        return f"{caller} -> {callee}: DENIED"
    return f"{caller} -> {callee}: ok"

print(call("gateway", "orders"))
print(call("orders", "payment"))
print(call("gateway", "payment"))       # skipping orders
print(call("stock", "payment"))         # a compromised service moving sideways
```

Вывод:

```text
gateway -> orders: ok
orders -> payment: ok
gateway -> payment: DENIED
stock -> payment: DENIED
```

### Разбор

- Разрешены только заданные пути: `gateway -> orders` и `orders -> payment`.
- Шлюз не может обратиться к оплате напрямую (`DENIED`): путь обязан идти через заказы.
- Скомпрометированный `stock` не может «ходить вбок» к оплате (`DENIED`). Поверхность атаки ограничена правилами: принцип **минимальных привилегий**.
- В реальных системах такие правила задают платформа или сервис-меш (14 · Sidecar и service mesh): идентичность сервиса берётся из сертификата, а не из заголовка, который легко подделать.

## Секреты

Пароли баз, ключи, токены — **секреты**. Их не хранят в репозитории, образе и переменных, видимых всем. Хранилище секретов выдаёт их сервису при запуске, ограничивает доступ и позволяет **ротацию** (замену без остановки). Утёкший секрет с ротацией живёт недолго.

## Когда использовать

| Ситуация | Подход |
|---|---|
| нужно знать пользователя во многих сервисах | подписанный токен, проверка на входе |
| сервис владеет чувствительными данными | авторизация внутри сервиса |
| боитесь горизонтального перемещения злоумышленника | нулевое доверие, mTLS, явные разрешения |
| секрет попал в репозиторий | отозвать и заменить, хранить в хранилище |
| не подходит: полагаться на «внутреннюю сеть» | один взлом открывает всё |

Сравнение подходов:

| Критерий | Сессия на сервере | Токен (JWT) | Вызов к серверу выдачи на каждый запрос |
|---|---|---|---|
| где проверка | общая база сессий | локально по подписи | сервер выдачи |
| нагрузка на общий компонент | высокая | нет | высокая |
| мгновенный отзыв | да | нет (до истечения) | да |
| подходит микросервисам | редко | да | иногда (непрозрачные токены) |

Управление идентичностью и протоколы OAuth 2.0/OIDC — в [треке идентификации](../../../identity/overview.ru.md).

## Попробуйте сами

1. Что произойдёт, если в `can` убрать проверку владельца и оставить только роль?
2. Добавьте в разрешения `shipping` вызов `payment`. Как изменится вывод?
3. Почему подпись нельзя заменить простым шифрованием содержимого токена?

<details><summary>Ответы</summary>

1. Клиент без роли администратора не сможет читать вообще ничего: даже собственные заказы, потому что правило владения исчезло.
2. Вызов `shipping -> payment` станет разрешён (`ok`), остальные пути останутся запрещёнными: правила явные.
3. Шифрование скрывает содержимое, но не гарантирует его неизменность и источник; подпись именно доказывает, что токен выдан владельцем ключа и не изменён.

</details>

## Типичные ошибки новичков

- ❌ Доверять любому запросу «изнутри».
- ❌ Проверять права только на шлюзе.
- ❌ Хранить секреты в коде и репозитории.
- ❌ Долгоживущие токены без отзыва.
- ❌ Писать токены и персональные данные в логи.

## Итоги

- Аутентификация — на входе один раз, авторизация — в каждом сервисе.
- Подписанный токен нельзя изменить незаметно; подпись проверяют на входе.
- Внутренняя сеть не даёт доверия: каждый вызов проверяется (zero trust, mTLS).
- Права минимальны и явные: запрет по умолчанию.
- Секреты хранят и ротируют отдельно.

**Дальше:** как проверять такую систему тестами — в модуле 11 · Тестирование.

## Связанные материалы

- [Предыдущий модуль: наблюдаемость](../09-observability/overview.ru.md)
- Следующий модуль: 11 · Тестирование
- [Идентификация и доступ](../../../identity/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [Безопасность инфраструктуры](../../../infrastructure-security/overview.ru.md)

## Источники

- [OWASP. Microservices Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Microservices_Security_Cheat_Sheet.html)
- [RFC 7519. JSON Web Token](https://www.rfc-editor.org/rfc/rfc7519)
- [NIST SP 800-207. Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
- [Microsoft. Security considerations for microservices](https://learn.microsoft.com/azure/architecture/microservices/design/api-design#security)
