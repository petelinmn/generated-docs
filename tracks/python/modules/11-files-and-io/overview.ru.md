---
title: "Файлы и ввод-вывод"
lang: ru
track: python
kind: module
doc: overview
slug: 11-files-and-io
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [files,io,pathlib,json,csv,encoding,serialization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-09
---

# Файлы и ввод-вывод

🌐 **Русский** · [English](overview.en.md)

> Работа с файлами и вводом-выводом в Python: `open` и режимы, кодировки, `pathlib`, форматы JSON, CSV и TOML, бинарные данные, временные файлы и надёжная запись.

## Коротко

`open(path, mode, encoding=...)` возвращает файловый объект; в `with` он гарантированно закрывается. Текстовый режим работает со `str` и декодирует байты, бинарный (`"b"`) — с `bytes`. Пути удобнее всего строить через `pathlib.Path`. Для форматов — стандартные модули `json`, `csv`, `tomllib`.

## Ключевые идеи

- Всегда `with open(...)` и явный `encoding="utf-8"`.
- Большие файлы читают построчно или блоками, а не целиком.
- `pathlib.Path`: `/` для склейки, `read_text`, `glob`, `mkdir(parents=True)`.
- `json` для данных, `csv` (с `newline=""`) для таблиц, `tomllib` для конфигов.
- `io.StringIO`/`BytesIO` — файлы в памяти, удобно для тестов.
- Надёжная запись — через временный файл и `os.replace`.

## Минимальный пример

```python
import json
from pathlib import Path

config = {"name": "app", "port": 8080, "debug": True, "tags": ["api", "v2"], "owner": None}
Path("config.json").write_text(json.dumps(config, indent=2, ensure_ascii=False), encoding="utf-8")

loaded = json.loads(Path("config.json").read_text(encoding="utf-8"))
print(loaded == config, loaded["port"] + 1)
print(Path("config.json").read_text(encoding="utf-8")[:40])
print(json.dumps({"city": "Москва"}), json.dumps({"city": "Москва"}, ensure_ascii=False))
```

```text
True 8081
{
  "name": "app",
  "port": 8080,
  "de
{"city": "\u041c\u043e\u0441\u043a\u0432\u0430"} {"city": "Москва"}
```

## Когда применять и когда нет

| Задача | Инструмент |
|---|---|
| Конфигурация | TOML (`tomllib`) или переменные окружения |
| Обмен данными, API | JSON |
| Таблицы для Excel и аналитики | CSV или Parquet ([21 · Анализ данных](../21-data-analysis/overview.ru.md)) |
| Много записей с запросами | база данных ([20 · Работа с БД](../20-databases/overview.ru.md)) |
| Объекты Python между своими процессами | `pickle` — только для доверенных данных |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | open и режимы, кодировки, pathlib, чтение и запись текста, JSON, CSV, обход каталогов |
| [2. Продвинутая теория](advanced.ru.md) | бинарные файлы, буферизация, io.StringIO/BytesIO, tempfile, shutil, атомарная запись, TOML, большие файлы |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- [Регулярные выражения](../11a-regex/overview.ru.md)
- Раньше: [10 · Декораторы и замыкания](../10-decorators-and-closures/overview.ru.md)
- Дальше: [12 · Тестирование с pytest](../12-testing-pytest/overview.ru.md)
- Аналоги: [C#: файлы и потоки](../../../csharp/modules/12b-files-and-streams/overview.ru.md), [JavaScript: файлы, потоки и процессы в Node.js](../../../javascript/modules/16-nodejs-files-streams-processes/overview.ru.md)
- [Ввод-вывод и кодирование в Go](../../../golang/modules/11-io-and-encoding/overview.ru.md)
- [Ввод-вывод и serde в Rust](../../../rust/modules/14-io-and-serde/overview.ru.md)
- [03 · Загрузка и сохранение (pandas)](../../../pandas/modules/03-loading-data/overview.ru.md)
