---
title: "Bash-скрипты"
lang: ru
track: linux
kind: module
doc: overview
slug: 09-bash-scripting
part: 2
levels: [1, 2, 3, 4]
tags: [linux,bash,shell-scripting,set-e,pipefail,trap,shellcheck,getopts,quoting]
versions: "Ubuntu 26.04 LTS, GNU bash 5.3.9, ShellCheck 0.11.0"
status: draft
updated: 2026-12-28
---

# Bash-скрипты

🌐 **Русский** · [English](overview.en.md)

> Скрипт — это команды, записанные в файл: способ превратить ручную работу в повторяемую и проверяемую.

## Коротко

Bash-скрипт — текстовый файл с `#!/usr/bin/env bash` в первой строке. В нём есть переменные, условия, циклы, функции и аргументы командной строки. Надёжные скрипты начинаются с `set -euo pipefail`, всегда заключают подстановки в кавычки, прибираются через `trap` и проверяются `shellcheck`.

## Ключевые идеи

- **Кавычки решают всё:** `"$var"` не делится на слова и не раскрывает шаблоны.
- **`[[ … ]]` вместо `[ … ]`** в Bash: меньше сюрпризов с пустыми значениями и шаблонами.
- **`set -euo pipefail`:** выход при ошибке, ошибка на необъявленной переменной, ошибка конвейера. У `set -e` есть исключения, их надо знать.
- **Функции** возвращают код выхода; значения передают через `echo` и `$(…)`.
- **`trap … EXIT`** прибирает за скриптом при любом выходе.
- **`getopts`** разбирает флаги.
- **`shellcheck`** находит типичные ошибки до запуска.

## Минимальный пример

```bash
#!/usr/bin/env bash
set -euo pipefail
name="${1:-world}"
echo "hello, $name"
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Задача | Выбор |
|---|---|
| Склеить несколько команд, автоматизировать администрирование | Bash |
| Сложная логика, структуры данных, JSON/HTTP, тесты | Python или другой язык |
| Нужна переносимость на минимальные системы (Alpine, BusyBox) | POSIX `sh`, без башизмов |

- ❌ Если скрипт перерос ~100 строк и ветвится, подумайте о другом языке.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | переменные, условия, циклы, функции, аргументы |
| [2. Продвинутая теория](advanced.ru.md) | `set -euo pipefail`, `trap`, `getopts`, shellcheck |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn linux 09-bash-scripting level 5` |
| 6. Тесты | пока не создан — `/learn linux 09-bash-scripting level 6` |

## Связанные материалы

- Раньше: [03 · Основы shell](../03-shell-basics/overview.ru.md), [05 · Обработка текста](../05-text-processing/overview.ru.md), [06 · Процессы и сигналы](../06-processes/overview.ru.md)
- Дальше: [10 · Сеть](../10-networking/overview.ru.md)
- Контейнеры: [Docker: Dockerfile](../../../docker/modules/03-dockerfile/overview.ru.md) (`RUN` и `ENTRYPOINT` со скриптами)
- Скрипты как службы и по таймеру: [11 · systemd](../11-systemd/overview.ru.md)
- Скрипты в конвейерах: [CI/CD: что такое CI/CD](../../../cicd/modules/01-what-is-cicd/overview.ru.md), [основы GitHub Actions](../../../cicd/modules/03-github-actions-basics/overview.ru.md)
- [14 · Планирование задач](../../modules/14-scheduling-tasks/overview.ru.md)
- [Инструмент: jq](../../tools/jq/overview.ru.md)
- [Рецепт: скрипт бэкапа](../../recipes/backup-script/overview.ru.md)
