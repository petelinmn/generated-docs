---
title: "Метрики и диагностика: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 18-metrics-and-troubleshooting
part: 3
tags: [ci,github-actions,dora-metrics,ci-observability,troubleshooting,logging,flaky-tests]
versions: "GitHub Actions, GitHub CLI, act 0.2, Python 3.13, DORA (5 metrics)"
status: draft
updated: 2026-12-04
---

# Метрики и диагностика: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник

Команды workflow:

| Команда | Действие |
|---|---|
| `::group::{title}` / `::endgroup::` | сворачиваемый блок |
| `::error file=,line=,endLine=,col=,endColumn=,title=::{msg}` | аннотация-ошибка; так же `::warning` и `::notice` |
| `::debug::{msg}` | видно только при `ACTIONS_STEP_DEBUG` |
| `::add-mask::{value}` | маскировать значение до конца job; один раз на значение |
| `::stop-commands::{token}` … `::{token}::` | временно не обрабатывать команды (вывод чужих файлов) |
| `$GITHUB_STEP_SUMMARY` | Markdown-сводка; до 1 МиБ на шаг, до 20 сводок шагов на job |

`gh run`:

| Команда | Ключевые флаги |
|---|---|
| `gh run list` | `-w` workflow, `-b` ветка, `-s` статус, `-e` событие, `--created`, `-L` (по умолчанию 20), `--json` |
| `gh run view` | `--log`, `--log-failed`, `-j/--job`, `-a/--attempt`, `-v`, `--exit-status`, `--json` |
| `gh run rerun` | `--failed`, `-j/--job`, `-d/--debug` |
| `gh run watch` | следить за запуском до завершения |

REST API:

| Запрос | Назначение |
|---|---|
| `GET /repos/{o}/{r}/actions/runs` | список запусков; фильтры `branch`, `event`, `status`, `created`; до 1000 результатов на поиск с фильтрами |
| `GET …/runs/{id}/jobs` | jobs и шаги с временем |
| `GET …/runs/{id}/logs` | архив логов (ссылка действует 1 минуту) |
| `GET …/jobs/{job_id}/logs` | лог одного job |
| `POST …/runs/{id}/rerun`, `…/rerun-failed-jobs`, `…/jobs/{job_id}/rerun` | перезапуски, `enable_debug_logging` |
| `POST …/runs/{id}/cancel` | отмена |

Прочее: `timeout-minutes` job по умолчанию — 360; логи и артефакты по умолчанию хранятся 90 дней (настраивается); перезапуск возможен в течение 30 дней после запуска, не больше 50 раз; job на GitHub-hosted раннере выполняется не дольше 6 часов, на self-hosted — 5 дней.

## Внутреннее устройство

- Раннер разбирает stdout шагов построчно: строки вида `::команда параметры::значение` — команды, а не вывод.
- Маскирование работает на стороне раннера: значение заменяется в логах до отправки на GitHub. Секреты из `secrets` маскируются автоматически.
- Перезапуск создаёт новую попытку (`run_attempt` + 1) того же запуска: тот же `GITHUB_SHA` и `GITHUB_REF`, предыдущие попытки и их логи сохраняются.
- Аннотации привязываются к check run; ссылки на строки работают для файлов из изменений PR.

## Подвохи

### Перезапуск использует старый workflow

Исправили YAML и нажали «Re-run» — запуск снова падает: перезапуск берёт workflow из исходного коммита. Нужен новый коммит или новый запуск.

### Маска после вывода

`::add-mask::` действует только на строки **после** команды. Значение, напечатанное раньше, уже в логе открытым текстом. В act: `echo "::add-mask::$API_TOKEN"`, затем `token is ***`.

### Job без timeout-minutes

Зависший тест или ожидание ввода держит раннер до 360 минут: тратит минуты и блокирует очередь self-hosted раннеров. `timeout-minutes` — на каждый job, для долгих шагов — на шаг.

### Debug-логи и секреты

Debug-логи подробнее и могут содержать вычисленные значения, которые не маскировались. Включайте их на один перезапуск, а не постоянно, и проверяйте артефакты диагностики.

### Аннотации из чужого вывода

Если шаг печатает содержимое файлов из PR, строка `::error …::` или `::add-mask::` в них будет выполнена как команда. Для такого вывода — `::stop-commands::`.

### Метрика как цель

Цель «увеличить частоту развёртываний» без контроля доли сбоев приводит к мелким бессмысленным выпускам; цель «доля успешных запусков 100%» — к выключенным тестам. Метрики — для поиска проблем, а не KPI отдельных людей.

## Компромиссы и альтернативы

- **Встроенные Actions metrics** — без настройки; ограничены организацией и набором показателей.
- **Свои скрипты по API** — гибко; хранение истории и дашборды — свои.
- **Экспорт в систему наблюдаемости** (OpenTelemetry, Prometheus, Datadog) — трассировка конвейера рядом с метриками сервисов.
- **Готовые инструменты DORA** (Four Keys и аналоги) — быстрый старт; нужно правильно отметить развёртывания и инциденты.

