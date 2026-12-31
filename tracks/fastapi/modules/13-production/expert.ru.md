---
title: "13 · Эксплуатация: экспертная теория"
lang: ru
track: fastapi
kind: module
doc: expert
slug: 13-production
part: 3
tags: [fastapi, uvicorn, deployment, graceful-shutdown, structured-logging, opentelemetry, health-check, docker]
versions: "FastAPI 0.170, Uvicorn 0.58; Python 3.12+; Linux"
status: draft
updated: 2026-12-31
---

# 13 · Эксплуатация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Сколько процессов

- Асинхронный код ждёт сеть без потоков, поэтому процессов нужно не больше, чем ядер.
- В Kubernetes проще один процесс на под: масштабирует платформа, а метрики и память понятны.
- Соединений с базой будет `процессы × (pool_size + max_overflow)`. Сверьте с пределом сервера, см. [пул соединений](../07-database/expert.ru.md).
- Обработчики `def` занимают пул из 40 потоков на процесс.

## Справочник Uvicorn

| Параметр | По умолчанию | Смысл |
|---|---|---|
| `--workers` | 1 или `$WEB_CONCURRENCY` | процессы |
| `--limit-concurrency` | нет | предел соединений и задач, дальше `503` |
| `--limit-max-requests` | нет | завершить процесс после N запросов |
| `--timeout-keep-alive` | 5 с | простой соединения |
| `--timeout-graceful-shutdown` | нет | предел ожидания при остановке |
| `--backlog` | 2048 | очередь соединений ядра |
| `--proxy-headers` | включено | читать `X-Forwarded-*` |
| `--forwarded-allow-ips` | `127.0.0.1` | кому верить |
| `--root-path` | пусто | префикс за прокси |

## За прокси

Прокси завершает TLS, поэтому приложение видит `http` и адрес прокси. Uvicorn берёт настоящие значения из `X-Forwarded-For` и `X-Forwarded-Proto`, но только от доверенных адресов. Значение `*` допустимо, если до приложения никто, кроме прокси, не дотянется: иначе клиент подделает адрес.

`--timeout-keep-alive` должен быть больше простоя, заданного у балансировщика, иначе он пошлёт запрос в уже закрытое соединение и получит редкие `502`.

## Порядок обновления

1. Миграция, совместимая со старым кодом.
2. Новые процессы стартуют, готовность становится верной.
3. Старые выходят из балансировки, получают `SIGTERM`, дорабатывают.
4. Удаление старых столбцов — следующим выпуском.

## Подвохи

- Балансировщик узнаёт об остановке не сразу: в Kubernetes добавляют паузу `preStop` в несколько секунд.
- Запуск миграций в `lifespan` при нескольких процессах выполнит их одновременно.
- `BackgroundTasks` теряются при падении процесса: важное — в очередь.
- `/docs` в рабочей среде открыт всем, пока не задано `docs_url=None, redoc_url=None, openapi_url=None`.
- `print` без `PYTHONUNBUFFERED` в контейнере задерживается в буфере.
- Метрики Prometheus при `--workers` показывают один случайный процесс.
- Планировщик в `lifespan` сработает в каждом процессе.

## Вопросы с собеседований

<details>
<summary>Зачем несколько процессов асинхронному серверу?</summary>


Цикл событий занимает одно ядро; процессы занимают остальные.


</details>

<details>
<summary>Чем живость отличается от готовности?</summary>


Живость ведёт к перезапуску, готовность — к исключению из балансировки.


</details>

<details>
<summary>Что происходит по `SIGTERM`?</summary>


Новые соединения не принимаются, начатые завершаются, выполняется конец `lifespan`.


</details>

<details>
<summary>Как ограничить время обработчика?</summary>


`asyncio.timeout` вокруг ожиданий и таймауты клиентов базы и HTTP.


</details>

<details>
<summary>Почему кэш в переменной — ошибка?</summary>


У каждого процесса свой, данные расходятся.


</details>

<details>
<summary>Как связать журналы одного запроса?</summary>


Номер в `ContextVar`, заголовок ответа, поле в каждой строке.


</details>

<details>
<summary>Что такое быстрый отказ?</summary>


Ответ `503` при перегрузке вместо роста очереди.


</details>

<details>
<summary>Почему приложение за прокси видит `http`?</summary>


TLS завершён на прокси; нужны `X-Forwarded-Proto` и доверие к адресу.


</details>

<details>
<summary>Где выполнять миграции?</summary>


Отдельным шагом до запуска новой версии.


</details>

<details>
<summary>Когда нужен Gunicorn?</summary>


Когда нужны его возможности управления процессами; Uvicorn умеет запускать и перезапускать их сам.


</details>

## Чек-лист code review

- У внешних вызовов есть таймауты, у тела — предел.
- Нет общего состояния в памяти процесса.
- Живость не ходит в базу.
- Секреты не попадают в журнал и образ.
- `CMD` — список, пользователь не root.
- Число соединений с базой посчитано.

## Связанные материалы

- [Асинхронность и конкурентность](../06-async-and-concurrency/overview.ru.md)
- [Структура приложения](../10-project-structure/overview.ru.md)
- [Развёртывание Django](../../../django/modules/13-deployment/overview.ru.md)
- [Многоэтапная сборка](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- [Инструментирование приложений](../../../observability/modules/09-instrumenting-applications/overview.ru.md)
- [Поставка сервиса на Rust](../../../rust-web/modules/12-delivery/overview.ru.md)

## Источники

- [Uvicorn: settings](https://www.uvicorn.org/settings/)
- [FastAPI: behind a proxy](https://fastapi.tiangolo.com/advanced/behind-a-proxy/)
- [Kubernetes: pod termination](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)
