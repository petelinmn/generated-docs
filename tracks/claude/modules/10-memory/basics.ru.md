---
title: "CLAUDE.md и память: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 10-memory
part: 2
tags: [claude, claude-code, claude-md, memory, context]
versions: "Claude Code 2.1.332"
status: draft
updated: 2026-12-24
---

# CLAUDE.md и память: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [09 · Claude Code](../09-claude-code/overview.ru.md)

## О чём этот модуль

Сессия Claude Code начинается с пустого контекста, а проект имеет правила, которые агент обязан знать всегда: команды сборки и тестов, стиль, расположение кода. Файл `CLAUDE.md` и автоматическая память решают эту задачу: их текст добавляется в начало каждого разговора. Модуль показывает, какие файлы где лежат, когда загружаются, чем память отличается от принуждения и как писать файл; сквозной сценарий на Python моделирует загрузку файлов в контекст и проверку типичных ошибок. Опирается на [модуль 09](../09-claude-code/basics.ru.md): режимы разрешений и работа агента в репозитории. Контекст и его стоимость — в [модуле 05](../05-prompt-caching/basics.ru.md).

К концу модуля читатель умеет:

- написать короткий проверяемый `CLAUDE.md`;
- выбрать место файла: личный, общий, локальный, по каталогу, по типу файлов;
- отличать текст в контексте от настоящего запрета;
- проверять, что загружено, командами `/memory` и `/context`.

## Как проверялся материал

Загрузка проверена в Claude Code 2.1.332: в файлы вставлялись метки, а локальная заглушка API записывала запросы. Так видно, **что именно уходит в модель**. Как модель следует инструкциям, этим не проверяется.

## Зачем нужна память

Каждая сессия начинается с чистого контекста. Всё, что агенту надо знать о проекте всегда, записывают в файл — он добавляется в начало каждого разговора.

| | CLAUDE.md | Автопамять |
|---|---|---|
| Кто пишет | вы | Claude |
| Что внутри | инструкции и правила | замеченное по ходу работы |
| Где живёт | репозиторий или домашний каталог | `~/.claude/projects/<project>/memory/` |

## Первый CLAUDE.md

Команда `/init` создаст черновик по коду проекта. Хороший файл короткий и конкретный:

```markdown
# Project

- Build: `npm run build`. Tests: `npm test` (run them before committing).
- Use 2-space indentation.
- API handlers live in `src/api/`.

See @docs/conventions.md
```

- Пишите проверяемое: «2 пробела», а не «форматируй аккуратно».
- Ориентир документации — меньше 200 строк.
- Не пишите то, что видно из кода.

## Где лежат файлы

```text
~/.claude/CLAUDE.md                 yours, every project
repo/CLAUDE.md                      shared through git (or repo/.claude/CLAUDE.md)
repo/CLAUDE.local.md                yours, this project; add to .gitignore
repo/.claude/rules/general.md       loaded at start
repo/.claude/rules/python.md        has `paths:`; loaded when a matching file is opened
repo/sub/CLAUDE.md                  loaded when a file in sub/ is opened
```

## Это не принуждение

`CLAUDE.md` — текст в контексте, а не правило, которое программа обязана выполнить. То, что должно соблюдаться всегда (не читать `.env`, не пушить), задают [правами](../09-claude-code/advanced.ru.md) или hooks.

## Посмотреть и изменить

- `/memory` — открыть файлы инструкций и автопамять, включить или выключить автопамять.
- `/context` — какие файлы загружены и сколько занимают.

## Частые ошибки новичков

- Огромный файл «обо всём».
- Противоречия между пользовательским и проектным файлами.
- Секреты в `CLAUDE.md`: файл уходит в модель и в git.

## Аналогия: памятка на двери мастерской

Сотрудник, который каждое утро приходит с чистой головой, читает памятку на двери: где лежат инструменты, как запускать станок. Общая памятка висит для всей мастерской, личная лежит в кармане, а у отдельного стеллажа своя инструкция, которую читают, только подойдя к нему. Памятка — просьба, а не замок: если опасное действие нужно запретить, ставят замок (разрешения или хуки).

```mermaid
flowchart TD
  S[session start] --> U[~/.claude/CLAUDE.md]
  S --> P[repo/CLAUDE.md and CLAUDE.local.md]
  S --> R[.claude/rules without paths]
  O[open a file] --> RP[rules with matching paths]
  O --> D[CLAUDE.md of its directory]
  U --> C[context]
  P --> C
  R --> C
  RP --> C
  D --> C
```

## Сценарий: какие файлы попадают в контекст

`FILES` описывает файлы из раздела «Где лежат файлы» с моментом загрузки. `loaded` возвращает список файлов в контексте после открытия заданных файлов. `lint` ищет ошибки из раздела об ошибках новичка: слишком длинный файл, возможные секреты, непроверяемые формулировки. Слова-признаки в `lint` — собственная эвристика сценария, а не правило Claude Code. Скрипт `ctx.py` использует только стандартную библиотеку (Python 3.13):

