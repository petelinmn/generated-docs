---
title: "Kestrel и протоколы"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 16-kestrel-and-protocols
part: 3
levels: [1, 2, 3, 4]
tags: [aspnet-core, kestrel, http2, http3, reverse-proxy]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Kestrel и протоколы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Kestrel — встроенный веб-сервер ASP.NET Core. Он принимает соединения, разбирает HTTP и передаёт запрос в конвейер. Работает сам по себе или за reverse proxy.

## Ключевые идеи

- Адреса задают конфигурацией, переменными окружения или кодом.
- Поддерживаются HTTP/1.1, HTTP/2 и HTTP/3.
- У сервера есть лимиты на тело, заголовки и время.
- За прокси нужно настроить forwarded headers.
- Доверять этим заголовкам можно только от известного прокси.

## Минимальный пример

```csharp
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 1_000_000);
```

## Когда применять, а когда нет

- ✅ Kestrel как сервер приложения — всегда по умолчанию.
- ❌ Не меняй лимиты без причины: значения по умолчанию защищают от злоупотреблений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что такое Kestrel, адреса, HTTPS |
| [2. Продвинутая теория](advanced.ru.md) | протоколы, лимиты, работа за прокси |
| [3. Экспертная теория](expert.ru.md) | значения по умолчанию, подвохи с заголовками, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 16-kestrel-and-protocols level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 16-kestrel-and-protocols level 6` |

## Связанные материалы

- Пререквизиты: [01 · Хостинг](../01-hosting/overview.ru.md), [компьютерные сети](../../../networks/overview.ru.md)
- Безопасность: [криптография и TLS](../../../cryptography/overview.ru.md)
- Следующий шаг: [17 · Производительность и Native AOT](../17-performance-and-aot/overview.ru.md)
