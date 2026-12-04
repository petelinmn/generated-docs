---
title: "Beautiful Soup: экспертная теория"
lang: ru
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

# Beautiful Soup: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2, beautifulsoup4 4.15.0.

## Справочник

| Что | Как |
|---|---|
| Первый элемент / все | `find(...)` / `find_all(...)` (`limit=`, `recursive=False`) |
| CSS | `select(css)`, `select_one(css)` |
| Фильтры | имя, `class_`, `id`, `attrs={}`, `string=`, регулярное выражение, список, функция, `True` |
| Текст | `.text`, `.string`, `get_text(sep, strip=True)`, `.strings`, `.stripped_strings` |
| Атрибуты | `tag["x"]`, `tag.get("x")`, `tag.attrs`, `tag.has_attr("x")` |
| Вверх | `.parent`, `.parents`, `find_parent(s)` |
| Вниз | `.contents`, `.children`, `.descendants` |
| В стороны | `.next_sibling(s)`, `.previous_sibling(s)`, `find_next_sibling(s)` |
| Вперёд/назад по документу | `.next_element(s)`, `find_next(...)`, `find_all_next(...)` |
| Изменение | `append`, `insert`, `extract`, `decompose`, `replace_with`, `wrap`, `unwrap`, `new_tag` |
| Вывод | `str(tag)`, `prettify()`, `decode(formatter=...)` |

| Парсер | Строка | Особенности |
|---|---|---|
| встроенный | `"html.parser"` | без зависимостей, средняя скорость |
| lxml | `"lxml"` | быстрый, лояльный к ошибкам |
| lxml XML | `"xml"` | единственный XML-парсер |
| html5lib | `"html5lib"` | правила HTML5 как в браузере, медленный |

## Внутреннее устройство

Beautiful Soup не разбирает текст сам: парсер (`html.parser`, `lxml`, `html5lib`) генерирует события «начался тег / текст / закончился тег», а Beautiful Soup строит из них дерево `Tag` и `NavigableString`. Поэтому тип парсера определяет форму дерева для некорректной разметки. `find_all` обходит потомков и применяет фильтры; `select` использует библиотеку `soupsieve` для CSS-селекторов. Для документов в другой кодировке есть `UnicodeDammit` — определение кодировки по байтам.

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

## Подвохи

- **`None` вместо элемента.** `soup.find("table").text` падает, если таблицы нет; проверяйте или используйте `select_one` с условием.
- **`class` — список.** Сравнение `tag["class"] == "item"` ложно; используйте `class_="item"` или `"item" in tag["class"]`.
- **Разные парсеры — разные деревья** для некорректного HTML; результат тестов может отличаться от продакшена.
- **`find_all("li")` ищет на любой глубине**; для прямых детей — `recursive=False` или `select("ul > li")`.
- **`.string` — `None`** у тега с несколькими дочерними узлами; для текста используйте `get_text()`.
- **`decompose()` делает объект непригодным**: обращаться к удалённому тегу нельзя.
- **JavaScript.** Загруженный `httpx`'ом HTML — это то, что отдал сервер, а не то, что видит браузер после выполнения скриптов.
- **Вежливость и право.** Соблюдайте `robots.txt`, условия сайта, ограничивайте частоту запросов.

## Компромиссы и альтернативы

- **`lxml` напрямую** (XPath): быстрее, строже, но менее лояльный API.
- **`selectolax`, `parsel`**: быстрые парсеры с CSS/XPath; `parsel` — из Scrapy.
- **Playwright/Selenium**: когда содержимое строит JavaScript.
- **Scrapy**: фреймворк для обхода сайтов целиком.
- **Beautiful Soup**: самый удобный API для небольших задач и кривого HTML.

## Вопросы с собеседований

<details><summary>1. Что такое Beautiful Soup?</summary>

Библиотека разбора HTML/XML: превращает разметку (в том числе кривую) в дерево объектов, по которому можно искать и из которого достают текст и атрибуты. Загрузкой страниц не занимается.

→ [basics](basics.ru.md#первый-разбор)

</details>

<details><summary>2. Чем `find` отличается от `find_all` и `select`?</summary>

`find` — первый подходящий элемент или `None`; `find_all` — список (`ResultSet`); `select`/`select_one` — то же по CSS-селектору.

→ [basics](basics.ru.md#поиск-элементов)

</details>

<details><summary>3. Что вернёт `soup.find("table")`, если таблицы нет?</summary>

`None`; обращение к `.text` даст `AttributeError`. Проверяйте результат перед использованием.

→ [basics](basics.ru.md#отсутствующие-элементы)

</details>

<details><summary>4. Как получить значение атрибута без `KeyError`?</summary>

`tag.get("href")` (или `get("href", default)`); `tag["href"]` бросит `KeyError`.

→ [basics](basics.ru.md#текст-и-атрибуты)

</details>

<details><summary>5. Почему `class` — список?</summary>

У HTML `class` — набор значений, разделённых пробелами; Beautiful Soup отдаёт их списком (`['title', 'main']`).

→ [basics](basics.ru.md#текст-и-атрибуты)

</details>

<details><summary>6. Чем различаются парсеры?</summary>

`html.parser` — встроенный, без зависимостей; `lxml` — быстрее и «исправляет» кривую разметку иначе; `html5lib` — как браузер, но медленнее. Результат для некорректного HTML может отличаться.

→ [advanced](advanced.ru.md#парсеры)

</details>

<details><summary>7. Что делает `get_text(" ", strip=True)`?</summary>

Склеивает весь текст внутри тега, разделяя фрагменты пробелом и обрезая пробелы по краям.

→ [basics](basics.ru.md#текст-и-атрибуты)

</details>

<details><summary>8. Как ускорить разбор большой страницы?</summary>

`SoupStrainer`/`parse_only` — разобрать только нужные теги; парсер `lxml`.

→ [advanced](advanced.ru.md#разбор-только-нужного)

</details>

<details><summary>9. Как превратить относительную ссылку в абсолютную?</summary>

`urllib.parse.urljoin(base_url, href)`.

→ [advanced](advanced.ru.md#ссылки-и-сущности)

</details>

<details><summary>10. Когда Beautiful Soup не подходит?</summary>

Страница строится JavaScript'ом (нужен браузер), нужны гарантированно быстрый разбор огромных объёмов или XPath (`lxml` напрямую), либо у сайта есть API.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [httpx](../httpx/overview.ru.md)

## Источники

- [Beautiful Soup: документация](https://www.crummy.com/software/BeautifulSoup/bs4/doc/)
- [Beautiful Soup: Searching the tree](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#searching-the-tree)
- [Soup Sieve: CSS-селекторы](https://facelessuser.github.io/soupsieve/selectors/)
- [Beautiful Soup: Encodings](https://www.crummy.com/software/BeautifulSoup/bs4/doc/#encodings)
