---
title: "Beautiful Soup"
lang: en
track: python
kind: library
doc: overview
slug: beautifulsoup
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [beautifulsoup,html-parsing,scraping,css-selectors]
versions: "beautifulsoup4 4.15.0, Python 3.15"
status: draft
updated: 2026-12-11
---

# Beautiful Soup

🌐 [Русский](overview.ru.md) · **English**

> Beautiful Soup (the `beautifulsoup4` package) is a library for parsing HTML and XML: it turns markup into a tree that is convenient to search.

## In short

A page is text with tags, often sloppy. Beautiful Soup parses it (with any of the parsers: the built-in `html.parser`, `lxml`, `html5lib`) into a tree of `Tag` objects, and you search for elements by tag, class, attribute or CSS selector and take out text and links. The library does not fetch pages — for that you need [httpx](../httpx/overview.en.md) or `requests`.

## Key ideas

- `BeautifulSoup(html, "html.parser")` — the document tree.
- Search: `find`/`find_all` (by name, `class_`, attributes, regular expressions) and `select`/`select_one` (CSS selectors).
- Text — `.text`/`get_text()`, attributes — `tag["href"]` or `tag.get("href")`.
- A missing element gives `None`; without a check — `AttributeError`.
- The tree can be changed: `decompose`, `append`, attribute assignment.
- Links are made absolute with `urljoin`.

## Minimal example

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

## When to use and when not

| Task | Choice |
|---|---|
| Extract data from static HTML, including broken HTML | Beautiful Soup |
| The page is built by JavaScript | browser automation (Playwright) |
| The site has an API | the API, not HTML parsing |
| Maximum speed and XPath | `lxml` directly |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | parsing HTML, searching with `find`/`find_all`/`select`, text and attributes, missing elements |
| [2. Advanced theory](advanced.en.md) | tree navigation, regular expressions and CSS selectors, modifying the tree, parsers, `SoupStrainer`, links |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | runnable examples; exercise solutions are in the [exercises](exercises.en.md) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- [httpx](../httpx/overview.en.md) — fetching pages
- Recipe: an async scraper
- [11 · Files and I/O](../../modules/11-files-and-io/overview.en.md)
