---
title: "Проект: контейнеризация многосервисного приложения"
lang: ru
track: docker
kind: project
doc: overview
slug: containerize-multi-service-app
part: 2
tags: [docker, compose, healthcheck, volumes, networking]
status: draft
updated: 2026-12-04
---

# Проект: контейнеризация многосервисного приложения

🌐 **Русский** · [English](overview.en.md)

> Упаковываем приложение из трёх сервисов — веб, API и база данных — в образы и запускаем через Compose с healthcheck, томами и сетями. Закрепляет Dockerfile, тома, сети и Compose.

**Закрепляет модули:** [03 · Dockerfile](../../modules/03-dockerfile/overview.ru.md), [04 · Тома и данные](../../modules/04-volumes-and-data/overview.ru.md), [05 · Сети](../../modules/05-networking/overview.ru.md), [06 · Compose](../../modules/06-compose/overview.ru.md), [09 · Compose на практике](../../modules/09-compose-in-practice/overview.ru.md)  
**Время:** ~5–7 ч

## Требования

### Обязательные

- Три сервиса: статический веб-сервер, API (любой язык) и база данных; образы и контейнеры с префиксом `learn-`.
- `compose.yaml`: порядок запуска по `depends_on` с `condition: service_healthy`, healthcheck у API и базы.
- Данные базы — в именованном томе; после пересоздания контейнера данные сохраняются.
- Сети: база доступна только API, веб — снаружи; наружу опубликован один порт.
- Конфигурация — через переменные окружения и `.env` (он в `.gitignore`); пароли не в образе.

### Дополнительные

- Файл `compose.override.yaml` для разработки с монтированием исходников.
- Запуск процессов не от root.
- Ограничения ресурсов контейнеров.

## Архитектура

```mermaid
flowchart LR
    U[Browser] -->|published port| W[web]
    W --> A[api]
    A --> D[(db)]
    D --- V[(named volume)]
```

Сеть `backend` содержит API и базу, сеть `frontend` — веб и API: база не видна вебу.

## Этапы

1. Dockerfile для API и конфигурация веб-сервера.
2. Базовый `compose.yaml` из трёх сервисов.
3. Healthcheck и ожидание готовности.
4. Том для базы и проверка сохранности данных.
5. Раздельные сети.
6. Переменные окружения и `.env`.
7. Дополнительно: override, не root, лимиты.
8. README с командами запуска и остановки.

## Критерии готовности

- `docker compose up` поднимает всё одной командой на чистой машине.
- После `down` и повторного `up` данные базы на месте.
- С веб-контейнера база недоступна.
- В образах нет секретов; `.env` не в репозитории.

## Подсказки

<details><summary>Застрял на порядке запуска</summary>

`depends_on` без условия ждёт только запуск контейнера, а не готовность: добавьте healthcheck и `condition: service_healthy` ([09 · Compose на практике](../../modules/09-compose-in-practice/overview.ru.md)).

</details>

## Решение

Ваш код — в [src/](src/).
