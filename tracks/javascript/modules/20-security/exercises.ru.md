---
title: "Упражнения: Безопасность"
lang: ru
track: javascript
kind: module
doc: exercises
slug: 20-security
part: 3
tags: [security,injection,xss,csrf,prototype-pollution,ssrf,npm-audit,owasp]
versions: "Node.js 24, OWASP Top 10"
status: draft
updated: 2026-12-04
---

# Упражнения: Безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Node.js 24.

## 1. 🟢 Безопасный запрос

**Задача:** перепишите запрос `select name from users where name = '<ввод>'` на параметризованный в `node:sqlite` и убедитесь, что ввод `x' OR '1'='1` не возвращает строк, а `alice` — возвращает.

**Ожидаемый результат:** `[]` и `[ 'alice' ]`

<details><summary>Подсказка</summary>

Используйте `?` и передайте значение в `.all(value)`.

</details>

<details><summary>Решение</summary>

```js
import { DatabaseSync } from "node:sqlite";

const db = new DatabaseSync(":memory:");
db.exec("create table users (name text)");
db.prepare("insert into users values (?)").run("alice");
const find = db.prepare("select name from users where name = ?");

console.log(find.all("x' OR '1'='1").map((r) => r.name));
console.log(find.all("alice").map((r) => r.name));
```

```text
[]
[ 'alice' ]
```

</details>

## 2. 🟡 Безопасное слияние

**Задача:** напишите `deepMerge(target, source)`, который игнорирует `__proto__`, `constructor`, `prototype`. Проверьте, что после слияния `{}.polluted` равен `undefined`, а обычные вложенные поля сливаются.

**Ожидаемый результат:** `undefined { a: { b: 1, c: 2 } }`

<details><summary>Подсказка</summary>

Обходите `Object.keys(source)` и пропускайте опасные ключи; для вложенных объектов создавайте цель только если у неё нет собственного ключа.

</details>

<details><summary>Решение</summary>

```js
const BAD = new Set(["__proto__", "constructor", "prototype"]);

function deepMerge(target, source) {
  for (const key of Object.keys(source)) {
    if (BAD.has(key)) continue;
    const v = source[key];
    if (v && typeof v === "object" && !Array.isArray(v)) {
      if (!Object.hasOwn(target, key)) target[key] = {};
      deepMerge(target[key], v);
    } else {
      target[key] = v;
    }
  }
  return target;
}

deepMerge({}, JSON.parse('{"__proto__": {"polluted": true}}'));
console.log({}.polluted, deepMerge({ a: { b: 1 } }, { a: { c: 2 } }));
```

```text
undefined { a: { b: 1, c: 2 } }
```

</details>

## 3. 🔴 Проверка адреса запроса

**Задача:** реализуйте `isPublicAddress(ip)` на `net.BlockList` (частные и служебные сети IPv4: 10/8, 127/8, 169.254/16, 172.16/12, 192.168/16). Проверьте адреса `127.0.0.1`, `169.254.169.254`, `172.20.0.1`, `8.8.8.8` и `::ffff:10.0.0.1`.

**Ожидаемый результат:** `false false false true false`

<details><summary>Подсказка</summary>

`BlockList.check(ip, family)`; семейство определяйте через `isIP`. Отображённый IPv4 в IPv6 проверяется по правилам IPv4.

</details>

<details><summary>Решение</summary>

```js
import { BlockList, isIP } from "node:net";

const internal = new BlockList();
for (const [net, bits] of [["10.0.0.0", 8], ["127.0.0.0", 8], ["169.254.0.0", 16], ["172.16.0.0", 12], ["192.168.0.0", 16]]) {
  internal.addSubnet(net, bits, "ipv4");
}

const isPublicAddress = (ip) => !internal.check(ip, isIP(ip) === 6 ? "ipv6" : "ipv4");
const ips = ["127.0.0.1", "169.254.169.254", "172.20.0.1", "8.8.8.8", "::ffff:10.0.0.1"];
console.log(ips.map(isPublicAddress).join(" "));
```

```text
false false false true false
```

</details>
