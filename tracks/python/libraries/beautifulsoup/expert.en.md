---
title: "Beautiful Soup: expert"
lang: en
track: python
kind: library
doc: expert
slug: beautifulsoup
part: 2
tags: [beautifulsoup,html-parsing,scraping,css-selectors]
versions: "beautifulsoup4 4.15.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Beautiful Soup: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2, beautifulsoup4 4.15.0.

## Reference

| What | How |
|---|---|
| The first element / all | `find(...)` / `find_all(...)` (`limit=`, `recursive=False`) |
| CSS | `select(css)`, `select_one(css)` |
| Filters | name, `class_`, `id`, `attrs={}`, `string=`, a regular expression, a list, a function, `True` |
| Text | `.text`, `.string`, `get_text(sep, strip=True)`, `.strings`, `.stripped_strings` |
| Attributes | `tag["x"]`, `tag.get("x")`, `tag.attrs`, `tag.has_attr("x")` |
| Up | `.parent`, `.parents`, `find_parent(s)` |
| Down | `.contents`, `.children`, `.descendants` |
| Sideways | `.next_sibling(s)`, `.previous_sibling(s)`, `find_next_sibling(s)` |
| Forward/back through the document | `.next_element(s)`, `find_next(...)`, `find_all_next(...)` |
| Modification | `append`, `insert`, `extract`, `decompose`, `replace_with`, `wrap`, `unwrap`, `new_tag` |
| Output | `str(tag)`, `prettify()`, `decode(formatter=...)` |

| Parser | String | Notes |
|---|---|---|
| built-in | `"html.parser"` | no dependencies, average speed |
| lxml | `"lxml"` | fast, lenient to errors |
| lxml XML | `"xml"` | the only XML parser |
| html5lib | `"html5lib"` | HTML5 rules as in a browser, slow |

## Internals

Beautiful Soup does not parse text itself: a parser (`html.parser`, `lxml`, `html5lib`) generates events "a tag started / text / a tag ended", and Beautiful Soup builds a tree of `Tag` and `NavigableString` from them. That is why the parser type determines the shape of the tree for invalid markup. `find_all` walks the descendants and applies the filters; `select` uses the `soupsieve` library for CSS selectors. For documents in another encoding there is `UnicodeDammit` — encoding detection from bytes.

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

## Gotchas

- **`None` instead of an element.** `soup.find("table").text` fails if there is no table; check, or use `select_one` with a condition.
- **`class` is a list.** The comparison `tag["class"] == "item"` is false; use `class_="item"` or `"item" in tag["class"]`.
- **Different parsers — different trees** for invalid HTML; the test results may differ from production.
- **`find_all("li")` searches at any depth**; for direct children use `recursive=False` or `select("ul > li")`.
- **`.string` is `None`** for a tag with several child nodes; for text use `get_text()`.
- **`decompose()` makes the object unusable**: you cannot access a removed tag.
- **JavaScript.** The HTML fetched with `httpx` is what the server returned, not what the browser sees after running scripts.
- **Politeness and law.** Respect `robots.txt` and the site's terms, limit the request rate.

## Trade-offs and alternatives

- **`lxml` directly** (XPath): faster, stricter, but a less lenient API.
- **`selectolax`, `parsel`**: fast parsers with CSS/XPath; `parsel` is from Scrapy.
- **Playwright/Selenium**: when JavaScript builds the content.
- **Scrapy**: a framework for crawling whole sites.
- **Beautiful Soup**: the most convenient API for small tasks and broken HTML.

## Interview questions

<details><summary>1. What is Beautiful Soup?</summary>

A library for parsing HTML/XML: it turns markup (including broken markup) into a tree of objects you can search and take text and attributes from. It does not fetch pages.

→ [basics](basics.en.md#the-first-parse)

</details>

<details><summary>2. How do `find`, `find_all` and `select` differ?</summary>

`find` — the first matching element or `None`; `find_all` — a list (`ResultSet`); `select`/`select_one` — the same by a CSS selector.

→ [basics](basics.en.md#finding-elements)

</details>

<details><summary>3. What does `soup.find("table")` return if there is no table?</summary>

`None`; accessing `.text` raises `AttributeError`. Check the result before using it.

→ [basics](basics.en.md#missing-elements)

</details>

<details><summary>4. How do you get an attribute value without `KeyError`?</summary>

`tag.get("href")` (or `get("href", default)`); `tag["href"]` raises `KeyError`.

→ [basics](basics.en.md#text-and-attributes)

</details>

<details><summary>5. Why is `class` a list?</summary>

In HTML `class` is a set of space-separated values; Beautiful Soup gives them as a list (`['title', 'main']`).

→ [basics](basics.en.md#text-and-attributes)

</details>

<details><summary>6. How do parsers differ?</summary>

`html.parser` is built in, no dependencies; `lxml` is faster and "repairs" broken markup differently; `html5lib` works like a browser but is slower. The result for invalid HTML may differ.

→ [advanced](advanced.en.md#parsers)

</details>

<details><summary>7. What does `get_text(" ", strip=True)` do?</summary>

Joins all the text inside the tag, separating fragments with a space and trimming whitespace at the edges.

→ [basics](basics.en.md#text-and-attributes)

</details>

<details><summary>8. How do you speed up parsing a big page?</summary>

`SoupStrainer`/`parse_only` — parse only the needed tags; the `lxml` parser.

→ [advanced](advanced.en.md#parsing-only-what-you-need)

</details>

<details><summary>9. How do you turn a relative link into an absolute one?</summary>

`urllib.parse.urljoin(base_url, href)`.

→ [advanced](advanced.en.md#links-and-entities)

</details>

<details><summary>10. When is Beautiful Soup not suitable?</summary>

The page is built by JavaScript (a browser is needed), guaranteed fast parsing of huge volumes or XPath is needed (`lxml` directly), or the site has an API.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [httpx](../httpx/overview.en.md)

## Sources

- [Beautiful Soup: documentation](https://www.crummy.com/software/BeautifulSoup/bs4/doc/)
- [Beautiful Soup: Searching the tree](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#searching-the-tree)
- [Soup Sieve: CSS selectors](https://facelessuser.github.io/soupsieve/selectors/)
- [Beautiful Soup: Encodings](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#encodings)
