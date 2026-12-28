---
title: "Compose на практике"
lang: ru
track: docker
kind: module
doc: overview
slug: 09-compose-in-practice
part: 2
levels: [1, 2, 3, 4]
tags: [docker,docker-compose,healthcheck,profiles,env-file,override]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Compose на практике

🌐 **Русский** · [English](overview.en.md)

> На практике Compose-проект — это проверки готовности, переменные окружения, профили и файлы переопределения, а не только список сервисов.

## Коротко

Продвинутое использование Compose: **`healthcheck`** и `depends_on` с условием `service_healthy` гарантируют порядок готовности, **переменные** из `.env` и окружения настраивают проект, **профили** включают необязательные сервисы, а **`compose.override.yaml`** добавляет настройки разработки поверх основного файла.

## Ключевые идеи

- **`healthcheck`:** команда, по которой Docker определяет, что сервис здоров.
- **`depends_on: condition: service_healthy`:** запуск зависимого сервиса ждёт здоровья.
- **Переменные:** приоритет — оболочка выше `.env`; `${VAR:-значение}` задаёт значение по умолчанию.
- **Профили:** сервис с `profiles` запускается только при включённом профиле.
- **Override-файл:** `compose.override.yaml` сливается с `compose.yaml` автоматически.
- **`docker compose config`:** показывает итог после слияния и подстановки.

## Минимальный пример

```yaml
name: learn-prac
services:
  api:
    image: nginx:1.27-alpine
    ports:
      - "${API_PORT:-18090}:80"
    healthcheck:
      test: ["CMD", "wget", "-q", "-O", "/dev/null", "http://localhost/"]
      interval: 2s
      retries: 10
  client:
    image: alpine:3.20
    command: sh -c "wget -qO- http://api | head -1; echo GREETING=$$GREETING"
    environment:
      GREETING: ${GREETING:-hello}
    depends_on:
      api:
        condition: service_healthy
  debug:
    image: alpine:3.20
    command: sleep 300
    profiles: ["debug"]
```

```console
$ docker compose up -d client   # starts api first, waits for healthy
$ docker compose logs --no-log-prefix client
<!DOCTYPE html>
GREETING=from-env-file
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что использовать |
|---|---|
| База данных должна быть готова до приложения | `healthcheck` + `service_healthy` |
| Отладочные сервисы | профили |
| Отличия dev и prod | override-файлы |
| Конфигурация под окружение | `.env` и переменные |

- ❌ Не храните секреты в `compose.yaml` и закоммиченном `.env`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | healthcheck, переменные, профили, override |
| [2. Продвинутая теория](advanced.ru.md) | приоритет переменных, `include`, секреты, ресурсы |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker 09-compose-in-practice level 5` |
| 6. Тесты | пока не создан — `/learn docker 09-compose-in-practice level 6` |

## Связанные материалы

- Раньше: [06 · Docker Compose](../06-compose/overview.ru.md), [08 · Оптимизация и безопасность образов](../08-image-optimization-and-security/overview.ru.md)
- Дальше: модуль 10 · Конфигурация во время выполнения (в дорожной карте [трека](../../overview.ru.md))
- Глубже: [10 · Конфигурация во время выполнения](../10-runtime-configuration/overview.ru.md)
- [Приложение с базой данных в Compose](../../recipes/compose-app-with-db/overview.ru.md) — рецепт: том, healthcheck, порядок запуска
- [lazydocker](../../tools/lazydocker/overview.ru.md)
