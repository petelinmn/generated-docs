---
title: "Автоматизация репозитория с Claude Code"
lang: ru
track: claude
kind: recipe
doc: overview
slug: claude-code-workflow
part: 3
levels: [1, 2, 3, 4]
tags: [claude, claude-code, hooks, skills, ci]
versions: "Claude Code 2.1.337, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Автоматизация репозитория с Claude Code

🌐 **Русский** · [English](overview.en.md)

> Рецепт: настроить репозиторий так, чтобы Claude Code знал правила проекта, не трогал защищённое, не заканчивал с красными тестами и проверял pull request.

## Коротко

Четыре слоя: `CLAUDE.md` — знания о проекте; разрешения — что можно без вопроса и что нельзя; hooks — проверки, которые выполняются всегда; skills — повторяемые процедуры. Всё лежит в репозитории и действует для всей команды. Скрипты hooks проверены запуском: им подаётся такой же JSON на stdin, какой передаёт Claude Code.

## Ключевые идеи

- `CLAUDE.md` — просьба, hook — принуждение.
- Hook тестируется как обычная программа.
- Код 2 блокирует, код 1 — нет.
- Stop-hook обязан уметь остановиться.
- Битый `settings.json` в CI проходит молча — проверяйте его.

## Минимальный пример

```text
repo/
├── CLAUDE.md
└── .claude/
    ├── settings.json          permissions and hooks, in git
    ├── settings.local.json    personal, not in git
    ├── hooks/
    └── skills/release/SKILL.md
```

## Когда использовать и когда нет

| Что нужно | Чем сделать |
|---|---|
| Рассказать об архитектуре и командах | `CLAUDE.md` |
| Не спрашивать про тесты, запретить чтение секретов | разрешения |
| Гарантированно проверять | hook |
| Описать процедуру релиза | skill |
| Защитить ветку main | настройки репозитория, а не Claude Code |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | CLAUDE.md, разрешения, первый hook |
| [2. Продвинутая теория](advanced.ru.md) | skill, проверка тестов перед завершением, ревью в CI |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn claude claude-code-workflow level 5` |
| 6. Тесты | пока не создан — `/learn claude claude-code-workflow level 6` |

## Связанные материалы

- [10 · CLAUDE.md и память](../../modules/10-memory/overview.ru.md)
- [11 · Skills и hooks](../../modules/11-skills-and-hooks/overview.ru.md)
- [09 · Claude Code](../../modules/09-claude-code/overview.ru.md)
- [Claude Code как инструмент](../../libraries/claude-code/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)
