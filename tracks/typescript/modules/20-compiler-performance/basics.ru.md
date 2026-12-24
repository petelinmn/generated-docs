---
title: "Производительность компилятора: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 20-compiler-performance
part: 3
tags: [typescript,performance,extended-diagnostics,incremental,isolated-declarations,project-references,skip-lib-check]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Производительность компилятора: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запущены на TypeScript 7.0.2 и Node.js 24.15. Время и память из вывода убраны (они меняются от запуска к запуску), оставлены только счётчики. Абсолютные значения зависят от версии TypeScript и состава `lib`.

## О чём этот модуль

Проверка типов — работа, и на больших проектах она занимает заметное время: редактор «думает», CI ждёт. Прежде чем ускорять, нужно измерить: понять, чем занят компилятор — вашим кодом или чужими декларациями. Модуль показывает базовые приёмы: статистику `--extendedDiagnostics`, сокращение набора `lib`, `skipLibCheck` и инкрементальную проверку. Сквозной пример — проект из 301 файла, имитирующий модули магазина. Опирается на `tsconfig.json` и опции `lib` и `types` ([модуль 08](../08-modules-and-tsconfig/basics.ru.md)), файлы деклараций ([модуль 15](../15-declaration-files/basics.ru.md)) и сборку ([модуль 16](../16-build-and-monorepos/basics.ru.md)).

К концу модуля читатель умеет:

- прочитать вывод `--extendedDiagnostics`: файлы, строки, типы, время;
- понять, откуда берутся десятки тысяч строк в проекте из нескольких сотен;
- ограничить `lib` и `types` и включить `skipLibCheck`, зная цену;
- включить инкрементальную проверку и назначить файл `.tsbuildinfo`;
- отличать реальное ускорение от шума измерений.

## Измерение: --extendedDiagnostics

Флаг `--extendedDiagnostics` печатает статистику проверки: число файлов, строк, типов и инстанцирований, а также время и память. Для проекта из одного файла с настройками по умолчанию:

```console
$ npx tsc --extendedDiagnostics
Files:              68
Lines:           57173
Types:             342
Instantiations:      0
```

Почти 57 тысяч строк — это не ваш код, а встроенные декларации `lib`: по умолчанию подключаются в том числе DOM и родственные библиотеки.

## Меньше файлов: lib и types

Ограничьте `lib` тем, что реально нужно (для Node.js — `es2023`), и счётчики падают в разы:

```console
$ npx tsc --extendedDiagnostics
Files:              62
Lines:           11643
Types:             342
Instantiations:      0
```

Подробнее об опциях — в [модуле 08](../08-modules-and-tsconfig/overview.ru.md): в TypeScript 7 `types` по умолчанию пуст, поэтому пакеты `@types` не подключаются сами.

## skipLibCheck

Опция `skipLibCheck` пропускает проверку файлов `.d.ts` (в том числе из `node_modules`): проверка становится быстрее ценой того, что ошибки в декларациях остаются незамеченными (см. [модуль 15](../15-declaration-files/overview.ru.md)). В файле, созданном `tsc --init`, она включена.

## Инкрементальная сборка

Опция `incremental` записывает в файл `.tsbuildinfo` сведения о проверенных файлах, и следующий запуск проверяет только изменившееся. Путь файла задаёт `tsBuildInfoFile`:

```console
$ npx tsc -p .
$ ls .cache
.cache/app.tsbuildinfo
```

## Аналогия: ревизия склада

Проверка типов — ревизия склада. Сначала смотрят, из чего складывается работа: в вашем складе 300 стеллажей с вашим товаром, а ревизия по умолчанию заодно пересчитывает огромный соседний склад встроенных деклараций (DOM, десятки тысяч строк), хотя в Node.js он не нужен. Решения: не пересчитывать чужое (`lib`, `types`), не перепроверять упаковку чужого (`skipLibCheck`) и пересчитывать только изменившиеся стеллажи (`incremental`). Но сначала измерить: иначе можно ускорять то, что и так быстро.

