---
title: "Строковые алгоритмы: экспертная теория"
lang: ru
track: algorithms
kind: module
doc: expert
slug: 13-string-algorithms
part: 3
tags: [computer-science, string-search, trie, kmp, unicode]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Строковые алгоритмы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Z-функция:** `z[i]` — длина общего префикса строки и её суффикса с позиции `i`. Эквивалентна по возможностям префикс-функции.

```python
def z_function(s):
    z, left, right = [0] * len(s), 0, 0
    for i in range(1, len(s)):
        if i < right:
            z[i] = min(right - i, z[i - left])
        while i + z[i] < len(s) and s[z[i]] == s[i + z[i]]:
            z[i] += 1
        if i + z[i] > right:
            left, right = i, i + z[i]
    return z

print(z_function("aaabaaab"))
```

```text
[0, 2, 1, 0, 4, 2, 1, 0]
```

**Суффиксный массив** — позиции суффиксов в лексикографическом порядке. После построения любой образец ищется бинарным поиском.

```python
from bisect import bisect_left

text = "banana"
suffix_array = sorted(range(len(text)), key=lambda i: text[i:])     # simple, not for large texts
print(suffix_array)

def find_all(pattern):
    key = lambda i: text[i:i + len(pattern)]
    lo = bisect_left(suffix_array, pattern, key=key)
    result = []
    while lo < len(suffix_array) and key(suffix_array[lo]) == pattern:
        result.append(suffix_array[lo])
        lo += 1
    return sorted(result)

print(find_all("ana"))
```

```text
[5, 3, 1, 0, 4, 2]
[1, 3]
```

## Справочник

| Алгоритм | Подготовка | Поиск | Особенность |
|---|---|---|---|
| наивный | — | `O(n·m)` | прост |
| КМП | `O(m)` | `O(n)` | поток без возвратов |
| Z-функция | `O(n + m)` | включён | поиск по склейке |
| Рабин — Карп | `O(m)` | `O(n)` в среднем | много образцов одной длины |
| Бойер — Мур | `O(m + алфавит)` | часто сублинейный | пропускает символы |
| Ахо — Корасик | `O(сумма длин)` | `O(n + ответы)` | словарь образцов |
| суффиксный массив | `O(n log n)` и больше | `O(m log n)` | много запросов к одному тексту |

Реализация `str.find` в CPython использует эвристики в духе Бойера — Мура, а для длинных входов — двухсторонний алгоритм с линейным худшим случаем.

## Подвохи

### Одинаковые на вид строки не равны

```python
import unicodedata

a = "caf\u00e9"
b = "cafe\u0301"
print(a == b, len(a), len(b))
print(unicodedata.normalize("NFC", b) == a)
```

```text
False 4 5
True
```

### `lower` — не то же, что `casefold`

```python
print("Straße".lower(), "Straße".casefold())
print("STRASSE".casefold() == "Straße".casefold())
```

```text
straße strasse
True
```

### Перекрывающиеся вхождения

```python
import re

text = "aaaa"
print(text.count("aa"), len(re.findall("aa", text)), len(re.findall("(?=aa)", text)))
```

```text
2 2 3
```

### Слабый хеш

```python
def weak_hash(s):
    return sum(map(ord, s)) % 101       # order is ignored

print(weak_hash("listen") == weak_hash("silent"))
```

```text
True
```

## Компромиссы и альтернативы

- **Бор или хеш-множество:** множество проще и компактнее, бор умеет префиксы.
- **Суффиксный массив или инвертированный индекс:** первый ищет любые подстроки, второй дешевле для слов.
- **Своя реализация или библиотека:** в реальных задачах берите проверенную.

## Вопросы с собеседований

**1. Почему КМП линеен?**

<details><summary>Ответ</summary>

Указатель по тексту не возвращается, а откаты образца в сумме не превышают числа продвижений.

</details>

**2. Что хранит префикс-функция?**

<details><summary>Ответ</summary>

Длину наибольшей собственной границы каждого префикса.

</details>

**3. Худший случай Рабина — Карпа?**

<details><summary>Ответ</summary>

`O(n·m)` при постоянных коллизиях.

</details>

**4. Когда нужен бор?**

<details><summary>Ответ</summary>

Префиксные запросы, автодополнение, наибольший совпадающий префикс.

</details>

**5. Чем Ахо — Корасик лучше k запусков КМП?**

<details><summary>Ответ</summary>

Один проход по тексту независимо от числа образцов.

</details>

**6. Как найти период строки?**

<details><summary>Ответ</summary>

`n − pi[n−1]`, если оно делит `n`.

</details>

**7. Зачем нормализация Unicode?**

<details><summary>Ответ</summary>

Один символ может кодироваться разными последовательностями.

</details>

**8. Что такое катастрофический backtracking?**

<details><summary>Ответ</summary>

Экспоненциальное время некоторых регулярных выражений на неудачном входе.

</details>

**9. Как найти самую длинную повторяющуюся подстроку?**

<details><summary>Ответ</summary>

Наибольший общий префикс соседей в суффиксном массиве.

</details>

**10. Как защитить хеш-поиск от подбора коллизий?**

<details><summary>Ответ</summary>

Случайное основание и большой модуль.

</details>

## Шпаргалка

| Задача | Инструмент |
|---|---|
| одна подстрока | `in`, `find` |
| поток | КМП |
| много образцов | Ахо — Корасик |
| префиксы | бор |
| много запросов к тексту | суффиксный массив |
| шаблон | `re` |

## Связанные материалы

- [Конечные автоматы](../../../theory-of-computation/overview.ru.md)
- [Лексический анализ](../../../compilers/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Python: unicodedata.normalize](https://docs.python.org/3/library/unicodedata.html#unicodedata.normalize)
- [Python: str.casefold](https://docs.python.org/3/library/stdtypes.html#str.casefold)
- [cp-algorithms: Suffix Array](https://cp-algorithms.com/string/suffix-array.html)
- [cp-algorithms: Z-function](https://cp-algorithms.com/string/z-function.html)
