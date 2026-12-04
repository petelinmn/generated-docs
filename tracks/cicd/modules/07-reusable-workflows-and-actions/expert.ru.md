---
title: "Переиспользование: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 07-reusable-workflows-and-actions
part: 2
tags: [github-actions,reusable-workflows,composite-actions,javascript-actions,docker-actions,workflow]
versions: "GitHub Actions (workflow_call, node24 actions), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Переиспользование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Справочник

### `on.workflow_call`

| Ключ | Значение |
|---|---|
| `inputs.<id>.type` | `boolean`, `number`, `string` |
| `inputs.<id>.required`, `default`, `description` | обязательность, значение по умолчанию, описание |
| `secrets.<id>.required` | проверка, что секрет передан (не что он непустой) |
| `outputs.<id>.value` | выражение из `jobs.<id>.outputs.*` |

### Job, вызывающий reusable workflow

| Ключ | Есть |
|---|---|
| `name`, `uses`, `with`, `secrets` (`inherit`), `strategy`, `needs`, `if`, `concurrency`, `permissions`, `cache-mode` | да |
| `runs-on`, `steps`, `env`, `container`, `services`, `timeout-minutes`, `environment` | нет |

### Ссылки `uses`

| Форма | Что означает |
|---|---|
| `owner/repo/.github/workflows/file.yml@ref` | reusable workflow из другого репозитория |
| `./.github/workflows/file.yml` | тот же репозиторий, тот же коммит |
| `$/.github/workflows/file.yml` | тот же репозиторий на текущем коммите, рекомендуемая форма; без `@ref` |
| `owner/repo@ref`, `owner/repo/path@ref` | action из репозитория или его подпапки |
| `./path/to/action` | локальный action из рабочей папки (нужен checkout) |
| `$/path/to/action` | action того же репозитория на текущем коммите, без checkout и без `@ref` |
| `docker://image:tag` | готовый образ как шаг |

### Лимиты

| Что | Значение |
|---|---|
| Уровни вложенности workflow | до 10 |
| Уникальные reusable workflows на файл | до 50, включая вложенные деревья |
| Вложенность composite actions | до 10 в одном workflow |
| Секреты | только непосредственно вызванному workflow |
| Права `GITHUB_TOKEN` | во вложенных — такие же или строже |

### `action.yml`

| Ключ | Значение |
|---|---|
| `name`, `description`, `runs` | обязательны |
| `author`, `inputs`, `outputs`, `branding` | необязательны; `branding` — иконка и цвет в Marketplace |
| `runs.using` | `node20`, `node24`, `composite`, `docker` |
| JavaScript: `main`, `pre`, `post`, `pre-if`, `post-if` | точки входа |
| Docker: `image` (`Dockerfile` или `docker://…`), `args`, `env`, `entrypoint`, `pre-entrypoint`, `post-entrypoint` | запуск контейнера |
| Composite: `steps` с `run` + `shell` или `uses`; `if`, `continue-on-error`, `env`, `working-directory` | шаги |

## Внутреннее устройство

1. **Reusable workflow** разворачивается при планировании запуска: его jobs встают в граф вызывающего запуска (`test-1/Reusable tests/test` в логе act), используют контекст `github` вызывающего события и раннеры, назначенные по контексту вызывающего.
2. Actions из другого репозитория, вызванные внутри reusable workflow, работают в контексте вызывающего репозитория: `actions/checkout` получит код вызывающего, а не репозитория с шаблоном.
3. **Composite action** подставляется в job как один шаг; его внутренние шаги выполняются на том же раннере и видят ту же рабочую папку.
4. **JavaScript action:** раннер скачивает репозиторий action по ссылке и запускает `node <main>` встроенным Node.js нужной версии; `INPUT_*`, `GITHUB_OUTPUT` и прочие файлы окружения — общие с job.
5. **Docker action:** раннер собирает образ из `Dockerfile` в начале job (или скачивает готовый), монтирует рабочую папку в `/github/workspace` и передаёт переменные окружения job.

## Подвохи

### shell в composite обязателен

Composite не наследует `defaults.run` вызывающего job; шаг `run` без `shell` — ошибка метаданных action.

### Локальный action без checkout

`uses: ./.github/actions/greet` до `actions/checkout` падает: папки ещё нет. Форма `$/.github/actions/greet` берёт action из того же репозитория на текущем коммите без checkout (форма новая — проверьте поддержку в своих инструментах; act и actionlint могут её ещё не знать).

### Output матрицы — один

В примере `summary=python 3.13 ok`, но это лишь последний завершившийся вызов. Строить логику на output матричного вызова нельзя.

### `env` не доходит до вызываемого workflow

Самая частая ошибка при выносе jobs в шаблон: `APP=''` в примере. Решения — `inputs` или `vars`.

### Версии actions и reusable workflows

- Ссылка `@main` — каждый запуск получает новый код.
- Тег (`@v1`) удобен, но его можно передвинуть: владелец action (или злоумышленник с доступом) меняет код под вашим тегом.
- Полный SHA (`@8f4b7f8…`) неизменяем; читаемость возвращают комментарием `# v7.0.1` и обновляют через Dependabot или Renovate ([09 · Quality gates](../09-quality-gates/overview.ru.md), [14 · Безопасность конвейера](../14-pipeline-security/overview.ru.md)).
- Свой action публикуют тегами `v1.2.3` и подвижным `v1`.

