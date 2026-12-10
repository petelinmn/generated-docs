---
title: "Упражнения: redis-cli"
lang: ru
track: redis
kind: library
doc: exercises
slug: redis-cli
part: 2
tags: [redis-cli, redis, scan, mass-insertion, lua]
status: draft
updated: 2026-12-10
---

# Упражнения: redis-cli

🌐 **Русский** · [English](exercises.en.md)

> Упражнения выполняются в оболочке контейнера `learn-redis` из [обзора трека](../../overview.ru.md): `docker exec -it learn-redis sh`. Подсказки и решения — под спойлерами.

Заготовка:

```bash
redis-cli FLUSHALL > /dev/null
for i in 1 2 3; do redis-cli SET user:$i "u$i" > /dev/null; done
for i in 1 2; do redis-cli SET order:$i "o$i" > /dev/null; done
redis-cli SET cache:home "<html>" > /dev/null
redis-cli DBSIZE
```

```text
6
```

## 1. Сколько ключей с каждым префиксом

Выведите число ключей для каждого префикса до первого двоеточия, не используя `KEYS`.

<details><summary>Подсказка</summary>

`--scan` печатает имена по одному на строку; дальше — `cut`, `sort`, `uniq -c`. См. [поиск ключей](advanced.ru.md#поиск-ключей-без-блокировки---scan).

</details>

<details><summary>Решение</summary>

```bash
redis-cli --scan | cut -d: -f1 | sort | uniq -c
```

```text
      1 cache
      2 order
      3 user
```

</details>

## 2. Скрипт, который замечает ошибки Redis

Напишите фрагмент shell-скрипта: увеличить счётчик `user:1`, а при ошибке напечатать `failed` и код возврата. `user:1` хранит строку `u1`, поэтому `INCR` должен завершиться ошибкой.

<details><summary>Подсказка</summary>

Без `-e` код возврата будет 0. См. [ошибки и код возврата](basics.ru.md#ошибки-и-код-возврата).

</details>

<details><summary>Решение</summary>

```bash
if ! redis-cli -e INCR user:1 > /dev/null 2>&1; then
  echo "failed"
fi
redis-cli -e INCR user:1 > /dev/null 2>&1; echo "rc=$?"
```

```text
failed
rc=1
```

Без `-e` условие `if !` не сработало бы: код возврата 0.

</details>

## 3. Массовая загрузка хешей

Загрузите через `--pipe` 100 хешей `product:1` … `product:100` с полем `name` = `item N` и убедитесь, что их 100.

<details><summary>Подсказка</summary>

`HSET key field value` — массив из 4 элементов: `*4`, затем `$длина` и значение для каждого. Длину строки в sh даёт `${#var}`. См. [массовую загрузку](advanced.ru.md#массовая-загрузка---pipe).

</details>

<details><summary>Решение</summary>

```bash
gen() {
  for i in $(seq 1 100); do
    k="product:$i"; v="item $i"
    printf '*4\r\n$4\r\nHSET\r\n$%d\r\n%s\r\n$4\r\nname\r\n$%d\r\n%s\r\n' "${#k}" "$k" "${#v}" "$v"
  done
}
gen | redis-cli --pipe | tail -1
redis-cli --scan --pattern 'product:*' --count 1000 | wc -l
redis-cli HGET product:42 name
```

```text
errors: 0, replies: 100
100
item 42
```

Значение с пробелом (`item 42`) прошло без кавычек: в протоколе RESP длина задана явно. Учтите, что `${#v}` считает символы, а RESP ждёт байты: для не-ASCII значений длину нужно считать в байтах.

</details>

## 4. Безопасное снятие блокировки

Блокировка `lock:report` хранит токен владельца. Напишите скрипт Lua `unlock.lua`: удалить ключ, только если в нём лежит переданный токен; вернуть 1 или 0. Проверьте его через `--eval` с чужим и своим токеном.

<details><summary>Подсказка</summary>

`GET` и `DEL` в одном скрипте выполняются атомарно. Запятая отделяет ключи от аргументов. См. [`--eval`](advanced.ru.md#скрипты-lua-из-файла---eval) и [рецепт распределённой блокировки](../../recipes/distributed-lock/overview.ru.md).

</details>

<details><summary>Решение</summary>

```bash
cat > /tmp/unlock.lua <<'LUA'
if redis.call('GET', KEYS[1]) == ARGV[1] then
  return redis.call('DEL', KEYS[1])
end
return 0
LUA
redis-cli SET lock:report token-a PX 30000 > /dev/null
redis-cli --eval /tmp/unlock.lua lock:report , token-b
redis-cli --eval /tmp/unlock.lua lock:report , token-a
redis-cli EXISTS lock:report
```

```text
0
1
0
```

</details>

## 5. Самый тяжёлый ключ

Добавьте строку `blob` на 20 000 байт и найдите самый большой по памяти ключ одной командой `redis-cli`, выведя только строку с ним.

<details><summary>Подсказка</summary>

`--keystats --top 1` и `grep` по номеру `1`; или `--memkeys` и строка `Biggest string`. См. [самые большие ключи](advanced.ru.md#самые-большие-ключи).

</details>

<details><summary>Решение</summary>

```bash
head -c 20000 /dev/zero | tr '\0' x | redis-cli -x SET blob > /dev/null
redis-cli --keystats --top 1 | grep -A1 -- '--- Top 1 key sizes'
```

```text
--- Top 1 key sizes ---
  1   20.02K string     "blob"
```

</details>
