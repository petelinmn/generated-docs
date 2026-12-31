---
title: "13 · Эксплуатация"
lang: ru
track: fastapi
kind: module
doc: overview
slug: 13-production
part: 3
levels: [1, 2, 3, 4]
tags: [fastapi, uvicorn, deployment, graceful-shutdown, structured-logging, opentelemetry, health-check, docker]
versions: "FastAPI 0.170, Uvicorn 0.58; Python 3.12+; Linux"
status: draft
updated: 2026-12-31
---

# 13 · Эксплуатация

🌐 **Русский** · [English](overview.en.md)

> В рабочей среде приложению нужны несколько процессов, проверки готовности, мягкая остановка, таймауты и наблюдаемость. Сам код обработчиков почти не меняется.

## Коротко

Модуль запускает приложение в двух процессах, останавливает его посреди запроса без потерь, ограничивает перегрузку и добавляет журналы и трассировку.

## Ключевые идеи

- Один процесс Uvicorn использует одно ядро; процессы не делят память.
- Живость и готовность — разные проверки.
- По `SIGTERM` сервер дорабатывает начатое и закрывает ресурсы.
- У каждого ожидания есть таймаут, у каждой очереди — предел.
- Номер запроса связывает журнал, трассировку и жалобу клиента.

## Минимальный пример

```bash
uvicorn main:app --port 8132 --log-level warning --timeout-graceful-shutdown 10 &
server=$!
until curl -sf -o /dev/null http://127.0.0.1:8132/health/ready; do sleep 0.2; done  # wait until it is ready
curl -s http://127.0.0.1:8132/slow &
client=$!
sleep 0.5
kill -TERM $server  # the platform asks the server to stop in the middle of a request
sleep 0.5
curl -s http://127.0.0.1:8132/health/live || echo "new requests are refused"
wait $client; echo  # the answer to the first request
wait $server || echo "exit code $?"
```

```text
new requests are refused
{"tea":"brewed"}
process closed its resources, orders accepted: 0
exit code 143
```

## Когда использовать и когда нет

| Задача | Решение |
|---|---|
| Kubernetes | один процесс на контейнер, много подов |
| одна машина | `--workers` и прокси впереди |
| разработка | `fastapi dev` |
| долгие задачи | очередь, а не веб-процесс |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | процессы, проверки готовности, мягкая остановка |
| [2. Продвинутая теория](advanced.ru.md) | таймауты, лимиты, журналы, трассировка, образ Docker |
| [3. Экспертная теория](expert.ru.md) | сколько процессов, прокси, справочник настроек, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn fastapi 13-production level 5` |
| 6. Тесты | пока не создан — `/learn fastapi 13-production level 6` |

## Связанные материалы

- [Асинхронность и конкурентность](../06-async-and-concurrency/overview.ru.md)
- [Структура приложения](../10-project-structure/overview.ru.md)
- [Развёртывание Django](../../../django/modules/13-deployment/overview.ru.md)
- [Многоэтапная сборка](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- [Инструментирование приложений](../../../observability/modules/09-instrumenting-applications/overview.ru.md)
- [Поставка сервиса на Rust](../../../rust-web/modules/12-delivery/overview.ru.md)
