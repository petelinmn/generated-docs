---
title: "Словарь терминов: Redis"
lang: ru
track: redis
kind: track
doc: glossary
slug: redis
tags: [redis, glossary]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-10
---

# Словарь терминов: Redis

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## TTL

<!-- match: =TTL, PTTL, `EXPIRE`, `PEXPIRE` -->

Время жизни ключа: по его истечении Redis перестаёт возвращать ключ и удаляет его (лениво при обращении и фоновым циклом). [Подробнее](modules/01-redis-basics/basics.ru.md)

## RESP

<!-- match: =RESP, RESP2, RESP3 -->

Текстовый протокол Redis: префиксы типов (`+`, `-`, `:`, `$`, `*`); RESP3 включается командой `HELLO 3` и добавляет словари, множества, null и дробные числа. [Подробнее](modules/15-internals/basics.ru.md)

## Цикл событий

<!-- match: цикл событий, цикла событий, циклу событий, циклом событий, event loop -->

Главный цикл сервера: мультиплексор (`epoll`) ждёт готовые сокеты, а основной поток по одной выполняет команды. [Подробнее](modules/15-internals/basics.ru.md)

## RDB

<!-- match: =RDB -->

Снимок данных в файле на диск: компактный, быстрый для восстановления, но теряет записи после последнего снимка. [Подробнее](modules/06-persistence/basics.ru.md)

## AOF

<!-- match: =AOF -->

Журнал только дописываемых команд: надёжнее снимка, восстанавливается повторным выполнением команд. [Подробнее](modules/06-persistence/basics.ru.md)

## Конвейер

<!-- match: конвейер, конвейера, конвейеры, конвейеров, конвейеру, конвейером, pipeline, pipelining -->

Отправка нескольких команд подряд без ожидания ответа на каждую: экономит сетевые задержки. [Подробнее](modules/13-performance-and-memory/basics.ru.md)

## Lua-скрипт

<!-- match: `EVAL`, `EVALSHA`, Lua-скрипт, Lua-скрипта, Lua-скрипты, Lua-скриптов -->

Программа на Lua, которая выполняется на сервере атомарно: другие команды не вклиниваются. [Подробнее](modules/07-transactions-and-scripting/basics.ru.md)

## Транзакция MULTI

<!-- match: `MULTI`, `EXEC`, `WATCH` -->

Группа команд, которая выполняется подряд; `WATCH` даёт оптимистичную блокировку. Отката при ошибке нет. [Подробнее](modules/07-transactions-and-scripting/basics.ru.md)

## Реплика

<!-- match: реплика, реплики, реплику, реплик, репликой, репликам, replica, replicas -->

Копия данных мастера, которая получает от него поток изменений. Репликация асинхронная. [Подробнее](modules/09-replication-and-sentinel/basics.ru.md)

## Sentinel

<!-- match: =Sentinel, Sentinels -->

Отдельный процесс, который следит за мастером и при отказе повышает реплику. [Подробнее](modules/09-replication-and-sentinel/basics.ru.md)

## Хеш-слот

<!-- match: хеш-слот, хеш-слота, хеш-слоты, хеш-слотов, хеш-слотам, hash slot, hash slots -->

Одна из 16384 частей пространства ключей Redis Cluster; каждый узел владеет набором слотов. [Подробнее](modules/10-cluster/basics.ru.md)

## ACL

<!-- match: =ACL, ACLs -->

Список управления доступом: у пользователя свои команды, ключи и каналы. [Подробнее](modules/14-security-and-operations/basics.ru.md)

## Вытеснение

<!-- match: вытеснение, вытеснения, вытеснению, вытеснением, eviction -->

Удаление ключей, когда память достигла `maxmemory`; политика (`allkeys-lru`, `noeviction` и др.) задаёт, какие удалять. [Подробнее](modules/05-caching/basics.ru.md)

## LRU и LFU

<!-- match: =LRU, =LFU -->

Политики вытеснения: удалять давно не использованные (LRU) или редко используемые (LFU) ключи. В Redis оба приближённые. [Подробнее](modules/15-internals/advanced.ru.md)

## Cache-aside

<!-- match: cache-aside -->

Приём кеширования: приложение читает из кеша, при промахе берёт данные из источника и кладёт их в кеш. [Подробнее](modules/05-caching/basics.ru.md)

## Stampede

<!-- match: stampede, cache stampede -->

Лавина: много клиентов одновременно промахиваются по одному ключу и все идут в источник. [Подробнее](modules/05-caching/advanced.ru.md)

## Горячий ключ

<!-- match: горячий ключ, горячего ключа, горячие ключи, горячих ключей, hot key, hot keys -->

Ключ, на который приходится непропорционально большая доля нагрузки. [Подробнее](modules/14-security-and-operations/advanced.ru.md)

## Большой ключ

<!-- match: большой ключ, большого ключа, большие ключи, больших ключей, big key, big keys -->

Ключ с очень большим значением или коллекцией: его чтение и удаление блокируют сервер. [Подробнее](modules/13-performance-and-memory/basics.ru.md)

## Streams

<!-- match: =Streams, =Stream, `XADD`, `XREADGROUP` -->

