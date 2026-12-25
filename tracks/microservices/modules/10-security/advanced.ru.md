---
title: "Безопасность микросервисов: продвинутая теория"
lang: ru
track: microservices
kind: module
doc: advanced
slug: 10-security
part: 2
tags: [security, authentication, authorization, jwt, zero-trust, mtls, secrets]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Безопасность микросервисов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [Обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md): токен, авторизация в сервисе, нулевое доверие, секреты.

## OAuth 2.0 и OpenID Connect

**OAuth 2.0** — протокол делегирования доступа: приложение получает токен доступа (access token) от сервера авторизации. **OpenID Connect** (OIDC) надстраивается над ним и добавляет аутентификацию: ID-токен с данными о пользователе. В микросервисах клиент получает токены от провайдера идентификации, а сервисы их проверяют ([трек идентификации](../../../identity/overview.ru.md)).

## Что проверять в JWT

| Утверждение | Что проверять |
|---|---|
| подпись | алгоритм ожидаемый, ключ из доверенного источника |
| `exp` | токен не просрочен |
| `iss` | издатель известен |
| `aud` | токен выдан для этого сервиса |
| `sub`, роли | для авторизации |

Алгоритм подписи не берут из самого токена вслепую: атакующий может подставить `none`.

## Передача удостоверения между сервисами

| Способ | Суть | Риск |
|---|---|---|
| передать токен пользователя дальше | сервис получает те же права | широкая область действия токена |
| обмен токена (token exchange) | шлюз меняет токен на узкий для сервиса | дополнительный вызов |
| токен самого сервиса | сервис действует от своего имени | теряется контекст пользователя |

Обычно сочетают: идентичность сервиса (mTLS) плюс контекст пользователя (токен).

## mTLS и идентичность сервисов

Каждый сервис получает сертификат (часто выдаёт платформа или сервис-меш, [14 · Sidecar и service mesh](../14-sidecar-and-service-mesh/overview.ru.md)) с короткой жизнью и автоматической ротацией. Получатель проверяет, что клиент — именно тот сервис, которому разрешён вызов.

## Секреты и ротация

Хранилище выдаёт короткоживущие секреты (например, динамические учётные данные базы). Приложение читает их при старте или обновляет по сигналу. Секреты не пишут в образы и логи.

## Проверка токена по шагам

Каждый сервис проверяет токен сам. Модель подписывает токены общим секретом, чтобы обойтись стандартной библиотекой.

```python
# What a service must check in a token (HS256 only to keep the model self-contained).
import base64, hashlib, hmac, json

KEY = b"demo-key"

def encode(data):
    return base64.urlsafe_b64encode(data).rstrip(b"=").decode()

def decode(text):
    return base64.urlsafe_b64decode(text + "=" * (-len(text) % 4))

def sign(claims, alg="HS256"):
    body = encode(json.dumps({"alg": alg}).encode()) + "." + encode(json.dumps(claims).encode())
    mac = hmac.new(KEY, body.encode(), hashlib.sha256).digest() if alg == "HS256" else b""
    return body + "." + encode(mac)

def validate(token, now):
    header, payload, signature = token.split(".")
    if json.loads(decode(header))["alg"] != "HS256":     # the service decides, not the token
        return "bad algorithm"
    expected = hmac.new(KEY, f"{header}.{payload}".encode(), hashlib.sha256).digest()
    if not hmac.compare_digest(expected, decode(signature)):
        return "bad signature"
    claims = json.loads(decode(payload))
    if claims["iss"] != "auth": return "wrong issuer"
    if claims["aud"] != "orders": return "wrong audience"
    if claims["exp"] <= now: return "expired"
    return "ok"

good = {"iss": "auth", "aud": "orders", "exp": 2000, "sub": "ann"}
print("good token      :", validate(sign(good), now=1000))
print("alg none        :", validate(sign(good, alg="none"), now=1000))
print("for another API :", validate(sign({**good, "aud": "billing"}), now=1000))
print("expired         :", validate(sign(good), now=3000))
h, _, s = sign(good).split(".")
forged = encode(json.dumps({**good, "sub": "root"}).encode())
print("edited payload  :", validate(f"{h}.{forged}.{s}", now=1000))
```

Вывод:

```text
good token      : ok
alg none        : bad algorithm
for another API : wrong audience
expired         : expired
edited payload  : bad signature
```

Причины отказов разные, и проверка одной только подписи поймала бы не все: токены «для другого API» и просроченный подписаны правильно. Алгоритм задаёт сервис, а не заголовок токена, иначе `none` отключает проверку. `compare_digest` сравнивает подписи за постоянное время.

В рабочей системе подпись асимметричная (RS256, ES256): сервисы получают только открытые ключи и не могут выпускать токены, а ключи берутся по идентификатору `kid` из набора издателя. Проверку не пишут вручную — берут поддерживаемую библиотеку; модель показывает, что именно ей нужно велеть проверять.

## Когда использовать

| Ситуация | Подход |
|---|---|
| сервису нужны права пользователя в цепочке | обмен токена на узкий |
| нужна идентичность сервиса | mTLS с автоматической ротацией сертификатов |
| утёк токен | короткий срок жизни и отзыв ключей |
| секреты в окружении | динамические секреты из хранилища |
| не подходит: брать алгоритм подписи из токена | атака подменой алгоритма |

## Попробуйте сами

1. Какие четыре утверждения проверяют в JWT кроме подписи?
2. Зачем проверять `aud`?
3. Чем идентичность сервиса отличается от идентичности пользователя?

<details><summary>Ответы</summary>

1. Практически: `exp`, `iss`, `aud` и права (`sub`/роли).
2. Чтобы токен, выданный для одного сервиса, не использовали против другого.
3. Идентичность сервиса говорит, какой процесс вызывает (mTLS), идентичность пользователя — от чьего имени выполняется операция (токен).

</details>

## Типичные ошибки

- ❌ Токен без проверки `aud` и `iss`.
- ❌ Доверие алгоритму из заголовка токена.
- ❌ Один секрет на все сервисы.

## Связанные материалы

- [Предыдущий модуль: наблюдаемость](../09-observability/overview.ru.md)
- Следующий модуль: [11 · Тестирование](../11-testing/overview.ru.md)
- [Идентификация и доступ](../../../identity/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [Безопасность инфраструктуры](../../../infrastructure-security/overview.ru.md)

## Источники

- [OWASP. Microservices Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Microservices_Security_Cheat_Sheet.html)
- [RFC 7519. JSON Web Token](https://www.rfc-editor.org/rfc/rfc7519)
- [NIST SP 800-207. Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
- [Microsoft. Security considerations for microservices](https://learn.microsoft.com/azure/architecture/microservices/design/api-design#security)
