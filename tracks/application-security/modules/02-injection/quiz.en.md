---
title: "Quiz: injection"
lang: en
track: application-security
kind: module
doc: quiz
slug: 02-injection
part: 1
tags: [security, application-security, injection, sql-injection, command-injection, ssti]
versions: ".NET 11, EF Core 10, Python 3.14"
status: draft
updated: 2026-12-14
---

# Quiz: injection

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What protects from SQL injection most reliably?

- A) removing quotes from input
- B) a parameterized query
- C) a check in the browser
- D) hiding error text

<details><summary>Answer</summary>

**B.** A breaks valid data and misses numeric contexts, C is bypassed, D does not stop blind injection. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print if the table has users alice and bob?

```python
evil = "' OR 1=1 --"
print(db.execute("SELECT name FROM users WHERE name = ?", (evil,)).fetchall())
```

<details><summary>Answer</summary>

```text
[]
```

The value is compared as a string. → [Basics](basics.en.md)

</details>

## 3. 🟢 Select the safe ways to start a program with user input

- [ ] A) `subprocess.run(["ping", host])` with a checked format of `host`
- [ ] B) `subprocess.run(f"ping {host}", shell=True)`
- [ ] C) `ProcessStartInfo` with `ArgumentList` and a checked value
- [ ] D) `cmd.exe /c` with a glued string

<details><summary>Answer</summary>

**A, C.** B and D give the input to a shell. The format check is needed in A and C too: a value with a hyphen may become an option. → [Basics](basics.en.md)

</details>

## 4. 🟡 Find the bug

```python
db.execute(f"SELECT name FROM users ORDER BY {request.args['sort']}")
```

<details><summary>Answer</summary>

The column name is glued from input. A parameter will not help; an allowlist is needed: `SORT.get(value, "name")`. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 Which call is vulnerable?

- A) `FromSql($"... WHERE Name = {name}")`
- B) `FromSqlRaw("... WHERE Name = {0}", name)`
- C) `FromSqlRaw($"... WHERE Name = '{name}'")`
- D) `Where(u => u.Name == name)`

<details><summary>Answer</summary>

**C.** The string is built before it is passed to the method. In the others the value becomes a parameter. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why does `LIKE ? || '%'` with input `%` return everything?

<details><summary>Key points of a good answer</summary>

- there is no injection: the value does not change the query structure;
- `%` remains a LIKE pattern character;
- escape `%`, `_` and the escape character itself, set `ESCAPE`.

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is `--end-of-options` for?

- A) to start faster
- B) so that a value with a hyphen does not become an option
- C) to disable the shell
- D) to escape spaces

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does this code print?

```python
class Config: SECRET = "p@ss"
class Greeting:
    def check(self): pass
print("{u.check.__globals__[Config].SECRET}".format(u=Greeting()))
```

<details><summary>Answer</summary>

```text
p@ss
```

A format string walks attributes and items, so it must not come from a user. → [Expert](expert.en.md)

</details>

## 9. 🔴 Find the bug

```csharp
Exec("INSERT INTO users(name) VALUES ($n)", ("$n", input));
var name = Query("SELECT name FROM users WHERE id = 3")[0];
Query($"SELECT name FROM users WHERE name = '{name}'");
```

<details><summary>Answer</summary>

Second-order injection: the first write is safe, but the second query glues a value from the database. A parameter is needed. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: users need their own e-mail template with a name and an order number. How to do it?

<details><summary>Key points of a good answer</summary>

- do not give them a full template engine or `str.format`;
- allow a fixed set of fields and replace only those;
- an unknown field is an error;
- encode the result for the output channel (HTML).

→ [Exercises](exercises.en.md)

</details>
