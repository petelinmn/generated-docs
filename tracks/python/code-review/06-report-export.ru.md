---
title: "06 · Выгрузка отчёта в файл"
lang: ru
track: python
kind: code-review
doc: task
slug: 06-report-export
part: 2
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 06 · Выгрузка отчёта в файл 🟡

🌐 **Русский** · [English](06-report-export.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Пользователь скачивает отчёт, имя файла он задаёт сам. Требования:

- Файл создаётся только внутри папки `base`.
- `rows` может быть генератором (строки читаются из базы).
- Функция возвращает число записанных строк.
- Другой процесс не должен увидеть наполовину записанный файл; при ошибке старый отчёт остаётся целым.

## Код

`report_export.py`:

```python
import os
from collections.abc import Iterable


def export_report(base: str, name: str, rows: Iterable[list[str]]) -> int:
    path = os.path.join(base, name)
    if not path.startswith(base):
        raise ValueError("invalid name")

    with open(path, "w", encoding="utf-8") as file:
        for row in rows:
            file.write(";".join(row) + "\n")

    return len(list(rows))
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 1 блокер и 3 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 7 · блокер · выход за пределы папки**

`os.path.join` не убирает `..`: `reports/../evil.csv` начинается с `reports`. Пользователь пишет файл куда угодно; абсолютное имя вообще отбрасывает `base`. Нормализуй путь (`resolve()`) и проверь `is_relative_to`.

**Комментарий к PR:** «Блокер: `../` выходит из папки отчётов»

</details>

<details><summary>Проблема 2</summary>

**Строка 10 · важно · запись прямо в итоговый файл**

Режим `"w"` сразу обнуляет файл. Читатель видит половину отчёта, а при ошибке в генераторе старый отчёт уже уничтожен. Пиши во временный файл в той же папке и переименуй через `os.replace`.

**Комментарий к PR:** «Нужна запись во временный файл и `os.replace`»

</details>

<details><summary>Проблема 3</summary>

**Строка 12 · важно · значения не экранируются**

Разделитель, кавычка или перевод строки внутри значения ломают колонки. Используй `csv.writer(..., delimiter=";")`.

**Комментарий к PR:** «Без `csv.writer` значения с `;` разъезжаются»

</details>

<details><summary>Проблема 4</summary>

**Строка 14 · важно · генератор уже исчерпан**

`rows` прочитан в цикле, второй обход пуст: для генератора функция всегда возвращает `0`. Считай строки во время записи.

**Комментарий к PR:** «Для генератора это всегда 0 — считай в цикле»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 10.** `with` здесь достаточно: файл закроется и при исключении. Отдельный `try/finally` ради `close()` не нужен.

</details>

<details><summary>Замечания вне счёта</summary>

Если отчёт открывают в Excel, значения, начинающиеся с `=`, `+`, `-`, `@`, могут выполниться как формулы (CSV injection) — спроси, кто будет открывать файл.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/report_export.py](code/fixed/report_export.py), [code/tests/test_report_export.py](code/tests/test_report_export.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_report_export.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Файлы и ввод-вывод](../modules/11-files-and-io/overview.ru.md)
- [Итераторы и генераторы](../modules/07-iterators-and-generators/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [pathlib.PurePath.is_relative_to](https://docs.python.org/3/library/pathlib.html#pathlib.PurePath.is_relative_to)
- [os.replace](https://docs.python.org/3/library/os.html#os.replace)

</details>
