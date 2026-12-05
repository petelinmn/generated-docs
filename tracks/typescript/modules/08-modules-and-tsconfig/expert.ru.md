---
title: "Модули и tsconfig: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 08-modules-and-tsconfig
part: 1
tags: [typescript,modules,esm,commonjs,tsconfig,module-resolution,verbatim-module-syntax,project-references]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Модули и tsconfig: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Опция | Назначение | Замечания |
|---|---|---|
| `module` | формат выходных модулей | `nodenext`, `esnext`, `commonjs` и др. |
| `moduleResolution` | как искать файлы по пути импорта | `nodenext`, `bundler`; `node10` удалено |
| `target` | версия JavaScript на выходе | `esnext` в стартовом `tsconfig` |
| `lib` | типы встроенных API | |
| `types` | подключаемые пакеты `@types` | по умолчанию пуст |
| `strict` | набор строгих проверок | включён по умолчанию |
| `noEmit` | не писать файлы | только проверка |
| `outDir`, `rootDir` | куда и откуда писать | структура папок сохраняется |
| `declaration`, `declarationMap` | `.d.ts` и их карты | нужны библиотекам |
| `sourceMap` | карты исходников | для отладки |
| `paths` | псевдонимы путей | `tsc` не переписывает вывод |
| `baseUrl` | — | удалено в TypeScript 7 |
| `resolveJsonModule` | импорт `.json` | в `nodenext` нужен `with { type: "json" }` |
| `verbatimModuleSyntax` | точное сохранение импортов | требует `import type` |
| `isolatedModules` | запрет конструкций, не компилируемых по одному файлу | |
| `erasableSyntaxOnly` | только стираемый синтаксис | `enum`, параметры-свойства запрещены |
| `rewriteRelativeImportExtensions` | `./a.ts` → `./a.js` при выводе | |
| `moduleDetection` | что считать модулем | `force` — любой файл |
| `noUncheckedSideEffectImports` | проверять `import "x"` | см. подвохи |
| `composite`, `references` | проекты и `tsc -b` | |
| `extends` | наследование конфигурации | дочерние опции перекрывают базовые |

