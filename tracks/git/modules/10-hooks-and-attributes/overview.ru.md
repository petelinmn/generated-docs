---
title: "Хуки и атрибуты"
lang: ru
track: git
kind: module
doc: overview
slug: 10-hooks-and-attributes
part: 2
levels: [1, 2, 3, 4]
tags: [git, hooks, pre-commit, gitattributes, line-endings, crlf, filters]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Хуки и атрибуты

🌐 **Русский** · [English](overview.en.md)

> Модуль: как автоматизировать действия при операциях Git (хуки) и как управлять тем, как Git обращается с файлами (`.gitattributes`: переводы строк, фильтры, драйверы).

## Коротко

**Хуки** — исполняемые скрипты, которые Git запускает в определённые моменты (перед коммитом, после слияния, перед отправкой). Они проверяют сообщения, запрещают секреты, запускают линтеры. **Атрибуты** — правила в `.gitattributes`, которые говорят Git, как обращаться с конкретными путями: считать ли файл текстом, какие концы строк использовать, как сравнивать и сливать, что исключить из архива.

## Ключевые идеи

- Хуки лежат в `.git/hooks` и **не передаются** при `clone`; для команды их кладут в репозиторий и подключают через `core.hooksPath`.
- Хук-«страж» (`pre-commit`, `commit-msg`, `pre-push`) отменяет операцию кодом возврата не ноль; `--no-verify` его пропускает.
- Серверные хуки (`pre-receive`, `update`, `post-receive`) — единственный обязательный контроль; клиентские можно обойти.
- Хук должен быть исполняемым, иначе Git его молча (точнее, с подсказкой) игнорирует.
- `.gitattributes` версионируется и действует для всех, в отличие от личных настроек `core.autocrlf`.
- `* text=auto` и `.gitattributes` с `eol=` — надёжный способ сохранить единые концы строк.
- Фильтры (`clean`/`smudge`) и драйверы (`diff`, `merge`) расширяют Git своими командами.

## Минимальный пример

```console
$ cat .git/hooks/pre-commit
#!/bin/sh
if git diff --cached --name-only | grep -q '\.env$'; then
  echo "pre-commit: refusing to commit a .env file" >&2
  exit 1
fi
$ git add .env
$ git commit -m "add env"; echo "exit $?"
pre-commit: refusing to commit a .env file
exit 1
$ git commit --no-verify -m "add env anyway"; echo "exit $?"
[main 1d56791] add env anyway
 1 file changed, 1 insertion(+)
 create mode 100644 .env
exit 0
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| Не пустить `.env` или секрет в коммит | `pre-commit` (и сканер на сервере) |
| Единый формат сообщений | `commit-msg` |
| Проверка перед отправкой | `pre-push` |
| Обязательная политика для всех | серверный хук / защита веток |
| Единые концы строк в команде | `.gitattributes` |
| Двоичные файлы без бессмысленного diff | `binary` / `-diff` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | хуки `pre-commit` и `commit-msg`, `core.hooksPath`, `text=auto` |
| [2. Продвинутая теория](advanced.ru.md) | `pre-push`, общие хуки, `eol`, `export-ignore`, `check-attr` |
| [3. Экспертная теория](expert.ru.md) | список хуков и атрибутов, фильтры и драйверы, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn git 10-hooks-and-attributes level 5` |
| 6. Тесты | пока не созданы — `/learn git 10-hooks-and-attributes level 6` |

## Связанные материалы

- Раньше: [01 · Основы Git](../01-basics/overview.ru.md), [03 · Удалённые репозитории](../03-remotes/overview.ru.md)
- Секреты в репозитории: [Безопасность приложений: секреты](../../../application-security/modules/09-secrets-and-configuration/overview.ru.md)
- Проверки в конвейере: [CI/CD: Git для CI/CD](../../../cicd/modules/02-git-workflows/overview.ru.md)
- Концы строк в Linux и Windows: [Linux: основы shell](../../../linux/modules/03-shell-basics/overview.ru.md)
- Подписи коммитов: [15 · Подписи и безопасность](../15-signing-and-security/overview.ru.md)
