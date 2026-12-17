---
title: "03 · Workflow выпуска образа по тегу"
lang: ru
track: cicd
kind: code-review
doc: task
slug: 03-release-image-workflow
part: 3
tags: [code-review]
versions: "GitHub Actions workflows; actionlint 1.7, PyYAML; nothing is run on GitHub"
status: draft
updated: 2026-12-16
---


# 03 · Workflow выпуска образа по тегу 🔴

🌐 **Русский** · [English](03-release-image-workflow.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Workflow выпускает версию: при отправке тега `vX.Y.Z` прогоняет тесты и публикует образ в реестр с этим тегом. Токен реестра хранится в секрете `REGISTRY_TOKEN`.

Требования:

- Образ публикуется после **успешных** тестов и **не** публикуется, если тесты упали.
- Два тега, отправленные подряд, не отменяют друг друга: запущенная публикация всегда доходит до конца.
- Токен реестра не попадает в текст скрипта; права `GITHUB_TOKEN` минимальны для каждого job (тестам нужно только чтение).
- Кэш сборки не отдаёт устаревший результат, когда исходники или зависимости изменились.

## Код

`.github/workflows/release.yml`:

```yaml
name: release
on:
  push:
    tags: ["v*"]
concurrency:
  group: release
  cancel-in-progress: true
permissions:
  contents: write
  packages: write
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@11bd71901bbe5b1630ceea73d27597364c9af683 # v4.2.2
      - run: make test
  publish:
    runs-on: ubuntu-latest
    if: github.ref == 'refs/heads/main'
    steps:
      - uses: actions/checkout@11bd71901bbe5b1630ceea73d27597364c9af683 # v4.2.2
      - uses: actions/cache@5a3ec84eff668545956fd18022155c47e93e2684 # v4.2.3
        with:
          path: ~/.cache/build
          key: build-${{ runner.os }}
      - run: echo "${{ secrets.REGISTRY_TOKEN }}" | docker login ghcr.io -u bot --password-stdin
      - run: make image VERSION=${{ github.ref_name }}
      - run: docker push ghcr.io/example/app:${{ github.ref_name }}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**6 проблем:** 2 блокера и 4 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 7 · важно · новый тег отменяет идущую публикацию**

Группа `release` общая для всех тегов, а `cancel-in-progress: true` отменяет предыдущий запуск при появлении нового: отмена на середине `docker push` оставляет в реестре неполный набор слоёв. Для релизов запуски ставят в очередь (`cancel-in-progress: false`), а группу делают по тегу, чтобы разные версии не ждали друг друга.

**Комментарий к PR:** «Для релизов `cancel-in-progress: false`»

</details>

<details><summary>Проблема 2</summary>

**Строка 9 · важно · права записи для всего workflow, в том числе для тестов**

Блок `permissions` на уровне workflow действует на все job. `contents: write` (изменение кода и тегов) не нужен ни тестам, ни публикации образа: ghcr.io требует только `packages: write`. По требованию у тестов только чтение. Базовое значение — `contents: read`, а `packages: write` добавляют в job `publish`.

**Комментарий к PR:** «Права: чтение по умолчанию, запись пакетов только в `publish`»

</details>

<details><summary>Проблема 3</summary>

**Строка 17 · блокер · `publish` не ждёт тесты**

Jobs без `needs` запускаются параллельно: образ собирается и публикуется одновременно с тестами и остаётся в реестре, даже если тесты упали. Требование — не публиковать при падении тестов: нужен `needs: test`. (Условие из первой проблемы только скрывает эту, не решая её: после его исправления публикация пошла бы мимо тестов.)

**Комментарий к PR:** «Добавь `needs: test`»

</details>

<details><summary>Проблема 4</summary>

**Строка 19 · блокер · условие job никогда не выполняется для тега**

Workflow запускается только на отправку тега, а у такого запуска `github.ref` равен `refs/tags/v1.2.3`, не `refs/heads/main`. Условие ложно всегда: тесты проходят, `publish` получает статус «skipped», образ не публикуется, а workflow при этом зелёный. Условие для тега, если оно нужно, — `startsWith(github.ref, 'refs/tags/v')`, а здесь триггер уже ограничен `tags: ["v*"]`, поэтому `if` можно убрать.

**Комментарий к PR:** «Блокер: убери проверку ветки, у тега другой `ref`»

</details>

<details><summary>Проблема 5</summary>

**Строка 25 · важно · ключ кэша не зависит от содержимого**

Ключ `build-Linux` одинаков для всех запусков: первый сохранённый кэш подставляется навсегда, и релиз собирается из устаревших артефактов, даже если зависимости изменились. В ключ включают хэш файлов, от которых зависит результат: `hashFiles('**/go.sum', 'Makefile')`. Тогда изменение любого из них даёт новый ключ.

**Комментарий к PR:** «Добавь `hashFiles(...)` в ключ»

</details>

<details><summary>Проблема 6</summary>

**Строка 26 · важно · секрет подставляется в текст скрипта**

Выражение `${{ secrets.X }}` раскрывается до запуска оболочки, и значение оказывается в тексте команды: в логе отладки, в теле временного скрипта на диске раннера. Требование — токена нет в тексте скрипта. Передавай его через `env` шага и читай как `"$REGISTRY_TOKEN"`: так значение остаётся в окружении, а маскирование в логе работает надёжнее.

**Комментарий к PR:** «Передай секрет через `env` шага»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 27.** Имя тега подставлено прямо в `run`, и это похоже на внедрение, но отправить тег может только тот, у кого есть право записи в репозиторий, а такой человек и так может изменить workflow. Безопаснее брать `$GITHUB_REF_NAME` из окружения (как в исправленной версии), но в счёт проблем эта строка не входит, и `actionlint` её не отмечает.

</details>

<details><summary>Замечания вне счёта</summary>

Подпись образа (cosign) и аттестация происхождения (provenance) стоит добавить отдельным изменением: см. материалы по защите цепочки поставок.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/release-image-workflow/.github/workflows/release.yml](code/fixed/release-image-workflow/.github/workflows/release.yml), [code/tests/release-image-workflow.bats](code/tests/release-image-workflow.bats).

```bash
cd tracks/cicd/code-review/code
bats tests/release-image-workflow.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Релизы и версии](../modules/10-releases-and-versioning/overview.ru.md)
- [Контейнеры в CI](../modules/08-containers-in-ci/overview.ru.md)
- [Безопасность конвейера](../modules/14-pipeline-security/overview.ru.md)
- [Цепочка поставок](../modules/15-supply-chain/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [GitHub Actions: Using concurrency](https://docs.github.com/en/actions/how-tos/write-workflows/choose-when-workflows-run/control-workflow-concurrency)
- [GitHub Actions: Workflow syntax (needs, if, permissions)](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [GitHub Actions: Dependency caching (hashFiles, keys)](https://docs.github.com/en/actions/reference/workflows-and-actions/dependency-caching)
- [GitHub Actions: Contexts (github.ref)](https://docs.github.com/en/actions/reference/workflows-and-actions/contexts#github-context)

</details>
