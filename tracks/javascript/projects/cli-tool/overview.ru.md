---
title: "Проект: CLI-утилита на Node.js"
lang: ru
track: javascript
kind: project
doc: overview
slug: cli-tool
part: 2
tags: [cli, nodejs, npm, testing, packaging]
status: draft
updated: 2026-12-04
---

# Проект: CLI-утилита на Node.js

🌐 **Русский** · [English](overview.en.md)

> Пишем утилиту `wordstat`, которая считает слова в файлах и ставится через `npm`. Закрепляет модули, потоки и файлы, обработку ошибок и тестирование.

**Закрепляет модули:** [09 · Модули](../../modules/09-modules/overview.ru.md), [14 · Ошибки и отладка](../../modules/14-errors-and-debugging/overview.ru.md), [15 · Тестирование](../../modules/15-testing/overview.ru.md), [16 · Node.js: файлы, потоки, процессы](../../modules/16-nodejs-files-streams-processes/overview.ru.md)  
**Помогут материалы:** [Commander](../../libraries/commander/overview.ru.md)  
**Время:** ~4–6 ч

## Требования

### Обязательные

- Команда `wordstat [--top N] [--json] <файл…>`: топ слов с числом вхождений; без файлов читает stdin.
- Большие файлы читаются потоком, а не целиком в память.
- Ошибки (нет файла, нет прав) — сообщение в stderr и ненулевой код выхода, без трейсбэка для пользователя.
- `package.json` с полем `bin`, shebang в точке входа; запуск после `npm link`.
- Тесты на `node:test`: счёт слов отделён от ввода-вывода и тестируется отдельно.

### Дополнительные

- Подсчёт по нескольким файлам параллельно.
- Флаг `--ignore-case` и список стоп-слов из файла.
- Цветной вывод с отключением при перенаправлении.

## Архитектура

```mermaid
flowchart LR
    A[argv] --> P[Argument parsing]
    P --> R[Stream reader: files / stdin]
    R --> C[countWords]
    C --> F[Formatter: table / JSON]
    F --> O[stdout]
    P --> E[stderr + exit code]
```

`countWords` — чистая функция над строкой или потоком: она и тестируется.

## Этапы

1. Каркас пакета и точка входа.
2. Разбор аргументов (встроенный `util.parseArgs`).
3. Чтение файлов и stdin потоком.
4. Подсчёт и формат вывода.
5. Ошибки и коды выхода.
6. Тесты.
7. Дополнительно: параллельность, стоп-слова.
8. README и `npm link`.

## Критерии готовности

- `npm test` проходит.
- Пустой файл, несуществующий файл и stdin обработаны.
- `wordstat --json f.txt | node -e "JSON.parse(require('fs').readFileSync(0))"` работает (чистый stdout).
- `node_modules/` не в репозитории.

## Подсказки

<details><summary>Застрял на потоках</summary>

Читайте через `readline` над `fs.createReadStream`: он отдаёт строки по мере чтения, не загружая файл целиком ([16 · Файлы, потоки](../../modules/16-nodejs-files-streams-processes/overview.ru.md)).

</details>

## Решение

Ваш код — в [src/](src/).
