---
title: "Claude Code как инструмент: экспертная теория"
lang: ru
track: claude
kind: library
doc: expert
slug: claude-code
part: 2
tags: [claude, claude-code, cli, automation, ide]
versions: "Claude Code 2.1.337"
status: draft
updated: 2026-12-07
---

# Claude Code как инструмент: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Флаги по группам

| Группа | Флаги |
|---|---|
| Вывод | `-p`, `--output-format`, `--input-format`, `--json-schema`, `--include-partial-messages`, `--include-hook-events` |
| Лимиты | `--max-budget-usd`, `--max-turns` |
| Разрешения | `--permission-mode` (`manual`, `acceptEdits`, `plan`, `auto`, `dontAsk`, `bypassPermissions`), `--allowedTools`, `--disallowedTools`, `--tools`, `--permission-prompts`, `--restricted` |
| Сессии | `-c`, `-r`, `--session-id`, `--fork-session`, `--from-pr`, `-n`, `--no-session-persistence` |
| Модель | `--model`, `--effort` (`low` … `max`), `--fallback-model`, `--autocompact` |
| Контекст | `--system-prompt`, `--append-system-prompt`, `--add-dir`, `--agent`, `--agents` |
| Расширения | `--mcp-config`, `--strict-mcp-config`, `--plugin-dir`, `--plugin-url`, `--disable-slash-commands` |
| Настройки | `--settings`, `--setting-sources`, `--bare`, `--safe-mode` |
| Где запускать | `--bg`, `--worktree`, `--tmux`, `--cloud`, `--teleport`, `--desktop`, `--ide`, `--chrome` |
| Отладка | `--debug`, `--debug-file`, `--verbose` |

`--max-turns` в `--help` не показан, но принимается (проверено в [модуле 09](../../modules/09-claude-code/expert.ru.md) на 2.1.332).

## Подкоманды

| Подкоманда | Назначение |
|---|---|
| `auth`, `setup-token` | вход и долгоживущий токен |
| `mcp` | MCP-серверы |
| `plugin` | плагины |
| `agents`, `attach`, `logs`, `stop`, `respawn`, `rm` | фоновые сессии |
| `install`, `update` | установка и обновление |
| `doctor` | диагностика |
| `purge` | удалить локальные данные Claude Code о проекте |
| `import` | перенести настройки другого агента |
| `auto-mode` | настройки режима auto |
| `ultrareview` | облачное ревью несколькими агентами |
| `gateway` | корпоративный шлюз |

## Режимы для чистого запуска

| Режим | Что отключает | Для чего |
|---|---|---|
| `--bare` | hooks из настроек и плагинов, автозагрузку `CLAUDE.md`, auto-memory и другое; вход только по API-ключу | воспроизводимые скрипты |
| `--safe-mode` | все кастомизации, кроме управляемых политикой | поиск того, что сломалось |
| `--restricted` | инструменты запуска кода и WebFetch, файлы настроек | ненадёжные входные данные |
| `--setting-sources` | оставляет только перечисленные источники | изоляция от личных настроек |

`--bare` отключает и ваши защитные hooks: не используйте его там, где hook что-то запрещает.

## Подвохи автоматизации

- `-p` не показывает диалог доверия к каталогу. Не запускайте в чужом репозитории.
- `-p` **молча игнорирует** файл настроек, не прошедший проверку, — вместе с вашими `deny`. Проверяйте JSON отдельным шагом:

```python
import json
import pathlib

pathlib.Path(".claude").mkdir(exist_ok=True)
pathlib.Path(".claude/settings.json").write_text('{"permissions": {"deny": ["Read(./.env)"],}}')
for path in sorted(pathlib.Path(".claude").glob("settings*.json")):
    try:
        json.loads(path.read_text())
        print(path.name, "ok")
    except json.JSONDecodeError as e:
        print(path.name, "BROKEN:", e.msg)
```

```text
settings.json BROKEN: Illegal trailing comma before end of object
```

- Отказ в разрешении даёт код 0.
- Переменные `CLAUDE_*`, унаследованные от другой сессии, меняют поведение дочернего запуска.
- Алиас модели (`sonnet`) со временем указывает на новую модель; для воспроизводимости задавайте полный ID.

## Вопросы с собеседований

<details><summary>1. Назовите поверхности Claude Code.</summary>

Терминал, VS Code, JetBrains, desktop, облако, CI.

→ [основы](basics.ru.md#где-работает)

</details>

<details><summary>2. Что делает `claude -c`?</summary>

Продолжает последний разговор в этом каталоге.

→ [основы](basics.ru.md#первые-команды)

</details>

<details><summary>3. Что общего у всех поверхностей?</summary>

Файлы настроек проекта в репозитории.

→ [основы](basics.ru.md#что-общего-у-всех-поверхностей)

</details>

<details><summary>4. Почему мало проверить код выхода?</summary>

Отказы в разрешениях не делают его ненулевым.

→ [продвинутая](advanced.ru.md#разбор-результата-в-скрипте)

</details>

<details><summary>5. Зачем `dontAsk` в CI?</summary>

Чтобы всё неразрешённое отклонялось без вопросов.

→ [продвинутая](advanced.ru.md#запуск-без-присмотра)

</details>

<details><summary>6. Как не мешать двум сессиям?</summary>

Запускать в отдельных worktree.

→ [продвинутая](advanced.ru.md#параллельная-работа)

</details>

<details><summary>7. Что нужно облачной сессии для pull request?</summary>

Доступ к GitHub.

→ [продвинутая](advanced.ru.md#облачные-сессии)

</details>

<details><summary>8. Чем опасен `--bare`?</summary>

Отключает и защитные hooks.

→ [эксперт](expert.ru.md#режимы-для-чистого-запуска)

</details>

<details><summary>9. Что будет с битым `settings.json` в `-p`?</summary>

Он молча проигнорируется.

→ [эксперт](expert.ru.md#подвохи-автоматизации)

</details>

<details><summary>10. Почему задавать полный ID модели?</summary>

Алиасы со временем переезжают.

→ [эксперт](expert.ru.md#подвохи-автоматизации)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [09 · Claude Code](../../modules/09-claude-code/overview.ru.md)
- [10 · CLAUDE.md и память](../../modules/10-memory/overview.ru.md)
- [11 · Skills и hooks](../../modules/11-skills-and-hooks/overview.ru.md)
- Автоматизация репозитория

## Источники

- [CLI reference](https://code.claude.com/docs/en/cli-reference)
- [Run Claude Code programmatically](https://code.claude.com/docs/en/headless)
- [Desktop application](https://code.claude.com/docs/en/desktop)
- [Claude Code in the cloud](https://code.claude.com/docs/en/claude-code-on-the-web)
- [Platforms and integrations](https://code.claude.com/docs/en/platforms)
