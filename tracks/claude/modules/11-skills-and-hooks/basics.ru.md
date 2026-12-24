---
title: "Skills и hooks: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 11-skills-and-hooks
part: 2
tags: [claude, claude-code, skills, hooks, automation]
versions: "Claude Code 2.1.332"
status: draft
updated: 2026-12-24
---

# Skills и hooks: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [09 · Claude Code](../09-claude-code/overview.ru.md), [10 · CLAUDE.md](../10-memory/overview.ru.md)

## О чём этот модуль

Claude Code можно расширять двумя способами: навык (skill) — инструкция, которую читает модель, и хук (hook) — команда, которую сама программа запускает на событие. Модуль объясняет различие, показывает первый навык и первый хук, запрещающий `rm -rf`, и границы такой защиты. Сквозной сценарий на Python запускает настоящий скрипт хука так, как это делает программа: JSON на stdin, код выхода в ответ. Опирается на [модуль 09](../09-claude-code/basics.ru.md) (инструменты и разрешения агента) и [модуль 10](../10-memory/basics.ru.md): `CLAUDE.md` — просьба, а запрет требует хука или разрешений.

К концу модуля читатель умеет:

- написать навык с описанием и аргументами;
- написать хук `PreToolUse`, блокирующий вызов;
- выбрать между навыком и хуком;
- назвать границы защиты хуком.

## Как проверялся материал

Skills, hooks и их коды выхода запускались в Claude Code 2.1.332 в отдельном каталоге; вместо API отвечала локальная заглушка, которая по сценарию запрашивала инструменты. Поэтому проверено поведение программы, а не то, когда настоящая модель решит применить skill.

## Два способа расширить Claude Code

| | Skill | Hook |
|---|---|---|
| Что это | инструкция, которую читает модель | ваша команда, которую запускает программа |
| Когда срабатывает | по решению модели или по `/имя` | всегда на своём событии |
| Для чего | повторяемые процедуры и знания | проверки, запреты, автоматика |

## Первый skill

Файл `.claude/skills/greet/SKILL.md` (для всех проектов — `~/.claude/skills/`):

```markdown
---
description: Greet a person by name. Use when the user asks for a greeting.
---

Greet $0 politely. Mention the current branch: !`git branch --show-current`
```

- Имя каталога становится командой: `/greet Ann`.
- `description` попадает в список доступных skills — по нему модель решает, брать ли его.
- Тело загружается только при вызове, поэтому длинная процедура не занимает контекст постоянно.
- `$0` — первый аргумент; строка `` !`команда` `` заменяется выводом команды до того, как текст увидит модель.

## Первый hook

Запретим `rm -rf` независимо от того, что решит модель. `.claude/settings.json`:

```json
{
  "hooks": {
    "PreToolUse": [
      {
        "matcher": "Bash",
        "hooks": [{"type": "command", "command": "python \"$CLAUDE_PROJECT_DIR/.claude/hooks/guard.py\""}]
      }
    ]
  }
}
```

```python
# .claude/hooks/guard.py
import json
import sys

data = json.load(sys.stdin)
command = data.get("tool_input", {}).get("command", "")

if "rm -rf" in command:
    print("rm -rf is blocked in this project; delete specific files instead", file=sys.stderr)
    sys.exit(2)          # 2 blocks the call; stderr goes to Claude
```

Hook получает JSON на stdin: событие, имя инструмента, его аргументы. Код выхода 2 блокирует вызов, и текст из stderr видит модель.

Это защита от случайности, а не граница безопасности: ту же операцию можно записать иначе.

## Частые ошибки новичков

- Выходить с кодом 1, чтобы запретить: это не блокирует.
- Расплывчатое `description` у skill.
- Запускать чужие hooks и skills, не прочитав: это код с вашими правами.

## Аналогия: рецепт и сторож

Навык — рецепт в книге поваров: повар достаёт его, когда решает, что блюдо этого требует. Хук — сторож у кладовой: он проверяет каждого, кто идёт за ножом, независимо от того, что повар думает. Сторож останавливает по списку примет, поэтому хитро переодетый нарушитель может пройти.

```mermaid
flowchart TD
  M[model chooses a tool call] --> E[event PreToolUse]
  E --> X{matcher equals tool name?}
  X -->|no| RUN[run the tool]
  X -->|yes| H[run hook command with JSON on stdin]
  H --> C{exit code}
  C -->|2| BL[call blocked, stderr goes to Claude]
  C -->|0| RUN
  C -->|1| RUN
```

## Сценарий: хук-сторож и подстановка в навык

`GUARD` — скрипт хука из модуля. `dispatch` повторяет работу программы: находит записи с совпавшим именем инструмента (`matcher`), подаёт событие в JSON на stdin и по коду выхода решает судьбу вызова. `render_skill` подставляет `$0` в тело навыка. Сценарий — модель: настоящую диспетчеризацию выполняет Claude Code. Скрипт `hooks.py` использует только стандартную библиотеку (Python 3.13):

