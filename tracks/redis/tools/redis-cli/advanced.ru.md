---
title: "redis-cli: продвинутый уровень"
lang: ru
track: redis
kind: library
doc: advanced
slug: redis-cli
part: 2
tags: [redis-cli, redis, scan, bigkeys, latency, mass-insertion, lua]
versions: "Redis 8.12.2; redis-cli 8.12.2"
status: draft
updated: 2026-12-10
---

# redis-cli: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md); [13 · Производительность и память](../../modules/13-performance-and-memory/overview.ru.md) · **Время:** ~1,5 ч

Все выводы получены на Redis 8.12.2 и redis-cli 8.12.2 в оболочке контейнера `learn-redis`. Блоки `sh` показывают вывод, который меняется от запуска к запуску (время, задержки).

## Данные для примеров

Двадцать маленьких строк, два хеша, множество, строка на 5000 байт и список из 500 элементов:

```bash
redis-cli FLUSHALL > /dev/null
for i in $(seq 1 20); do redis-cli SET cache:item:$i "value $i" > /dev/null; done
redis-cli HSET user:1 name Alice city Berlin > /dev/null
redis-cli HSET user:2 name Bob city Paris > /dev/null
redis-cli SADD tags:popular redis go python rust sql > /dev/null
head -c 5000 /dev/zero | tr '\0' x | redis-cli -x SET session:abc > /dev/null
seq 1 500 | xargs redis-cli RPUSH queue:emails > /dev/null
redis-cli DBSIZE
```

```text
25
```

## Поиск ключей без блокировки: `--scan`

Команда `KEYS pattern` обходит всё пространство ключей за один вызов и на большой базе блокирует сервер на секунды. `--scan` делает то же через курсор `SCAN`: много коротких вызовов, между которыми сервер обслуживает других клиентов. Ключи печатаются по одному на строку — удобно для конвейера.

```bash
redis-cli --scan --pattern 'user:*' | sort
redis-cli --scan --pattern 'cache:item:1*' --count 100 | wc -l
```

```text
user:1
user:2
11
```

- `--pattern` — glob-шаблон, как у `KEYS` (`*`, `?`, `[abc]`); кавычки нужны, чтобы шаблон не раскрыла оболочка.
- `--count` — подсказка серверу, сколько элементов просматривать за один `SCAN` (по умолчанию 10). Больше — меньше вызовов, но каждый дольше.
- Порядок ключей не определён, а ключ, изменённый во время обхода, может встретиться дважды: `SCAN` гарантирует только, что ключи, существовавшие всё время обхода, будут найдены.

Удаление по шаблону — `--scan` плюс `xargs`, который сам разбивает длинный список на несколько вызовов `DEL`:

```bash
redis-cli --scan --pattern 'cache:item:*' | xargs redis-cli DEL
redis-cli DBSIZE
```

```text
20
5
```

Для ключей с пробелами и спецсимволами этот конвейер не годится: используйте `--quoted-pattern` и обработку в скрипте или удаление скриптом Lua на сервере.

## Самые большие ключи

Большой ключ (big key) — частая причина задержек: удалить или прочитать список на миллион элементов — это одна долгая операция. В `redis-cli` есть три режима анализа; все обходят базу через `SCAN` и не блокируют её.

`--bigkeys` ищет самый большой ключ каждого типа по **числу элементов** (у строк — по длине в байтах):

```bash
redis-cli --bigkeys | sed -n '/summary/,$p'
```

```text
-------- summary -------

Sampled 5 keys in the keyspace!
Total key length in bytes is 47 (avg len 9.40)

Biggest   list found "queue:emails" has 500 items
Biggest   hash found "user:2" has 2 fields
Biggest string found "session:abc" has 5000 bytes
Biggest    set found "tags:popular" has 5 members

1 lists with 500 items (20.00% of keys, avg size 500.00)
2 hashs with 4 fields (40.00% of keys, avg size 2.00)
0 streams with 0 entries (00.00% of keys, avg size 0.00)
1 strings with 5000 bytes (20.00% of keys, avg size 5000.00)
0 bitmaps with 0 set bits (00.00% of keys, avg size 0.00)
1 sets with 5 members (20.00% of keys, avg size 5.00)
0 zsets with 0 members (00.00% of keys, avg size 0.00)
```

