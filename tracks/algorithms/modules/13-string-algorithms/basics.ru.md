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
updated: 2026-12-24
---

# Строковые алгоритмы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [анализ сложности](../01-complexity-analysis/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

[Анализ сложности](../01-complexity-analysis/basics.ru.md) показал, что `O(n · m)` на длинных данных больно. Поиск образца в тексте — частая операция: логи, редакторы, сигнатуры вирусов, геномы. К концу модуля читатель умеет:

- оценить стоимость наивного поиска подстроки и найти для него худший вход;
- построить префикс-функцию и объяснить, как KMP избегает возвратов по тексту;
- выбирать между встроенными методами строк и собственным алгоритмом.

## Модель: чтение с закладкой

Человек ищет слово в книге. Наивный путь: после каждого несовпадения начать заново со следующей буквы. Умный путь: если уже совпало `abac`, а дальше не сошлось, то часть `a` уже прочитана и её не нужно читать заново. **Префикс-функция** `pi[i]` — длина наибольшего собственного префикса строки `s[:i+1]`, который одновременно её суффикс; она подсказывает, на какую позицию образца откатиться при несовпадении. **Подстрока** — непрерывный фрагмент строки; **образец** — искомая подстрока.

```mermaid
flowchart LR
  A["text: a a a a b"] --> B["pattern: a a b"]
  B --> C{"mismatch?"}
  C -- yes --> D["pi[k-1]: fall back in the pattern"]
  C -- no --> E["advance in both"]
```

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

## Сценарий: поиск сигнатуры в логе

Худший вход для наивного поиска — текст из почти одинаковых символов и образец, похожий на него. Алгоритм Кнута–Морриса–Пратта (KMP) использует префикс-функцию образца, чтобы никогда не возвращаться назад по тексту.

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

def prefix_function(s):
    pi = [0] * len(s)
    for i in range(1, len(s)):
        k = pi[i - 1]
        while k and s[i] != s[k]:
            k = pi[k - 1]
        pi[i] = k + (s[i] == s[k])
    return pi

def kmp_find(text, pattern):
    pi, k, comparisons = prefix_function(pattern), 0, 0
    for i, ch in enumerate(text):
        while k:
            comparisons += 1
            if ch == pattern[k]:
                break
            k = pi[k - 1]                 # fall back, never move left in the text
        else:
            comparisons += 1
        if ch == pattern[k]:
            k += 1
        if k == len(pattern):
            return i - k + 1, comparisons
    return -1, comparisons

text, pattern = "a" * 1000 + "b", "a" * 100 + "b"
print("naive:", naive_find(text, pattern))
print("kmp:  ", kmp_find(text, pattern))
print("same answer as str.find:", text.find(pattern))

# Overlapping occurrences: count() skips them
print("aaaa".count("aa"), [i for i in range(3) if "aaaa".startswith("aa", i)])
```

```text
naive: (900, 91001)
kmp:   (900, 1901)
same answer as str.find: 900
2 [0, 1, 2]
```

### Разбор

- Наивный поиск нашёл образец с позиции 900 за 91 001 сравнение: на каждой из 900 позиций он проходит почти весь образец, прежде чем встретить `b`. Асимптотика `O(n · m)`.
- KMP нашёл ту же позицию за 1901 сравнение, то есть порядка `n + m` (1001 + 101 символ) вместо 91 001. Указатель по тексту только растёт, а при несовпадении образец «сдвигается» через `pi`: длиннейший собственный префикс, совпадающий с суффиксом уже сопоставленной части, остаётся сопоставленным.
- Встроенный `str.find` даёт ту же позицию. На практике его и стоит использовать: он написан на C и быстрее самописного кода; KMP нужен для понимания, потоков символов и задач, где метод недоступен.
- `count("aa")` в `"aaaa"` даёт 2, а позиций вхождения три (0, 1, 2): `count` не учитывает перекрывающиеся вхождения.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| найти подстроку в строке в Python | `in`, `str.find` | собственный KMP |
| поток символов, нельзя вернуться | KMP | наивный поиск с возвратом |
| много образцов сразу | Ахо–Корасик | KMP по каждому |
| шаблоны с символами подстановки | регулярные выражения (`re`) | `find` |
| опечатки, приблизительное совпадение | расстояние Левенштейна (ДП, [модуль 11](../11-dynamic-programming/basics.ru.md)) | точный поиск |

Сравнение с аналогами: Наивный поиск `O(n · m)` в худшем случае, KMP — `O(n + m)`; Бойера–Мура на реальном тексте часто быстрее за счёт пропусков; Рабина–Карп использует хеши ([модуль 03](../03-stacks-queues-hash-tables/basics.ru.md)) и подходит для множества образцов. Встроенный `str.find` оптимизирован на C. См. [продвинутую теорию](advanced.ru.md).

## Попробуйте сами

1. Чему равна `prefix_function("aaaa")` и почему?
2. Сколько сравнений сделает наивный поиск `"b"` в `"a" * 1000 + "b"`?
3. Как найти все (в том числе перекрывающиеся) вхождения с помощью `str.find`?

<details>
<summary>Ответы</summary>

1. `[0, 1, 2, 3]`: для каждого префикса длины `k` наибольший собственный префикс, равный суффиксу, имеет длину `k - 1`.
2. 1001: образец из одного символа сравнивается на каждой позиции один раз, `b` находится на последней.
3. Цикл: `i = text.find(p)`; пока `i != -1`, записать `i` и искать снова с `text.find(p, i + 1)`.

</details>

## Ошибки новичка

- ❌ Писать свой поиск вместо `in` → ✅ встроенный на C почти всегда быстрее.
- ❌ Склеивать строку по символу в цикле → ✅ список и `join`.
- ❌ Считать, что `count` находит перекрывающиеся вхождения → ✅ не находит.

## Итоги

- Наивный поиск подстроки — `O(n · m)` в худшем случае (почти одинаковые символы).
- Префикс-функция даёт длину наибольшего префикса, равного суффиксу; на ней построен KMP за `O(n + m)`.
- Указатель по тексту в KMP не движется назад, поэтому алгоритм годится для потоков.
- В Python для обычного поиска берут `in` и `str.find`: они быстрее самописного кода.
- `str.count` не считает перекрывающиеся вхождения.

**Дальше:** как отвечать на запросы по диапазонам массива быстрее перебора — в [модуле 14](../14-range-queries/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Бинарный поиск](../04-recursion-and-binary-search/overview.ru.md)

## Источники

- [Python: String Methods](https://docs.python.org/3/library/stdtypes.html#string-methods)
- [cp-algorithms: Prefix function](https://cp-algorithms.com/string/prefix-function.html)
