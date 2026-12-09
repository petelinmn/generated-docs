---
title: "Упражнения: TLS и сертификаты"
lang: ru
track: networks
kind: module
doc: exercises
slug: 06-tls
part: 4
tags: [networking, tls, https, certificates, pki, handshake, encryption, mtls, sni, alpn]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Упражнения: TLS и сертификаты

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Обмен Диффи — Хеллмана

**Задача:** напиши `dh_shared(p, g, a, b)`, которая возвращает открытые значения обеих сторон и секрет, вычисленный каждой стороной. Проверь на `p=467`, `g=2`, `a=127`, `b=213`, затем получи из секрета ключ через SHA-256 и проверь HMAC: подделка сообщения должна обнаруживаться.

**Ожидаемый результат:**

```text
132 29 True
True False
```

<details><summary>Подсказка</summary>

Открытое значение — `pow(g, секрет, p)`. Секрет стороны — `pow(чужое_открытое, свой_секрет, p)`. Для сравнения MAC используй `hmac.compare_digest`.

</details>

<details><summary>Решение</summary>

```python
import hashlib
import hmac


def dh_shared(p, g, a, b):
    """Return (A, B, secret_from_a_side, secret_from_b_side) for a toy Diffie-Hellman exchange."""
    A, B = pow(g, a, p), pow(g, b, p)
    return A, B, pow(B, a, p), pow(A, b, p)


A, B, s1, s2 = dh_shared(467, 2, 127, 213)
print(A, B, s1 == s2)

key = hashlib.sha256(str(s1).encode()).digest()
tag = hmac.new(key, b"pay 10", "sha256").digest()
print(hmac.compare_digest(tag, hmac.new(key, b"pay 10", "sha256").digest()),
      hmac.compare_digest(tag, hmac.new(key, b"pay 99", "sha256").digest()))
```

```text
132 29 True
True False
```

Подпись `pay 10` проверяется успешно, а изменённое сообщение `pay 99` — нет.

</details>

## 2. 🟡 Сопоставление имени с сертификатом

**Задача:** напиши `host_matches(names, host)`: имя подходит, если совпадает точно (без учёта регистра) или подпадает под шаблон `*.example.test`. Шаблон заменяет ровно одну крайнюю левую метку: `www.example.test` подходит, `a.b.example.test` и сам `example.test` — нет (последний нужно указать отдельно).

**Ожидаемый результат:**

```text
example.test True
www.example.test True
a.b.example.test False
EXAMPLE.test True
example.test.evil False
```

<details><summary>Подсказка</summary>

Для шаблона отдели первую метку хоста (`partition(".")`) и сравни остаток с частью шаблона после `*.`.

</details>

<details><summary>Решение</summary>

```python
def host_matches(names, host):
    """Certificate name matching: exact names or a wildcard that replaces exactly one leftmost label."""
    host = host.lower()
    for name in (n.lower() for n in names):
        if name == host:
            return True
        if name.startswith("*."):
            head, _, tail = host.partition(".")
            if head and tail == name[2:]:
                return True
    return False


names = ["example.test", "*.example.test"]
for host in ("example.test", "www.example.test", "a.b.example.test", "EXAMPLE.test", "example.test.evil"):
    print(host, host_matches(names, host))
```

```text
example.test True
www.example.test True
a.b.example.test False
EXAMPLE.test True
example.test.evil False
```

Строгое правило «одна метка» защищает от того, чтобы сертификат на `*.example.test` подходил для любого вложенного поддомена.

</details>

## 3. 🔴 Проверка цепочки доверия

**Задача:** реализуй `verify_chain(chain, roots, now)`. Цепочка идёт от листа к издателю; каждый сертификат должен быть действителен в момент `now`, подписан следующим (имя издателя совпадает, и тот является CA), а последний — выпущен корнем из доверенного набора. Верни `"ok"` или причину отказа.

**Ожидаемый результат:**

```text
ok
expired or not yet valid: example.test
untrusted root: Inter CA
untrusted root: Evil CA
```

<details><summary>Подсказка</summary>

Пройди по цепочке в цикле: проверь срок, затем что `cert.issuer` совпадает с `subject` следующего и тот помечен как CA. После цикла проверь издателя последнего сертификата по словарю корней.

</details>

<details><summary>Решение</summary>

```python
from dataclasses import dataclass


@dataclass
class Cert:
    subject: str
    issuer: str
    not_before: int
    not_after: int
    is_ca: bool = False


def verify_chain(chain, roots, now):
    """chain[0] is the leaf; every certificate must be valid at `now` and issued by the next one."""
    for i, cert in enumerate(chain):
        if not cert.not_before <= now <= cert.not_after:
            return f"expired or not yet valid: {cert.subject}"
        if i + 1 < len(chain):
            issuer = chain[i + 1]
            if cert.issuer != issuer.subject or not issuer.is_ca:
                return f"bad issuer for {cert.subject}"
    top = chain[-1]
    if top.issuer in roots and roots[top.issuer].is_ca:
        return "ok"
    return f"untrusted root: {top.issuer}"


roots = {"Root CA": Cert("Root CA", "Root CA", 0, 1000, is_ca=True)}
inter = Cert("Inter CA", "Root CA", 0, 500, is_ca=True)
leaf = Cert("example.test", "Inter CA", 100, 200)
print(verify_chain([leaf, inter], roots, 150))
print(verify_chain([leaf, inter], roots, 300))
print(verify_chain([leaf], roots, 150))
print(verify_chain([Cert("x", "Evil CA", 0, 10)], roots, 5))
```

```text
ok
expired or not yet valid: example.test
untrusted root: Inter CA
untrusted root: Evil CA
```

Во втором случае время вне срока действия листа; в третьем промежуточный сертификат не прислан, и издатель листа (`Inter CA`) не входит в доверенные корни, поэтому цепочка не строится.

</details>
