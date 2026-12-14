---
title: "Blazor: развёртывание"
lang: ru
track: blazor
kind: module
doc: overview
slug: 19-deployment
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, deployment, docker, reverse-proxy, websocket, data-protection, health-checks]
versions: ".NET 11, Docker 29, nginx 1.29"
status: draft
updated: 2026-12-14
---

# Blazor: развёртывание

🌐 **Русский** · [English](overview.en.md)

## Коротко

Как разворачивать приложение, зависит от режима. Standalone WebAssembly — это статические файлы. Приложению с Interactive Server нужны процесс ASP.NET Core, WebSocket, привязка сессии и общие ключи защиты данных.

## Ключевые идеи

- `dotnet publish` собирает готовый каталог; образ Docker делают многоступенчатым.
- Прокси должен пропускать WebSocket и передавать исходные заголовки.
- Ключи Data Protection сохраняют вне контейнера.
- Несколько экземпляров требуют sticky sessions.
- Под подпутём приложению нужны `UsePathBase` и `<BasePath />`.

## Минимальный пример

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY publish/ .
USER $APP_UID
ENTRYPOINT ["dotnet", "Shop.dll"]
```

`publish/` — результат `dotnet publish`, `Shop.dll` — ваше приложение.

## Когда применять, а когда нет

- ✅ Контейнер за прокси — обычный вариант для серверных режимов.
- ✅ Статический хостинг или CDN — для standalone WebAssembly.
- ❌ Статический хостинг для приложения с серверным режимом.
- ❌ Несколько экземпляров без привязки сессии.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | публикация и образ |
| [2. Продвинутая теория](advanced.ru.md) | прокси, ключи, подпуть |
| [3. Экспертная теория](expert.ru.md) | проверки состояния, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | приложение, `Dockerfile`, `compose.yaml`, [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 19 level 6` |

## Связанные материалы

- Пререквизиты: [17 · Interactive Server подробно](../17-interactive-server-in-depth/overview.ru.md), [16 · WebAssembly подробно](../16-webassembly-in-depth/overview.ru.md)
- Дальше: [20 · Архитектура приложения](../20-architecture/overview.ru.md)
- [Docker](../../../docker/overview.ru.md), [Kubernetes](../../../kubernetes/overview.ru.md)