```mermaid
flowchart LR
    M[tsc --extendedDiagnostics] --> A{what dominates?}
    A -->|Lines far above your code| L[lib, types]
    A -->|Check time of .d.ts| S[skipLibCheck]
    A -->|many unchanged files| I[incremental]
    A -->|your own types are slow| T[simplify types, see advanced level]
```

## Сценарий: проект из 301 файла: что даёт каждая настройка

Скрипт сгенерировал 300 модулей: каждый объявляет интерфейс и функцию, вызывающую функцию соседнего модуля, плюс `main.ts`. Проект проверяется с четырьмя вариантами настроек; все измерения выполнены на одной машине подряд, поэтому сравнивать можно порядок величин, а не последнюю цифру. Конфигурации:

```json
// tsconfig.json: the baseline (300 modules m0.ts ... m299.ts plus main.ts)
{
  "compilerOptions": {
    "module": "nodenext",
    "target": "es2023",
    "strict": true,
    "noEmit": true,
    "allowImportingTsExtensions": true
  },
  "include": ["src"]
}

// variant 2: add to compilerOptions
"lib": ["es2023"], "types": []

// variant 3: add to variant 2 (or to the baseline for variant 3b)
"skipLibCheck": true

// variant 4: add to variant 2
"incremental": true, "tsBuildInfoFile": ".cache/app.tsbuildinfo"
```

```text
$ npx tsc -p . --extendedDiagnostics            # baseline
Files:             368
Lines:           58973
Types:           36692
Instantiations:  39859
Memory used:    77500K
Check time:     0.510s
Total time:     0.718s

$ npx tsc -p t1.json --extendedDiagnostics      # variant 2: lib es2023, types []
Files:             362
Lines:           13443
Types:           11614
Instantiations:  13988
Memory used:    28277K
Check time:     0.051s
Total time:     0.187s

$ npx tsc -p t4.json --extendedDiagnostics      # variant 3b: baseline + skipLibCheck
Files:             368
Lines:           58974
Check time:     0.027s
Total time:     0.171s

$ npx tsc -p t3.json --extendedDiagnostics      # variant 4: first run
Files:                   362
Check time:           0.080s
Total time:           0.200s
$ ls .cache
app.tsbuildinfo
$ npx tsc -p t3.json --extendedDiagnostics      # second run, nothing changed
Total time:           0.173s
$ echo "// touched" >> src/m299.ts
$ npx tsc -p t3.json --extendedDiagnostics      # one file changed
Check time:           0.101s
Total time:           0.250s
```

### Разбор

- Базовая проверка читает 368 файлов и почти 59 тысяч строк, хотя собственного кода — 301 файл по нескольку строк. Остальное — встроенные файлы `lib`, подключаемые по умолчанию (DOM и другие). Среди них 36 692 типа и 39 859 инстанцирований: именно они, а не ваш код, определяют время (0,5 с проверки).
- Вариант 2 (`lib: ["es2023"]`, `types: []`) уменьшает строки до 13 443 и типы до 11 614, а время проверки — с 0,510 до 0,051 с. Память падает с 77 до 28 МБ. Файлы не исчезли (362): `lib` остаются, но намного меньше. Цена: нельзя использовать DOM-типы (`document`, `window`) в этом проекте; для Node.js это не нужно, а для браузерного кода `lib` должен включать `dom`.
- Вариант 3b (только `skipLibCheck: true` на базовой конфигурации) даёт время проверки 0,027 с без потери доступных типов: проверка `.d.ts` пропущена, а сами типы остаются. Цена — ошибки в декларациях (своих и из `node_modules`) остаются незамеченными ([модуль 15](../15-declaration-files/basics.ru.md)). Поэтому типичная настройка — `skipLibCheck: true` и осмысленный `lib`.
- Инкрементальный вариант записывает `.cache/app.tsbuildinfo`; здесь он не даёт видимого выигрыша (0,200 с на первом запуске, 0,173 с на втором, 0,250 с после правки одного файла): проект мал, а `tsc` 7 уже быстр, поэтому накладные расходы сопоставимы с выигрышем. Инкрементальность окупается на крупных проектах и вместе со ссылками между проектами (`tsc -b`, [продвинутый уровень](advanced.ru.md)).
- Измерение шумит: два запуска базовой конфигурации подряд дали 0,528 с и 0,318 с проверки. Один замер ничего не доказывает; нужно повторить 3–5 раз и смотреть на порядок величин и на счётчики (строки, типы), которые от запуска к запуску не меняются.

