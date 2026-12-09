---
title: "Контекстно-свободные языки: основы"
lang: ru
track: theory-of-computation
kind: module
doc: basics
slug: 07-context-free-languages
part: 2
tags: [context-free-grammar, derivation, parse-tree, pushdown-automaton, balanced-parentheses]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Контекстно-свободные языки: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Конечные автоматы и регулярные языки](../06-finite-automata/overview.ru.md) · **Время:** ~3 ч

Все примеры запускались на Python 3.15 (подойдёт 3.12+).

## Зачем это нужно

Регулярные языки не умеют проверять правильность скобок: для этого нужно помнить, сколько скобок открыто, а число состояний автомата конечно. Любой язык программирования, JSON и XML содержат вложенность, значит, нужна модель мощнее.

## Грамматики

**Контекстно-свободная грамматика** — четвёрка `(V, Σ, R, S)`: конечные множества **нетерминалов** `V` и **терминалов** `Σ`, правила `R` вида `A → w` (слева один нетерминал, справа любая цепочка из терминалов и нетерминалов) и начальный символ `S`. «Контекстно-свободная» значит: нетерминал заменяется независимо от окружения.

Пример: `S → aSb | ε` порождает `aⁿbⁿ`. Вывод — последовательность подстановок: `S ⇒ aSb ⇒ aaSbb ⇒ aabb`. **Язык грамматики** — множество всех терминальных строк, выводимых из `S`. Функция `generate` перебирает такие выводы, раскрывая крайний левый нетерминал, и находит все строки до заданной длины:

```python
def generate(grammar, start, max_len):
    out, seen, todo = set(), {start}, [start]
    while todo:
        form = todo.pop()
        nts = [i for i, ch in enumerate(form) if ch in grammar]
        if not nts:
            out.add(form)
            continue
        i = nts[0]
        for rhs in grammar[form[i]]:
            new = form[:i] + rhs + form[i + 1:]
            terminals = sum(1 for ch in new if ch not in grammar)
            if terminals <= max_len and new not in seen and len(new) <= max_len + 4:
                seen.add(new)
                todo.append(new)
    return out

print(sorted(generate({"S": ["aSb", ""]}, "S", 6), key=lambda s: (len(s), s)))
```

```text
['', 'ab', 'aabb', 'aaabbb']
```

## Правильные скобки

Грамматика `S → SS | (S) | ε` порождает все правильные скобочные последовательности. Сверим со стековой проверкой:

```python
import itertools

g2 = {"S": ["SS", "(S)", ""]}

def balanced(w):
    d = 0
    for ch in w:
        d += 1 if ch == "(" else -1
        if d < 0:
            return False
    return d == 0

L = generate(g2, "S", 6)
truth = {w for n in range(7) for w in map("".join, itertools.product("()", repeat=n)) if balanced(w)}
print(L == truth, len(L))
```

```text
True 9
```

Грамматика порождает ровно правильные последовательности длины до 6: их девять (по длинам 0, 2, 4, 6: 1 + 1 + 2 + 5).

## Дерево разбора

**Дерево разбора** показывает, как строка выведена: корень — `S`, внутренние вершины — нетерминалы, листья — терминалы. Для `aabb` корень `S` имеет детей `a`, `S`, `b`; средний `S` снова `a`, `S`, `b`; самый нижний `S` даёт `ε`. Дерево отражает структуру, а порядок подстановок (какой нетерминал раскрывать первым) не важен: левый и правый вывод дают одно дерево.

Компиляторы строят такое дерево для программы: вложенность в нём соответствует вложенности конструкций.

## Автомат с магазином

**Автомат с магазином** (стековый автомат, pushdown automaton, PDA) — конечный автомат плюс **стек** неограниченной глубины. На каждом шаге он читает символ, смотрит на вершину стека и может положить или снять символ. Он распознаёт ровно КС-языки. Для `aⁿbⁿ`: на каждую `a` кладём метку, на каждую `b` снимаем; в конце стек должен быть пуст.

```python
def pda_anbn(w):
    stack = []
    i = 0
    while i < len(w) and w[i] == "a":
        stack.append("A")
        i += 1
    while i < len(w) and w[i] == "b":
        if not stack:
            return False
        stack.pop()
        i += 1
    return i == len(w) and not stack

print([w for w in ("", "ab", "aabb", "aab", "abb", "ba") if pda_anbn(w)])
```

```text
['', 'ab', 'aabb']
```

Стек — это «счётчик», которого не хватало конечному автомату.

## Частые ошибки новичков

- ❌ Считать грамматику «регулярным выражением с рекурсией» без различия → ✅ грамматики строго мощнее: `aⁿbⁿ` и скобки не выражаются регулярными выражениями.
- ❌ Путать нетерминалы и терминалы → ✅ заглавные буквы слева в правилах — нетерминалы; терминалы входят в строки языка.
- ❌ Забывать правило для пустой строки в `S → aSb` → ✅ без `ε` язык не содержит `ε`.
- ❌ Думать, что дерево разбора — это порядок вывода → ✅ деревьев меньше, чем выводов.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md). Назад: [06 · Конечные автоматы](../06-finite-automata/overview.ru.md).
- [Алгоритмы: стеки и очереди](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md); [компиляторы](../../../compilers/overview.ru.md).

## Источники

- [Sipser, Introduction to the Theory of Computation, глава 2](https://math.mit.edu/~sipser/book.html)
- [Wikipedia: Context-free grammar](https://en.wikipedia.org/wiki/Context-free_grammar), [Pushdown automaton](https://en.wikipedia.org/wiki/Pushdown_automaton), [Parse tree](https://en.wikipedia.org/wiki/Parse_tree)
