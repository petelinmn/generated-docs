---
title: "Автоматизация репозитория с Claude Code: экспертная теория"
lang: ru
track: claude
kind: recipe
doc: expert
slug: claude-code-workflow
part: 3
tags: [claude, claude-code, hooks, skills, ci]
versions: "Claude Code 2.1.337, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Автоматизация репозитория с Claude Code: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Проверка самой конфигурации

`claude -p` молча пропускает невалидный файл настроек, а hook с опечаткой в пути не защищает. Это проверяется отдельным шагом CI:

```python
import json
import pathlib
import re
import sys


def problems(root="."):
    root, found = pathlib.Path(root), []
    settings = root / ".claude/settings.json"
    if settings.exists():
        try:
            data = json.loads(settings.read_text(encoding="utf-8"))
        except json.JSONDecodeError as e:
            return [f"settings.json: {e.msg}"]
        for groups in data.get("hooks", {}).values():
            for group in groups:
                for hook in group.get("hooks", []):
                    for name in re.findall(r"\.claude/hooks/[\w.-]+", hook.get("command", "")):
                        if not (root / name).exists():
                            found.append(f"missing hook script {name}")
    for skill in root.glob(".claude/skills/*/SKILL.md"):
        if "description:" not in skill.read_text(encoding="utf-8").split("---")[1]:
            found.append(f"{skill.parent.name}: no description")
    return found
```

```python
import json, pathlib
from check import problems

pathlib.Path(".claude/skills/release").mkdir(parents=True)
pathlib.Path(".claude/skills/release/SKILL.md").write_text("---\nname: release\n---\nSteps...\n")
pathlib.Path(".claude/settings.json").write_text(json.dumps({"hooks": {"Stop": [
    {"hooks": [{"type": "command", "command": 'python "$CLAUDE_PROJECT_DIR/.claude/hooks/test_gate.py"'}]}]}}))
for line in problems():
    print(line)
```

```text
missing hook script .claude/hooks/test_gate.py
release: no description
```

## Справочник слоёв

| Файл | В git | Для чего |
|---|---|---|
| `CLAUDE.md` | да | правила проекта |
| `CLAUDE.local.md` | нет | личные заметки по проекту |
| `.claude/settings.json` | да | разрешения и hooks команды |
| `.claude/settings.local.json` | нет | личные |
| `.claude/skills/<name>/SKILL.md` | да | процедуры |
| `.claude/hooks/` | да | скрипты (имя каталога — договорённость) |
| `.mcp.json` | да, без секретов | MCP-серверы проекта |
| managed settings | вне репозитория | политика организации |

## Границы защиты

| Мера | Защищает | Не защищает |
|---|---|---|
| `CLAUDE.md` | от незнания | ни от чего принудительно |
| `deny` для Bash | от точного совпадения команды | от обёрток вроде `sh -c` |
| hook | от выбранного инструмента | от других путей к тому же |
| sandbox, контейнер | файлы и сеть вне разрешённого | то, что разрешено внутри |
| защита ветки и ревью | main от прямых изменений | ветки разработки |

Изменения в `.claude/`, `CLAUDE.md` и `.mcp.json` ревьюйте как код: они выполняются с правами разработчика.

## Внедрение в команде

1. Начните с `CLAUDE.md` и разрешений на чтение, тесты, линт.
2. Добавляйте hook после повторившейся ошибки, а не заранее.
3. Держите hooks быстрыми: они выполняются при каждом событии.
4. Проверьте, что нужный интерпретатор есть у всех (`python` на части систем называется `python3`).
5. Раз в несколько недель удаляйте из `CLAUDE.md` устаревшее.

## Вопросы с собеседований

<details><summary>1. Что писать в `CLAUDE.md`?</summary>

То, чего не видно из кода: команды, договорённости, запреты.

→ [основы](basics.ru.md#claudemd)

</details>

<details><summary>2. Когда действует `allow` из репозитория?</summary>

После доверия каталогу.

→ [основы](basics.ru.md#разрешения-и-защита-файлов)

</details>

<details><summary>3. Каким кодом hook блокирует?</summary>

2\.

→ [основы](basics.ru.md#первый-hook-и-его-проверка)

</details>

<details><summary>4. Зачем `stop_hook_active`?</summary>

Чтобы не зациклиться.

→ [продвинутая](advanced.ru.md#тесты-перед-завершением)

</details>

<details><summary>5. Что даёт `disable-model-invocation`?</summary>

Skill запускает только человек.

→ [продвинутая](advanced.ru.md#skill-для-процедуры)

</details>

<details><summary>6. Почему пропускать форки?</summary>

Чтобы чужой код не получил секреты.

→ [продвинутая](advanced.ru.md#ревью-pull-request-в-ci)

</details>

<details><summary>7. Зачем проверять конфигурацию в CI?</summary>

Ошибки в ней проходят молча.

→ [эксперт](expert.ru.md#проверка-самой-конфигурации)

</details>

<details><summary>8. Является ли `deny` для Bash границей безопасности?</summary>

Нет, это сравнение текста команды.

→ [эксперт](expert.ru.md#границы-защиты)

</details>

<details><summary>9. Почему ревьюить `.claude/`?</summary>

Это исполняемый код с правами разработчика.

→ [эксперт](expert.ru.md#границы-защиты)

</details>

<details><summary>10. Когда добавлять hook?</summary>

Когда ошибка повторилась.

→ [эксперт](expert.ru.md#внедрение-в-команде)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [10 · CLAUDE.md и память](../../modules/10-memory/overview.ru.md)
- [11 · Skills и hooks](../../modules/11-skills-and-hooks/overview.ru.md)
- [09 · Claude Code](../../modules/09-claude-code/overview.ru.md)
- [Claude Code как инструмент](../../libraries/claude-code/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)

## Источники

- [Memory and CLAUDE.md](https://code.claude.com/docs/en/memory)
- [Settings](https://code.claude.com/docs/en/settings)
- [Hooks reference](https://code.claude.com/docs/en/hooks)
- [Skills](https://code.claude.com/docs/en/skills)
- [GitHub Actions](https://code.claude.com/docs/en/github-actions)
