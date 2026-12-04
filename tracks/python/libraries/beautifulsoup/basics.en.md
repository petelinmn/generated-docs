---
title: "Beautiful Soup: basics"
lang: en
track: python
kind: library
doc: basics
slug: beautifulsoup
part: 2
tags: [beautifulsoup,html-parsing,scraping,css-selectors]
versions: "beautifulsoup4 4.15.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Beautiful Soup: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Python 3.15.2, beautifulsoup4 4.15.0. In all the examples below `soup` is built from this document (the `SETUP` code is shown in the first example and repeated in the others):

```html
<html><body><h1 class="title main">Shop</h1>
<ul id="items">
<li class="item" data-id="1"><a href="/a">Apple</a> <span class="price">1.5</span></li>
<li class="item sale" data-id="2"><a href="/b?x=1&amp;y=2">Banana</a> <span class="price">0.8</span></li>
<li class="item" data-id="3"><a>No link</a></li>
</ul>
<p>Tail <b>bold</b> text</p>
</body></html>
```

## Installation

```console
uv add beautifulsoup4 lxml
```

The package is called `beautifulsoup4`, the import is `from bs4 import BeautifulSoup`. `lxml` is only needed if you choose that parser.

## The first parse

```python
from bs4 import BeautifulSoup

HTML = """<html><body><h1 class="title main">Shop</h1>
<ul id="items">
<li class="item" data-id="1"><a href="/a">Apple</a> <span class="price">1.5</span></li>
<li class="item sale" data-id="2"><a href="/b?x=1&amp;y=2">Banana</a> <span class="price">0.8</span></li>
<li class="item" data-id="3"><a>No link</a></li>
</ul>
<p>Tail <b>bold</b> text</p>
</body></html>"""
soup = BeautifulSoup(HTML, "html.parser")

print(soup.h1.text, soup.h1["class"])
print([li.a.text for li in soup.find_all("li")])
print(soup.find("li", class_="sale")["data-id"])
print(soup.find(attrs={"data-id": "3"}).text)
print(soup.select_one("#items > li:nth-of-type(2) a")["href"])
print([li["data-id"] for li in soup.select("li.item.sale")])
```

```text
Shop ['title', 'main']
['Apple', 'Banana', 'No link']
2
No link
/b?x=1&y=2
['2']
```

- `soup.h1` — the first `h1` tag; `.text` — its text.
- `find_all("li")` — a list of all `li`; `find("li", class_="sale")` — the first with the class (`class_` with an underscore because `class` is a Python keyword).
- `select`/`select_one` accept CSS selectors: `#id`, `.class`, `a[href^='/']`, `li:nth-of-type(2)`.
- The entity `&amp;` in an attribute has already become `&`.

## Finding elements

`find` returns the first matching element or `None`, `find_all` — a list (`ResultSet`), `select` — a list by CSS, `select_one` — the first or `None`. Filters: tag name, `class_`, `id`, any attributes through `attrs={...}`, `string=` for text.

## Text and attributes

```python
from bs4 import BeautifulSoup

HTML = """<html><body><h1 class="title main">Shop</h1>
<ul id="items">
<li class="item" data-id="1"><a href="/a">Apple</a> <span class="price">1.5</span></li>
<li class="item sale" data-id="2"><a href="/b?x=1&amp;y=2">Banana</a> <span class="price">0.8</span></li>
<li class="item" data-id="3"><a>No link</a></li>
</ul>
<p>Tail <b>bold</b> text</p>
</body></html>"""
soup = BeautifulSoup(HTML, "html.parser")

print(repr(soup.ul.get_text()))
print(repr(soup.ul.get_text(" ", strip=True)))
print(list(soup.p.strings))
print(soup.a.get("href"), soup.a.get("missing"), soup.a.get("missing", "default"))
print(soup.h1.attrs)
```

```text
'\nApple 1.5\nBanana 0.8\nNo link\n'
'Apple 1.5 Banana 0.8 No link'
['Tail ', 'bold', ' text']
/a None default
{'class': ['title', 'main']}
```

- `get_text()` joins all the nested text; `get_text(" ", strip=True)` separates fragments with a space and trims the edges.
- `tag["href"]` raises `KeyError` if the attribute is missing; `tag.get("href")` returns `None`.
- `class` is a list of values (`['title', 'main']`), other attributes are strings.

## Missing elements

```python
from bs4 import BeautifulSoup

HTML = """<html><body><h1 class="title main">Shop</h1>
<ul id="items">
<li class="item" data-id="1"><a href="/a">Apple</a> <span class="price">1.5</span></li>
<li class="item sale" data-id="2"><a href="/b?x=1&amp;y=2">Banana</a> <span class="price">0.8</span></li>
<li class="item" data-id="3"><a>No link</a></li>
</ul>
<p>Tail <b>bold</b> text</p>
</body></html>"""
soup = BeautifulSoup(HTML, "html.parser")

print(soup.find("table"), soup.select_one("table"), soup.find_all("table"))
try:
    soup.find("table").text
except AttributeError as e:
    print("AttributeError:", e)

for li in soup.select("li.item"):          # the third item has no price
    price = li.select_one(".price")
    print(li.a.text, price.text if price else "no price")
```

```text
None None []
AttributeError: 'NoneType' object has no attribute 'text'
Apple 1.5
Banana 0.8
No link no price
```

Real pages are uneven: an element is not everywhere. Accessing an attribute of `None` is the most common scraping error; check the result of a search.

## Related materials

- [Advanced theory](advanced.en.md)
- [httpx](../httpx/overview.en.md)

## Sources

- [Beautiful Soup: documentation](https://www.crummy.com/software/BeautifulSoup/bs4/doc/)
- [Beautiful Soup: Quick Start](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#quick-start)
- [Beautiful Soup: Searching the tree](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#searching-the-tree)
