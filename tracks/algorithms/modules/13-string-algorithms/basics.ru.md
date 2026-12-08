---
title: "Строковые алгоритмы: базовая теория"
lang: ru
track: algorithms
kind: module
doc: basics
slug: 13-string-algorithms
part: 3
tags: [computer-science, string-search, trie, kmp, unicode]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Строковые алгоритмы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [анализ сложности](../01-complexity-analysis/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Поиск в логах, редакторы, антивирусные сигнатуры, геномы — везде нужно находить образцы в длинных строках.

## Наивный поиск

Пробуем каждую позицию. На «неудобных» строках получается почти `n·m` сравнений.

```python
def naive_find(text, pattern):
    comparisons = 0
    for i in range(len(text) - len(pattern) + 1):
        for j, ch in enumerate(pattern):
            comparisons += 1
            if text[i + j] != ch:
                break
        else:
            return i, comparisons
    return -1, comparisons

print(naive_find("a" * 1000 + "b", "a" * 100 + "b"))
```

```text
(900, 91001)
```

## Префикс-функция

`pi[i]` — длина самого длинного собственного префикса, совпадающего с суффиксом `s[:i+1]`. Она подсказывает, куда «откатиться» при несовпадении.

```python
def prefix_function(s):
    pi = [0] * len(s)                    # longest proper prefix that is also a suffix of s[:i+1]
    for i in range(1, len(s)):
        k = pi[i - 1]
        while k and s[i] != s[k]:
            k = pi[k - 1]
        pi[i] = k + (s[i] == s[k])
    return pi

print(prefix_function("abacaba"))
```

```text
[0, 0, 1, 0, 1, 2, 3]
```

## Встроенные средства

```python
text = "to be or not to be"
print(text.find("be"), text.rfind("be"), text.count("be"), "not" in text)
```

```text
3 16 2 True
```

## Ошибки новичка

- ❌ Писать свой поиск вместо `in` → ✅ встроенный на C почти всегда быстрее.
- ❌ Склеивать строку по символу в цикле → ✅ список и `join`.
- ❌ Считать, что `count` находит перекрывающиеся вхождения → ✅ не находит.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Бинарный поиск](../04-recursion-and-binary-search/overview.ru.md)

## Источники

- [Python: String Methods](https://docs.python.org/3/library/stdtypes.html#string-methods)
- [cp-algorithms: Prefix function](https://cp-algorithms.com/string/prefix-function.html)
