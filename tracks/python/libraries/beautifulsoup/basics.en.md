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
updated: 2026-12-24
---

# Beautiful Soup: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Types and data structures](../../modules/02-types-and-data-structures/basics.en.md), [06 · Exceptions](../../modules/06-exceptions-and-context-managers/basics.en.md) · **Time:** ~1.5 h

## What this library is about

The needed data is not always available through an API: prices on a supplier's site, a list of news, a catalogue with no export. What is left is an HTML page — text with tags written for a browser, not for a program. Parsing HTML with regular expressions is unreliable: nesting, unclosed tags and whitespace break the pattern. Beautiful Soup turns a document into a tree of objects in which elements can be searched the same way CSS selectors do in a browser. Pages are most often downloaded by [httpx](../httpx/overview.en.md), and Beautiful Soup parses them.

By the end the reader can:

- build a document tree and find elements by tag, class, attribute and CSS selector;
- extract text and attribute values;
- handle missing elements without getting `AttributeError`;
- assemble a list of records with the needed types from a page.

## How HTML parsing works

An analogy: a book's table of contents. HTML is text, but it has a nested structure: a page contains a list, a list contains items, an item a link and a price. Beautiful Soup builds this "table of contents" (a tree), and one can ask it: "show all list items", "take the link of the second".

```mermaid
flowchart TD
    A["HTML text"] --> B["Parser: html.parser or lxml"]
    B --> C["Tree: html → body → ul → li → a, span"]
    C --> D["find / find_all / select"]
    D --> E["Tag: .text, .get('href'), ['class']"]
    E --> F["Data: dicts, numbers, strings"]
```

New terms:

- **HTML tag** — a markup element: `<li class="item">…</li>`; a tag has a name, attributes and content.
- **Attribute** — a "name=value" pair in a tag: `href="/a"`, `data-id="1"`.
- **Parser** — a component that turns HTML text into a tree; the built-in `html.parser` needs no installation, `lxml` is faster.
- **CSS selector** — a notation that points to elements: `li.item.sale a`, `#items > li`.
- **Web scraping** — extracting data from pages; before it the site's terms of use and `robots.txt` are checked.

Installation: `pip install beautifulsoup4`. The package is called `beautifulsoup4`, the import is `from bs4 import BeautifulSoup`. The examples were run on Python 3.15.2, beautifulsoup4 4.15.0. In all the examples below `soup` is built from this document (the `SETUP` code is shown in the first example and repeated in the others):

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

## A scenario: a product catalogue from a page

The catalogue page from the examples above is turned into a list of records: an identifier, a name, an absolute link, a price, a sale flag. The third product has no link and no price — the function must not fail. Links on the page are relative (`/a`), so they are made full through `urllib.parse.urljoin`.

```python
from urllib.parse import urljoin

from bs4 import BeautifulSoup

HTML = """<html><body><h1 class="title main">Shop</h1>
<ul id="items">
<li class="item" data-id="1"><a href="/a">Apple</a> <span class="price">1.5</span></li>
<li class="item sale" data-id="2"><a href="/b?x=1&amp;y=2">Banana</a> <span class="price">0.8</span></li>
<li class="item" data-id="3"><a>No link</a></li>
</ul>
<p>Tail <b>bold</b> text</p>
</body></html>"""
BASE = "https://shop.example.com/catalog/"


def parse_catalog(html: str, base: str) -> list[dict]:
    soup = BeautifulSoup(html, "html.parser")
    products = []
    for li in soup.select("ul#items > li.item"):
        link = li.select_one("a")
        price_tag = li.select_one(".price")
        href = link.get("href") if link else None
        products.append({
            "id": int(li["data-id"]),
            "name": link.get_text(strip=True) if link else None,
            "url": urljoin(base, href) if href else None,
            "price": float(price_tag.get_text()) if price_tag else None,
            "on_sale": "sale" in li.get("class", []),
        })
    return products


products = parse_catalog(HTML, BASE)
for p in products:
    print(p)

priced = [p for p in products if p["price"] is not None]
print("average price:", round(sum(p["price"] for p in priced) / len(priced), 2))
print("without url:", [p["name"] for p in products if p["url"] is None])
```

```text
{'id': 1, 'name': 'Apple', 'url': 'https://shop.example.com/a', 'price': 1.5, 'on_sale': False}
{'id': 2, 'name': 'Banana', 'url': 'https://shop.example.com/b?x=1&y=2', 'price': 0.8, 'on_sale': True}
{'id': 3, 'name': 'No link', 'url': None, 'price': None, 'on_sale': False}
average price: 1.15
without url: ['No link']
```

### Walkthrough

- The selector `ul#items > li.item` picks only the elements of the needed list: direct children with the class `item`. A selector tied to structure is more stable than a general `find_all("li")`, which would also take menu items.
- For each product elements are searched inside `li` (`li.select_one(...)`), not in the whole document: otherwise all products would get the first one's price.
- Missing elements are handled explicitly: `link.get("href") if link else None`. For product 3 `url: None` and `price: None` came out and the script went on; accessing `link.text` on `None` would give `AttributeError`.
- `urljoin(base, "/a")` gives `https://shop.example.com/a`: a link with a leading `/` is counted from the site root, not from the `/catalog/` directory. The `&amp;` entity in `href` is already turned by the parser into `&`.
- `"sale" in li.get("class", [])` checks a class: the `class` attribute arrives as a list of values, so comparison with the string `"item sale"` would not work.
- Types are converted explicitly (`int`, `float`): only strings come from HTML. The average is computed only over products with a price (`1.15`), otherwise `None` would break the sum.

