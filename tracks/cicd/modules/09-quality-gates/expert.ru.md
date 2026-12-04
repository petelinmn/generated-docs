---
title: "Quality gates: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 09-quality-gates
part: 2
tags: [ci,quality-gates,linting,code-coverage,sast,codeql,dependabot,dependency-scanning]
versions: "GitHub Actions, ruff 0.17.6, pytest-cov 7.1, codeql-action@v4, dependency-review-action@v5, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Quality gates: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник

### Виды проверок

| Проверка | Что ловит | Пример инструмента |
|---|---|---|
| Форматтер | вид кода | `ruff format --check`, `dotnet format --verify-no-changes`, Prettier |
| Линтер | ошибки и плохие практики | ruff, ESLint, .NET analyzers |
| Типы | несоответствие типов | mypy, `tsc --noEmit` |
| Тесты + покрытие | поведение, непроверенный код | pytest-cov, coverlet, vitest coverage |
| SAST | уязвимые потоки данных | CodeQL, Semgrep |
| SCA (состав) | уязвимые и запрещённые зависимости | dependency review, pip-audit, `npm audit` |
| Секреты | токены в коде | push protection GitHub, gitleaks |
| Образы | уязвимости в слоях | Trivy, Docker Scout |
| Обновления | устаревшие зависимости | Dependabot, Renovate |

### Dependabot

| Ключ | Значения и умолчания |
|---|---|
| `version` | всегда `2` |
| обязательные в `updates[*]` | `package-ecosystem`, `directory` или `directories`, `schedule.interval` |
| `schedule.interval` | `daily`, `weekly`, `monthly`, `cron` (и редкие интервалы для GitHub Enterprise Server) |
| `cooldown` | `default-days`, `semver-major-days`, `semver-minor-days`, `semver-patch-days`, `include`, `exclude`; без настройки — 3 дня для обновлений версий; на обновления безопасности не действует |
| `groups` | `patterns`, `exclude-patterns`, `dependency-type`, `update-types` |
| `open-pull-requests-limit` | по умолчанию 5 для обновлений версий |

### dependency-review-action@v5

| Что | Значение |
|---|---|
| Среда выполнения | `node24`, раннер не ниже 2.327.1 |
| События | рассчитан на PR; для других событий нужны `base-ref` и `head-ref` |
| Доступность | публичные репозитории; приватные — с GitHub Advanced Security |

## Внутреннее устройство

1. **Аннотации:** линтер печатает `::error file=…,line=…::`, раннер превращает строку в аннотацию проверки; GitHub показывает её на строке diff PR.
2. **Проверка (check run)** создаётся на каждый job; защита ветки сравнивает **имена** обязательных проверок с проверками последнего коммита PR.
3. **CodeQL:** `init` перехватывает сборку (для компилируемых языков) или читает исходники и строит реляционную базу кода; запросы на языке QL ищут пути от источников к приёмникам; результат — SARIF, загружаемый через API code scanning.
4. **Dependency review** использует граф зависимостей репозитория (dependency graph) и базу GitHub Advisory Database; сравнивает манифесты и lock-файлы двух коммитов без установки пакетов.
5. **Dependabot** — сервис GitHub, а не workflow: он читает `dependabot.yml`, по расписанию проверяет реестры и создаёт PR от имени `dependabot[bot]`; CI на этих PR — обычные workflow с ограниченными секретами.

## Подвохи

### Покрытие не равно проверке

Тест `total([(10.0, 2)])` без `assert` даёт то же покрытие, что и тест с проверкой. Порог покрытия ловит удалённые тесты, но не пустые. Дополнительно — мутационное тестирование (mutmut, Stryker) на критичном коде.

### Линтер на старом коде

Включили линтер со всеми правилами — тысячи ошибок, проверку сделали необязательной, о ней забыли. Работает постепенно: базовый набор правил, исправить, расширить; проверять только изменённые файлы; для ruff — `--add-noqa` для фиксации существующих нарушений.

### Обязательная проверка с фильтром путей

