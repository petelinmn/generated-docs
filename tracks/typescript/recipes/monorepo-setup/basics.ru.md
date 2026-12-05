---
title: "Монорепозиторий: базовая теория"
lang: ru
track: typescript
kind: recipe
doc: basics
slug: monorepo-setup
part: 3
tags: [monorepo,npm-workspaces,project-references,composite,tsc-build,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, npm 11"
status: draft
updated: 2026-12-04
---

# Монорепозиторий: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Проверено на TypeScript 7.0.2, Node.js 24.15 и npm 11 (установка зависимостей — офлайн: пакеты рабочего пространства связываются локально).

## Структура

```text
.
├── package.json
├── tsconfig.json
├── tsconfig.base.json
└── packages
    ├── core
    │   ├── package.json
    │   ├── tsconfig.json
    │   └── src/index.ts
    └── app
        ├── package.json
        ├── tsconfig.json
        └── src/main.ts
```

## Корневые файлы

В корне — `package.json` с `workspaces` и скриптами, `tsconfig.json` только со ссылками и общий `tsconfig.base.json`:

```json
// package.json
{
  "name": "root",
  "private": true,
  "workspaces": [
    "packages/*"
  ],
  "scripts": {
    "build": "tsc -b",
    "clean": "tsc -b --clean"
  }
}
```

```json
// tsconfig.json
{
  "files": [],
  "references": [
    {
      "path": "./packages/core"
    },
    {
      "path": "./packages/app"
    }
  ]
}
```

```json
// tsconfig.base.json
{
  "compilerOptions": {
    "composite": true,
    "declaration": true,
    "module": "nodenext",
    "target": "es2023",
    "strict": true,
    "skipLibCheck": true,
    "types": []
  }
}
```

## Конфигурация пакета

Пакет наследует базовые настройки и указывает ссылки на зависимости (`composite` наследуется из базового файла):

```json
// packages/app/tsconfig.json
{
  "extends": "../../tsconfig.base.json",
  "compilerOptions": {
    "rootDir": "src",
    "outDir": "dist"
  },
  "include": [
    "src"
  ],
  "references": [
    {
      "path": "../core"
    }
  ]
}
```

## Сборка и запуск

`npm install` связывает пакеты, `npm run build` запускает `tsc -b`:

```console
$ npm install
added 2 packages
$ npm run build
$ node packages/app/dist/main.js
3
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутый уровень](advanced.ru.md)
- [16 · Сборка и монорепозитории](../../modules/16-build-and-monorepos/overview.ru.md)

## Источники

- [npm: Workspaces](https://docs.npmjs.com/cli/v11/using-npm/workspaces)
- [TypeScript: Project References](https://www.typescriptlang.org/docs/handbook/project-references.html)
- [TSConfig: extends](https://www.typescriptlang.org/tsconfig/#extends)
