---
title: "Logging and error handling: basics"
lang: en
track: application-security
kind: module
doc: basics
slug: 13-logging-and-errors
part: 3
tags: [security, application-security, logging, error-handling, audit]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Logging and error handling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** logging in any language · **Time:** ~1.5 h

## Why it matters

An attack rarely succeeds at the first try. Password guessing, enumeration of others' identifiers and unusual requests show in logs, if they are written and someone looks.

## What to record

| Record | Do not record |
|---|---|
| sign-ins and failed sign-ins | passwords |
| access refusals | tokens and session identifiers |
| administrator actions | keys and connection strings |
| changes of rights and passwords | card data |
| rejected input | personal data without need |

For each event: UTC time, who, what, on what, from where, the result and a request identifier.

## Structured logs

Fields are written separately, and sensitive ones are masked:

```python
import json, logging, sys

SENSITIVE = {"password", "token", "authorization", "card"}

class JsonFormatter(logging.Formatter):
    def format(self, record):
        fields = getattr(record, "fields", {})
        safe = {k: "***" if k.lower() in SENSITIVE else v for k, v in fields.items()}
        return json.dumps({"level": record.levelname, "event": record.getMessage(), **safe})

handler = logging.StreamHandler(sys.stdout)
handler.setFormatter(JsonFormatter())
log = logging.getLogger("audit")
log.addHandler(handler)
log.setLevel(logging.INFO)

log.warning("login failed", extra={"fields": {"user": "eve\nINFO fake", "password": "123456", "ip": "203.0.113.7"}})
log.info("payment", extra={"fields": {"user": "alice", "amount": 50, "Token": "abc"}})
```

```text
{"level": "WARNING", "event": "login failed", "user": "eve\nINFO fake", "password": "***", "ip": "203.0.113.7"}
{"level": "INFO", "event": "payment", "user": "alice", "amount": 50, "Token": "***"}
```

The line break in the name stayed inside the JSON string and created no fake record.

## Beginner mistakes

- ❌ `log.info(f"login {user} {password}")` → ✅ no password, as fields.
- ❌ `except: pass` → ✅ record and make a decision.
- ❌ A stack trace in the user's response → ✅ a generic answer and an identifier.

## Related materials

- [Log injection](../02-injection/advanced.en.md)
- [Serilog](../../../csharp/libraries/serilog/overview.en.md), [structlog](../../../python/libraries/structlog/overview.en.md)

## Sources

- [OWASP: Logging Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html)
- [OWASP Top 10:2025, A09](https://top10.owasp.org/2025/A09_2025-Security_Logging_and_Alerting_Failures)