Gate с `paths:` в `on` на PR без подходящих файлов не запускается, и обязательная проверка висит в Pending ([05 · Синтаксис workflow](../05-workflow-syntax/advanced.ru.md#фильтры-путей-и-обязательные-проверки)).

### Переименование job ломает защиту

Обязательная проверка задана именем job. Переименовали `test` в `tests` — защита ждёт проверку `test`, которой больше нет, и все PR блокируются. Меняйте имя в защите ветки вместе с workflow.

### Плавающая версия инструмента

`pip install ruff` без версии — в день выхода новой версии с новыми правилами все PR краснеют без изменений в коде. Версии инструментов закрепляют и обновляют через Dependabot отдельными PR.

### `ruff format` без `--check`

Без `--check` форматтер исправляет файлы в рабочей папке раннера и завершается успешно — CI зелёный, а в репозитории код по-прежнему не отформатирован.

## Компромиссы и альтернативы

- **Блокирующие или информационные гейты:** блокирующие держат качество, но раздражают при ложных срабатываниях; новые правила вводят как предупреждения, потом делают обязательными.
- **Всё на PR или часть по расписанию:** быстрые проверки — на каждом PR; CodeQL и полный аудит — ещё и по `schedule`, чтобы находить новые CVE в неизменном коде.
- **Dependabot или Renovate:** Dependabot — ноль настройки на GitHub; Renovate — гибкость, автослияние, другие платформы.
- **Свой набор инструментов или pre-commit:** те же проверки в pre-commit дают обратную связь до push, CI остаётся последней линией.

## Вопросы с собеседований

<details><summary>1. Что такое quality gate и когда он реально что-то запрещает?</summary>

Автоматическая проверка, без прохождения которой изменение не сливается. Блокирует только в связке с обязательными проверками в защите ветки; без них красный job — лишь предупреждение.

→ [basics](basics.ru.md#что-такое-quality-gate)

</details>

<details><summary>2. Почему линтер и форматтер — отдельные шаги?</summary>

Линтер ищет ошибки и плохие практики (неиспользуемый импорт, порядок импортов), форматтер проверяет только вид кода. Разные причины падения проще понять и исправить по отдельности.

→ [basics](basics.ru.md#линтер-и-форматтер)

</details>

<details><summary>3. Как заставить CI падать при низком покрытии?</summary>

`pytest --cov=… --cov-fail-under=90` (или `fail_under` в настройках coverage): ненулевой код выхода, если покрытие ниже порога.

→ [basics](basics.ru.md#порог-покрытия)

</details>

<details><summary>4. Почему 100% покрытия — плохая цель?</summary>

Покрытие показывает выполненные строки, а не проверенное поведение; погоня за процентом рождает тесты без проверок. Порог защищает от снижения, а не доказывает качество.

→ [expert](expert.ru.md#покрытие-не-равно-проверке)

</details>

<details><summary>5. Что такое SAST и чем CodeQL отличается от линтера?</summary>

Статический анализ безопасности: CodeQL строит базу данных кода и ищет потоки данных от источника (ввод пользователя) к опасному приёмнику (SQL, shell). Линтер проверяет локальные шаблоны.

→ [advanced](advanced.ru.md#sast-с-codeql)

</details>

<details><summary>6. Какие права нужны workflow CodeQL?</summary>

`security-events: write` для загрузки результатов и `contents: read`.

→ [advanced](advanced.ru.md#sast-с-codeql)

</details>

<details><summary>7. Что проверяет dependency review?</summary>

Разницу зависимостей между базой и головой PR: новые уязвимые версии (`fail-on-severity`) и запрещённые лицензии (`allow-licenses`). Работает на событиях PR; для приватных репозиториев нужна лицензия Advanced Security.

→ [advanced](advanced.ru.md#проверка-зависимостей-в-pr)

</details>

<details><summary>8. Чем Dependabot отличается от Renovate?</summary>

Dependabot встроен в GitHub и настраивается файлом `.github/dependabot.yml`; Renovate — отдельный инструмент для многих платформ с гибкими правилами группировки и автослияния.

→ [advanced](advanced.ru.md#dependabot-и-renovate)

</details>

<details><summary>9. Зачем `cooldown` в Dependabot?</summary>

Не предлагать версию сразу после выхода: свежие релизы чаще отзывают или они бывают скомпрометированы. По умолчанию для обновлений версий действует пауза 3 дня; на обновления безопасности она не распространяется.

→ [expert](expert.ru.md#справочник)

</details>

<details><summary>10. Почему Dependabot должен обновлять и `github-actions`?</summary>

Actions — зависимости конвейера; закреплённые по SHA версии устаревают, и только автоматическое обновление держит их свежими.

→ [advanced](advanced.ru.md#dependabot-и-renovate)

</details>

<details><summary>11. Где запускать медленные проверки (CodeQL, полный аудит)?</summary>

На PR — быстрые и блокирующие; тяжёлые — по `schedule` и на `main`, чтобы не тормозить каждый PR, но находить новые уязвимости в старом коде.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>

<details><summary>12. Как ввести линтер в большой старый проект?</summary>

Проверять только изменённые строки или файлы, базовая линия (baseline) существующих замечаний, постепенно расширять набор правил; иначе первый же запуск даст тысячи ошибок и проверку отключат.

→ [expert](expert.ru.md#линтер-на-старом-коде)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Фильтры путей: [05 · Синтаксис workflow](../05-workflow-syntax/advanced.ru.md#фильтры-путей-и-обязательные-проверки)
- Защита веток: [02 · Git для CI/CD](../02-git-workflows/advanced.ru.md#защита-веток)

## Источники

- [GitHub Docs: Dependabot options reference](https://docs.github.com/en/code-security/reference/supply-chain-security/dependabot-options-reference)
- [actions/dependency-review-action — configuration options](https://github.com/actions/dependency-review-action#configuration-options)
- [GitHub Docs: About code scanning with CodeQL](https://docs.github.com/en/code-security/code-scanning/introduction-to-code-scanning/about-code-scanning-with-codeql)
- [Ruff: Configuring Ruff](https://docs.astral.sh/ruff/configuration/)
- [GitHub Docs: Workflow commands — setting an error message](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-commands#setting-an-error-message)
