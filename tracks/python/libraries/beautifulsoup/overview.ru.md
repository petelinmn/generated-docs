---
title: "Beautiful Soup"
lang: ru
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

🌐 **Русский** · [English](overview.en.md)

> Beautiful Soup (пакет `beautifulsoup4`) — библиотека разбора HTML и XML: превращает разметку в дерево, по которому удобно искать элементы.

## Коротко

Страница — это текст с тегами, часто неаккуратный. Beautiful Soup разбирает его (любым из парсеров: встроенным `html.parser`, `lxml`, `html5lib`) в дерево объектов `Tag`, и вы ищете элементы по тегу, классу, атрибуту или CSS-селектору, достаёте текст и ссылки. Загрузку страниц библиотека не делает — для неё нужен [httpx](../httpx/overview.ru.md) или `requests`.

## Ключевые идеи

- `BeautifulSoup(html, "html.parser")` — дерево документа.
- Поиск: `find`/`find_all` (по имени, `class_`, атрибутам, регулярным выражениям) и `select`/`select_one` (CSS-селекторы).
- Текст — `.text`/`get_text()`, атрибуты — `tag["href"]` или `tag.get("href")`.
- Отсутствующий элемент даёт `None`; без проверки — `AttributeError`.
- Дерево можно менять: `decompose`, `append`, присваивание атрибутов.
- Ссылки делают абсолютными через `urljoin`.

## Минимальный пример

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

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Достать данные из статического HTML, в том числе кривого | Beautiful Soup |
| Страница строится JavaScript'ом | браузерная автоматизация (Playwright) |
| У сайта есть API | API, а не разбор HTML |
| Максимальная скорость и XPath | `lxml` напрямую |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | разбор HTML, поиск `find`/`find_all`/`select`, текст и атрибуты, отсутствующие элементы |
| [2. Продвинутая теория](advanced.ru.md) | навигация по дереву, регулярные выражения и CSS-селекторы, изменение дерева, парсеры, `SoupStrainer`, ссылки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | запускаемые примеры; решения упражнений — в [упражнениях](exercises.ru.md) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- [httpx](../httpx/overview.ru.md) — загрузка страниц
- Рецепт: async-скрейпер
- [11 · Файлы и ввод-вывод](../../modules/11-files-and-io/overview.ru.md)
