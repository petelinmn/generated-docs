---
title: "Exercises: redis-cli"
lang: en
track: redis
kind: library
doc: exercises
slug: redis-cli
part: 2
tags: [redis-cli, redis, scan, mass-insertion, lua]
status: draft
updated: 2026-12-10
---

# Exercises: redis-cli

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run in the shell of the `learn-redis` container from the [track overview](../../overview.en.md): `docker exec -it learn-redis sh`. Hints and solutions are under spoilers.

Setup:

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

## 1. How many keys per prefix

Print the number of keys for each prefix up to the first colon, without using `KEYS`.

<details><summary>Hint</summary>

`--scan` prints names one per line; then `cut`, `sort`, `uniq -c`. See [finding keys](advanced.en.md#finding-keys-without-blocking---scan).

</details>

<details><summary>Solution</summary>

```bash
redis-cli --scan | cut -d: -f1 | sort | uniq -c
```

```text
      1 cache
      2 order
      3 user
```

</details>

## 2. A script that notices Redis errors

Write a shell script fragment: increment the counter `user:1`, and on error print `failed` and the exit code. `user:1` holds the string `u1`, so `INCR` must fail.

<details><summary>Hint</summary>

Without `-e` the exit code is 0. See [errors and the exit code](basics.en.md#errors-and-the-exit-code).

</details>

<details><summary>Solution</summary>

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

Without `-e` the `if !` condition would not fire: the exit code is 0.

</details>

## 3. Mass insertion of hashes

Load 100 hashes `product:1` … `product:100` with the field `name` = `item N` via `--pipe` and make sure there are 100 of them.

<details><summary>Hint</summary>

`HSET key field value` is an array of 4 elements: `*4`, then `$length` and the value for each. `${#var}` gives the string length in sh. See [mass insertion](advanced.en.md#mass-insertion---pipe).

</details>

<details><summary>Solution</summary>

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

The value with a space (`item 42`) went through without quotes: in the RESP protocol the length is explicit. Note that `${#v}` counts characters while RESP expects bytes: for non-ASCII values the length must be counted in bytes.

</details>

## 4. Releasing a lock safely

The lock `lock:report` holds the owner's token. Write a Lua script `unlock.lua` that deletes the key only if it holds the given token, returning 1 or 0. Check it via `--eval` with someone else's token and with your own.

<details><summary>Hint</summary>

`GET` and `DEL` in one script run atomically. The comma separates keys from arguments. See [`--eval`](advanced.en.md#lua-scripts-from-a-file---eval) and the [distributed lock recipe](../../recipes/distributed-lock/overview.en.md).

</details>

<details><summary>Solution</summary>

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

## 5. The heaviest key

Add a 20,000-byte string `blob` and find the biggest key by memory with a single `redis-cli` command, printing only its line.

<details><summary>Hint</summary>

`--keystats --top 1` and `grep` for number `1`; or `--memkeys` and the `Biggest string` line. See [the biggest keys](advanced.en.md#the-biggest-keys).

</details>

<details><summary>Solution</summary>

```bash
head -c 20000 /dev/zero | tr '\0' x | redis-cli -x SET blob > /dev/null
redis-cli --keystats --top 1 | grep -A1 -- '--- Top 1 key sizes'
```

```text
--- Top 1 key sizes ---
  1   20.02K string     "blob"
```

</details>
