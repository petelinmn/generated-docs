---
title: "08 · Поиск пользователей"
lang: ru
track: python
kind: code-review
doc: task
slug: 08-user-search
part: 2
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 08 · Поиск пользователей 🟡

🌐 **Русский** · [English](08-user-search.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Админка получает поиск по имени в SQLite. Требования:

- Поиск по подстроке; символы `%` и `_` в запросе — обычные символы.
- Удалённые пользователи (`deleted = 1`) не показываются.
- Постранично: `page` с 1, `size` записей, порядок — по имени, стабильный между страницами.
- Функция открывает базу сама и не оставляет открытых соединений.

## Код

`user_search.py`:

```python
import sqlite3


def search_users(db: str, query: str, page: int, size: int = 20) -> list[tuple]:
    with sqlite3.connect(db) as connection:
        sql = (
            "SELECT id, name FROM users "
            f"WHERE deleted = 0 AND name LIKE '%{query}%' OR email = '{query}' "
            "ORDER BY name "
            f"LIMIT {size} OFFSET {page * size}"
        )
        return connection.execute(sql).fetchall()
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 2 блокера и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 5 · важно · соединение не закрывается**

`with` у соединения `sqlite3` управляет транзакцией (commit или rollback), а не закрывает соединение. Под нагрузкой копятся открытые файлы. Оберни в `contextlib.closing`.

**Комментарий к PR:** «`with` здесь не закрывает соединение»

</details>

<details><summary>Проблема 2</summary>

**Строка 8 · блокер · SQL-инъекция**

Ввод вставляется в текст запроса. `' OR 1=1 --` возвращает всю таблицу, а апостроф в фамилии роняет запрос. Передавай значения параметрами `?`.

**Комментарий к PR:** «Блокер: инъекция. Только параметры»

</details>

<details><summary>Проблема 3</summary>

**Строка 8 · блокер · удалённые видны из-за приоритета `OR`**

`AND` связывает сильнее `OR`: условие читается как `(deleted = 0 AND name …) OR email = …`, и удалённого пользователя можно найти по email. Нужны скобки.

**Комментарий к PR:** «Возьми `name … OR email …` в скобки»

</details>

<details><summary>Проблема 4</summary>

**Строка 9 · важно · нестабильный порядок страниц**

Одинаковые имена могут переставляться между запросами: запись попадёт на две страницы или ни на одну. Добавь уникальный ключ: `ORDER BY name, id`.

**Комментарий к PR:** «Добавь `id` в сортировку»

</details>

<details><summary>Проблема 5</summary>

**Строка 10 · важно · первая страница пропускается**

Страницы считаются с 1, поэтому смещение — `(page - 1) * size`.

**Комментарий к PR:** «`(page - 1) * size`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 7.** Соседние строковые литералы в скобках склеиваются компилятором — это обычный способ разбить длинный запрос, `+` не нужен. Опасны не склеенные литералы, а подставленные в них значения.

</details>

<details><summary>Замечания вне счёта</summary>

`LIKE` в SQLite не различает регистр только для ASCII: спроси, нужен ли поиск по кириллице без учёта регистра. `list[tuple]` лучше заменить на именованные записи.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/user_search.py](code/fixed/user_search.py), [code/tests/test_user_search.py](code/tests/test_user_search.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_user_search.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Работа с БД](../modules/20-databases/overview.ru.md)
- [Файлы и ввод-вывод](../modules/11-files-and-io/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [sqlite3: placeholders](https://docs.python.org/3/library/sqlite3.html#how-to-use-placeholders-to-bind-values-in-sql-queries)
- [sqlite3: context manager](https://docs.python.org/3/library/sqlite3.html#how-to-use-the-connection-context-manager)

</details>
