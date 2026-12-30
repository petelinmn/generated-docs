---
title: "The language: advanced"
lang: en
track: powershell
kind: module
doc: advanced
slug: 03-language
part: 1
tags: [powershell, variables, types, collections, strings, operators]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# The language: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Typed variables

`[int]$qty = 5` — assigning the string "abc" becomes an error.

## Lists

```powershell
$list = [System.Collections.Generic.List[string]]::new()
$list.Add('Sencha')
```

## Here-strings

`@" … "@` and `@' … '@` for multi-line text; the closing pair starts a line.

## Strings

`-split`, `-join`, `-replace`, `-f` for formatting.

## Common mistakes

- ❌ Taking `-like` and `-match` for the same: a wildcard and a regular expression.

## Related materials

- [C#](../../../csharp/overview.en.md)

## Sources

- [about_Arrays](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_arrays)
- [about_Hash_Tables](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_hash_tables)
