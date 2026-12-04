---
title: "Квиз: Beautiful Soup"
lang: ru
track: python
kind: library
doc: quiz
slug: beautifulsoup
part: 2
tags: [beautifulsoup,html-parsing,scraping,css-selectors]
versions: "beautifulsoup4 4.15.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Квиз: Beautiful Soup

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как называется пакет в PyPI и откуда импортировать?

- A) `soup`, `import soup`
- B) `beautifulsoup4`, `from bs4 import BeautifulSoup`
- C) `bs`, `import bs`
- D) `beautifulsoup`, `import beautifulsoup`

<details><summary>Ответ</summary>

**B.** Имя пакета и модуля различаются.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что вернёт `soup.find("table")`, если таблицы нет?

- A) `KeyError`
- B) Пустой `Tag`
- C) `None`
- D) Пустой список

<details><summary>Ответ</summary>

**C.** Пустой список вернёт `find_all`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как получить атрибут `href` и не получить ошибку, если его нет?

- A) `tag["href"]`
- B) `tag.href!`
- C) `tag.attrs.href`
- D) `tag.get("href")`

<details><summary>Ответ</summary>

**D.** `tag["href"]` бросает `KeyError`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что даёт `find_all("li")`?

- A) Список всех `li`
- B) Первый `li`
- C) Текст `li`
- D) Число `li`

<details><summary>Ответ</summary>

**A.** Первый — `find`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Чем `select_one("a.link")` отличается от `find("a", class_="link")`?

- A) Медленнее в 100 раз
- B) Принимает CSS-селектор; результат для этого случая тот же
- C) Возвращает список
- D) Ищет только по тексту

<details><summary>Ответ</summary>

**B.** Селекторы выразительнее.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как превратить `/b` в абсолютный адрес?

- A) `soup.absolute()`
- B) Не нужно
- C) `urljoin(base, "/b")`
- D) `base + "/b"` всегда

<details><summary>Ответ</summary>

**C.** Конкатенация ломается на слэшах.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Для чего `SoupStrainer`?

- A) Очистить HTML от скриптов
- B) Сменить парсер
- C) Проверить валидность
- D) Разобрать только нужные теги — экономия памяти

<details><summary>Ответ</summary>

**D.** Параметр `parse_only`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `decompose()`?

- A) Удаляет тег с содержимым; объектом больше нельзя пользоваться
- B) Выводит тег
- C) Копирует тег
- D) Разбирает на строки

<details><summary>Ответ</summary>

**A.** `extract()` сохраняет тег.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему тесты на `html.parser` могут не совпасть с продакшеном на `lxml`?

- A) Они не отличаются
- B) Для некорректного HTML парсеры строят разные деревья
- C) Из-за версии Python
- D) `lxml` игнорирует `class`

<details><summary>Ответ</summary>

**B.** Выбирайте парсер явно.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Страница показывает данные в браузере, но `find` их не находит. Самая вероятная причина?

- A) Неверная кодировка
- B) Лимит запросов
- C) Данные подставляет JavaScript уже после загрузки
- D) Баг Beautiful Soup

<details><summary>Ответ</summary>

**C.** Нужен браузер или API сайта.
→ [Экспертная теория](expert.ru.md)

</details>
