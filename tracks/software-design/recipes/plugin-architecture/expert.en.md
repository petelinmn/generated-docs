---
title: "Plugin architecture: scale and edge cases"
lang: en
track: software-design
kind: recipe
doc: expert
slug: plugin-architecture
part: 3
tags: [plugin,extensibility,registry,reflection,discovery,versioning,dependency-inversion]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Plugin architecture: scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [minimal solution](basics.en.md) and the [production-ready solution](advanced.en.md).

## Reference

### Ways to attach plugins

| Way | How it works | Pros | Cons |
|---|---|---|---|
| Explicit registration | the host or composition root calls `Register` | transparent, type-safe | code edit on adding |
| Discovery by reflection | search types by attribute or interface | no host edit needed | slower startup, magic |
| A folder of modules | load files by convention | plugins without a rebuild | versions and dependencies |
| Package entry points | a package declares plugins in metadata (Python entry points) | a standard mechanism | package installation required |
| A separate process | a plugin is a service, exchange by a protocol | isolation and security | overhead |

### What the host must guarantee

| Guarantee | How |
|---|---|
| Compatibility | a contract version at load time (verified) |
| Resilience | catching plugin exceptions (verified) |
| Unique names | refusal on a duplicate (verified) |
| Order | explicit sorting or priority |
| A log | a record of every refusal |

## Internals

- **A registry is a dictionary "name → plugin",** lookup by name is fast; a duplicate is detected on insertion (verified).
- **Reflection enumerates the types of an assembly,** filters by contract and attribute and creates instances through `Activator` (verified: `upper` and `trim` were found).
- **Python finds modules in a folder through `pkgutil.iter_modules`** and imports them by name; the folder must be temporarily added to `sys.path` (verified).
- **The host does not know plugin types:** it calls only the methods of the contract.

## Gotchas

### 1. Plugins run with the host's rights

Catching exceptions does not protect against malicious code: a plugin in the host's process sees everything the host sees. Untrusted code is run in a separate process or container.

### 2. A conflict of dependency versions

Two plugins may require different versions of one library; in one process this is often unsolvable. A separate load context (in .NET) or a process helps.

### 3. The discovery order is not guaranteed

The order of files and types depends on the environment. If the order affects the result, set the priority explicitly.

### 4. A plugin with a side effect on import

The code of a Python module runs on import, so "discovery" already runs the plugin's code. Keep imports free of side effects.

### 5. Unloading a plugin

A loaded plugin cannot always be unloaded: references to it keep the assembly or module alive. If unloading is needed, the plugin lives in a separate context or process.

## Trade-offs and alternatives

- **Plugins against configuration:** if the difference comes down to parameters, configuration is enough.
- **Plugins against microservices:** a service gives isolation at the price of the network ([architecture styles](../../../system-design/modules/11-architecture-styles/overview.en.md)).
- **Explicit registration against discovery:** explicit is easier to debug, discovery is handier for third-party authors.
- **An interface contract against events:** events decouple plugins from the host but complicate ordering.

## Interview questions

<details><summary>1. What is a plugin architecture?</summary>

The core defines a contract and a host, and functionality is added by external plugins without editing the core.

→ [The minimal solution](basics.en.md)

</details>

<details><summary>2. Which principle is at the basis?</summary>

Open–closed and dependency inversion: the core depends on an abstraction, plugins on the core.

→ [The minimal solution](basics.en.md)

</details>

<details><summary>3. How are plugins discovered?</summary>

By reflection over an attribute or interface, by searching modules by convention, by package entry points.

→ [Advanced level](advanced.en.md)

</details>

<details><summary>4. Why a contract version?</summary>

To reject an incompatible plugin at load time instead of breaking at call time.

→ [Advanced level](advanced.en.md)

</details>

<details><summary>5. How do you protect the host from a plugin failure?</summary>

Catch exceptions at the call boundary and write them to a log.

→ [Advanced level](advanced.en.md)

</details>

<details><summary>6. Does catching exceptions protect against a malicious plugin?</summary>

No: the plugin runs with the host's rights; isolation by a process or container is needed.

→ [Expert level](expert.en.md)

</details>

<details><summary>7. Gotcha: why is "discovery" of Python modules unsafe by itself?</summary>

Import executes the module's code, so the plugin runs already during discovery.

→ [Expert level](expert.en.md)

</details>

<details><summary>8. What to do with a duplicate plugin name?</summary>

Reject it with a clear error instead of silently overwriting.

→ [The minimal solution](basics.en.md)

</details>

<details><summary>9. When are plugins not needed?</summary>

When there are few variants and they are built in: Strategy or configuration is enough.

→ [Overview](overview.en.md)

</details>

<details><summary>10. Why must the order of plugins be set explicitly?</summary>

The discovery order depends on the environment, and the result may depend on it.

→ [Expert level](expert.en.md)

</details>

## Cheat sheet

| What | How |
|---|---|
| The contract | owned by the core, minimal, versioned |
| The registry | name → plugin, refusal on a duplicate |
| Discovery | an attribute (C#), a naming convention (Python) |
| A failure | catching at the boundary and a log |
| Untrusted code | a separate process |

## Related materials

- Before: [the minimal solution](basics.en.md), [production-ready](advanced.en.md)
- Principles: [10 · Architectural patterns](../../modules/10-architectural-patterns/expert.en.md)

## Sources

- [Plug-in (Wikipedia)](https://en.wikipedia.org/wiki/Plug-in_(computing))
- [importlib — Python documentation](https://docs.python.org/3/library/importlib.html)
- [About AssemblyLoadContext — .NET](https://learn.microsoft.com/en-us/dotnet/core/dependency-loading/understanding-assemblyloadcontext)
