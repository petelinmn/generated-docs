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
updated: 2026-12-24
---

# Beautiful Soup: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Типы и структуры данных](../../modules/02-types-and-data-structures/basics.ru.md), [06 · Исключения](../../modules/06-exceptions-and-context-managers/basics.ru.md) · **Время:** ~1,5 ч

## О чём эта библиотека

Нужные данные не всегда доступны через API: цены на сайте поставщика, список новостей, каталог без выгрузки. Остаётся страница HTML — текст с тегами, написанный для браузера, а не для программы. Регулярными выражениями разбирать HTML ненадёжно: вложенность, незакрытые теги и пробелы ломают шаблон. Beautiful Soup превращает документ в дерево объектов, по которому можно искать элементы так же, как это делают CSS-селекторы в браузере. Страницы чаще всего загружает [httpx](../httpx/overview.ru.md), а Beautiful Soup их разбирает.

К концу материала читатель умеет:

- построить дерево документа и найти элементы по тегу, классу, атрибуту и CSS-селектору;
- извлечь текст и значения атрибутов;
- обработать отсутствующие элементы, не получая `AttributeError`;
- собрать из страницы список записей с нужными типами.

## Как устроен разбор HTML

Аналогия: оглавление книги. HTML — это текст, но в нём есть вложенная структура: страница содержит список, список — элементы, элемент — ссылку и цену. Beautiful Soup строит это «оглавление» (дерево), и по нему можно спросить: «покажи все элементы списка», «возьми у второго ссылку».

```mermaid
flowchart TD
    A["HTML-текст"] --> B["Парсер: html.parser или lxml"]
    B --> C["Дерево: html → body → ul → li → a, span"]
    C --> D["find / find_all / select"]
    D --> E["Tag: .text, .get('href'), ['class']"]
    E --> F["Данные: словари, числа, строки"]
```

Новые термины:

- **HTML-тег (tag)** — элемент разметки: `<li class="item">…</li>`; у тега есть имя, атрибуты и содержимое.
- **Атрибут** — пара «имя=значение» в теге: `href="/a"`, `data-id="1"`.
- **Парсер** — компонент, превращающий текст HTML в дерево; встроенный `html.parser` не требует установки, `lxml` быстрее.
- **CSS-селектор** — запись, указывающая элементы: `li.item.sale a`, `#items > li`.
- **Скрапинг (web scraping)** — извлечение данных из страниц; перед ним проверяют условия использования сайта и `robots.txt`.

Установка: `pip install beautifulsoup4`. Пакет называется `beautifulsoup4`, а импорт — `from bs4 import BeautifulSoup`. Примеры запускались на Python 3.15.2, beautifulsoup4 4.15.0. Во всех примерах ниже `soup` построен из такого документа (код `SETUP` показан в первом примере и повторяется в остальных):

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

## Сценарий: каталог товаров из страницы

Страница каталога из примеров выше превращается в список записей: идентификатор, название, абсолютная ссылка, цена, признак скидки. У третьего товара нет ссылки и цены — функция не должна падать. Ссылки на странице относительные (`/a`), поэтому их приводят к полным через `urllib.parse.urljoin`.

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

### Разбор

- Селектор `ul#items > li.item` выбирает только элементы нужного списка: прямые потомки с классом `item`. Селектор с привязкой к структуре устойчивее, чем общий `find_all("li")`, который заберёт и элементы меню.
- Для каждого товара элементы ищутся внутри `li` (`li.select_one(...)`), а не по всему документу: иначе все товары получили бы цену первого.
- Отсутствующие элементы обработаны явно: `link.get("href") if link else None`. Для товара 3 получились `url: None` и `price: None`, а скрипт продолжил работу; обращение `link.text` к `None` дало бы `AttributeError`.
- `urljoin(base, "/a")` даёт `https://shop.example.com/a`: ссылка с ведущим `/` отсчитывается от корня сайта, а не от каталога `/catalog/`. Сущность `&amp;` в `href` уже превращена парсером в `&`.
- `"sale" in li.get("class", [])` проверяет класс: атрибут `class` приходит списком значений, поэтому сравнение со строкой `"item sale"` не сработало бы.
- Типы приведены явно (`int`, `float`): из HTML приходят только строки. Среднее считается лишь по товарам с ценой (`1.15`), иначе `None` сломал бы сумму.

## Хрупкость и этика скрапинга

Разбор HTML привязан к разметке чужого сайта, а владелец вправе её менять без предупреждения. Если класс `.price` переименуют, парсер молча начнёт возвращать `None`. Поэтому в парсер закладывают проверки: ожидаемое число записей, обязательные поля, оповещение при резком изменении. Хорошая привычка — хранить пример страницы рядом с тестом ([модуль 12](../../modules/12-testing-pytest/basics.ru.md)): разбор проверяется без сети, а при смене разметки на сайте достаточно обновить образец.