## Fragility and the ethics of scraping

HTML parsing is tied to another site's markup, and the owner may change it without warning. If the class `.price` is renamed, the parser will silently start returning `None`. So checks are built into the parser: the expected number of records, required fields, an alert on a sharp change. A good habit is to keep a sample page next to the test ([module 12](../../modules/12-testing-pytest/basics.en.md)): parsing is tested without a network, and when the site's markup changes it is enough to update the sample.

A parser is more reliable on correct HTML, but real pages are often faulty. A check showed that `html.parser` builds `<ul><li>One<li>Two</li></li></ul><p>unclosed <b>bold</b></p>` for the text `<ul><li>One<li>Two</ul><p>unclosed <b>bold`: the unclosed second `li` ended up nested in the first. Other parsers (`lxml`, `html5lib`) repair such errors differently, so when in doubt compare the result on a real page.

Finally, ethics and law. Before collecting data one must read the site's terms of use and its `robots.txt`, limit the request rate, give a contact in the `User-Agent` header and not collect personal data without grounds. If a site has an official API, it should be used: it is more stable and permitted.

## find or select: which to choose

Both approaches find the same elements, the difference is convenience. `find`/`find_all` accept a tag name and a dictionary of attributes, and they combine easily with filter functions. `select` accepts a CSS selector, familiar to anyone who has laid out pages, and lets you describe a path in one line: `ul#items > li.item a`. For nested structures a selector is shorter and clearer than a chain of `find` calls. The rule is simple: for a simple search by tag and class `find_all` fits, for everything connected with nesting and compound conditions — `select`.

Note the difference in results: `find` and `select_one` return one element or `None`, while `find_all` and `select` return a list that may be empty. An empty list is safe for a loop, while `None` is not, so code that handles a single result always checks that it is present.

Parsing speed rarely matters on small pages but is noticeable on thousands of documents: the built-in `html.parser` is slower than `lxml`, but needs no installation and behaves predictably. Start with the built-in one, move to `lxml` when a measurement ([module 18](../../modules/18-performance/basics.en.md)) shows that parsing is the bottleneck.

## When to use what

| Task | Tool | Why |
|---|---|---|
| parse an HTML page, extract a few fields | Beautiful Soup | simple tree search |
| the site has an API | [httpx](../httpx/overview.en.md) + JSON | stable and permitted |
| the page is built by JavaScript in a browser | browser automation (Playwright) | the source HTML has no data |
| a large crawl with a queue and retries | Scrapy or [an async scraper](../../recipes/async-scraper/overview.en.md) | parallelism, limits |
| parse XML and very large documents | `lxml` directly | speed and XPath |
| one fragment in a string without structure | a regular expression | a tree is excessive |

Comparison: in C# the analogues are HtmlAgilityPack and AngleSharp; in JavaScript — `cheerio` and the DOM in a browser. The principle is the same: a document tree and search by selectors.

## Try it yourself

1. Parse `<ul><li>One<li>Two</ul>` through `html.parser`. How many `li` elements are at the top level of the list?
2. For `<p class="a b">x</p>` check whether elements are found by `class_="a b"`, `class_="b"` and `select("p.a.b")`.
3. What does `soup.find_all("p", limit=1)` return for a document with two paragraphs?
4. Why would `float(price_tag.text)` fail for the third product of the scenario?

<details>
<summary>Answers</summary>

1. One: the second `li` is nested in the first (`<ul><li>One<li>Two</li></li></ul>`), so `ul.find_all("li", recursive=False)` returns one element and the nested one will be inside it.
2. They are found in all three cases: `class_="b"` matches any one of the element's classes, `class_="a b"` the exact value string, and the selector `p.a.b` both classes at once.
3. A list of one element (the first paragraph).
4. The third product has no `.price`: `select_one` returned `None`, and `None` has no `.text` — `AttributeError`. That is why the scenario has the check `if price_tag`.

</details>

## Summary

- Beautiful Soup builds a tree from HTML and searches it for elements: `find`, `find_all`, `select`, `select_one`.
- Text is taken through `get_text(strip=True)`, attributes through `.get(...)`; `class` arrives as a list.
- Missing elements are handled explicitly: `find` and `select_one` return `None`.
- Relative links are made full through `urljoin`; numeric types are converted by hand.
- Scraping is fragile and bound by a site's rules; an official API is preferable.

**Next:** the [advanced level](advanced.en.md) covers parsers, tree navigation and modifying a document; together with [httpx](../httpx/overview.en.md) it makes a full data collector.

## Related materials

- [Advanced theory](advanced.en.md)
- [httpx](../httpx/overview.en.md)

## Sources

- [Beautiful Soup: documentation](https://www.crummy.com/software/BeautifulSoup/bs4/doc/)
- [Beautiful Soup: Quick Start](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#quick-start)
- [Beautiful Soup: Searching the tree](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#searching-the-tree)
