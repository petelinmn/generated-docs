---
title: "Контейнеризация Python-приложения: экспертная теория"
lang: ru
track: docker
kind: recipe
doc: expert
slug: containerize-python-app
part: 2
tags: [docker,dockerfile,python,flask,gunicorn,non-root,healthcheck,layer-cache]
versions: "Docker 29.6, python:3.12-slim, Flask 3, gunicorn 23"
status: draft
updated: 2026-12-05
---

# Контейнеризация Python-приложения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовый](basics.ru.md) и [продвинутый уровни](advanced.ru.md). Версия: Docker 29.6, `python:3.12-slim`.

## Справочник

| Решение | Зачем | Проверено |
|---|---|---|
| `COPY requirements.txt` до `COPY app.py` | кэш слоя зависимостей | да |
| `RUN useradd --uid 10001` и `USER app` | не root | да |
| `HEALTHCHECK` | состояние `healthy` | да |
| `CMD [...]` в exec-форме | сигналы доходят до процесса | да (форма использована) |
| `.dockerignore` | меньший контекст, без секретов | да |
| `PYTHONUNBUFFERED=1` | логи без буфера | задано |
| `PIP_NO_CACHE_DIR=1` | без кэша pip в слое | задано |
| `EXPOSE` | документация порта | задано |
| несколько воркеров gunicorn, `--graceful-timeout` | продакшен-настройки | не запускалось |

> ⚠️ Проверить: настройки gunicorn для продакшена (число воркеров, `--graceful-timeout`, `--access-logfile`) и поведение `CMD` в shell-форме при `docker stop` — по документации gunicorn и Docker; здесь не запускались.

## Внутреннее устройство

Каждая инструкция `COPY` и `RUN` создаёт слой; кэш слоя действителен, пока не изменились инструкция и содержимое входов (для `COPY` — файлы). Поэтому редко меняющийся `requirements.txt` копируют отдельно и раньше кода. `HEALTHCHECK` — это команда, которую демон Docker периодически запускает внутри контейнера; результат (`healthy` или `unhealthy`) виден в `docker inspect` и `docker ps`.

## Подвохи

- **`uid` 10001 без записи в `/app`:** если приложение пишет рядом с кодом, права нужно выдать (`--chown`).
- **Образ с `HEALTHCHECK` не перезапускается сам:** без оркестратора статус только информационный.
- **`pip install` без закреплённых версий:** сборки в разное время дают разные образы; закрепляйте версии и применяйте файл блокировки.
- **`docker build` и `.dockerignore` в подкаталоге:** файл читается из корня контекста.

## Компромиссы и альтернативы

- **`slim` или `alpine`:** alpine меньше, но использует musl; некоторые колёса Python недоступны (см. минимальный образ).
- **gunicorn или uvicorn:** выбор зависит от WSGI/ASGI-приложения.
- **`HEALTHCHECK` в образе или в Compose/Kubernetes:** проверки оркестратора гибче; в образе — значение по умолчанию.

> ⚠️ Проверить: совместимость колёс Python с musl и сравнение gunicorn и uvicorn — по документации; не запускалось.

## Вопросы с собеседований

<details><summary>1. Почему `requirements.txt` копируют отдельно и до кода?</summary>

Слой с установкой зависимостей кэшируется и пересобирается только при изменении `requirements.txt`, а не при любой правке кода.

→ [основы](basics.ru.md#что-здесь-не-так)

</details>

<details><summary>2. Чем плох запуск от root в контейнере?</summary>

Уязвимость в приложении даёт root внутри контейнера; ограничивают пользователем без прав.

→ [основы](basics.ru.md#улучшенный-dockerfile)

</details>

<details><summary>3. Зачем числовой uid у пользователя?</summary>

Проверки вроде `runAsNonRoot` в Kubernetes сверяют числовой идентификатор.

→ [основы](basics.ru.md#улучшенный-dockerfile)

</details>

<details><summary>4. Что такое `HEALTHCHECK`?</summary>

Команда, которую демон периодически выполняет в контейнере; результат — `healthy` или `unhealthy`.

→ [основы](basics.ru.md#улучшенный-dockerfile)

</details>

<details><summary>5. Что делает `.dockerignore`?</summary>

Исключает файлы из контекста сборки: `.git`, `.env`, окружения.

→ [основы](basics.ru.md#что-здесь-не-так)

</details>

<details><summary>6. Как проверить, что кэш сработал?</summary>

Повторная сборка после правки кода: слои с зависимостями — CACHED, выполняется только `COPY app.py`.

→ [продвинутый уровень](advanced.ru.md#кэш-слоёв-при-правке-кода)

</details>

<details><summary>7. Почему `CMD` лучше в exec-форме?</summary>

Процесс получает сигналы напрямую, а не через `/bin/sh`.

→ [продвинутый уровень](advanced.ru.md#частые-ошибки)

</details>

<details><summary>8. Что случится, если поставить `USER` до `pip install`?</summary>

Установка в системные каталоги упадёт из-за прав.

→ [продвинутый уровень](advanced.ru.md#частые-ошибки)

</details>

<details><summary>9. Перезапустит ли Docker нездоровый контейнер сам?</summary>

Нет, без оркестратора статус информационный.

→ [экспертный уровень](expert.ru.md#подвохи)

</details>

<details><summary>10. `slim` или `alpine`?</summary>

alpine меньше, но musl и недоступные колёса; slim надёжнее для Python.

→ [экспертный уровень](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутый уровень](advanced.ru.md)
- [Минимальный образ](../minimal-image/overview.ru.md)
- [08 · Оптимизация и безопасность образов](../../modules/08-image-optimization-and-security/overview.ru.md)

## Источники

- [Docker: Dockerfile reference](https://docs.docker.com/reference/dockerfile/)
- [Docker: Building best practices](https://docs.docker.com/build/building/best-practices/)
- [Docker: Build cache](https://docs.docker.com/build/cache/)
