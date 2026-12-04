---
title: "Beautiful Soup: advanced"
lang: en
track: python
kind: library
doc: advanced
slug: beautifulsoup
part: 2
tags: [beautifulsoup,html-parsing,scraping,css-selectors]
versions: "beautifulsoup4 4.15.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Beautiful Soup: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The examples were run on Python 3.15.2, beautifulsoup4 4.15.0 (in each example `soup` is built from the document in the [basics](basics.en.md)).

## Tree navigation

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

link = soup.a
print(link.parent.name, link.find_next_sibling().name, link.find_parent("ul")["id"])
print([child.name for child in soup.ul.children if child.name])
print(type(soup.a.string).__name__, soup.ul.string)
```

```text
li span items
['li', 'li', 'li']
NavigableString None
```

`.parent`, `.children`, `.find_next_sibling()`, `.find_parent("ul")` move along the tree. For a tag with several children `.string` is `None`; a single string node is a `NavigableString` (a subclass of `str`).

## Regular expressions and CSS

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

import re

print([a.text for a in soup.find_all("a", href=re.compile("^/"))])
print(soup.find("a", string="Banana")["href"])
print([a.text for a in soup.find_all("a", href=True)])
print(soup.select("li:has(span)")[0].a.text, soup.select("a[href^='/']")[0].text)
```

```text
['Apple', 'Banana']
/b?x=1&y=2
['Apple', 'Banana']
Apple Apple
```

Filters accept a string, a regular expression, a list, a function and `True` ("the attribute exists"). CSS selectors cover most tasks, including `:has()` and the attribute operators `^=`, `$=`, `*=`.

## Modifying the tree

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

soup.h1["class"] = ["big"]
soup.p.b.string = "BOLD"
soup.p.append(soup.new_tag("i"))
print(soup.h1)
print(soup.p)
soup.find("li").decompose()
print(len(soup.find_all("li")), "items left")
```

```text
<h1 class="big">Shop</h1>
<p>Tail <b>BOLD</b> text<i></i></p>
2 items left
```

Assignment of attributes and `.string`, `append`, `new_tag`, `decompose` (remove with content), `extract` (take out but keep), `replace_with`. The result is output with `str(soup)` or `prettify()`:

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

snippet = BeautifulSoup("<ul><li>a</li><li>b</li></ul>", "html.parser")
print(snippet.prettify())
```

```text
<ul>
 <li>
  a
 </li>
 <li>
  b
 </li>
</ul>
```

## Parsers

```python
from bs4 import BeautifulSoup

broken = "<p>One<p>Two<b>x"
print(BeautifulSoup(broken, "html.parser"))
print(BeautifulSoup(broken, "lxml"))
```

```text
<p>One<p>Two<b>x</b></p></p>
<html><body><p>One</p><p>Two<b>x</b></p></body></html>
```

For invalid markup the result depends on the parser: `html.parser` nests the second `<p>` in the first, `lxml` builds something closer to a browser and adds `html`/`body`. If stability matters — choose the parser explicitly and do not change it without checking; `html5lib` repeats the browser's rules but is slower.

## Parsing only what you need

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

from bs4 import SoupStrainer

only_links = BeautifulSoup(HTML, "html.parser", parse_only=SoupStrainer("a"))
print(only_links)
```

```text
<a href="/a">Apple</a><a href="/b?x=1&amp;y=2">Banana</a><a>No link</a>
```

`SoupStrainer` (the `parse_only` parameter) builds the tree only from matching tags — it saves memory on big pages.

## Links and entities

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

from urllib.parse import urljoin

base = "https://example.org/shop/"
print([urljoin(base, a["href"]) for a in soup.find_all("a", href=True)])
print(str(BeautifulSoup("<p>caf&eacute; &amp; co</p>", "html.parser").p.string))
```

```text
['https://example.org/a', 'https://example.org/b?x=1&y=2']
café & co
```

Relative links are made absolute through `urljoin` with the page address; entities (`&eacute;`, `&amp;`) are decoded by Beautiful Soup itself.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [httpx](../httpx/overview.en.md)
- Recipe: an async scraper

## Sources

- [Beautiful Soup: Navigating the tree](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#navigating-the-tree)
- [Beautiful Soup: Modifying the tree](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#modifying-the-tree)
- [Beautiful Soup: Differences between parsers](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#differences-between-parsers)
- [Beautiful Soup: Parsing only part of a document](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#parsing-only-part-of-a-document)
- [urllib.parse.urljoin](https://docs.python.org/3/library/urllib.parse.html#urllib.parse.urljoin)
