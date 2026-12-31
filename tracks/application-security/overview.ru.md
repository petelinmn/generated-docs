---
title: "Безопасность приложений"
lang: ru
track: application-security
kind: track
doc: overview
slug: application-security
tags: [security, application-security, owasp, threat-modeling]
versions: "OWASP Top 10:2025, ASVS 5.0, .NET 11, Python 3.14"
default_level: 4
status: draft
updated: 2026-12-30
---

# Безопасность приложений

🌐 **Русский** · [English](overview.en.md)

## Коротко

Безопасность приложений — это защита кода и его данных от человека, который пользуется программой не так, как задумано. Большинство уязвимостей возникает на границах доверия: программа принимает чужие данные и позволяет им стать командой, разметкой, путём к файлу или чужим идентификатором. Трек идёт от модели угроз к конкретным классам уязвимостей и к тому, как встроить защиту в процесс разработки.

**Пререквизиты:** программирование на любом языке; примеры написаны на [C#](../csharp/overview.ru.md) и [Python](../python/overview.ru.md).
- [SQL](../sql/overview.ru.md) — запросы, параметры и миграции

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Языки примеров | C# (.NET 11), Python 3.14 |
| Одиночный пример на C# | файл `app.cs` и `dotnet run app.cs` |
| Код модуля (уровни 5–6) | `code/`: решение .NET `Code.slnx` как в треке C# |
| Запустить все тесты модуля | `dotnet test` в `code/` |

> Проверяй атаки только на своих и учебных системах. Проверка чужой системы без письменного разрешения незаконна.

## Дорожная карта

Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы и модель угроз](modules/01-security-basics/overview.ru.md) — активы и угрозы, границы доверия, STRIDE, проверка ввода, принципы защиты
- [02 · Инъекции](modules/02-injection/overview.ru.md) — SQL, команды и аргументы, код и шаблоны, логи и CSV
- [03 · Межсайтовый скриптинг (XSS)](modules/03-xss/overview.ru.md) — отражённый, хранимый и DOM XSS, кодирование вывода, санитизация, CSP, Trusted Types
- [04 · Межсайтовые запросы](modules/04-cross-site-requests/overview.ru.md) — same-origin policy, cookies, CSRF, CORS, clickjacking
- [05 · Контроль доступа](modules/05-access-control/overview.ru.md) — IDOR, права на объекты и поля, массовое присваивание

### Часть 2. Продвинутые темы

- [06 · SSRF](modules/06-ssrf/overview.ru.md) — запросы сервера по чужому адресу, DNS rebinding, метаданные облака
- [07 · Файлы и пути](modules/07-files-and-paths/overview.ru.md) — path traversal, загрузка файлов, архивы
- [08 · Десериализация и XML](modules/08-deserialization-and-xml/overview.ru.md) — небезопасные форматы, XXE
- [09 · Секреты и конфигурация](modules/09-secrets-and-configuration/overview.ru.md) — хранение секретов, заголовки, сообщения об ошибках
- [10 · Зависимости и цепочка поставок](modules/10-supply-chain/overview.ru.md) — CVE, lock-файлы, SBOM, подпись артефактов

### Часть 3. Темы для опытных

- [11 · Безопасность API](modules/11-api-security/overview.ru.md) — OWASP API Security, лимиты, GraphQL и gRPC
- [12 · Бизнес-логика и гонки](modules/12-business-logic-and-races/overview.ru.md) — злоупотребление функциями, идемпотентность, TOCTOU
- [13 · Логи и обработка ошибок](modules/13-logging-and-errors/overview.ru.md) — аудит, оповещения, отказ в безопасное состояние
- [14 · Безопасная разработка](modules/14-secure-sdlc/overview.ru.md) — SAST, DAST, fuzzing, ревью, ASVS

## Связанные треки

- [Криптография](../cryptography/overview.ru.md) — шифрование, TLS и хранение паролей
- [Архитектура и system design](../system-design/overview.ru.md) — [архитектура безопасности](../system-design/modules/15-security-architecture/overview.ru.md)
- [JavaScript](../javascript/modules/20-security/overview.ru.md), [Angular](../angular/modules/18-security/overview.ru.md), [Blazor](../blazor/modules/18-security/overview.ru.md) — защита на стороне интерфейса
- [LLM](../llm/modules/16-security/overview.ru.md) — prompt injection и агенты
- [MongoDB](../mongodb/overview.ru.md)
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [Веб-платформа](../web-platform/overview.ru.md) — как браузер разбирает страницу и выполняет скрипты
- [06 · Аутентификация и права (Django)](../django/modules/06-auth-and-permissions/overview.ru.md)

## Источники

- [OWASP Top 10:2025](https://top10.owasp.org/2025)
- [OWASP ASVS](https://asvs.owasp.org/)
- [OWASP Cheat Sheet Series: Threat Modeling](https://cheatsheetseries.owasp.org/cheatsheets/Threat_Modeling_Cheat_Sheet.html)
- [MITRE: CWE Top 25](https://cwe.mitre.org/top25/)
