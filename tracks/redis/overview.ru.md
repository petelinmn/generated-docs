---
title: "Redis"
lang: ru
track: redis
kind: track
doc: overview
slug: redis
tags: [redis, in-memory, key-value, cache, data-structures, nosql]
versions: "Redis 8.12; redis-cli 8.12; Python redis-py"
default_level: 4
status: draft
updated: 2026-12-09
---

# Redis

🌐 **Русский** · [English](overview.en.md)

## Коротко

Redis — сервер структур данных в оперативной памяти. Клиенты отправляют команды по простому текстовому протоколу (RESP), а сервер хранит в памяти строки, списки, хеши, множества, упорядоченные множества, потоки (streams) и другие структуры и выполняет каждую команду атомарно в одном главном потоке. Поэтому операции занимают микросекунды, и Redis используют как кеш, хранилище сессий, счётчики и ограничители частоты, лёгкую очередь, таблицу лидеров и шину сообщений, а с модулями, встроенными в Redis 8, — как хранилище JSON, полнотекстового и векторного поиска.

Redis — не только кеш. Он умеет сохранять данные на диск (снимки RDB и журнал AOF), реплицироваться на другие узлы, автоматически переключаться при отказе (Sentinel) и делить данные между узлами (Cluster). Трек начинается с команд и структур данных, затем разбирает кеширование, персистентность, транзакции, репликацию и кластер и заканчивается памятью, производительностью, безопасностью и внутренним устройством.

**Пререквизиты:** терминал и общее понимание, как клиент общается с сервером. [Трек по Linux](../linux/overview.ru.md) и [по Docker](../docker/overview.ru.md) помогают, но не обязательны.

Незнакомые понятия объясняет [словарь](glossary.ru.md): на сайте они слегка подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Сервер | `redis:8` в Docker: `docker run -d --name learn-redis -p 6379:6379 redis:8` (примеры запускались на Redis 8.12.2) |
| CLI | `redis-cli` внутри контейнера: `docker exec -it learn-redis redis-cli` |
| Язык примеров | команды `redis-cli`; клиент Python `redis-py` там, где важен именно клиент |
| Примеры в тексте | ответы скопированы из настоящего запуска; префикс `> ` — команда, которую вводите вы, строки без него — ответ |
| Код модулей | у уровней 1–4 нет `code/`; для уровней 5–6 как в треке Python: `code/` с `pyproject.toml`, `examples/`, `solutions/`, `tests/` |
| Запустить все тесты модуля | `uv run pytest` в `code/` (тесты, которым нужен живой сервер, помечены `integration` и пропускаются без `localhost:6379`) |
| Одноразовый сервер | `docker rm -f learn-redis` удаляет сервер и его данные |

> Не открывайте порт Redis в интернет. Свежий сервер без пароля принимает команды от любого, кто достучится до порта; см. модуль про безопасность.

## Дорожная карта

Прогресс изучения — в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы Redis](modules/01-redis-basics/overview.ru.md) — модель, redis-cli, ключи, типы, время жизни, базы данных
- [02 · Строки и ключи](modules/02-strings-and-keys/overview.ru.md) — команды для строк, счётчики, битовые приёмы, дизайн ключей, `SCAN`
- [03 · Хеши, списки и множества](modules/03-hashes-lists-and-sets/overview.ru.md) — объекты, очереди и стеки, уникальные коллекции, операции над множествами
- [04 · Упорядоченные множества](modules/04-sorted-sets/overview.ru.md) — оценки (scores), диапазоны, таблицы лидеров, индексы по времени
- [05 · Кеширование](modules/05-caching/overview.ru.md) — cache-aside, TTL, `maxmemory` и вытеснение, защита от stampede

### Часть 2. Продвинутые темы

- [06 · Персистентность](modules/06-persistence/overview.ru.md) — RDB, AOF, политики fsync, перезапись, резервные копии
- [07 · Транзакции и скрипты](modules/07-transactions-and-scripting/overview.ru.md) — `MULTI`, `WATCH`, скрипты Lua, функции, атомарные приёмы
- [08 · Pub/Sub и потоки](modules/08-pubsub-and-streams/overview.ru.md) — каналы, потоки (streams), группы потребителей, подтверждения
- [09 · Репликация и Sentinel](modules/09-replication-and-sentinel/overview.ru.md) — реплики, переключение при отказе, гарантии согласованности
- [10 · Redis Cluster](modules/10-cluster/overview.ru.md) — хеш-слоты, перераспределение, ограничения многоключевых команд
- [11 · Вероятностные и специальные типы](modules/11-probabilistic-and-special-types/overview.ru.md) — битовые карты, HyperLogLog, geo, фильтры Блума и кукушки, Top-K

### Часть 3. Темы для опытных

- [12 · JSON, поиск и векторы](modules/12-json-search-and-vectors/overview.ru.md) — документы JSON, поисковый движок, векторные множества
- [13 · Производительность и память](modules/13-performance-and-memory/overview.ru.md) — конвейеризация, большие ключи, кодировки, `SLOWLOG`, задержки, потоки ввода-вывода
- [14 · Безопасность и эксплуатация](modules/14-security-and-operations/overview.ru.md) — ACL, TLS, конфигурация, мониторинг, обновления
- [15 · Внутреннее устройство](modules/15-internals/overview.ru.md) — цикл событий, RESP, кодировки объектов, алгоритмы истечения и вытеснения

## Библиотеки и инструменты

- [redis-py](libraries/redis-py/overview.ru.md) — клиент для Python
- [redis-cli](tools/redis-cli/overview.ru.md) — клиент командной строки и его режимы

## Рецепты

- [Ограничитель частоты](recipes/rate-limiter/overview.ru.md) — фиксированное окно, скользящее окно и token bucket на Redis
- [Распределённая блокировка](recipes/distributed-lock/overview.ru.md) — `SET NX PX`, безопасное снятие, пределы идеи

## Связанные треки

- [PostgreSQL](../postgresql/overview.ru.md) — обычный источник истины за кешем Redis
- [Kafka](../kafka/overview.ru.md) и [RabbitMQ](../rabbitmq/overview.ru.md) — более тяжёлые брокеры; сравните их с потоками и Pub/Sub
- [Проектирование систем](../system-design/overview.ru.md) — [кеширование](../system-design/modules/03-caching/overview.ru.md) как приём проектирования
- [Kubernetes](../kubernetes/overview.ru.md) — запуск Redis в кластере
- [Алгоритмы](../algorithms/overview.ru.md) — [вероятностные структуры](../algorithms/modules/15-probabilistic-structures/overview.ru.md) за HyperLogLog и фильтрами Блума
- [Рецепт кеширования на C#](../csharp/recipes/caching/overview.ru.md) — Redis как распределённый кеш для .NET
- [Идентификация · Сессии и cookie](../identity/modules/03-sessions-and-cookies/overview.ru.md)
- [Устройство баз данных](../databases-internals/overview.ru.md) — страницы, WAL, MVCC, репликация, шардирование изнутри

## Источники

- Официальная документация: [Redis documentation](https://redis.io/docs/latest/)
- [Справочник команд Redis](https://redis.io/docs/latest/commands/)
- [Примечания к выпуску Redis Open Source 8.0](https://redis.io/docs/latest/operate/oss_and_stack/stack-with-enterprise/release-notes/redisce/redisos-8.0-release-notes/)