Парсер надёжнее на правильном HTML, но реальные страницы нередко ошибочны. Проверка показала, что `html.parser` для текста `<ul><li>One<li>Two</ul><p>unclosed <b>bold` строит `<ul><li>One<li>Two</li></li></ul><p>unclosed <b>bold</b></p>`: незакрытый второй `li` оказался вложенным в первый. Другие парсеры (`lxml`, `html5lib`) исправляют такие ошибки иначе, поэтому при сомнениях сравните результат на реальной странице.

Наконец, этика и право. Прежде чем собирать данные, нужно прочитать условия использования сайта и файл `robots.txt`, ограничивать частоту запросов, указывать в заголовке `User-Agent` контакт и не собирать персональные данные без основания. Если у сайта есть официальный API, использовать нужно его: он стабильнее и разрешён.

## find или select: что выбрать

Оба подхода находят одни и те же элементы, различие — в удобстве. `find`/`find_all` принимают имя тега и словарь атрибутов, их легко комбинировать с функциями-фильтрами. `select` принимает CSS-селектор, который знаком каждому, кто верстал страницы, и позволяет описать путь одной строкой: `ul#items > li.item a`. Для вложенных структур селектор короче и нагляднее цепочки вызовов `find`. Правило простое: для простого поиска по тегу и классу подходит `find_all`, для всего, что связано со вложенностью и составными условиями, — `select`.

Обратите внимание на различие результатов: `find` и `select_one` возвращают один элемент или `None`, а `find_all` и `select` — список, который может быть пустым. Пустой список безопасен для цикла, а `None` — нет, поэтому код, обрабатывающий единичный результат, всегда проверяет его наличие.

Скорость разбора редко важна на небольших страницах, но на тысячах документов заметна: встроенный `html.parser` медленнее `lxml`, зато не требует установки и ведёт себя предсказуемо. Начинайте с встроенного, переходите на `lxml`, когда измерение ([модуль 18](../../modules/18-performance/basics.ru.md)) покажет, что разбор — узкое место.

## Когда что использовать

| Задача | Инструмент | Почему |
|---|---|---|
| разобрать HTML-страницу, достать несколько полей | Beautiful Soup | простой поиск по дереву |
| у сайта есть API | [httpx](../httpx/overview.ru.md) + JSON | стабильно и разрешено |
| страница строится JavaScript в браузере | браузерная автоматизация (Playwright) | в исходном HTML данных нет |
| большой обход с очередью и повторами | Scrapy или [async-скрапер](../../recipes/async-scraper/overview.ru.md) | параллельность, лимиты |
| разобрать XML и очень большие документы | `lxml` напрямую | скорость и XPath |
| один фрагмент в строке без структуры | регулярное выражение | дерево избыточно |

Сравнение: в C# аналог — HtmlAgilityPack и AngleSharp; в JavaScript — `cheerio` и DOM в браузере. Принцип одинаков: дерево документа и поиск по селекторам.

## Попробуйте сами

1. Разберите `<ul><li>One<li>Two</ul>` через `html.parser`. Сколько элементов `li` окажется на верхнем уровне списка?
2. Для `<p class="a b">x</p>` проверьте, найдутся ли элементы по `class_="a b"`, `class_="b"` и `select("p.a.b")`.
3. Что вернёт `soup.find_all("p", limit=1)` для документа с двумя абзацами?
4. Почему `float(price_tag.text)` для третьего товара из сценария упало бы?

<details>
<summary>Ответы</summary>

1. Один: второй `li` вложен в первый (`<ul><li>One<li>Two</li></li></ul>`), поэтому `ul.find_all("li", recursive=False)` вернёт один элемент, а вложенный будет внутри него.
2. Найдутся во всех трёх случаях: `class_="b"` совпадает с любым из классов элемента, `class_="a b"` — с точной строкой значения, а селектор `p.a.b` — с обоими классами сразу.
3. Список из одного элемента (первый абзац).
4. У третьего товара нет `.price`: `select_one` вернул `None`, а у `None` нет `.text` — `AttributeError`. Поэтому в сценарии стоит проверка `if price_tag`.

</details>

## Итоги

- Beautiful Soup строит из HTML дерево и ищет в нём элементы: `find`, `find_all`, `select`, `select_one`.
- Текст берут через `get_text(strip=True)`, атрибуты — через `.get(...)`; `class` приходит списком.
- Отсутствующие элементы обрабатывают явно: `find` и `select_one` возвращают `None`.
- Относительные ссылки приводят к полным через `urljoin`; типы чисел преобразуют вручную.
- Скрапинг хрупок и ограничен правилами сайта; предпочтительнее официальный API.

**Дальше:** [продвинутый уровень](advanced.ru.md) разбирает парсеры, навигацию по дереву и изменение документа; вместе с [httpx](../httpx/overview.ru.md) получается полноценный сборщик данных.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [httpx](../httpx/overview.ru.md)

## Источники

- [Beautiful Soup: документация](https://www.crummy.com/software/BeautifulSoup/bs4/doc/)
- [Beautiful Soup: Quick Start](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#quick-start)
- [Beautiful Soup: Searching the tree](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#searching-the-tree)
