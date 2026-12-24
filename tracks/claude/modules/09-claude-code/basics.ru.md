---
title: "Claude Code: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 09-claude-code
part: 2
tags: [claude, claude-code, permissions, headless, ci]
versions: "Claude Code 2.1.332"
status: draft
updated: 2026-12-24
---

# Claude Code: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Claude Code — агент Anthropic, который работает над вашим проектом: читает файлы, правит код и запускает команды. Это тот же цикл tool use, но с готовым набором инструментов. Раз агент может менять файлы и выполнять команды, главный вопрос — что ему разрешено делать без подтверждения. Модуль объясняет установку, первый запуск, режимы разрешений, команды сессии и формулировку задач; сквозной сценарий на Python моделирует режимы разрешений для записи файла и проверку формулировки задачи. Опирается на [модуль 07](../07-tool-use/basics.ru.md) (цикл инструментов, который здесь уже реализован), [модуль 08](../08-mcp/basics.ru.md) (подключение MCP-серверов командой `/mcp`) и на основы [Git](../../../git/overview.ru.md): работа в репозитории делает любые правки видимыми и обратимыми.

К концу модуля читатель умеет:

- установить Claude Code и запустить интерактивный сеанс или один запрос;
- объяснить режимы разрешений и выбрать подходящий;
- пользоваться основными командами сеанса;
- формулировать задачу с целью и способом проверки.

## Как проверялся материал

Команды запускались в Claude Code 2.1.332 на Windows с изолированным каталогом настроек. Вместо API отвечала локальная заглушка, которая по сценарию «просила» инструменты. Поэтому проверено поведение самой программы (права, коды выхода, форматы), а не ответы модели. Интерактивные команды, IDE и GitHub Actions описаны по документации.

## Что это

Claude Code — агент от Anthropic, работающий с вашим проектом: читает файлы, правит код, запускает команды. Это тот же цикл из [tool use](../07-tool-use/overview.ru.md), где инструменты уже готовы.

## Установка

| Система | Команда |
|---|---|
| macOS, Linux, WSL | `curl -fsSL https://claude.ai/install.sh \| bash` |
| Windows PowerShell | `irm https://claude.ai/install.ps1 \| iex` |
| Homebrew | `brew install --cask claude-code` |
| WinGet | `winget install Anthropic.ClaudeCode` |

Homebrew и WinGet сами не обновляют программу. Нужен вход по подписке или ключ API.

## Первый запуск

```bash
cd my-project
claude                       # interactive session
claude -p "Explain what this repository does"      # one answer, then exit
```

## Права доступа

Перед рискованным действием Claude Code спрашивает разрешение. В режиме по умолчанию чтение и безопасные команды вроде `ls` проходили без вопроса, а `touch` и запись файла требовали одобрения.

| Режим | Запись файла в проекте |
|---|---|
| `default` (в интерфейсе Manual) | спрашивает |
| `acceptEdits` | разрешает |
| `plan` | отклоняет: только исследование и план |
| `dontAsk` | отклоняет всё, что потребовало бы вопроса |
| `auto` | решает классификатор |
| `bypassPermissions` | разрешает; только в изолированной среде |

Режим переключают `Shift+Tab` или флагом `--permission-mode`.

## Полезные команды в сессии

| Команда | Что делает |
|---|---|
| `/init` | создаёт `CLAUDE.md` |
| `/clear`, `/compact` | новый разговор; сжатие текущего |
| `/context` | что занимает контекст |
| `/permissions`, `/model`, `/mcp` | права, модель, серверы MCP |
| `/resume`, `/rewind` | вернуться к сессии; откатить правки и разговор |
| `Esc` | прервать, не теряя сделанного |
| `@file`, `!cmd` | упомянуть файл; выполнить команду самому |

## Как формулировать задачу

- Дайте цель и способ проверки: «почини тест X, запусти `npm test`».
- Для крупных изменений начните с режима plan.
- Работайте в git: так видно и легко откатить всё.

## Частые ошибки новичков

- Включить `bypassPermissions` на рабочей машине.
- Вести всё в одной сессии: старый контекст мешает.
- Считать `/rewind` заменой git.

## Аналогия: стажёр в мастерской

Стажёру можно доверить посмотреть чертежи и измерить деталь без спроса, но резать металл он начинает только после вашего «да». В режиме «план» он только изучает и предлагает, в режиме «принимать правки» работает со станком сам, а «обходить разрешения» оставляют для огороженного полигона, где ошибка ничего не сломает. Хорошее задание стажёру содержит цель и способ проверки: «выточи деталь и сверь размер».

```mermaid
flowchart TD
  A[agent wants to act] --> R{read or safe command?}
  R -->|yes| OK[run without asking]
  R -->|no: write a file| M{mode}
  M -->|default| ASK[ask the user]
  M -->|acceptEdits, bypassPermissions| ALLOW[allow]
  M -->|plan, dontAsk| REF[refuse]
  M -->|auto| CL[classifier decides]
```

## Сценарий: режимы разрешений и формулировка задачи

