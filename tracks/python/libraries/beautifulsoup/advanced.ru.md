---
title: "Beautiful Soup: продвинутая теория"
lang: ru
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

# Beautiful Soup: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md). Примеры запускались на Python 3.15.2, beautifulsoup4 4.15.0 (в каждом примере `soup` построен из документа в [основах](basics.ru.md)).

## Навигация по дереву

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

`.parent`, `.children`, `.find_next_sibling()`, `.find_parent("ul")` двигаются по дереву. У тега с несколькими детьми `.string` — `None`; единственный строковый узел — `NavigableString` (подкласс `str`).

## Регулярные выражения и CSS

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

Фильтры принимают строку, регулярное выражение, список, функцию и `True` («атрибут есть»). CSS-селекторы покрывают большую часть задач, включая `:has()` и операторы атрибутов `^=`, `$=`, `*=`.

## Изменение дерева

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

Присваивание атрибутов и `.string`, `append`, `new_tag`, `decompose` (удалить с содержимым), `extract` (убрать, но сохранить), `replace_with`. Результат выводится `str(soup)` или `prettify()`:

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

## Парсеры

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

Для некорректной разметки результат зависит от парсера: `html.parser` вкладывает второй `<p>` в первый, `lxml` строит ближе к браузеру и добавляет `html`/`body`. Если важна устойчивость — выберите парсер явно и не меняйте его без проверки; `html5lib` повторяет правила браузера, но медленнее.

## Разбор только нужного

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

`SoupStrainer` (параметр `parse_only`) создаёт дерево только из подходящих тегов — экономит память на больших страницах.

## Ссылки и сущности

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

Относительные ссылки превращают в абсолютные через `urljoin` с адресом страницы; сущности (`&eacute;`, `&amp;`) Beautiful Soup декодирует сам.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [httpx](../httpx/overview.ru.md)
- Рецепт: async-скрейпер

## Источники

- [Beautiful Soup: Navigating the tree](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#navigating-the-tree)
- [Beautiful Soup: Modifying the tree](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#modifying-the-tree)
- [Beautiful Soup: Differences between parsers](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#differences-between-parsers)
- [Beautiful Soup: Parsing only part of a document](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#parsing-only-part-of-a-document)
- [urllib.parse.urljoin](https://docs.python.org/3/library/urllib.parse.html#urllib.parse.urljoin)
