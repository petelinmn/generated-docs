---
title: "Beautiful Soup: базовая теория"
lang: ru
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

# Beautiful Soup: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Python 3.15.2, beautifulsoup4 4.15.0. Во всех примерах ниже `soup` построен из такого документа (код `SETUP` показан в первом примере и повторяется в остальных):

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

## Установка

```console
uv add beautifulsoup4 lxml
```

Пакет называется `beautifulsoup4`, импорт — `from bs4 import BeautifulSoup`. `lxml` нужен только если вы выбираете этот парсер.

## Первый разбор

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

- `soup.h1` — первый тег `h1`; `.text` — его текст.
- `find_all("li")` — список всех `li`; `find("li", class_="sale")` — первый с классом (`class_` с подчёркиванием, потому что `class` — ключевое слово Python).
- `select`/`select_one` принимают CSS-селекторы: `#id`, `.class`, `a[href^='/']`, `li:nth-of-type(2)`.
- Сущность `&amp;` в атрибуте уже превращена в `&`.

## Поиск элементов

`find` возвращает первый подходящий элемент или `None`, `find_all` — список (`ResultSet`), `select` — список по CSS, `select_one` — первый или `None`. Фильтры: имя тега, `class_`, `id`, любые атрибуты через `attrs={...}`, `string=` для текста.

## Текст и атрибуты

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

- `get_text()` склеивает весь вложенный текст; `get_text(" ", strip=True)` разделяет фрагменты пробелом и обрезает края.
- `tag["href"]` бросает `KeyError`, если атрибута нет; `tag.get("href")` возвращает `None`.
- `class` — список значений (`['title', 'main']`), остальные атрибуты — строки.

## Отсутствующие элементы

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

Реальные страницы неоднородны: элемент есть не везде. Обращение к атрибуту у `None` — самая частая ошибка скрейпинга; проверяйте результат поиска.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [httpx](../httpx/overview.ru.md)

## Источники

- [Beautiful Soup: документация](https://www.crummy.com/software/BeautifulSoup/bs4/doc/)
- [Beautiful Soup: Quick Start](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#quick-start)
- [Beautiful Soup: Searching the tree](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#searching-the-tree)
