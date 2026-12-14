---
title: "Логи и обработка ошибок: базовая теория"
lang: ru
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

# Логи и обработка ошибок: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** логирование в любом языке · **Время:** ~1,5 ч

## Зачем это нужно

Атака редко удаётся с первой попытки. Перебор паролей, перебор чужих идентификаторов и необычные запросы видны в логах, если их записывают и на них кто-то смотрит.

## Что писать

| Писать | Не писать |
|---|---|
| входы и отказы входа | пароли |
| отказы в доступе | токены и идентификаторы сессий |
| действия администраторов | ключи и строки подключения |
| изменения прав и паролей | данные карт |
| отклонённый ввод | личные данные без необходимости |

Для каждого события: время в UTC, кто, что, с чем, откуда, результат и идентификатор запроса.

## Структурные логи

Поля записываются отдельно, а чувствительные маскируются:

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

Перевод строки в имени остался внутри строки JSON и не создал поддельной записи.

## Ошибки новичка

- ❌ `log.info(f"login {user} {password}")` → ✅ без пароля, полями.
- ❌ `except: pass` → ✅ записать и принять решение.
- ❌ Стек в ответе пользователю → ✅ общий ответ и идентификатор.

## Связанные материалы

- [Инъекции в логи](../02-injection/advanced.ru.md)
- [Serilog](../../../csharp/libraries/serilog/overview.ru.md), [structlog](../../../python/libraries/structlog/overview.ru.md)

## Источники

- [OWASP: Logging Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html)
- [OWASP Top 10:2025, A09](https://top10.owasp.org/2025/A09_2025-Security_Logging_and_Alerting_Failures)