```python
"""Run the guard hook from the module the way the program does: JSON on stdin, exit code back."""
import json
import subprocess
import sys
import tempfile
from pathlib import Path

GUARD = '''
import json
import sys

data = json.load(sys.stdin)
command = data.get("tool_input", {}).get("command", "")

if "rm -rf" in command:
    print("rm -rf is blocked in this project; delete specific files instead", file=sys.stderr)
    sys.exit(2)
'''

SETTINGS = {"PreToolUse": [{"matcher": "Bash", "hooks": ["guard.py"]}]}

def dispatch(tool, tool_input, guard_path):
    """Run every hook whose matcher equals the tool name; exit code 2 blocks."""
    for entry in SETTINGS["PreToolUse"]:
        if entry["matcher"] != tool:
            continue
        event = json.dumps({"hook_event_name": "PreToolUse", "tool_name": tool, "tool_input": tool_input})
        done = subprocess.run([sys.executable, str(guard_path)], input=event, capture_output=True, text=True)
        if done.returncode == 2:
            return f"BLOCKED ({done.stderr.strip()})"
        if done.returncode != 0:
            return f"hook failed with {done.returncode}: the call is NOT blocked"
    return "allowed"

def render_skill(body, args):
    """Substitute $0, $1 like the skill file does."""
    for i, a in enumerate(args):
        body = body.replace(f"${i}", a)
    return body

with tempfile.TemporaryDirectory() as tmp:
    guard = Path(tmp) / "guard.py"
    guard.write_text(GUARD)
    for tool, cmd in [("Bash", "ls -la"), ("Bash", "rm -rf build"), ("Bash", "rm -fr build"),
                      ("Read", "rm -rf build")]:
        print(f"{tool:5} {cmd!r:16} -> {dispatch(tool, {'command': cmd}, guard)}")
print(render_skill("Greet $0 politely.", ["Ann"]))
```

```text
Bash  'ls -la'         -> allowed
Bash  'rm -rf build'   -> BLOCKED (rm -rf is blocked in this project; delete specific files instead)
Bash  'rm -fr build'   -> allowed
Read  'rm -rf build'   -> allowed
Greet Ann politely.
```

### Разбор

- `ls -la` проходит. `rm -rf build` блокируется: хук вышел с кодом 2, а текст из stderr получает модель и может выбрать другой путь.
- `rm -fr build` проходит: хук ищет подстроку `rm -rf`, а та же операция записана иначе. Поэтому хук защищает от случайностей и не является границей безопасности.
- `Read` с той же строкой проходит: `matcher` равен `Bash`, хук для других инструментов не запускается. Последняя строка показывает, как `$0` заменяется аргументом `Ann`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| повторяемая процедура («подготовь релиз») | навык | хук: он не решает, что делать |
| запретить или проверить действие всегда | хук | навык: модель может не вызвать его |
| правило стиля | `CLAUDE.md` | хук: избыточно |
| жёсткая граница безопасности | разрешения и изоляция среды | хук с поиском подстроки |

Сравнение: хук похож на pre-commit-проверку в Git ([CI/CD](../../../cicd/overview.ru.md)) — тоже команда, которая блокирует действие по коду выхода. Расширение инструментами через MCP ([модуль 08](../08-mcp/basics.ru.md)) добавляет возможности, а хук ограничивает уже существующие.

## Попробуйте сами

1. Что произойдёт, если хук завершится с кодом 1, а не 2?
2. Как обойти хук командой `rm -rf`, кроме перестановки флагов?
3. Нужно ли хук запускать на `Read`?

<details>
<summary>Ответы</summary>

1. Вызов не блокируется: в сценарии это ветка «hook failed … NOT blocked», так же в модуле: код 1 не запрещает.
2. Например, записать удаление через переменную или скрипт: подстрока `rm -rf` в тексте команды не встретится. Надёжнее разрешения и изоляция.
3. Для этой цели нет: `matcher` равен `Bash`, остальные инструменты хук не затрагивает.

</details>

## Итоги

- Навык — инструкции, которые читает модель; хук — команда, которую запускает программа.
- Навык загружается по описанию или по `/имя`, тело читается только при вызове.
- Хук получает JSON на stdin; код 2 блокирует вызов, остальные ненулевые коды не блокируют.
- Хук защищает от случайностей; чужие хуки и навыки — это код с вашими правами.

**Дальше:** когда один агент не справляется с большой задачей, работу делят между несколькими — в модуле [«Агенты»](../12-agents/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [09 · Claude Code](../09-claude-code/advanced.ru.md)

## Источники

- [Skills](https://code.claude.com/docs/en/skills)
- [Hooks guide](https://code.claude.com/docs/en/hooks-guide)
