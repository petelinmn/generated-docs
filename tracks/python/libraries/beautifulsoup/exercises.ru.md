---
title: "Упражнения: Beautiful Soup"
lang: ru
track: python
kind: library
doc: exercises
slug: beautifulsoup
part: 2
tags: [beautifulsoup,html-parsing,scraping,css-selectors]
versions: "beautifulsoup4 4.15.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Упражнения: Beautiful Soup

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Список товаров

**Задача:** из HTML ниже достаньте пары `(название, цена)`; цена отсутствует — `None`.

**Ожидаемый результат:** `[('Apple', 1.5), ('Banana', 0.8), ('No link', None)]`.

<details><summary>Подсказка</summary>

`select("li.item")`, `select_one(".price")`.

</details>

<details><summary>Решение</summary>

```python
from bs4 import BeautifulSoup

HTML = """
<ul>
<li class="item"><a href="/a">Apple</a> <span class="price">1.5</span></li>
<li class="item"><a href="/b">Banana</a> <span class="price">0.8</span></li>
<li class="item"><a>No link</a></li>
</ul>
"""
soup = BeautifulSoup(HTML, "html.parser")
rows = []
for li in soup.select("li.item"):
    price = li.select_one(".price")
    rows.append((li.a.text, float(price.text) if price else None))
print(rows)
```

```text
[('Apple', 1.5), ('Banana', 0.8), ('No link', None)]
```

</details>

## 2. 🟡 Ссылки страницы

**Задача:** соберите абсолютные адреса всех ссылок на сайте `https://example.org/`, пропуская `mailto:`, пустые и повторы, сохраняя порядок.

**Ожидаемый результат:** `['https://example.org/a', 'https://example.org/b?x=1', 'https://other.org/c']`.

<details><summary>Подсказка</summary>

`find_all("a", href=True)`, `urljoin`, `dict.fromkeys` для порядка.

</details>

<details><summary>Решение</summary>

```python
from urllib.parse import urljoin

from bs4 import BeautifulSoup

HTML = """
<a href="/a">A</a> <a href="/a">again</a> <a href="mailto:x@y.z">mail</a>
<a href="">empty</a> <a href="b?x=1">B</a> <a href="https://other.org/c">C</a> <a>no href</a>
"""
soup = BeautifulSoup(HTML, "html.parser")
base = "https://example.org/"
links = [urljoin(base, a["href"]) for a in soup.find_all("a", href=True)
         if a["href"] and not a["href"].startswith("mailto:")]
print(list(dict.fromkeys(links)))
```

```text
['https://example.org/a', 'https://example.org/b?x=1', 'https://other.org/c']
```

</details>

## 3. 🔴 Таблица в словари

**Задача:** из HTML-таблицы с `<th>` в шапке сделайте список словарей `{заголовок: значение}`; числа преобразуйте в `int`, пустые ячейки — в `None`.

**Ожидаемый результат:** `[{'name': 'ann', 'age': 30}, {'name': 'bob', 'age': None}]`.

<details><summary>Подсказка</summary>

`zip(headers, cells)`; `get_text(strip=True)`.

</details>

<details><summary>Решение</summary>

```python
from bs4 import BeautifulSoup

HTML = """
<table>
<tr><th>name</th><th>age</th></tr>
<tr><td>ann</td><td>30</td></tr>
<tr><td>bob</td><td></td></tr>
</table>
"""


def convert(text: str):
    if not text:
        return None
    return int(text) if text.isdigit() else text


soup = BeautifulSoup(HTML, "html.parser")
headers = [th.get_text(strip=True) for th in soup.select("tr th")]
records = []
for row in soup.select("tr")[1:]:
    cells = [convert(td.get_text(strip=True)) for td in row.find_all("td")]
    records.append(dict(zip(headers, cells)))
print(records)
```

```text
[{'name': 'ann', 'age': 30}, {'name': 'bob', 'age': None}]
```

</details>
