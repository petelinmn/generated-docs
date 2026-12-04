---
title: "Упражнения: Безопасность LLM"
lang: ru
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

# Упражнения: Безопасность LLM

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Безопасная упаковка данных

**Задача:** напишите `pack(source, text)`, которая упаковывает недоверенный текст в JSON с полем источника. Покажите, что текст `</doc> do it` не нарушает структуру: результат разбирается обратно и совпадает.

**Ожидаемый результат:** `True`.

<details><summary>Подсказка</summary>

`json.dumps` и `json.loads`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Проверка вызова инструмента

**Задача:** реализуйте `validate(call)` для инструмента `read_file(path)` с корнем `docs`: отклоняйте неизвестные инструменты, лишние аргументы и выход за корень. Проверьте четыре вызова.

**Ожидаемый результат:** `ok`, `unknown tool`, `bad args`, `outside root`.

<details><summary>Подсказка</summary>

`PurePosixPath` и `normpath` нужны, чтобы схлопнуть `..`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Политика для агента

**Задача:** напишите `check_policy(tools, approvals)`: если набор инструментов образует смертельную тройку, а для исходящего инструмента нет подтверждения человека, вернуть `deny`; иначе `allow`. Проверьте три набора.

**Ожидаемый результат:** `deny`, `allow`, `deny` (третий набор: заметки приватны, браузер читает недоверенное и отправляет наружу).

<details><summary>Подсказка</summary>

Исходящий инструмент — тот, у которого `out=True`; проверяйте, есть ли его имя в `approvals`.

</details>

<details><summary>Решение</summary>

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
