---
title: "Claude Code как инструмент: базовая теория"
lang: ru
track: claude
kind: library
doc: basics
slug: claude-code
part: 2
tags: [claude, claude-code, cli, automation, ide]
versions: "Claude Code 2.1.337"
status: draft
updated: 2026-12-07
---

# Claude Code как инструмент: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Установка, режимы разрешений и команды сессий разобраны в [модуле 09](../../modules/09-claude-code/basics.ru.md). Здесь — инструмент в целом.

## Где работает

| Поверхность | Особенности |
|---|---|
| Терминал | `claude`; полный набор возможностей |
| VS Code | diff в редакторе, `@`-упоминания, видит выделение |
| JetBrains | плагин поверх установленного CLI |
| Desktop-приложение | список параллельных сессий, просмотр diff с комментариями; macOS и Windows, Linux — beta |
| Облако (claude.ai/code) | задача выполняется на стороне Anthropic с клоном репозитория |
| GitHub Actions | `anthropics/claude-code-action@v1` |

> ⚠️ Проверить: редакторы, desktop, облако и GitHub Actions описаны по документации и не запускались.

## Первые команды

```bash
claude --version                 # 2.1.337 (Claude Code)
claude                           # interactive session in the current directory
claude "explain this project"    # interactive session with a first prompt
claude -p "what does main do?"   # print the answer and exit
claude -c                        # continue the latest conversation here
claude -r                        # pick a conversation to resume
claude doctor                    # check the installation
```

## Что общего у всех поверхностей

`CLAUDE.md`, настройки, разрешения, skills, hooks и MCP-серверы проекта описываются файлами в репозитории (`CLAUDE.md`, `.claude/`, `.mcp.json`). Личные настройки в домашнем каталоге остаются на вашей машине и в облачную сессию не попадают сами.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