### Docker action — только Linux

Job на `windows-latest` или `macos-latest` с Docker action падает. Для кроссплатформенных actions выбирают JavaScript.

## Компромиссы и альтернативы

- **Reusable workflow или composite:** reusable — стандартизирует конвейер целиком (организационные шаблоны), но вызывающий теряет гибкость шагов; composite — гибче, но не держит секреты и раннеры.
- **Composite или JavaScript action:** composite проще писать, JavaScript — тестируемый код, нормальная обработка ошибок, API GitHub.
- **Docker или JavaScript:** Docker — любые инструменты, но медленный старт и только Linux.
- **Свой action или скрипт в репозитории:** скрипт (`scripts/deploy.sh`) запускается и локально; action удобнее для переиспользования между репозиториями.

## Вопросы с собеседований

<details><summary>1. Чем reusable workflow отличается от composite action?</summary>

Reusable workflow — целые jobs со своими раннерами, вызывается на уровне job (`jobs.<id>.uses`), может принимать секреты, каждый шаг логируется отдельно. Composite action — набор шагов внутри чужого job, вызывается шагом (`steps[*].uses`), в логе — один шаг, секреты только через inputs.

→ [basics](basics.ru.md#два-способа-переиспользования)

</details>

<details><summary>2. Какие ключи доступны у job, вызывающего reusable workflow?</summary>

`name`, `uses`, `with`, `secrets`, `strategy`, `needs`, `if`, `concurrency`, `permissions`, `cache-mode`. `runs-on`, `steps`, `env` — нет.

→ [expert](expert.ru.md#справочник)

</details>

<details><summary>3. Доходит ли `env` вызывающего workflow до вызываемого?</summary>

Нет: `env` уровня workflow не передаётся (в примере `APP=''`). Значения передают через `inputs` или берут из `vars`.

→ [advanced](advanced.ru.md#границы-reusable-workflow)

</details>

<details><summary>4. Как передать секреты в reusable workflow?</summary>

Явно по имени в `secrets:` или `secrets: inherit` (в пределах организации или enterprise). Секреты передаются только непосредственно вызванному workflow — вложенному нужно передать снова.

→ [advanced](advanced.ru.md#секреты-и-права)

</details>

<details><summary>5. Может ли вызываемый workflow повысить права `GITHUB_TOKEN`?</summary>

Нет, только понизить: права во вложенных workflow такие же или строже.

→ [advanced](advanced.ru.md#секреты-и-права)

</details>

<details><summary>6. Что вернёт output reusable workflow, вызванного матрицей?</summary>

Значение от последнего успешно завершившегося вызова, который это значение задал; пустая строка не перетирает предыдущее значение.

→ [advanced](advanced.ru.md#outputs-и-матрица)

</details>

<details><summary>7. Какие ограничения у reusable workflows?</summary>

До 10 уровней вложенности и до 50 уникальных reusable workflows на файл, включая вложенные деревья; типы inputs — только `boolean`, `number`, `string`.

→ [expert](expert.ru.md#справочник)

</details>

<details><summary>8. Какие бывают actions и чем они отличаются?</summary>

JavaScript (`node20`/`node24`) — быстрые, на всех ОС; Docker — любое окружение, но только Linux-раннеры и время на сборку образа; composite — шаги YAML, проще всего.

→ [advanced](advanced.ru.md#javascript-и-docker-actions)

</details>

<details><summary>9. Как JavaScript action получает inputs без библиотек?</summary>

Из переменных `INPUT_<ИМЯ>` (имя в верхнем регистре); outputs пишет в файл `$GITHUB_OUTPUT`. Обычно используют `@actions/core`.

→ [advanced](advanced.ru.md#javascript-и-docker-actions)

</details>

<details><summary>10. Почему в composite action у `run` обязателен `shell`?</summary>

У composite нет `defaults.run` вызывающего job; `shell` обязателен для каждого шага с `run`.

→ [expert](expert.ru.md#shell-в-composite-обязателен)

</details>

<details><summary>11. Как версионировать свой action?</summary>

Теги semver (`v1.2.3`) и подвижный мажорный тег (`v1`), который переносят на последний совместимый релиз; потребители с высокими требованиями закрепляют полный SHA.

→ [expert](expert.ru.md#версии-actions-и-reusable-workflows)

</details>

<details><summary>12. Нужен ли checkout для локального action `./…`?</summary>

Да: путь `./` читается из рабочей папки, поэтому сначала `actions/checkout`. Новый синтаксис `$/…` указывает на тот же репозиторий на текущем коммите и не требует checkout.

→ [expert](expert.ru.md#локальный-action-без-checkout)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Права и секреты: [06 · Секреты и окружения](../06-secrets-and-environments/expert.ru.md)
- Матрица и артефакты: [04 · Сборка и тесты в CI](../04-build-and-test/expert.ru.md)

## Источники

- [GitHub Docs: Reusing workflow configurations — limitations](https://docs.github.com/en/actions/reference/workflows-and-actions/reusing-workflow-configurations)
- [GitHub Docs: Reuse workflows](https://docs.github.com/en/actions/how-tos/reuse-automations/reuse-workflows)
- [GitHub Docs: Metadata syntax for GitHub Actions](https://docs.github.com/en/actions/reference/workflows-and-actions/metadata-syntax)
- [GitHub Docs: Workflow syntax — `jobs.<job_id>.uses`](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#jobsjob_iduses)
