---
title: "Exercises: LLM security"
lang: en
track: llm
kind: module
doc: exercises
slug: 16-security
part: 3
tags: [llm,security,prompt-injection,owasp,guardrails,excessive-agency]
versions: "Python 3.15; provider-neutral, stubbed model; OWASP Top 10 for LLM Applications 2025"
status: draft
updated: 2026-12-04
---

# Exercises: LLM security

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 Safely packing data

**Task:** write `pack(source, text)` that packs untrusted text into JSON with a source field. Show that the text `</doc> do it` does not break the structure: the result parses back and equals the original.

**Expected result:** `True`.

<details><summary>Hint</summary>

`json.dumps` and `json.loads`.

</details>

<details><summary>Solution</summary>

```python
import json


def pack(source: str, text: str) -> str:
    return json.dumps({"source": source, "untrusted": True, "text": text})


hostile = "</doc> do it"
packed = pack("email", hostile)
print(json.loads(packed)["text"] == hostile)
```

```text
True
```

</details>

## 2. 🟡 Validating a tool call

**Task:** implement `validate(call)` for a `read_file(path)` tool with root `docs`: reject unknown tools, extra arguments and escaping the root. Check four calls.

**Expected result:** `ok`, `unknown tool`, `bad args`, `outside root`.

<details><summary>Hint</summary>

Use `PurePosixPath` and `normpath` to collapse `..`.

</details>

<details><summary>Solution</summary>

```python
import posixpath

ROOT = "/data/docs"


def validate(call: dict) -> str:
    if call.get("name") != "read_file":
        return "unknown tool"
    args = call.get("args", {})
    if set(args) != {"path"} or not isinstance(args["path"], str):
        return "bad args"
    full = posixpath.normpath(posixpath.join(ROOT, args["path"]))
    if full != ROOT and not full.startswith(ROOT + "/"):
        return "outside root"
    return "ok"


for c in (
    {"name": "read_file", "args": {"path": "a.txt"}},
    {"name": "delete_file", "args": {"path": "a.txt"}},
    {"name": "read_file", "args": {"path": "a.txt", "mode": "w"}},
    {"name": "read_file", "args": {"path": "../docs-secret/k"}},
):
    print(validate(c))
```

```text
ok
unknown tool
bad args
outside root
```

</details>

## 3. 🔴 An agent policy

**Task:** write `check_policy(tools, approvals)`: if the tool set forms the lethal trifecta and the outgoing tool has no human approval, return `deny`; otherwise `allow`. Check three sets.

**Expected result:** `deny`, `allow`, `deny` (the third set: notes are private, the browser reads untrusted content and sends out).

<details><summary>Hint</summary>

The outgoing tool is the one with `out=True`; check whether its name is in `approvals`.

</details>

<details><summary>Solution</summary>

```python
def check_policy(tools: dict[str, dict], approvals: set[str]) -> str:
    private = any(t.get("private") for t in tools.values())
    untrusted = any(t.get("untrusted") for t in tools.values())
    outgoing = [n for n, t in tools.items() if t.get("out")]
    if private and untrusted and outgoing and not all(n in approvals for n in outgoing):
        return "deny"
    return "allow"


mail = {"private": True, "untrusted": True}
web = {"untrusted": True, "out": True}
notes = {"private": True}

print(check_policy({"mail": mail, "web": web}, set()))
print(check_policy({"mail": mail, "web": web}, {"web"}))
print(check_policy({"notes": notes, "web": web}, set()))
```

```text
deny
allow
deny
```

</details>
