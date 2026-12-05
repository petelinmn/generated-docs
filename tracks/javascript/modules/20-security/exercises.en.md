---
title: "Exercises: Security"
lang: en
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

# Exercises: Security

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Node.js 24.

## 1. 🟢 A safe query

**Task:** rewrite the query `select name from users where name = '<input>'` as a parameterized one in `node:sqlite` and make sure the input `x' OR '1'='1` returns no rows while `alice` returns one.

**Expected result:** `[]` and `[ 'alice' ]`

<details><summary>Hint</summary>

Use `?` and pass the value to `.all(value)`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 A safe merge

**Task:** write `deepMerge(target, source)` that ignores `__proto__`, `constructor`, `prototype`. Check that after the merge `{}.polluted` is `undefined` while ordinary nested fields are merged.

**Expected result:** `undefined { a: { b: 1, c: 2 } }`

<details><summary>Hint</summary>

Walk `Object.keys(source)` and skip dangerous keys; for nested objects create the target only if it has no own key.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Checking a request address

**Task:** implement `isPublicAddress(ip)` with `net.BlockList` (IPv4 private and special networks: 10/8, 127/8, 169.254/16, 172.16/12, 192.168/16). Check the addresses `127.0.0.1`, `169.254.169.254`, `172.20.0.1`, `8.8.8.8` and `::ffff:10.0.0.1`.

**Expected result:** `false false false true false`

<details><summary>Hint</summary>

`BlockList.check(ip, family)`; get the family with `isIP`. A mapped IPv4 in IPv6 is checked by the IPv4 rules.

</details>

<details><summary>Solution</summary>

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
