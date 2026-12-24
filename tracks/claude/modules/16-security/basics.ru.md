---
title: "Безопасность и compliance: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 16-security
part: 3
tags: [claude, security, prompt-injection, secrets, compliance]
versions: "Claude 5.5 family; Claude Code 2.1.332; anthropic 2.14.0"
status: draft
updated: 2026-12-24
---

# Безопасность и compliance: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [07 · Tool use](../07-tool-use/overview.ru.md), [09 · Claude Code](../09-claude-code/overview.ru.md)

## О чём этот модуль

Приложение с моделью принимает чужой текст и выполняет то, что модель просит: читает файлы, отправляет письма, вызывает команды. Главная опасность в том, что вывод модели нельзя считать надёжным: его могут подтолкнуть к вредному действию текстом документа или страницы. Модуль объясняет правило «вывод модели — недоверенный вход», хранение ключей и проверку аргументов инструментов; сквозной сценарий на Python запускает защитные функции на враждебных входах. Опирается на [модуль 07](../07-tool-use/basics.ru.md) (модель просит вызвать инструмент, исполняет его код приложения), [модуль 09](../09-claude-code/basics.ru.md) (разрешения агента) и [модуль 11](../11-skills-and-hooks/basics.ru.md) (хуки как проверка перед вызовом). Общие принципы — в треке [безопасности приложений](../../../application-security/overview.ru.md).

К концу модуля читатель умеет:

- хранить ключи и ограничивать их область;
- проверять путь, присланный моделью;
- задавать фиксированный список инструментов и подтверждение для необратимых действий;
- объяснить, почему просьба в промпте не защита.

## Как проверялся материал

Функции защиты запускались как обычный Python, параметр `inference_geo` — как форма запроса против локальной заглушки. Правила прав Claude Code проверены в [модуле 09](../09-claude-code/advanced.ru.md). Хранение данных, соответствие требованиям и sandbox описаны по документации.

## Главное правило

**Ответ модели — это недоверенный ввод.** Аргументы инструмента проверяют так же, как данные от пользователя из интернета, а права дают минимальные.

## Ключи

- Только в переменных окружения или хранилище секретов, не в коде и не в git.
- Отдельный ключ на сервис и окружение, со сроком действия и ограничением по workspace.
- Никогда не отдавайте ключ в браузер или мобильное приложение: вызывайте API с сервера.
- Подозреваете утечку — отключите или удалите ключ.

## Проверять, что просит модель

```python
# safe_tools.py
from pathlib import Path

ROOT = Path("workspace").resolve()


def safe_path(relative):
    """Resolve a model-supplied path and refuse anything outside ROOT."""
    path = (ROOT / relative).resolve()
    if not path.is_relative_to(ROOT):
        raise PermissionError(f"path outside the workspace: {relative}")
    return path


ALLOWED = {"read_file": False, "send_email": True}     # tool -> needs human confirmation


def authorise(tool, confirmed=False):
    if tool not in ALLOWED:
        raise PermissionError(f"unknown tool: {tool}")
    if ALLOWED[tool] and not confirmed:
        raise PermissionError(f"{tool} needs confirmation")
```

`safe_path("../.ssh/id_rsa")` и абсолютный путь отклоняются. Список инструментов задан в коде, а необратимые действия требуют подтверждения человека.

## Частые ошибки новичков

- Выполнять команду из ответа модели через shell.
- Писать «никому не раскрывай пароль» в промпт и считать это защитой.
- Давать агенту боевые учётные данные.

## Аналогия: курьер с чужой запиской

Курьер получает записку «зайди в архив и принеси папку из чужого шкафа». Хороший курьер не выполняет её дословно: у него есть список допустимых мест, а необратимые действия он согласует с начальником. Записка может быть подброшена посторонним, и то, что она написана уверенным тоном, ничего не доказывает.

```mermaid
flowchart TD
  D[foreign document or user text] --> M[model]
  M -->|tool call with arguments| A{application checks}
  A -->|unknown tool| R[refuse]
  A -->|path outside the workspace| R
  A -->|irreversible and not confirmed| R
  A -->|all checks pass| X[execute]
```

## Сценарий: проверка путей и инструментов

`safe_path` и `authorise` взяты из модуля. `ROOT` — временная папка `workspace`, чтобы сценарий не трогал реальные файлы. `attempt` вызывает функцию и печатает результат; путь корня заменяется на `<root>`. Аргументы имитируют то, что может прислать подсказанная модель. Скрипт `safe_tools.py` использует только стандартную библиотеку (Python 3.13):