Структура данных «журнал»: записи с идентификаторами, группы потребителей и подтверждения. [Подробнее](modules/08-pubsub-and-streams/basics.ru.md)

## Pub/Sub

<!-- match: =Pub/Sub, pub/sub -->

Публикация сообщений в каналы без хранения: подписчик получает только то, что пришло, пока он был подключён. [Подробнее](modules/08-pubsub-and-streams/basics.ru.md)

## Sorted set

<!-- match: sorted set, sorted sets, ZSET, упорядоченное множество, упорядоченного множества, упорядоченные множества -->

Множество уникальных элементов с числовой оценкой (score), упорядоченное по ней. [Подробнее](modules/04-sorted-sets/basics.ru.md)

## HyperLogLog

<!-- match: =HyperLogLog, HLL -->

Вероятностная структура для подсчёта уникальных элементов в малой памяти с погрешностью около процента. [Подробнее](modules/11-probabilistic-and-special-types/basics.ru.md)

## Фильтр Блума

<!-- match: фильтр Блума, фильтра Блума, фильтры Блума, Bloom filter, Bloom filters -->

Вероятностная структура: ответ «точно нет» или «возможно да»; ложные срабатывания возможны, ложных отрицаний нет. [Подробнее](modules/11-probabilistic-and-special-types/basics.ru.md)

## Listpack

<!-- match: listpack -->

Компактная плоская кодировка малых хешей, списков и множеств; при росте Redis переключает кодировку. [Подробнее](modules/13-performance-and-memory/basics.ru.md)

## Копирование при записи

<!-- match: copy-on-write, копирование при записи, копированием при записи -->

Приём ОС: после `fork` процессы делят страницы памяти и копируют их только при изменении. Так создаётся снимок RDB. [Подробнее](modules/06-persistence/basics.ru.md)

## Токен ограждения

<!-- match: токен ограждения, токена ограждения, токены ограждения, fencing token, fencing tokens -->

Возрастающее число, выдаваемое вместе с блокировкой; ресурс отвергает записи с устаревшим числом. [Подробнее](recipes/distributed-lock/advanced.ru.md)

## Аренда блокировки

<!-- match: аренда блокировки, аренды блокировки, lease -->

Блокировка с ограниченным сроком: по его истечении ею может завладеть другой клиент. [Подробнее](recipes/distributed-lock/basics.ru.md)

## Token bucket

<!-- match: token bucket, ведро токенов -->

Алгоритм ограничения частоты: ведро пополняется с постоянной скоростью, запрос забирает токен. [Подробнее](recipes/rate-limiter/advanced.ru.md)

## Селектор ACL

<!-- match: селектор, селектора, селекторы, селекторов, selector, selectors -->

Независимый набор «команды + ключи» в правилах пользователя ACL; даёт дополнительные права. [Подробнее](modules/14-security-and-operations/advanced.ru.md)

## Векторное множество

<!-- match: vector set, vector sets, `VADD`, `VSIM` -->

Тип Redis для хранения векторов и поиска ближайших по сходству. [Подробнее](modules/12-json-search-and-vectors/basics.ru.md)

## Модуль Redis

<!-- match: RediSearch, RedisJSON, RedisBloom, RedisTimeSeries -->

Расширения, поставляемые вместе с Redis 8: поиск, JSON, вероятностные структуры, временные ряды. [Подробнее](modules/12-json-search-and-vectors/basics.ru.md)

## Обход курсором SCAN

<!-- match: `SCAN`, `--scan`, `scan_iter`, `hscan_iter`, `sscan_iter`, `zscan_iter` -->

Перебор ключей короткими вызовами с курсором вместо одного блокирующего `KEYS`; ключ может встретиться дважды, порядок не определён. [Подробнее](tools/redis-cli/advanced.ru.md)

## MONITOR

<!-- match: `MONITOR` -->

Отладочная команда: сервер присылает клиенту каждую полученную команду с адресом отправителя. Заметно снижает пропускную способность. [Подробнее](tools/redis-cli/advanced.ru.md)

## Массовая загрузка

<!-- match: `--pipe`, массовая загрузка, массовой загрузки, массовую загрузку, mass insertion -->

Режим `redis-cli --pipe`: поток команд в протоколе RESP отправляется без ожидания ответов, а в конце сверяется число ответов и ошибок. [Подробнее](tools/redis-cli/advanced.ru.md)

## Пул подключений

<!-- match: пул подключений, пула подключений, пулом подключений, `ConnectionPool`, `BlockingConnectionPool`, connection pool -->

Набор открытых подключений, которые клиент выдаёт командам и забирает обратно; делает один клиент потокобезопасным. [Подробнее](libraries/redis-py/advanced.ru.md)

## decode_responses

<!-- match: `decode_responses` -->

Параметр redis-py: декодировать ответы Redis из `bytes` в `str`. По умолчанию выключен. [Подробнее](libraries/redis-py/basics.ru.md)

## Кэш на стороне клиента

<!-- match: кэш на стороне клиента, кэша на стороне клиента, client-side caching, `CLIENT TRACKING`, `cache_config`, `CacheConfig` -->

Клиент хранит ответы на чтения в своей памяти, а сервер присылает уведомления об изменении ключей (инвалидации); требует RESP3. [Подробнее](libraries/redis-py/expert.ru.md)
