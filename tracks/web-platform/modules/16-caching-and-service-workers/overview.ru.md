---
title: "Кэш и service worker"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 16-caching-and-service-workers
part: 3
levels: [1, 2, 3, 4]
tags: [web-platform, http-caching, service-worker, cache-api, offline, pwa]
versions: "RFC 9111, Service Workers; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Кэш и service worker

🌐 **Русский** · [English](overview.en.md)

## Коротко

Кэш позволяет не качать повторно то, что уже есть. HTTP-кэшем управляют заголовки сервера, а service worker — сценарий между страницей и сетью — даёт полный контроль и работу без сети.

## Ключевые идеи

- `Cache-Control` решает, сколько ответ свеж.
- `no-cache` — хранить, но проверять; `no-store` — не хранить.
- Файлы с хешем в имени кэшируют надолго.
- Service worker перехватывает запросы своей области.
- Ошибка в service worker живёт дольше, чем ошибка в странице.

## Минимальный пример

```http
Cache-Control: max-age=31536000, immutable
```

## Когда это нужно

- ✅ Повторные посещения, нестабильная сеть.
- ❌ Service worker «на всякий случай».

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | HTTP-кэш, ревалидация, service worker, офлайн |
| [2. Продвинутая теория](advanced.ru.md) | стратегии, обновление версий, хранилища, манифест |
| [3. Экспертная теория](expert.ru.md) | жизненный цикл, директивы, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 16-caching-and-service-workers level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 16-caching-and-service-workers level 6` |

## Связанные материалы

- Раньше: [10 · Загрузка ресурсов](../10-resource-loading/overview.ru.md)
- Дальше: [17 · Безопасность в браузере](../17-browser-security/overview.ru.md)