Опции, которые не удалось проверить в TypeScript 7.0.2, в таблицу не включены; полный список — в [TSConfig Reference](https://www.typescriptlang.org/tsconfig/).

> ⚠️ Проверить: значения `target`/`lib` по умолчанию в TypeScript 7.0.2 (в таблице указано только значение из `tsc --init`).

## Внутреннее устройство

Компилятор строит граф модулей от файлов, перечисленных в `files`/`include`, и по `moduleResolution` находит каждый импортируемый файл. Затем он проверяет типы всего графа и, если `noEmit` не включён, для каждого файла пишет JavaScript и `.d.ts`. `tsc` не бандлит и не переписывает пути (кроме расширений при `rewriteRelativeImportExtensions`): он лишь проверяет их и сохраняет в выводе как есть. Режим `tsc -b` хранит информацию о предыдущей сборке в файлах `.tsbuildinfo` и пересобирает только изменившиеся проекты.

## Подвохи

- **Импорт ради побочного эффекта проверяется.** `import "./nothing.js"` на несуществующий файл даёт ошибку TS2882 (опция `noUncheckedSideEffectImports` включена по умолчанию в TypeScript 7.0.2):

```text
t.ts(1,8): error TS2882: Cannot find module or type declarations for side-effect import of './nothing.js'.
```

- **Режим «скрипта».** Без `import`/`export` и без `moduleDetection: "force"` два файла объявляют общие глобальные имена:

`b.ts`:

```ts
const x = 2;
```

```ts
const x = 1;
```

```text
b.ts(1,7): error TS2451: Cannot redeclare block-scoped variable 'x'.
main.ts(1,7): error TS2451: Cannot redeclare block-scoped variable 'x'.
```

- **`import.meta` доступен не везде.** `import.meta.dirname` и `import.meta.filename` в Node.js 24 работают в ESM; при `module: commonjs` компилятор выдаёт ошибку:

```ts
console.log(typeof import.meta.dirname, import.meta.filename.endsWith("main.ts"));
```

```text
string true
```

```ts
export const url = import.meta.url;
```

```text
main.ts(1,20): error TS1343: The 'import.meta' meta-property is only allowed when the '--module' option is 'es2020', 'es2022', 'esnext', 'system', 'node16', 'node18', 'node20', or 'nodenext'.
```

- **`paths` не меняет вывод.** После компиляции в `dist/` остаётся `@lib/util.js`, который Node.js не найдёт.
- **Расширение — выходное.** В `.ts`-файле импорт `./util.js` ссылается на `util.ts`; забыть об этом — самая частая ошибка при переходе на ESM.
- **`type` в `package.json` влияет на тип файла.** Один и тот же `.ts` в папках с разным `type` компилируется в разные форматы.

## Компромиссы и альтернативы

- **`nodenext` или `bundler`:** `nodenext` честно моделирует Node.js, `bundler` удобнее, но допускает пути, которые Node.js не найдёт.
- **`tsc` или транспайлер:** esbuild, tsx и SWC быстрее, но не проверяют типы — их сочетают с `tsc --noEmit`.
- **Псевдонимы `paths` или workspaces:** псевдонимы требуют поддержки в сборщике, пакеты workspaces работают без неё (см. модуль 16).

## Вопросы с собеседований

<details><summary>1. Почему при `nodenext` пишут `./util.js`, а не `./util.ts`?</summary>

Узел загружает выходной файл, поэтому в пути стоит расширение выходного файла; компилятор сопоставляет `.js` с исходным `.ts`.

→ [основы](basics.ru.md#расширения-в-путях)

</details>

<details><summary>2. Что делает `import type`?</summary>

Подключает только тип: импорт стирается из JavaScript, использовать его как значение нельзя.

→ [основы](basics.ru.md#import-type-и-export-type)

</details>

<details><summary>3. Чем `nodenext` отличается от `bundler`?</summary>

`nodenext` следует правилам Node.js (расширения обязательны), `bundler` — правилам бандлеров (расширения необязательны).

→ [продвинутая теория](advanced.ru.md#module-и-moduleresolution)

</details>

<details><summary>4. Как определяется формат файла при `nodenext`?</summary>

Расширением (`.mts` — ESM, `.cts` — CommonJS) или полем `type` ближайшего `package.json` для `.ts`.

→ [продвинутая теория](advanced.ru.md#формат-модуля-esm-и-commonjs)

</details>

<details><summary>5. Зачем `verbatimModuleSyntax`?</summary>

Требует `import type` для типов и сохраняет остальные импорты как есть, чтобы транспайлеры не анализировали соседние файлы.

→ [продвинутая теория](advanced.ru.md#verbatimmodulesyntax-и-isolatedmodules)

</details>

<details><summary>6. Что запрещает `isolatedModules`?</summary>

Конструкции, которые нельзя скомпилировать по одному файлу, например реэкспорт типа без `type`.

→ [продвинутая теория](advanced.ru.md#verbatimmodulesyntax-и-isolatedmodules)

</details>

<details><summary>7. Переписывает ли `tsc` псевдонимы из `paths`?</summary>

Нет: в выходных файлах остаются исходные пути, псевдонимы должен понимать сборщик или загрузчик.

→ [продвинутая теория](advanced.ru.md#paths-и-псевдонимы)

</details>

<details><summary>8. Что даёт `erasableSyntaxOnly`?</summary>

Запрещает синтаксис, который нельзя получить простым стиранием типов (`enum`, параметры-свойства), чтобы Node.js мог запускать `.ts` напрямую.

→ [продвинутая теория](advanced.ru.md#erasablesyntaxonly-и-запуск-без-сборки)

</details>

<details><summary>9. Что значит `strict` по умолчанию в TypeScript 7?</summary>

Строгие проверки включены без настройки: неявный `any` даёт ошибку.

→ [основы](basics.ru.md#tsconfigjson-с-чего-начать)

</details>

<details><summary>10. Почему `process` не найден без `types`?</summary>

В TypeScript 7 `types` по умолчанию пуст, пакет `@types/node` нужно подключить явно.

→ [основы](basics.ru.md#tsconfigjson-с-чего-начать)

</details>

<details><summary>11. Что делает `tsc --showConfig`?</summary>

Печатает итоговую конфигурацию с учётом `extends` и выведенных значений.

→ [основы](basics.ru.md#tsconfigjson-с-чего-начать)

</details>

<details><summary>12. Зачем `composite` и `tsc -b`?</summary>

Позволяют собирать проекты по `references` в порядке зависимостей и пропускать неизменившиеся.

→ [продвинутая теория](advanced.ru.md#проекты-composite-и-tsc--b)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [15 · Файлы деклараций](../15-declaration-files/overview.ru.md)
- [16 · Сборка и монорепозитории](../16-build-and-monorepos/overview.ru.md)
- [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md)

## Источники

- [TypeScript: TSConfig Reference](https://www.typescriptlang.org/tsconfig/)
- [TypeScript: Modules Reference](https://www.typescriptlang.org/docs/handbook/modules/reference.html)
- [TypeScript: Project References](https://www.typescriptlang.org/docs/handbook/project-references.html)