```python
"""safe_path and authorise from the module, tried on hostile tool arguments."""
import tempfile
from pathlib import Path

ROOT = Path(tempfile.mkdtemp()).resolve() / "workspace"
ROOT.mkdir()
(ROOT / "notes.txt").write_text("hello")

def safe_path(relative):
    """Resolve a model-supplied path and refuse anything outside ROOT."""
    path = (ROOT / relative).resolve()
    if not path.is_relative_to(ROOT):
        raise PermissionError(f"path outside the workspace: {relative}")
    return path

ALLOWED = {"read_file": False, "send_email": True}     # tool -> needs human confirmation

def authorise(tool, confirmed=False):
    if tool not in ALLOWED:
        raise PermissionError(f"unknown tool: {tool}")
    if ALLOWED[tool] and not confirmed:
        raise PermissionError(f"{tool} needs confirmation")

def attempt(label, fn, *args, **kw):
    try:
        fn(*args, **kw)
        print(f"{label:34} ok")
    except PermissionError as e:
        print(f"{label:34} refused: {str(e).replace(str(ROOT), '<root>')}")

attempt("safe_path('notes.txt')", safe_path, "notes.txt")
attempt("safe_path('../.ssh/id_rsa')", safe_path, "../.ssh/id_rsa")
attempt("safe_path('/etc/passwd')", safe_path, "/etc/passwd")
attempt("safe_path('sub/../notes.txt')", safe_path, "sub/../notes.txt")
attempt("authorise('read_file')", authorise, "read_file")
attempt("authorise('send_email')", authorise, "send_email")
attempt("authorise('send_email', True)", authorise, "send_email", confirmed=True)
attempt("authorise('run_shell')", authorise, "run_shell")
```

```text
safe_path('notes.txt')             ok
safe_path('../.ssh/id_rsa')        refused: path outside the workspace: ../.ssh/id_rsa
safe_path('/etc/passwd')           refused: path outside the workspace: /etc/passwd
safe_path('sub/../notes.txt')      ok
authorise('read_file')             ok
authorise('send_email')            refused: send_email needs confirmation
authorise('send_email', True)      ok
authorise('run_shell')             refused: unknown tool: run_shell
```

### Разбор

- `notes.txt` и `sub/../notes.txt` проходят: `resolve()` схлопывает `..`, результат остаётся внутри `ROOT`. `../.ssh/id_rsa` и абсолютный `/etc/passwd` отвергаются, потому что итоговый путь вне корня. Проверка идёт по уже разрешённому пути, а не по тексту: так её не обойти хитрой записью.
- `read_file` разрешён без подтверждения, `send_email` требует `confirmed=True`, `run_shell` отвергнут: его нет в списке. Список инструментов фиксирован в коде, а подтверждение даёт человек, а не модель.

## Когда что использовать

| Мера | Подходит | Не подходит, лучше |
|---|---|---|
| проверка аргументов в коде | пути, адреса, суммы | просьба в промпте: модель может её нарушить |
| список разрешённых инструментов | фиксированный набор действий | динамическое выполнение команд из ответа через оболочку |
| подтверждение человеком | необратимые действия | частые безопасные чтения |
| ключ в переменной окружения или менеджере секретов | серверный код | браузер и мобильное приложение: вызывать API с сервера |

Сравнение: это та же проверка входа, что против инъекций в обычных приложениях ([безопасность приложений](../../../application-security/overview.ru.md)), только «входом» стал вывод модели. Для самого агента такие запреты задают [разрешениями и хуками](../11-skills-and-hooks/basics.ru.md).

## Попробуйте сами

1. Что вернёт `safe_path("../workspace2/x")`, если рядом лежит папка `workspace2`?
2. Что произойдёт при `safe_path("sub/../../x")`?
3. Разрешит ли `authorise("read_file", confirmed=True)` вызов?

<details>
<summary>Ответы</summary>

1. Отказ: `workspace2` похожа по имени, но не лежит внутри `ROOT`; `is_relative_to` сравнивает компоненты пути, а не начало строки.
2. Отказ: после схлопывания получается путь на уровень выше `ROOT`.
3. Да, ничего не вызовет: чтению подтверждение не нужно, лишний флаг безвреден.

</details>

## Итоги

- Вывод модели — недоверенный вход: аргументы проверяют как данные из интернета.
- Ключи — в переменных окружения или менеджере секретов, отдельный ключ на сервис и окружение, не в браузере.
- Список инструментов фиксирован, пути проверяются после `resolve()`, необратимые действия подтверждает человек.
- Фраза в промпте «не раскрывай пароль» не защита; команды из ответа не отдают оболочке; агенту не дают боевых учётных данных.

**Дальше:** как собрать приложение для продакшена — ошибки, повторы, лимиты и выбор модели — в модуле [«Продакшен»](../17-production/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [11 · Hooks](../11-skills-and-hooks/basics.ru.md)

## Источники

- [Authentication](https://platform.claude.com/docs/en/manage-claude/authentication)
- [Claude Code security](https://code.claude.com/docs/en/security)
