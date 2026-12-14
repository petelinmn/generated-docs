---
title: "SSRF: базовая теория"
lang: ru
track: application-security
kind: module
doc: basics
slug: 06-ssrf
part: 2
tags: [security, application-security, ssrf, dns-rebinding]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# SSRF: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** HTTP, DNS, IP-адреса · **Время:** ~1,5 ч

## Зачем это нужно

Приложение предлагает «загрузить аватар по ссылке». Сервер скачивает то, что ему дали. Вместо картинки можно указать `http://localhost:8080/admin` или адрес метаданных облака `http://169.254.169.254/`, и запрос уйдёт изнутри сети.

```mermaid
flowchart LR
    A[Attacker] -->|URL| S[Your server] -->|request| I[Internal service]
```

## Слепой SSRF

Ответ атакующему не обязательно показывать: по времени, по ошибке или по обращению к его серверу видно, что запрос дошёл. Действия по `GET` выполняются и без ответа.

## Защита списком

Если получателей мало и они известны, пользователь выбирает не адрес, а имя из списка:

```python
TARGETS = {"billing": "https://billing.example.com/hook", "crm": "https://crm.example.com/hook"}

def target_url(name):
    return TARGETS.get(name)

print(target_url("crm"))
print(target_url("http://169.254.169.254/"))
```

```text
https://crm.example.com/hook
None
```

## Разбор URL

Строка может выглядеть «своей», а вести на чужой хост:

```python
from urllib.parse import urlsplit

for u in ["https://api.example.com@evil.example/", "https://evil.example#@api.example.com", "https://api.example.com.evil.example/"]:
    print(u, urlsplit(u).hostname)
```

```text
https://api.example.com@evil.example/ evil.example
https://evil.example#@api.example.com evil.example
https://api.example.com.evil.example/ api.example.com.evil.example
```

Сравнивай разобранный хост целиком, а схему разрешай только `https` (или `http`, если нужно). Проверять и отправлять запрос должен один и тот же разборщик.

## Ошибки новичка

- ❌ `url.startswith("https://api.example.com")` → ✅ сравнение хоста.
- ❌ Запрещать только `localhost` и `127.0.0.1` → ✅ разрешать известное.
- ❌ Показывать пользователю ответ или ошибку целиком → ✅ возвращать только нужное.

## Связанные материалы

- [HTTP](../../../networks/modules/05-http/overview.ru.md)
- [IP-адресация](../../../networks/modules/02-ip-and-routing/overview.ru.md)

## Источники

- [OWASP: SSRF Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Server_Side_Request_Forgery_Prevention_Cheat_Sheet.html)
- [MITRE: CWE-918](https://cwe.mitre.org/data/definitions/918.html)
