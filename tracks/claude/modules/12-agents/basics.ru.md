---
title: "Агенты и subagents: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 12-agents
part: 2
tags: [claude, agents, subagents, agent-sdk, managed-agents]
versions: "Claude Code 2.1.332; claude-agent-sdk 0.2.189; anthropic 2.14.0; managed-agents-2026-04-01"
status: draft
updated: 2026-12-24
---

# Агенты и subagents: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [07 · Tool use](../07-tool-use/overview.ru.md), [09 · Claude Code](../09-claude-code/overview.ru.md)

## О чём этот модуль

Когда задача велика, один разговор забивается промежуточными результатами: десятками прочитанных файлов и выводов поиска. Субагент решает это: помощник с собственным контекстом получает часть работы и возвращает только короткий отчёт. Модуль объясняет, что такое агент, когда он не нужен, как описать субагента и что он видит; сквозной сценарий на Python сравнивает размеры контекстов основного агента и субагента. Опирается на [модуль 07](../07-tool-use/basics.ru.md) (цикл «модель — инструмент»), [модуль 09](../09-claude-code/basics.ru.md) и [модуль 11](../11-skills-and-hooks/basics.ru.md): субагент описывается файлом, как навык.

К концу модуля читатель умеет:

- отличать агента от обычного кода с вызовами модели;
- описать субагента файлом с `description`, `tools` и `model`;
- сформулировать задачу так, чтобы субагенту хватило контекста;
- выбрать между агентом и фиксированной цепочкой шагов.

## Как проверялся материал

Subagents запускались в Claude Code 2.1.332, Agent SDK — пакетом `claude-agent-sdk` 0.2.189. Вместо API отвечала локальная заглушка: она по сценарию запрашивала инструменты и записывала запросы. Managed Agents требуют настоящего API: проверены только формы запросов SDK.

## Что такое агент

Агент — это модель в цикле с инструментами: она сама решает следующий шаг, пока задача не сделана. Не всё должно быть агентом: если шаги известны заранее, обычный код дешевле и предсказуемее.

## Subagent

**Subagent** — помощник со своим контекстом, которому основной агент поручает часть работы и получает назад только отчёт. Так длинный поиск не засоряет основной разговор.

`.claude/agents/reviewer.md`:

```markdown
---
name: reviewer
description: Reviews code for bugs. Use after code changes.
tools: Read, Grep, Glob
model: haiku
---

You are a careful reviewer. Report concrete defects with file and line.
```

- `description` говорит основному агенту, когда его звать.
- `tools` ограничивает инструменты, `model` выбирает модель.
- Попросить явно: «пусть reviewer проверит изменения».

## Что видит subagent

| Получает | Не получает |
|---|---|
| свой системный промпт и задание | историю основного разговора |
| `CLAUDE.md` (кроме встроенных Explore и Plan) | |

Значит, всё нужное должно быть в самом задании.

## Встроенные

- `Explore` — поиск по коду без правок
- `Plan` — исследование для плана
- `general-purpose` — все инструменты

## Частые ошибки новичков

- Делегировать пустяк: у каждого subagent свой расход токенов.
- Задание без контекста: «проверь это».
- Верить отчёту без проверки.

## Аналогия: поручение сотруднику в соседнем кабинете

Руководитель просит коллегу из соседнего кабинета найти в архиве все договоры с оговоркой. Коллега перебирает папки и возвращает одну записку со списком. Руководитель не читал архив и не знает, что коллега видел, поэтому поручение должно быть самодостаточным: «проверь это» не сработает.

```mermaid
flowchart TD
  U[user task] --> M[main agent: short context]
  M -->|task text only| S[subagent: own context]
  S --> G[grep]
  S --> R[read files]
  G --> S
  R --> S
  S -->|short report| M
  M --> A[answer]
```

## Сценарий: отчёт вместо истории поиска

`FILES` — шесть учебных файлов, в одном из них комментарий `TODO`. Класс `Agent` хранит собственную историю `context`. Функция `subagent_search` — запрограммированная «модель»: ищет, читает все найденные файлы и возвращает строку. В основной контекст попадает только отчёт. Скрипт `agents.py` использует только стандартную библиотеку (Python 3.13); настоящий субагент вызывает модель по API:

