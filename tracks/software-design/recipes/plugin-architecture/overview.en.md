---
title: "Plugin architecture"
lang: en
track: software-design
kind: recipe
doc: overview
slug: plugin-architecture
part: 3
levels: [1, 2, 3, 4]
tags: [plugin,extensibility,registry,reflection,discovery,versioning,dependency-inversion]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Plugin architecture

🌐 [Русский](overview.ru.md) · **English**

> A recipe: extending an application without editing the core — a contract, a registry, plugin discovery, failure isolation and contract versions.

## In short

A **plugin** is a part of functionality attached to the core from outside. The core defines only the **contract** (an interface or a protocol) and a **host** that stores and runs plugins; the core does not know concrete plugins. This is the [open–closed principle](../../modules/01-solid/overview.en.md) and [dependency inversion](../../modules/07-dependency-injection/overview.en.md) at the scale of a whole application. A working solution adds three things: **discovery** (finding plugins by convention or attribute), **failure isolation** (a bad plugin does not bring the host down) and a **contract version** (an incompatible plugin is rejected in advance).

## Key ideas

- **The contract belongs to the core,** plugins depend on the core, not the other way round.
- **A registry** maps a name to a plugin and rejects duplicates.
- **Discovery** removes manual registration: reflection by attribute (C#), packages by a naming convention (Python).
- **A plugin failure must not bring the host down:** catching exceptions and a log.
- **A contract version** cuts off incompatible plugins at load time.
- **A plugin runs with the host's rights:** a sandbox cannot be replaced by this.
- **Not every extension must be a plugin:** for two built-in variants [Strategy](../../modules/05-behavioral-patterns-1/overview.en.md) is enough.

## Minimal example

```python
from typing import Protocol

class Plugin(Protocol):                                     # the core knows only this contract
    name: str
    def execute(self, text: str) -> str: ...

class PluginHost:
    def __init__(self): self._plugins: dict[str, Plugin] = {}

    def register(self, plugin: Plugin) -> None:
        if plugin.name in self._plugins:
            raise ValueError(f"duplicate plugin '{plugin.name}'")
        self._plugins[plugin.name] = plugin

    def run(self, name: str, text: str) -> str:
        if name not in self._plugins: raise KeyError(f"no plugin '{name}'")
        return self._plugins[name].execute(text)

    @property
    def names(self): return sorted(self._plugins)

# Plugins live "outside" the core and can be added without editing it
class Upper:
    name = "upper"
    def execute(self, text): return text.upper()

class Reverse:
    name = "reverse"
    def execute(self, text): return text[::-1]

host = PluginHost()
host.register(Upper())
host.register(Reverse())
print(f"plugins: {', '.join(host.names)}")
print(f"upper:   {host.run('upper', 'hello')}")
print(f"reverse: {host.run('reverse', 'hello')}")
try:
    host.register(Upper())
except ValueError as e:
    print(f"error: {e}")
```

```text
plugins: reverse, upper
upper:   HELLO
reverse: olleh
error: duplicate plugin 'upper'
```

All examples were run on C# (.NET 11) and Python 3.15. Details are in the [minimal solution](basics.en.md).

## When to use and when not

| Situation | What to take |
|---|---|
| Third-party developers extend the product | plugins |
| The set of capabilities depends on the installation | plugins and discovery |
| Two or three built-in variants | Strategy, no plugins |
| Plugins from untrusted authors | isolation by a process or container |
| One consumer and one implementation | just a class |

- ❌ Do not introduce plugins for "flexibility": the contract has to be maintained for years.
- ❌ Do not run untrusted code in the host's process.

## Material levels

| Level | What is inside |
|---|---|
| [1. The minimal solution](basics.en.md) | a contract, a registry, manual registration |
| [2. Production-ready](advanced.en.md) | discovery, failure isolation, the contract version |
| [3. Scale and edge cases](expert.en.md) | loading from a folder, security, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design plugin-architecture level 5` |
| 6. Tests | not created yet — `/learn software-design plugin-architecture level 6` |

## Related materials

- Principles: [01 · SOLID](../../modules/01-solid/overview.en.md), [07 · Dependency injection](../../modules/07-dependency-injection/overview.en.md), [10 · Architectural patterns](../../modules/10-architectural-patterns/overview.en.md)
- Other recipes: [Validation pipeline](../validation-pipeline/overview.en.md)
- In C#: [Reflection and source generators](../../../csharp/modules/20-reflection-and-source-generators/overview.en.md)
