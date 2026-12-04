---
title: "Проект: CLI-утилита как пакет"
lang: ru
track: python
kind: project
doc: overview
slug: cli-tool
part: 2
tags: [cli, typer, packaging, testing, json]
status: draft
updated: 2026-12-04
---

# Проект: CLI-утилита как пакет

🌐 **Русский** · [English](overview.en.md)

> Строим утилиту `notes` (заметки в терминале) и оформляем её как установимый пакет: команды, конфигурация из окружения, вывод в таблице и в JSON, тесты. Закрепляет функции, исключения, файлы, тестирование и упаковку.

**Закрепляет модули:** [03 · Управление потоком и функции](../../modules/03-control-flow-and-functions/overview.ru.md), [06 · Исключения и контекстные менеджеры](../../modules/06-exceptions-and-context-managers/overview.ru.md), [11 · Файлы и ввод-вывод](../../modules/11-files-and-io/overview.ru.md), [12 · Тестирование pytest](../../modules/12-testing-pytest/overview.ru.md), [16 · Упаковка и публикация](../../modules/16-packaging/overview.ru.md)  
**Помогут материалы:** [Typer](../../libraries/typer/overview.ru.md), [Rich](../../libraries/rich/overview.ru.md), [Рецепт: CLI-приложение](../../recipes/cli-app/overview.ru.md), [Рецепт: управление конфигурацией](../../recipes/config-management/overview.ru.md)  
**Время:** ~6–8 ч

## Требования

### Обязательные

- Команды: `notes add "текст" [--tag t]`, `notes list [--tag t] [--json]`, `notes done <id>`, `notes remove <id>`.
- Хранение заметок в JSON-файле; путь — из переменной окружения `NOTES_FILE`, по умолчанию — в каталоге данных пользователя.
- Ошибки — понятное сообщение в stderr и ненулевой код выхода (нет заметки, повреждённый файл); без трейсбэка для пользователя.
- Логика заметок отделена от ввода-вывода и покрыта тестами `pytest` (хранилище подставляется в памяти).
- Пакет с точкой входа `notes` в `pyproject.toml`, команда `--version`.

### Дополнительные

- Таблица с цветом в терминале и чистый текст при перенаправлении (Rich).
- Подкоманда `notes export --format json|csv`.
- Поле `due` и подсветка просроченных.
- Установка командой `uv tool install .`.

## Архитектура

```mermaid
flowchart LR
    U[Arguments] --> C[Typer commands]
    C --> S[NoteService]
    S --> R[(Repository: JSON file)]
    C --> O[Table / JSON output]
    E[NOTES_FILE] --> R
```

Репозиторий — отдельный класс с общим интерфейсом: в тестах его заменяет хранилище в памяти.

## Этапы

1. Каркас пакета (`src/`-раскладка, `pyproject.toml`, точка входа).
2. Модель `Note` (dataclass) и `NoteService`: добавление, список, отметка, удаление.
3. Репозиторий на JSON-файле; отсутствующий и повреждённый файл.
4. Команды Typer и коды выхода; вывод таблицей и `--json`.
5. Конфигурация из окружения.
6. Тесты сервиса (репозиторий в памяти) и команд (`CliRunner`).
7. Дополнительно: экспорт, `due`, установка через `uv tool`.
8. README с примерами.

## Критерии готовности

- `uv run pytest` проходит; сервис тестируется без файловой системы.
- Ошибки — сообщение в stderr и код `≠ 0`, без трейсбэка.
- `notes list --json | python -m json.tool` работает (чистый stdout).
- `.venv/`, `__pycache__/`, `dist/` не в репозитории.

## Подсказки

<details><summary>Застрял на этапе 3</summary>

Запишите во временный файл рядом и замените основной через `os.replace`: обрыв записи не испортит данные ([11 · Файлы](../../modules/11-files-and-io/overview.ru.md)). Повреждённый JSON — `json.JSONDecodeError`: превратите его в понятную ошибку приложения ([06 · Исключения](../../modules/06-exceptions-and-context-managers/overview.ru.md)).

</details>

## Решение

Ваш код — в [src/](src/).
