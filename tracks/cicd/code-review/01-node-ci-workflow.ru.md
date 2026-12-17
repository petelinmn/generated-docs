---
title: "01 · Workflow непрерывной интеграции для Node-проекта"
lang: ru
track: cicd
kind: code-review
doc: task
slug: 01-node-ci-workflow
part: 1
tags: [code-review]
versions: "GitHub Actions workflows; actionlint 1.7, PyYAML; nothing is run on GitHub"
status: draft
updated: 2026-12-16
---


# 01 · Workflow непрерывной интеграции для Node-проекта 🟢

🌐 **Русский** · [English](01-node-ci-workflow.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Первый workflow репозитория: проверка Node-проекта на каждый pull request и на каждую правку ветки `main`.

Требования:

- Если тесты упали, проверка красная и сборка не выполняется.
- Токен `GITHUB_TOKEN` получает только право читать код.
- Сторонние действия закреплены неизменяемой ссылкой (SHA коммита), чтобы их нельзя было подменить.
- Установка зависимостей воспроизводима (по `package-lock.json`) и кэшируется.
- Зависший шаг не держит раннер часами.

## Код

`.github/workflows/ci.yml`:

```yaml
name: CI
on: [push, pull_request]
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@master
      - uses: actions/setup-node@v4
        with:
          node-version: 22
      - run: npm install
      - run: npm test
        continue-on-error: true
      - run: npm run build
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 1 блокер, 2 важные и 2 мелочи. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 2 · мелочь · проверка запускается дважды на каждый PR из ветки репозитория**

Правка ветки с открытым PR вызывает и `push`, и `pull_request`: те же тесты бегут дважды. Требование — PR и правки `main`: `push` ограничивают `branches: [main]`.

**Комментарий к PR:** «Ограничь `push` веткой `main`»

</details>

<details><summary>Проблема 2</summary>

**Строка 3 · важно · не задан `permissions`**

Без блока `permissions` токен получает права по умолчанию для репозитория; во многих репозиториях это чтение и запись почти всего (контент, пакеты, pull request'ы). Любой шаг или скомпрометированное действие может изменить код. Требование — только чтение: `permissions: contents: read` на уровне workflow, повышать нужно точечно в тех job, которым это необходимо.

**Комментарий к PR:** «Добавь `permissions: contents: read`»

</details>

<details><summary>Проблема 3</summary>

**Строка 7 · важно · действие закреплено на изменяемой ветке `master`**

Ветка меняется с каждым коммитом автора действия: сегодня код один, завтра другой, а если у автора украдут доступ, чужой код выполнится в вашем workflow с вашими секретами (так была скомпрометирована `tj-actions/changed-files`). Закрепляй полным SHA коммита (`@11bd719...  # v4.2.2`): тег тоже можно переставить, а SHA — нет. Версию оставляй в комментарии, обновления принесёт Dependabot.

**Комментарий к PR:** «Закрепи действия по SHA»

</details>

<details><summary>Проблема 4</summary>

**Строка 11 · мелочь · `npm install` вместо `npm ci` и без кэша**

`npm install` может изменить `package-lock.json` и поставить другие версии, чем в lock-файле; `npm ci` ставит ровно по lock-файлу и падает, если он не согласован с `package.json`. Кэш зависимостей включается одной строкой `cache: npm` у `setup-node`. Заодно задай `timeout-minutes`: по умолчанию job живёт до 6 часов.

**Комментарий к PR:** «`npm ci`, `cache: npm` и `timeout-minutes`»

</details>

<details><summary>Проблема 5</summary>

**Строка 13 · блокер · `continue-on-error: true` на шаге с тестами**

Упавшие тесты не делают задание красным: шаг помечается ошибкой, а job идёт дальше и заканчивается зелёным. Проверка выглядит работающей, но ничего не гарантирует, и сломанный код попадает в `main`. Флаг оправдан только для заведомо необязательных шагов (например, отправки отчёта); тесты должны ронять job.

**Комментарий к PR:** «Блокер: убери `continue-on-error` у тестов»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 5.** `ubuntu-latest` — нормальный выбор для проверки проекта: образ обновляется редко и предсказуемо, а закрепление `ubuntu-24.04` — вопрос вкуса. Замечание «не закреплён образ раннера» здесь лишнее.

</details>

<details><summary>Замечания вне счёта</summary>

Матрица версий Node (`strategy.matrix`) полезна, если проект поддерживает несколько версий; в требованиях она не нужна.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/node-ci-workflow/.github/workflows/ci.yml](code/fixed/node-ci-workflow/.github/workflows/ci.yml), [code/tests/node-ci-workflow.bats](code/tests/node-ci-workflow.bats).

```bash
cd tracks/cicd/code-review/code
bats tests/node-ci-workflow.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Основы GitHub Actions](../modules/03-github-actions-basics/overview.ru.md)
- [Сборка и тесты в CI](../modules/04-build-and-test/overview.ru.md)
- [Безопасность конвейера](../modules/14-pipeline-security/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [GitHub Actions: Workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [GitHub Actions: Secure use reference](https://docs.github.com/en/actions/reference/security/secure-use)
- [GitHub Actions: Controlling permissions for GITHUB_TOKEN](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#permissions)
- [npm: npm ci](https://docs.npmjs.com/cli/v11/commands/npm-ci)

</details>