Словарь `WRITE_POLICY` содержит поведение записи файла проекта в каждом режиме по таблице этого модуля. `decide` разрешает чтение сразу, запись определяет режим, а всё, чего в таблице нет, получает осторожное «спросить»; для чтения в режимах, кроме `default`, сценарий предполагает «разрешено» — таблица этого не утверждает. `review_task` — упрощённая проверка, что в задаче есть цель и способ проверки. Скрипт `perms.py` использует только стандартную библиотеку (Python 3.13); настоящий Claude Code устанавливается и запускается отдельно:

```python
READ_ONLY = {"read_file", "list_dir", "ls"}       # reading and safe commands ran without asking (module text)

# What the module's table says about WRITING a project file in each mode.
WRITE_POLICY = {
    "default": "ask",
    "acceptEdits": "allow",
    "plan": "refuse",
    "dontAsk": "refuse",              # refuses anything that would prompt
    "auto": "classifier decides",
    "bypassPermissions": "allow",     # isolated environments only
}

def decide(mode, action):
    if action in READ_ONLY:
        return "allow"
    if action == "write_file":
        return WRITE_POLICY[mode]
    return "ask"                       # anything not covered by the table: be careful and ask

for mode in WRITE_POLICY:
    print(f"{mode:18} read={decide(mode, 'read_file'):6} write={decide(mode, 'write_file')}")

# A good task states a goal and a way to check it.
def review_task(text):
    t = text.lower()
    has_goal = any(w in t for w in ("fix", "add", "explain", "refactor", "rename"))
    has_check = any(w in t for w in ("run ", "test", "verify", "make sure"))
    notes = []
    if not has_goal: notes.append("state the goal")
    if not has_check: notes.append("add a check (for example, run the tests)")
    return notes or ["ok"]

for task in ("make it better", "fix test_total and run pytest", "refactor the cart module"):
    print(f"{task!r:35}", review_task(task))
```

```text
default            read=allow  write=ask
acceptEdits        read=allow  write=allow
plan               read=allow  write=refuse
dontAsk            read=allow  write=refuse
auto               read=allow  write=classifier decides
bypassPermissions  read=allow  write=allow
'make it better'                    ['state the goal', 'add a check (for example, run the tests)']
'fix test_total and run pytest'     ['ok']
'refactor the cart module'          ['add a check (for example, run the tests)']
```

### Разбор

- Режимы: в `default` запись требует подтверждения, в `acceptEdits` и `bypassPermissions` разрешена сразу, в `plan` и `dontAsk` отвергается, а в `auto` решает классификатор. `bypassPermissions` включают только в изолированной среде: контейнере или одноразовой виртуальной машине.
- Задачи: «make it better» не содержит ни цели, ни проверки; «fix test_total and run pytest» проходит; «refactor the cart module» имеет цель, но не способ убедиться, что поведение не изменилось. Хорошая формулировка сокращает число уточняющих вопросов и итераций.

## Когда что использовать

| Режим | Подходит | Не подходит, лучше |
|---|---|---|
| `default` | знакомство, чувствительный репозиторий | рутинная серия правок: лишние подтверждения |
| `plan` | изучить и спланировать большое изменение | нужно сразу внести правку |
| `acceptEdits` | правки принимаются, а команды всё равно проверяются | неизвестный код без Git |
| `auto` | длинные задачи с проверкой классификатором | требуется ручная проверка каждого шага |
| `bypassPermissions` | изолированная одноразовая среда | рабочая машина с важными данными |

Сравнение: помощники в IDE предлагают правки, а Claude Code сам выполняет цикл «прочитать — изменить — запустить — проверить»; поэтому для него важны Git, тесты и права. Постоянные правила проекта пишутся в `CLAUDE.md` ([модуль 10](../10-memory/basics.ru.md)), расширения — навыки и хуки ([модуль 11](../11-skills-and-hooks/basics.ru.md)).

## Попробуйте сами

1. Вызовите `decide("plan", "write_file")`. Что вернётся и зачем нужен такой режим?
2. Что вернёт `decide("default", "git_push")`?
3. Проверьте задачу «add a discount to total and run the tests».

<details>
<summary>Ответы</summary>

1. `refuse`: в режиме плана агент изучает и планирует, но не меняет файлы — удобно для крупного изменения, которое сначала нужно согласовать.
2. `ask`: действие не покрыто таблицей чтения и записи, поэтому сценарий осторожно спрашивает; настоящие правила для команд настраиваются отдельно через `/permissions`.
3. `['ok']`: есть цель («add») и проверка («the tests»).

</details>

## Итоги

- Claude Code — агент с готовыми инструментами чтения, правки файлов и запуска команд.
- Режим разрешений определяет, что делается без подтверждения; опасные режимы включают только в изолированной среде.
- Работают в Git, чтобы любую правку можно было увидеть и откатить.
- Задача содержит цель и способ проверки; большие изменения начинают в режиме плана.

**Дальше:** чтобы агент не получал одни и те же объяснения в каждой сессии, правила проекта записывают в память — в модуле [«Память и CLAUDE.md»](../10-memory/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [10 · CLAUDE.md и память](../10-memory/overview.ru.md)

## Источники

- [Overview and installation](https://code.claude.com/docs/en/overview)
- [Permission modes](https://code.claude.com/docs/en/permission-modes)
- [Commands](https://code.claude.com/docs/en/commands)
