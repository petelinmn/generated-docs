---
title: "Регулярные выражения: продвинутая теория"
lang: ru
track: python
kind: module
doc: advanced
slug: 11a-regex
part: 1
tags: [python, regex, text-processing]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Регулярные выражения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Жадность

```python
print(re.findall(r"<.+>", "<a><b>"))
print(re.findall(r"<.+?>", "<a><b>"))
```

```text
['<a><b>']
['<a>', '<b>']
```

`+` забирает как можно больше, `+?` — как можно меньше. Часто надёжнее сузить набор: `<[^>]+>`.

## Флаги

| Флаг | Что меняет |
|---|---|
| `re.IGNORECASE` | регистр не важен |
| `re.MULTILINE` | `^` и `$` — границы каждой строки |
| `re.DOTALL` | `.` совпадает и с переводом строки |
| `re.VERBOSE` | пробелы и комментарии внутри шаблона |
| `re.ASCII` | `\d`, `\w`, `\s` только ASCII |

```python
pattern = re.compile(r"""
    (?P<user>[\w.+-]+)   # local part
    @ (?P<host>[\w-]+(?:\.[\w-]+)+)
""", re.VERBOSE)
print(pattern.search("write to ann.lee@tea.example.com!").groupdict())
```

```text
{'user': 'ann.lee', 'host': 'tea.example.com'}
```

## Замена функцией

```python
print(re.sub(r"\d+", lambda m: str(int(m.group()) * 2), "2 teas, 10 cups"))
```

```text
4 teas, 20 cups
```

## Катастрофический перебор

```python
import re, time

for n in (18, 20, 22):
    text = "a" * n + "!"
    start = time.perf_counter()
    re.match(r"(a+)+$", text)
    print(n, f"{time.perf_counter() - start:.3f}s")
```

```text
18 0.036s
20 0.147s
22 0.608s
```

Каждые два символа увеличивают время вчетверо: движок перебирает все способы поделить `a` между внутренним и внешним `+`. Время зависит от машины, рост — нет. На пользовательском вводе это отказ в обслуживании (ReDoS).

Защита: не вкладывать квантификаторы и не делать альтернативы пересекающимися; ограничивать длину ввода; использовать possessive-квантификаторы и атомарные группы (Python 3.11+):

```python
print(re.search(r"(?>a+)a", "aaaa"), re.search(r"a++a", "aaaa"), re.search(r"a+a", "aaaa").group())
```

```text
None None aaaa
```

Они не отдают захваченное назад: это ускоряет отказ, но меняет смысл шаблона.

## Лучшие практики

- Компилировать шаблон, используемый многократно, и давать ему имя.
- Сложные шаблоны писать с `VERBOSE`.
- Проверять ввод `fullmatch`.
- Подставлять чужой текст в шаблон только через `re.escape`.

## Частые ошибки

- ❌ `^\d+$` для проверки → ✅ `fullmatch`: `$` совпадает и перед последним `\n`.
- ❌ `\d` для «цифр 0–9» → ✅ `[0-9]` или `re.ASCII`.
- ❌ Регулярка для «любого email» → ✅ простая проверка и письмо с подтверждением.

## Сравнение с другими треками

Синтаксис близок к [JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.ru.md), но именованные группы там пишутся `(?<name>…)`.

## Связанные материалы

- [Конечные автоматы](../../../theory-of-computation/modules/06-finite-automata/overview.ru.md)

## Источники

- [re: syntax](https://docs.python.org/3/library/re.html#regular-expression-syntax)
- [OWASP: ReDoS](https://owasp.org/www-community/attacks/Regular_expression_Denial_of_Service_-_ReDoS)
