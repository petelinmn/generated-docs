---
title: "SSRF"
lang: ru
track: application-security
kind: module
doc: overview
slug: 06-ssrf
part: 2
levels: [1, 2, 3, 4]
tags: [security, application-security, ssrf, dns-rebinding]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# SSRF

🌐 **Русский** · [English](overview.en.md)

## Коротко

SSRF (server-side request forgery) — это когда чужой ввод решает, куда пойдёт запрос твоего сервера. Сервер видит то, что снаружи недоступно: внутренние службы и метаданные облака. Надёжная защита — не принимать адрес вообще или выбирать его из своего списка.

## Ключевые идеи

- Опасны webhooks, загрузка картинки по ссылке, предпросмотр и импорт по URL.
- Лучше список разрешённых хостов, чем список запрещённых.
- Адрес нужно проверять после разрешения DNS, и соединяться именно с проверенным.
- Перенаправления отключают или проверяют каждое.
- Сетевые правила и IMDSv2 ограничивают ущерб.

## Минимальный пример

```python
import ipaddress

for a in ["93.184.216.34", "127.0.0.1", "169.254.169.254"]:
    print(a, ipaddress.ip_address(a).is_global)
```

```text
93.184.216.34 True
127.0.0.1 False
169.254.169.254 False
```

## Когда применять, а когда нет

- ✅ Везде, где сервер обращается по адресу, на который влияет пользователь.
- ❌ Не полагайся только на проверку строки URL.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | как сервер становится посредником, список разрешённых адресов |
| [2. Продвинутая теория](advanced.ru.md) | перенаправления, проверка IP при соединении, метаданные облака |
| [3. Экспертная теория](expert.ru.md) | особые диапазоны адресов, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn application-security 06-ssrf level 5` |
| 6. Тесты | ещё не создан — `/learn application-security 06-ssrf level 6` |

## Связанные материалы

- Пререквизиты: [05 · Контроль доступа](../05-access-control/overview.ru.md), [DNS](../../../networks/modules/04-dns/overview.ru.md)
- Архитектура: [архитектура безопасности](../../../system-design/modules/15-security-architecture/overview.ru.md)
- Агенты с доступом к сети: [безопасность LLM](../../../llm/modules/16-security/overview.ru.md)
- Следующий шаг: [07 · Файлы и пути](../07-files-and-paths/overview.ru.md)
- ASP.NET Core: [Исходящие HTTP-вызовы](../../../aspnet-core/modules/13-http-clients/overview.ru.md)
