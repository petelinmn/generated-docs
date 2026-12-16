---
title: "Тестирование в production: продвинутая теория"
lang: ru
track: testing
kind: module
doc: advanced
slug: 14-testing-in-production
part: 3
tags: [testing-in-production, canary-release, feature-flags, chaos-engineering, synthetic-monitoring]
versions: "Python 3.15"
status: draft
updated: 2026-12-16
---

# Тестирование в production: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Теневой запуск

```python
def old_price(total):
    return total - total // 10 if total >= 100 else total


def new_price(total):
    return int(total * 0.9) if total > 100 else total  # rewrite with two differences


mismatches = []


def price(total):
    result = old_price(total)
    try:
        candidate = new_price(total)  # computed but never returned to the user
        if candidate != result:
            mismatches.append((total, result, candidate))
    except Exception as error:
        mismatches.append((total, result, repr(error)))
    return result


for total in (50, 100, 105, 200):
    price(total)
print(mismatches)
```

```text
[(100, 90, 100), (105, 95, 94)]
```

Новый код считает параллельно, пользователь получает старый результат. Находятся расхождения на настоящих входах. Теневые операции не должны писать данные, слать письма и списывать деньги.

## Синтетические проверки

```python
import threading
import urllib.request
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer


class Health(BaseHTTPRequestHandler):
    def do_GET(self):
        self.send_response(200 if self.path == "/health" else 404)
        self.end_headers()

    def log_message(self, *args):
        pass


server = ThreadingHTTPServer(("127.0.0.1", 0), Health)
threading.Thread(target=server.serve_forever, daemon=True).start()

url = f"http://127.0.0.1:{server.server_port}/health"
with urllib.request.urlopen(url, timeout=2) as response:  # what a probe does every minute
    print("probe", response.status)
server.shutdown()
```

```text
probe 200
```

Регулярный сценарий снаружи находит сбой раньше пользователей. Тестовые аккаунты и данные помечают, чтобы не портить отчёты.

## Chaos engineering

1. Описать нормальное состояние метриками.
2. Сформулировать гипотезу: «при падении реплики ошибки не растут».
3. Внести сбой на малой части.
4. Иметь кнопку остановки и порог отмены.
5. Исправить найденное.

## A/B не то же самое

A/B-тест выбирает лучший вариант по метрикам продукта; canary проверяет, не сломалась ли новая версия.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Martin Fowler: Canary Release](https://martinfowler.com/bliki/CanaryRelease.html)
- [Martin Fowler: Feature Toggles](https://martinfowler.com/articles/feature-toggles.html)
- [Principles of Chaos Engineering](https://principlesofchaos.org/)
- [Google SRE Workbook: Canarying Releases](https://sre.google/workbook/canarying-releases/)
