---
title: "Управление секретами: базовая теория"
lang: ru
track: infrastructure-security
kind: module
doc: basics
slug: 04-secrets-management
part: 1
tags: [secrets-management, vault, shamir-secret-sharing, envelope-encryption, dynamic-secrets, secret-rotation, secret-scanning, kms]
versions: "Python 3.14, cryptography 51; HashiCorp Vault (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Управление секретами: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы безопасности инфраструктуры](../01-fundamentals/basics.ru.md), [криптография: управление ключами](../../../cryptography/modules/10-key-management/overview.ru.md) · **Время:** ~2 ч

Код проверен запуском (Python 3.14, `cryptography` 51); вывод скопирован из запуска.

## Где живут секреты

Плохо: в коде, в Git (даже в истории), в образе, в переменных окружения без контроля, в общих документах. Хорошо: в специальном хранилище, откуда приложение получает секрет при старте или по запросу, предъявив свою идентичность ([аутентификация сервисов](../../../identity/modules/10-service-authentication/overview.ru.md)).

## Шифрование конвертом

Для каждой записи создаётся свой ключ данных (DEK); сами данные шифруются им, а сам DEK шифруется мастер-ключом. Смена мастер-ключа требует перешифровать только короткие DEK, а не все данные.

```python
master = AESGCM.generate_key(128)

def seal(plain, ctx):
    dek = AESGCM.generate_key(128)
    n1, n2 = os.urandom(12), os.urandom(12)
    return dict(wrapped=n1 + AESGCM(master).encrypt(n1, dek, ctx),
                body=n2 + AESGCM(dek).encrypt(n2, plain, ctx))

def open_(env, ctx):
    w = env["wrapped"]
    dek = AESGCM(master).decrypt(w[:12], w[12:], ctx)
    b = env["body"]
    return AESGCM(dek).decrypt(b[:12], b[12:], ctx)

env = seal(b"db-password=s3cret", b"record:42")
print("opened:", open_(env, b"record:42"))
try:
    open_(env, b"record:43")
except InvalidTag:
    print("wrong context: InvalidTag")
env2 = seal(b"db-password=s3cret", b"record:42")
print("same plaintext, different ciphertext:", env["body"] != env2["body"])
```

```text
opened: b'db-password=s3cret'
wrong context: InvalidTag
same plaintext, different ciphertext: True
```

Контекст (`record:42`) входит в аутентифицированные данные: при другом контексте расшифровка падает с `InvalidTag`. Один и тот же текст шифруется каждый раз в разный шифртекст (случайный одноразовый номер).

## Защита мастер-ключа: разделение на доли

Мастер-ключ нельзя хранить в одном месте. Схема Шамира делит секрет на n долей; для восстановления нужно любые k, а меньше k не даёт ничего.

```python
P = 2**127 - 1  # Mersenne prime

def split(secret, k, n):
    coef = [secret] + [secrets.randbelow(P) for _ in range(k - 1)]
    return [(x, sum(c * pow(x, i, P) for i, c in enumerate(coef)) % P) for x in range(1, n + 1)]

def combine(shares):
    total = 0
    for j, (xj, yj) in enumerate(shares):
        num = den = 1
        for m, (xm, _) in enumerate(shares):
            if m != j:
                num = num * -xm % P
                den = den * (xj - xm) % P
        total = (total + yj * num * pow(den, -1, P)) % P
    return total

key = secrets.randbelow(P)
sh = split(key, 3, 5)
print("3 shares recover:", combine(sh[:3]) == key, "| other 3:", combine([sh[0], sh[2], sh[4]]) == key)
print("2 shares recover:", combine(sh[:2]) == key)
```

```text
3 shares recover: True | other 3: True
2 shares recover: False
```

Любые 3 из 5 долей восстанавливают ключ, 2 — нет. Так вскрывают (unseal) хранилище Vault: доли у разных людей.

## Динамические секреты и срок жизни

Хранилище создаёт учётные данные по запросу (например, пользователя БД) с ограниченным сроком. Модель с «часами» без реального времени:

```python
class Lease:
    def __init__(self, now, ttl): self.exp = now + ttl
    def valid(self, now): return now < self.exp

def issue(now, ttl=300):
    return {"user": "app-" + secrets.token_hex(3), "lease": Lease(now, ttl)}

c = issue(0)
print("t=299 valid:", c["lease"].valid(299), "| t=300 valid:", c["lease"].valid(300))
print("two credentials differ:", issue(0)["user"] != issue(0)["user"])
```

```text
t=299 valid: True | t=300 valid: False
two credentials differ: True
```

Срок истёк на отметке 300; у каждого запроса — свой пользователь, поэтому утечку видно по имени в журнале БД.

## Сканирование секретов

Сканеры ищут в коде и истории шаблоны секретов. Модель простого сканера:

```python
PATTERNS = {"aws-key-id": r"AKIA[0-9A-Z]{16}", "private-key": r"-----BEGIN [A-Z ]*PRIVATE KEY-----", "generic-password": r"(?i)password\s*=\s*\S+"}
sample = "aws = AKIAIOSFODNN7EXAMPLE\npassword = hunter2\n-----BEGIN PRIVATE KEY-----\nnothing here\n"
for name, rx in PATTERNS.items():
    print(name, len(re.findall(rx, sample)))
```

```text
aws-key-id 1
private-key 1
generic-password 1
```

Реальные сканеры используют сотни шаблонов и проверку энтропии, но принцип тот же. Сканируйте до слияния (pre-commit, CI) и всю историю.

> ⚠️ Проверить: команды и конфигурация HashiCorp Vault (`vault operator init`, `vault kv`, движки секретов, политики) и облачных хранилищ секретов не запускались: в тестовой среде нет Vault и облака. Работа Vault описана по концепциям; точные команды и параметры сверьте с документацией Vault.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [Vault: Seal/Unseal concepts](https://developer.hashicorp.com/vault/docs/concepts/seal)
- [Vault: Secrets engines](https://developer.hashicorp.com/vault/docs/secrets)
- [Shamir's secret sharing (Shamir, 1979)](https://dl.acm.org/doi/10.1145/359168.359176)
- [OWASP: Secrets Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
- [cryptography: AESGCM](https://cryptography.io/en/latest/hazmat/primitives/aead/)