## Когда что использовать

| Симптом | Причина | Средство | Цена |
|---|---|---|---|
| десятки тысяч строк в `Lines` | лишние `lib` | `lib: ["es2023"]` | нет DOM-типов |
| долгая проверка `.d.ts` | чужие декларации | `skipLibCheck` | ошибки в `.d.ts` не видны |
| подключены ненужные `@types` | `types` | `types: ["node"]` | нужные перечислить |
| повторная проверка неизменного | нет кэша | `incremental`, `tsc -b` | файл `.tsbuildinfo` |
| сложные типы в вашем коде | рекурсия, большие объединения | упростить типы | см. продвинутый уровень |
| время в редакторе | большой проект | ссылки между проектами | структура проекта |

Сравнение: в TypeScript 7 компилятор написан на Go и работает заметно быстрее прежнего (на этом проекте полная проверка заняла доли секунды), поэтому настройки производительности нужны в основном крупным кодовым базам. Другие экосистемы решают ту же задачу своими кэшами: инкрементальная компиляция в .NET и Rust, `mypy --cache-dir` в Python ([Python: типы](../../../python/modules/01-environment/basics.ru.md)). Бандлеры (esbuild, Vite) типов не проверяют вовсе, поэтому быстры по другой причине ([модуль 16](../16-build-and-monorepos/basics.ru.md)).

## Попробуйте сами

1. Запустите `tsc --extendedDiagnostics` с настройкой `skipLibCheck: true` и без неё. Что изменится в счётчиках `Files` и `Lines`, а что во времени проверки?
2. Запустите базовую конфигурацию два раза подряд. Совпадают ли `Check time`, `Lines`, `Types`?
3. Замените `"lib": ["es2023"]` на `"lib": ["es2023", "dom"]`. Что произойдёт со счётчиками?

<details>
<summary>Ответы</summary>

1. Счётчики `Files` (368) и `Lines` (около 59 тысяч) практически не меняются: файлы читаются, как раньше. Проверка пропускает `.d.ts`, поэтому `Check time` падает с 0,5 с до 0,03 с (в этом проекте). Ускорение достигается пропуском проверки, а не уменьшением объёма.
2. Счётчики `Files`, `Lines`, `Types` одинаковы, а время различается (0,528 с и 0,318 с): время шумит, счётчики детерминированы. Поэтому для сравнения вариантов смотрят на счётчики и повторяют замер.
3. Строки и типы возвращаются к уровню базовой конфигурации (`Lines` 58 570, `Types` 36 649), а `Check time` — к 0,4–0,6 с: DOM-декларации составляют почти весь выигрыш варианта 2. Включайте `dom` только для кода браузера.

</details>

## Итоги

- Прежде чем ускорять проверку, измеряют: `--extendedDiagnostics` показывает файлы, строки, типы и время.
- Основной объём в небольшом проекте — встроенные `lib`; `lib` и `types` ограничивают лишнее.
- `skipLibCheck` ускоряет проверку, но скрывает ошибки в `.d.ts`.
- `incremental` окупается на больших проектах, а на малых его выигрыш может быть неразличим.
- Время шумит, счётчики стабильны: замер нужно повторять.

**Дальше:** настройки ускоряют проверку, но не отвечают на вопрос, как устроен промышленный проект целиком: строгие опции, линтер, проверка в CI, обновление зависимостей. Это тема последнего модуля пути — [«TypeScript в продакшене»](../21-typescript-in-production/basics.ru.md).

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)
- [16 · Сборка и монорепозитории](../16-build-and-monorepos/overview.ru.md)

## Источники

- [TypeScript Wiki: Performance](https://github.com/microsoft/TypeScript/wiki/Performance)
- [TSConfig: incremental](https://www.typescriptlang.org/tsconfig/#incremental)
- [TSConfig: skipLibCheck](https://www.typescriptlang.org/tsconfig/#skipLibCheck)