`--memkeys` считает **память** каждого ключа командой `MEMORY USAGE` — с учётом накладных расходов, а не только данных:

```bash
redis-cli --memkeys | sed -n '/^Biggest/,$p'
```

```text
Biggest   list found "queue:emails" has 1411 bytes
Biggest   hash found "user:1" has 59 bytes
Biggest string found "session:abc" has 5150 bytes
Biggest    set found "tags:popular" has 68 bytes

1 lists with 1411 bytes (20.00% of keys, avg size 1411.00)
2 hashs with 115 bytes (40.00% of keys, avg size 57.50)
0 streams with 0 bytes (00.00% of keys, avg size 0.00)
1 strings with 5150 bytes (20.00% of keys, avg size 5150.00)
0 bitmaps with 0 bytes (00.00% of keys, avg size 0.00)
1 sets with 68 bytes (20.00% of keys, avg size 68.00)
0 zsets with 0 bytes (00.00% of keys, avg size 0.00)
```

Список из 500 чисел занимает 1411 байт: маленькие списки хранятся компактно (listpack), подробнее — в [модуле 13](../../modules/13-performance-and-memory/overview.ru.md).

`--keystats` объединяет оба режима и добавляет топ ключей по памяти (`--top N`, по умолчанию 10) и распределение размеров по перцентилям:

```bash
redis-cli --keystats --top 3 | sed -n '/--- Top 3/,/^$/p'
```

```text
--- Top 3 key sizes ---
  1    5.03K string     "session:abc"
  2    1.38K list       "queue:emails"
  3      68B set        "tags:popular"

```

Если обход прервали (Ctrl-C), `--keystats` можно продолжить с места остановки: `--cursor <n>`. Чтобы снизить нагрузку на сервер, все три режима принимают `-i 0.1` — паузу 0,1 с на каждые 100 вызовов `SCAN`.

## Горячие ключи

`--hotkeys` ищет ключи с самой большой частотой обращений. Частоту сервер ведёт только при политике вытеснения семейства LFU, иначе режим сразу завершается ошибкой:

```bash
redis-cli --hotkeys 2>&1 | head -1
```

```text
Error: ERR An LFU maxmemory policy is not selected, access frequency not tracked. Please note that when switching between policies at runtime LRU and LFU data will take some time to adjust.
```

Включается политикой `maxmemory-policy allkeys-lfu` или `volatile-lfu` ([05 · Кэширование](../../modules/05-caching/overview.ru.md)).

## Задержки

`--latency` раз в 10 мс отправляет `PING` и показывает минимальную, максимальную и среднюю задержку в **миллисекундах**; в терминале строка обновляется на месте:

```sh
redis-cli --latency
min: 0.083, max: 0.961, avg: 0.168 (292 samples)
```

`--latency-history` начинает новую строку каждые 15 секунд (интервал меняет `-i`) — видно, как задержка меняется во времени:

```sh
redis-cli --latency-history -i 2
min: 0.083, max: 0.803, avg: 0.175 (196 samples) -- 2.01 seconds range
min: 0.072, max: 0.722, avg: 0.149 (195 samples) -- 2.00 seconds range
```

`--latency-dist` рисует ту же статистику цветным спектром. `--intrinsic-latency <секунды>` к серверу не подключается вообще: он измеряет задержку **самой машины** (планировщик, виртуализация) и запускается на хосте сервера. Если собственная задержка хоста уже 1 мс, быстрее Redis на нём не ответит.

```sh
redis-cli --intrinsic-latency 2
...
51590308 total runs (avg latency: 0.0388 microseconds / 38.77 nanoseconds per run).
```

## Статистика в реальном времени: `--stat`

Раз в секунду (или `-i`) печатает строку: число ключей, память, клиенты, заблокированные клиенты, всего запросов (в скобках — прирост за интервал), подключений:

```sh
redis-cli --stat
------- data ------ --------------------- load -------------------- - child -
keys       mem      clients blocked requests            connections
1027       2.37M    1       0       1429 (+0)           88
1027       2.35M    1       0       1430 (+1)           88
```

Колонка `child` показывает фоновый процесс сохранения (RDB, AOF rewrite), когда он идёт.

## Все команды сервера: `MONITOR`

`MONITOR` печатает каждую команду, которую получает сервер: время, номер базы, адрес клиента и аргументы.

