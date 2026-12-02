---
title: "Exercises: plugin architecture"
lang: en
track: software-design
kind: recipe
doc: exercises
slug: plugin-architecture
part: 3
tags: [plugin,extensibility,registry,reflection,discovery,versioning,dependency-inversion]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: plugin architecture

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself in C# or Python; hints and solutions are under spoilers. Rely on the [minimal solution](basics.en.md).

## 1. 🟢 Plugin priorities

**Task:** give plugins a `priority` field and run them in ascending order of priority.

**Expected result:** the plugin with the smaller number first.

<details><summary>Hint</summary>

Sort the list before running: `sorted(plugins, key=...)`.

</details>

<details><summary>Solution</summary>

```python
class P:
    def __init__(self, name, priority, f): self.name, self.priority, self.f = name, priority, f

plugins = [P("b", 2, lambda s: s + "B"), P("a", 1, lambda s: s + "A")]
text = ""
for p in sorted(plugins, key=lambda p: p.priority):
    text = p.f(text)
print(text)   # AB
```

</details>

## 2. 🟡 A failing plugin in the log

**Task:** run three plugins, one of which throws an exception. The host must return the result of the others and record the error.

**Expected result:** the result of the two working plugins and one log entry.

<details><summary>Hint</summary>

`try/except Exception` around every call.

</details>

<details><summary>Solution</summary>

```python
def run_all(plugins, text, log):
    for name, f in plugins:
        try:
            text = f(text)
        except Exception as e:
            log.append(f"{name} failed: {e}")
    return text

def bad(_): raise RuntimeError("boom")

log = []
print(run_all([("up", str.upper), ("bad", bad), ("ex", lambda s: s + "!")], "hi", log), log)
# HI! ['bad failed: boom']
```

</details>

## 3. 🔴 A contract with a version

**Task:** the host accepts only plugins with `api_version == 3`. Rejected plugins must go into a list of refusals with a reason.

**Expected result:** the list of refusals contains the name and version of the rejected plugin.

<details><summary>Hint</summary>

Check at load time, not at call time.

</details>

<details><summary>Solution</summary>

```python
def load(plugins, host_version):
    accepted, rejected = [], []
    for name, version in plugins:
        (accepted if version == host_version else rejected).append((name, version))
    return accepted, rejected

print(load([("a", 3), ("b", 2)], 3))   # ([('a', 3)], [('b', 2)])
```

</details>
