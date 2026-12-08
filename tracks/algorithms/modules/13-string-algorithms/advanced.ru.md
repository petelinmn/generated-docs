---
title: "Строковые алгоритмы: продвинутая теория"
lang: ru
track: algorithms
kind: module
doc: advanced
slug: 13-string-algorithms
part: 3
tags: [computer-science, string-search, trie, kmp, unicode]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Строковые алгоритмы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Алгоритм Кнута — Морриса — Пратта

По тексту идём только вперёд; при несовпадении сдвигаем образец по таблице.

```python
def kmp_find_all(text, pattern):
    pi = [0] * len(pattern)
    for i in range(1, len(pattern)):
        k = pi[i - 1]
        while k and pattern[i] != pattern[k]:
            k = pi[k - 1]
        pi[i] = k + (pattern[i] == pattern[k])
    found, k = [], 0
    for i, ch in enumerate(text):          # the text index never moves back
        while k and ch != pattern[k]:
            k = pi[k - 1]
        k += ch == pattern[k]
        if k == len(pattern):
            found.append(i - k + 1)
            k = pi[k - 1]
    return found

print(kmp_find_all("abababacaba", "aba"))
```

```text
[0, 2, 4, 8]
```

## Рабин — Карп

Хеш следующего окна получается из предыдущего за `O(1)`. Совпадение хешей обязательно перепроверяют.

```python
def rabin_karp(text, pattern, base=257, mod=1_000_000_007):
    m = len(pattern)
    if m > len(text):
        return []
    high = pow(base, m - 1, mod)
    target = window = 0
    for i in range(m):
        target = (target * base + ord(pattern[i])) % mod
        window = (window * base + ord(text[i])) % mod
    found = []
    for i in range(len(text) - m + 1):
        if window == target and text[i:i + m] == pattern:      # hashes may collide
            found.append(i)
        if i + m < len(text):
            window = ((window - ord(text[i]) * high) * base + ord(text[i + m])) % mod
    return found

print(rabin_karp("abracadabra", "abra"))
```

```text
[0, 7]
```

## Бор

Каждое ребро — символ; слова с общим началом делят путь. Поиск по префиксу не зависит от числа слов.

```python
END = "$"

def build(words):
    root = {}
    for word in words:
        node = root
        for ch in word:
            node = node.setdefault(ch, {})
        node[END] = True
    return root

def complete(root, prefix):
    node = root
    for ch in prefix:
        if ch not in node:
            return []
        node = node[ch]
    out = []
    def walk(n, s):
        if END in n:
            out.append(s)
        for ch in sorted(k for k in n if k != END):
            walk(n[ch], s + ch)
    walk(node, prefix)
    return out

trie = build(["car", "cart", "carbon", "cat", "dog"])
print(complete(trie, "car"))
```

```text
['car', 'carbon', 'cart']
```

## Ахо — Корасик

Бор плюс суффиксные ссылки — обобщение КМП на словарь образцов.

```python
from collections import deque

def aho_corasick(text, patterns):
    goto, fail, out = [{}], [0], [[]]
    for p in patterns:
        state = 0
        for ch in p:
            if ch not in goto[state]:
                goto.append({}); fail.append(0); out.append([])
                goto[state][ch] = len(goto) - 1
            state = goto[state][ch]
        out[state].append(p)
    queue = deque(goto[0].values())
    while queue:                                   # BFS: shorter suffixes are ready first
        state = queue.popleft()
        for ch, nxt in goto[state].items():
            f = fail[state]
            while f and ch not in goto[f]:
                f = fail[f]
            fail[nxt] = goto[f].get(ch, 0)
            out[nxt] += out[fail[nxt]]
            queue.append(nxt)
    found, state = [], 0
    for i, ch in enumerate(text):
        while state and ch not in goto[state]:
            state = fail[state]
        state = goto[state].get(ch, 0)
        found += [(i - len(p) + 1, p) for p in out[state]]
    return found

print(aho_corasick("ushers", ["he", "she", "his", "hers"]))
```

```text
[(1, 'she'), (2, 'he'), (2, 'hers')]
```

## Лучшие практики

- Для многих образцов строить один автомат, а не искать по очереди.
- Нормализовать Unicode и регистр на границе системы.
- Для регулярных выражений с пользовательским вводом ограничивать время: возможен катастрофический перебор.

## Частые ошибки

- ❌ Доверять хешу без сравнения строк → ✅ проверять вхождение.
- ❌ Бор на словарях Python для миллионов слов → ✅ учитывать память, смотреть на сжатые структуры.

## Сравнение с другими треками

Полнотекстовые движки вроде [OpenSearch](../../../opensearch/overview.ru.md) не сканируют текст, а строят инвертированный индекс по словам.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Деревья](../06-trees/overview.ru.md)

## Источники

- [cp-algorithms: Rabin-Karp](https://cp-algorithms.com/string/rabin-karp.html)
- [cp-algorithms: Aho-Corasick](https://cp-algorithms.com/string/aho_corasick.html)
- [Python: re](https://docs.python.org/3/library/re.html)