```sh
redis-cli MONITOR
OK
1796905743.274980 [0 127.0.0.1:56268] "SET" "m:1" "a"
1796905743.277129 [0 127.0.0.1:56278] "GET" "m:1"
```

Это лучший способ увидеть, что на самом деле шлёт приложение, но на загруженном сервере `MONITOR` заметно снижает пропускную способность: включайте его на секунды, а не на часы, и помните, что в выводе видны значения — в том числе персональные данные.

## Вывод для других программ: CSV и JSON

```bash
redis-cli --csv HGETALL user:1
redis-cli --json HGETALL user:1
redis-cli -2 --json HGETALL user:1
```

```text
"name","Alice","city","Berlin"
{"name":"Alice","city":"Berlin"}
["name","Alice","city","Berlin"]
```

`--json` по умолчанию включает протокол RESP3, в котором `HGETALL` возвращает словарь (map), — отсюда объект JSON. С `-2` (RESP2) тот же ответ — плоский массив. `--quoted-json` выводит строки только ASCII-символами, экранируя остальные.

## Скрипты Lua из файла: `--eval`

`--eval <файл> ключи , аргументы` отправляет скрипт через `EVAL`; запятая с пробелами вокруг отделяет имена ключей (`KEYS`) от аргументов (`ARGV`).

```bash
cat > /tmp/incr.lua <<'LUA'
local n = redis.call('INCRBY', KEYS[1], ARGV[1])
redis.call('EXPIRE', KEYS[1], ARGV[2])
return n
LUA
redis-cli --eval /tmp/incr.lua hits:today , 5 60
redis-cli --eval /tmp/incr.lua hits:today , 5 60
redis-cli TTL hits:today
```

```text
5
10
60
```

Без пробелов (`hits:today,5`) запятая станет частью имени ключа. Для пошаговой отладки скрипта есть `--ldb` — отладчик Lua (подробнее — в [экспертной теории](expert.ru.md)). Сами скрипты разобраны в [07 · Транзакции и скрипты](../../modules/07-transactions-and-scripting/overview.ru.md).

## Массовая загрузка: `--pipe`

Миллион вызовов `redis-cli SET …` — это миллион подключений и ожиданий ответа. Режим `--pipe` читает из stdin команды в протоколе RESP, отправляет их потоком, не дожидаясь ответов, и в конце сверяет число ответов и ошибок.

```bash
gen() {
  for i in $(seq 1 1000); do
    k="bulk:$i"
    printf '*3\r\n$3\r\nSET\r\n$%d\r\n%s\r\n$%d\r\n%s\r\n' "${#k}" "$k" "${#i}" "$i"
  done
}
gen | redis-cli --pipe
redis-cli DBSIZE
```

```text
All data transferred. Waiting for the last reply...
Last reply received from server.
errors: 0, replies: 1000
1006
```

Каждая команда записана как массив RESP: `*3` — три элемента, перед каждым — `$длина`. Простой текст `SET k v` в `--pipe` тоже сработает, но ломается на значениях с пробелами и переводами строк, поэтому документация рекомендует протокол. Если сервер не ответил на последнюю команду за 30 секунд, клиент завершается ошибкой (`--pipe-timeout`, 0 — ждать бесконечно).

## Частые ошибки

- ❌ `KEYS *` на рабочем сервере → ✅ `redis-cli --scan --pattern …`.
- ❌ Искать «тяжёлые» ключи по `--bigkeys` → ✅ число элементов не равно памяти; для памяти — `--memkeys` или `--keystats`.
- ❌ Оставить `MONITOR` включённым → ✅ несколько секунд, потом Ctrl-C.
- ❌ `--eval script.lua key1,arg1` → ✅ `key1 , arg1` — с пробелами вокруг запятой.
- ❌ Загружать данные циклом из `redis-cli SET` → ✅ `--pipe` (или конвейер в клиентской библиотеке).
- ❌ Измерять `--latency` с ноутбука и винить Redis → ✅ сначала `--intrinsic-latency` на хосте сервера и задержка сети.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [13 · Производительность и память](../../modules/13-performance-and-memory/overview.ru.md); [07 · Транзакции и скрипты](../../modules/07-transactions-and-scripting/overview.ru.md); [05 · Кэширование](../../modules/05-caching/overview.ru.md).
- Аналог в другом треке: [консольные утилиты Kafka](../../../kafka/tools/kafka-cli/overview.ru.md).