## Вопросы с собеседований

<details><summary>1. Какие метрики DORA вы знаете?</summary>

Пять: пропускная способность — частота развёртываний, время от коммита до production (change lead time), время восстановления после неудачного развёртывания; нестабильность — доля неудачных изменений (change fail rate) и доля внеплановых развёртываний из-за инцидентов (deployment rework rate).

→ [basics](basics.ru.md#метрики-dora)

</details>

<details><summary>2. Почему метрики DORA смотрят вместе?</summary>

По отдельности их легко улучшить во вред: частые выпуски без контроля качества поднимают долю сбоев. Сильные команды хороши по всем пяти сразу.

→ [basics](basics.ru.md#метрики-dora)

</details>

<details><summary>3. Чем метрики DORA отличаются от метрик здоровья конвейера?</summary>

DORA измеряют поставку в production. Метрики конвейера — успешность запусков, длительность, очередь, перезапуски, время «красной» main — показывают, где конвейер мешает поставке.

→ [basics](basics.ru.md#здоровье-конвейера)

</details>

<details><summary>4. Почему смотрят медиану и p90, а не среднее?</summary>

Распределения длительностей скошены: один зависший запуск сильно сдвигает среднее. Медиана — типичный опыт, p90 — хвост, который раздражает разработчиков.

→ [advanced](advanced.ru.md#метрики-из-api)

</details>

<details><summary>5. Что говорит запуск, позеленевший после перезапуска?</summary>

Скорее всего, нестабильный тест или инфраструктурный сбой. Такие запуски считают отдельно: их рост — сигнал до того, как конвейеру перестанут доверять.

→ [advanced](advanced.ru.md#метрики-из-api)

</details>

<details><summary>6. С чего начинать разбор упавшего запуска?</summary>

С первой ошибки, а не с последней строки; определить класс причины (тест, зависимость, сеть, тайм-аут, конфигурация), затем решить: исправлять код или перезапускать.

→ [advanced](advanced.ru.md#разбор-упавших-запусков)

</details>

<details><summary>7. Как получить подробные логи?</summary>

Секрет или переменная `ACTIONS_STEP_DEBUG=true` (debug-сообщения шагов) и `ACTIONS_RUNNER_DEBUG=true` (диагностика раннера); либо перезапуск с debug-логированием: `gh run rerun --debug`.

→ [advanced](advanced.ru.md#debug-логи)

</details>

<details><summary>8. Чем помогают аннотации и сводки?</summary>

`::error file=…,line=…::` показывает ошибку на строке файла в PR; `$GITHUB_STEP_SUMMARY` выводит Markdown на странице запуска. Не нужно листать лог.

→ [basics](basics.ru.md#логи-аннотации-сводки)

</details>

<details><summary>9. Что перезапускает `gh run rerun --failed`?</summary>

Упавшие jobs и зависящие от них, на том же коммите и с тем же ref, что исходный запуск.

→ [expert](expert.ru.md#справочник)

</details>

<details><summary>10. Почему перезапуск не исправляет сломанный workflow?</summary>

Перезапуск берёт тот же коммит и тот же файл workflow; исправление нужно закоммитить и запустить новый запуск.

→ [expert](expert.ru.md#перезапуск-использует-старый-workflow)

</details>

<details><summary>11. Что делать, если job висит часами?</summary>

Задать `timeout-minutes` на job и шаги: по умолчанию job может выполняться 360 минут. Разобрать, на чём завис, — по шагам и времени в логе.

→ [expert](expert.ru.md#job-без-timeout-minutes)

</details>

<details><summary>12. Как не утечь секретам в логи при отладке?</summary>

Секреты маскируются автоматически, вычисленные значения — через `::add-mask::` до первого вывода; debug-логи и диагностические артефакты проверять перед публикацией.

→ [expert](expert.ru.md#маска-после-вывода)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Что такое CI/CD](../01-what-is-cicd/expert.ru.md)
- [Kubernetes: наблюдаемость](../../../kubernetes/modules/16-observability/overview.ru.md)

## Источники

- [DORA: software delivery performance metrics](https://dora.dev/guides/dora-metrics/)
- [DORA: history of the metrics](https://dora.dev/insights/dora-metrics-history)
- [GitHub Docs: Workflow commands](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-commands)
- [GitHub Docs: Re-running workflows and jobs](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/re-run-workflows-and-jobs)
- [REST API: Workflow runs](https://docs.github.com/en/rest/actions/workflow-runs)
- [GitHub CLI: gh run](https://cli.github.com/manual/gh_run)
- [GitHub Docs: Actions limits](https://docs.github.com/en/actions/reference/limits)