```python
"""Model of what CLAUDE.md files reach the context (rules from the module text)."""
from fnmatch import fnmatch

FILES = [
    {"path": "~/.claude/CLAUDE.md", "where": "start", "text": "Answer briefly."},
    {"path": "repo/CLAUDE.md", "where": "start", "text": "Tests: npm test.\nUse 2-space indentation."},
    {"path": "repo/CLAUDE.local.md", "where": "start", "text": "My sandbox url: localhost:8080"},
    {"path": "repo/.claude/rules/general.md", "where": "start", "text": "API handlers live in src/api/."},
    {"path": "repo/.claude/rules/python.md", "where": "paths", "paths": ["*.py"], "text": "Use type hints."},
    {"path": "repo/sub/CLAUDE.md", "where": "dir", "dir": "repo/sub/", "text": "Sub-package rules."},
]

def loaded(opened=()):
    """Return paths that are in the context after opening the given files."""
    result = []
    for f in FILES:
        if f["where"] == "start":
            result.append(f["path"])
        elif f["where"] == "paths" and any(fnmatch(o.rsplit("/", 1)[-1], p) for o in opened for p in f["paths"]):
            result.append(f["path"])
        elif f["where"] == "dir" and any(o.startswith(f["dir"]) for o in opened):
            result.append(f["path"])
    return result

def lint(text, limit=200):
    """Check a CLAUDE.md for the beginner mistakes from the module."""
    problems = []
    if len(text.splitlines()) > limit:
        problems.append(f"longer than {limit} lines")
    for word in ("password", "api_key", "secret", "token"):
        if word in text.lower():
            problems.append(f"possible secret: {word}")
    vague = [w for w in ("nicely", "properly", "clean") if w in text.lower()]
    if vague:
        problems.append("not checkable: " + ", ".join(vague))
    return problems or ["ok"]

print("start:          ", loaded())
print("open a.py:      ", loaded(["repo/a.py"]))
print("open sub/x.txt: ", loaded(["repo/sub/x.txt"]))
print(lint("- Format code nicely.\n- API_KEY=abc123"))
print(lint("- Use 2-space indentation.\n- Tests: npm test"))
print(lint("x\n" * 250))
```

```text
start:           ['~/.claude/CLAUDE.md', 'repo/CLAUDE.md', 'repo/CLAUDE.local.md', 'repo/.claude/rules/general.md']
open a.py:       ['~/.claude/CLAUDE.md', 'repo/CLAUDE.md', 'repo/CLAUDE.local.md', 'repo/.claude/rules/general.md', 'repo/.claude/rules/python.md']
open sub/x.txt:  ['~/.claude/CLAUDE.md', 'repo/CLAUDE.md', 'repo/CLAUDE.local.md', 'repo/.claude/rules/general.md', 'repo/sub/CLAUDE.md']
['possible secret: api_key', 'not checkable: nicely']
['ok']
['longer than 200 lines']
```

### Разбор

- Строка `start`: при запуске загружены личный файл, `CLAUDE.md` и `CLAUDE.local.md` репозитория и правила без `paths`. Правило `python.md` с `paths` появляется только после открытия `a.py`, а `sub/CLAUDE.md` — после открытия файла из `sub/`.
- Проверки: «Format code nicely» нельзя проверить, а `API_KEY` в файле уйдёт и в модель, и в git. «Use 2-space indentation» и «Tests: npm test» конкретны. Файл длиннее 200 строк выходит за документированный ориентир.

## Когда что использовать

| Место | Подходит | Не подходит, лучше |
|---|---|---|
| `~/.claude/CLAUDE.md` | личные привычки для всех проектов | правила конкретного проекта |
| `CLAUDE.md` в репозитории | команды и соглашения всей команды | личные заметки: `CLAUDE.local.md` |
| `.claude/rules/*.md` с `paths` | правила для одного типа файлов | правила для всего проекта |
| запрет действия | разрешения и хуки | текст в `CLAUDE.md`: это просьба |

Сравнение: системный промпт в коде приложения ([модуль 03](../03-prompt-engineering/basics.ru.md)) задаётся разработчиком приложения, а `CLAUDE.md` лежит рядом с кодом и меняется обычным коммитом. Повторять правила в каждом запросе дороже и теряется; файл загружается сам.

## Попробуйте сами

1. Что окажется в контексте после открытия `repo/sub/b.py`?
2. Что скажет `lint("Keep the code clean")`?
3. Можно ли запретить чтение `.env` строкой в `CLAUDE.md`?

<details>
<summary>Ответы</summary>

1. Файлы старта, `python.md` (расширение `.py`) и `sub/CLAUDE.md` (каталог `sub/`) — все шесть файлов.
2. `['not checkable: clean']`: «clean» нельзя проверить; лучше конкретное правило вроде «функции не длиннее 40 строк».
3. Нет: это текст в контексте, модель может его не выполнить. Запрет задают разрешениями или хуками.

</details>

## Итоги

- `CLAUDE.md` добавляется в начало каждой сессии; автоматическую память пишет сам Claude.
- Файлы бывают личные, общие, локальные, по каталогу и по типу файлов.
- Хороший файл короток и проверяем: команды, стиль, расположение кода.
- Это текст, а не принуждение: запреты задают разрешениями и хуками; секретов в файле нет.

**Дальше:** как поручить агенту повторяемую процедуру и автоматически реагировать на его действия — в модуле [«Навыки и хуки»](../11-skills-and-hooks/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Prompt caching](../05-prompt-caching/overview.ru.md)

## Источники

- [Memory](https://code.claude.com/docs/en/memory)
