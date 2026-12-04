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

1. К
2. а
3. р
4. к
5. а
6. с
7.  
8. п
9. а
10. к
11. е
12. т
13. а
14.  
15. и
16.  
17. т
18. о
19. ч
20. к
21. а
22.  
23. в
24. х
25. о
26. д
27. а
28. .

## Критерии готовности

- `
- n
- p
- m
-  
- t
- e
- s
- t
- `
-  
- п
- р
- о
- х
- о
- д
- и
- т
- .

## Подсказки

<details><summary>Застрял на потоках</summary>

Читайте через `readline` над `fs.createReadStream`: он отдаёт строки по мере чтения, не загружая файл целиком ([16 · Файлы, потоки](../../modules/16-nodejs-files-streams-processes/overview.ru.md)).

</details>

## Решение

Ваш код — в [src/](src/).
