---
title: "Regular expressions: expert"
lang: en
track: python
kind: module
doc: expert
slug: 11a-regex
part: 1
tags: [python, regex, text-processing]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Regular expressions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

`re.compile` parses the pattern into byte code executed by a backtracking engine. So backreferences and lookaround are possible, but there is no linear time guarantee as with automaton engines (RE2). The module functions cache recently compiled patterns, so `compile` is a matter of readability and the overhead of a cache lookup.

## Reference

| Construct | Meaning |
|---|---|
| `(?P<n>…)`, `(?P=n)` | named group and a reference to it |
| `(?=…)`, `(?!…)` | lookahead |
| `(?<=…)`, `(?<!…)` | lookbehind, of fixed length |
| `(?>…)`, `*+`, `++`, `?+` | atomic group, possessive |
| `\1` | backreference |
| `\g<name>` | a group in the replacement string |
| `(?i)`, `(?i:…)` | a flag in the pattern |
| `\A`, `\Z` | start and end of the whole string |

Functions: `compile`, `search`, `match`, `fullmatch`, `findall`, `finditer`, `sub`, `subn`, `split`, `escape`, `purge`.

## Gotchas

### `$` and the newline

```python
print(bool(re.match(r"^\d+$", "42\n")), bool(re.fullmatch(r"\d+", "42\n")))
```

```text
True False
```

### `\d` means any Unicode digits

```python
print(re.findall(r"\d", "4\u0665"), re.findall(r"\d", "4\u0665", re.ASCII))
```

```text
['4', '٥'] ['4']
```

### `findall` with groups

```python
print(re.findall(r"(?:ab)+", "ababab"), re.findall(r"(ab)+", "ababab"))
print(re.findall(r"(\w)\1", "coffee book"))
```

```text
['ababab'] ['ab']
['f', 'e', 'o']
```

Groups are returned, not the whole match; a repeated group keeps its last value.

### Empty matches

```python
print(re.findall(r"x*", "axxb"))
```

```text
['', 'xx', '', '']
```

### A group that did not participate

```python
m = re.search(r"(?P<a>x)?y", "y")
print(m["a"], m.groupdict(default="-"))
```

```text
None {'a': '-'}
```

## Code review example

```python
def is_order_id(value):
    return re.match("[A-Z]-\d+", value)
```

Comments: not a raw string (`\d` is an invalid escape with a warning); `match` lets `A-1; DROP` through; a `Match` is returned, not a `bool`.

```python
ORDER_ID = re.compile(r"[A-Z]-[0-9]{1,10}")

def is_order_id(value: str) -> bool:
    return ORDER_ID.fullmatch(value) is not None
```

## Code review checklist

- [ ] Raw string.
- [ ] Format validation uses `fullmatch`.
- [ ] No nested quantifiers on foreign input.
- [ ] Foreign text is escaped with `re.escape`.
- [ ] `None` is handled.
- [ ] No regex for HTML and JSON.

## Trade-offs and alternatives

`re` is convenient and built in; the third-party `regex` offers more; RE2 bindings guarantee linear time at the price of no backreferences. For real grammars take a parser (`lark`, `pyparsing`).

## Interview questions

**1. `match` versus `search`?**

<details><summary>Answer</summary>

Start only versus any position.

</details>

**2. What does greediness mean?**

<details><summary>Answer</summary>

A quantifier takes the maximum and gives back on failure.

</details>

**3. What is ReDoS?**

<details><summary>Answer</summary>

Hanging caused by exponential backtracking.

</details>

**4. Why `(?:…)`?**

<details><summary>Answer</summary>

To group without capturing.

</details>

**5. What does `findall` with two groups return?**

<details><summary>Answer</summary>

A list of tuples.

</details>

**6. Why a raw string?**

<details><summary>Answer</summary>

So backslashes reach `re`.

</details>

**7. Can you parse HTML?**

<details><summary>Answer</summary>

Not reliably: nesting.

</details>

**8. What does `MULTILINE` do?**

<details><summary>Answer</summary>

`^` and `$` apply to every line.

</details>

**9. What is an atomic group?**

<details><summary>Answer</summary>

It does not give back what it took when backtracking.

</details>

**10. How do you safely insert a user's string?**

<details><summary>Answer</summary>

`re.escape`.

</details>

## Cheat sheet

- `r""`, `fullmatch`, named groups.
- `+?` or `[^x]+` against greediness.
- No `(a+)+`.

## Related materials

- [Performance](../18-performance/expert.en.md)

## Sources

- [re module](https://docs.python.org/3/library/re.html)
- [What's New in Python 3.11: re](https://docs.python.org/3/whatsnew/3.11.html#re)