```python
"""A main agent delegates a search to a subagent that has its own context."""

FILES = {f"src/mod{i}.py": ("def f():\n    return 1\n" * 40 + ("# TODO fix\n" if i == 3 else "")) for i in range(6)}

def tool_grep(pattern):
    return [name for name, text in FILES.items() if pattern in text]

def tool_read(name):
    return FILES[name]

class Agent:
    def __init__(self, name, system, tools):
        self.name, self.system, self.tools = name, system, tools
        self.context = [("system", system)]   # its own history

    def size(self):
        return sum(len(text) for _, text in self.context)

def subagent_search(task):
    """Scripted 'model': greps, reads every hit, returns only a short report."""
    sub = Agent("searcher", "You search code and report briefly.", ["grep", "read"])
    sub.context.append(("user", task))             # the task is all it knows
    hits = tool_grep("TODO")
    sub.context.append(("tool", str(hits)))
    for hit in hits:
        sub.context.append(("tool", tool_read(hit)))   # big output stays here
    return f"TODO found in {', '.join(hits)}", sub

main = Agent("main", "You are the main agent.", ["Agent"])
main.context.append(("user", "Find the TODO and tell me where it is."))
report, sub = subagent_search("Find files containing 'TODO' in src/ and report their names.")
main.context.append(("tool", report))              # only the report comes back

print("report:", report)
print("main context chars:", main.size())
print("subagent context chars:", sub.size())
print("main sees history of subagent:", any("def f" in t for _, t in main.context))
```

```text
report: TODO found in src/mod3.py
main context chars: 86
subagent context chars: 1001
main sees history of subagent: False
```

### Разбор

- Отчёт `TODO found in src/mod3.py` содержит ровно ответ. В основном контексте 86 символов, в контексте субагента 1001: все прочитанные файлы остались там.
- `main sees history of subagent: False`: основной агент не видит прочитанного и судит только по отчёту. Из этого следуют два правила: задача для субагента самодостаточна, а отчёт проверяют, прежде чем на него полагаться.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| широкий поиск по коду с большим выводом | субагент | читать всё в основном разговоре |
| шаги заранее известны | обычный код или скрипт | агент: дороже и менее предсказуем |
| одна мелкая правка | основной агент | субагент: лишние токены |
| независимая проверка результата | субагент с ограниченными `tools` | тот же контекст, что писал код |

Сравнение: фиксированная цепочка вызовов модели (например, RAG из [модуля 06](../06-documents-and-citations/basics.ru.md)) выполняет заданные шаги, а агент выбирает шаги сам. Протокол инструментов — [MCP](../08-mcp/basics.ru.md).

## Попробуйте сами

1. Добавьте в `FILES` второй файл с `TODO`. Как изменится отчёт и размер основного контекста?
2. Замените образец поиска на `FIXME`. Что вернёт субагент?
3. Почему субагенту с инструментами `Read, Grep, Glob` нельзя поручить правку файла?

<details>
<summary>Ответы</summary>

1. Отчёт перечислит оба файла, а основной контекст вырастет на длину второго имени; контекст субагента вырастет сильнее, потому что он прочитает и второй файл.
2. Список находок пуст: отчёт `TODO found in ` без имён, а субагент ничего не читает. Хороший субагент сообщил бы явно, что ничего не найдено.
3. Поле `tools` ограничивает его инструменты: среди них нет записи файлов, поэтому такой субагент годится для проверки и поиска.

</details>

## Итоги

- Агент — модель в цикле с инструментами; если шаги известны, обычный код дешевле и предсказуемее.
- Субагент имеет собственный контекст и возвращает короткий отчёт.
- Он видит только свой промпт, задачу и `CLAUDE.md` (кроме встроенных Explore и Plan), но не историю основного разговора.
- Мелочи не делегируют, задачу формулируют целиком, отчёт проверяют.

**Дальше:** как удержать в окне модели большой объём материала — в модуле [«Длинный контекст»](../13-long-context/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [11 · Skills и hooks](../11-skills-and-hooks/basics.ru.md)

## Источники

- [Subagents](https://code.claude.com/docs/en/sub-agents)
