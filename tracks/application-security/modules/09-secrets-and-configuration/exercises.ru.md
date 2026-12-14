---
title: "Упражнения: секреты и конфигурация"
lang: ru
track: application-security
kind: module
doc: exercises
slug: 09-secrets-and-configuration
part: 2
tags: [security, application-security, secrets, security-headers, misconfiguration]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Упражнения: секреты и конфигурация

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Обязательные настройки

**Задача:** по словарю окружения проверь, что заданы `DB_URL` и `API_KEY`; перечисли отсутствующие, не печатая значений.

**Ожидаемый результат:**

```text
missing: API_KEY
ok
```

<details><summary>Подсказка</summary>

Пустая строка тоже считается отсутствующей.

</details>

<details><summary>Решение</summary>

```python
REQUIRED = ["DB_URL", "API_KEY"]

def check(env):
    missing = [name for name in REQUIRED if not env.get(name)]
    return "missing: " + ", ".join(missing) if missing else "ok"

print(check({"DB_URL": "postgres://db", "API_KEY": ""}))
print(check({"DB_URL": "postgres://db", "API_KEY": "x"}))
```

Проверка при запуске превращает тихую ошибку в явную.

</details>

## 2. 🟡 Маска в выводе конфигурации

**Задача:** напечатай настройки, заменяя значения ключей, содержащих `password`, `secret`, `key` или `token`.

**Ожидаемый результат:**

```text
{'host': 'db', 'db_password': '***', 'ApiKey': '***'}
```

<details><summary>Подсказка</summary>

Сравнивай имя в нижнем регистре.

</details>

<details><summary>Решение</summary>

```python
HIDDEN = ("password", "secret", "key", "token")

def masked(config):
    return {k: "***" if any(word in k.lower() for word in HIDDEN) else v for k, v in config.items()}

print(masked({"host": "db", "db_password": "s3cr3t", "ApiKey": "abc"}))
```

Список по именам не всесилен: пароль внутри строки подключения он пропустит. Надёжнее печатать только разрешённые ключи.

</details>

## 3. 🟡 Простой сканер секретов

**Задача:** найди в тексте строки вида `API_KEY = "…"` и ключи `sk_live_…`; выведи номера строк.

**Ожидаемый результат:**

```text
[2, 3]
```

<details><summary>Подсказка</summary>

Два регулярных выражения; `enumerate(..., 1)`.

</details>

<details><summary>Решение</summary>

```python
import re

PATTERNS = [re.compile(r"(?i)(api_key|password|secret)\s*=\s*[\"'][^\"']{6,}[\"']"), re.compile(r"sk_live_[A-Za-z0-9]+")]

def scan(text):
    return [n for n, line in enumerate(text.splitlines(), 1) if any(p.search(line) for p in PATTERNS)]

sample = 'password = os.environ["DB_PASSWORD"]\nAPI_KEY = "abcdef123456"\nurl = "https://x?k=sk_live_demo123"'
print(scan(sample))
```

Готовые сканеры знают сотни форматов и проверяют историю; свой пригоден только для понимания принципа.

</details>

## 4. 🔴 Два действующих ключа

**Задача:** проверь присланный ключ по списку действующих за постоянное время.

**Ожидаемый результат:**

```text
True True False
```

<details><summary>Подсказка</summary>

Храни хеши и сравнивай их `hmac.compare_digest`.

</details>

<details><summary>Решение</summary>

```python
import hashlib, hmac

def digest(key):
    return hashlib.sha256(key.encode()).digest()

ACTIVE = [digest("old-key"), digest("new-key")]

def valid(key):
    d = digest(key)
    results = [hmac.compare_digest(d, known) for known in ACTIVE]
    return any(results)

print(valid("old-key"), valid("new-key"), valid("guess"))
```

SHA-256 здесь годится, потому что ключ длинный и случайный; для паролей людей нужна медленная функция.

</details>
