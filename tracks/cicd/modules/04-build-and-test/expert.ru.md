---
title: "Сборка и тесты в CI: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 04-build-and-test
part: 1
tags: [ci,github-actions,matrix,caching,artifacts,test-reports,pytest]
versions: "GitHub Actions (setup-python@v7, cache@v6, upload-artifact@v7, download-artifact@v8), Python 3.12–3.14, pytest 9.2, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Сборка и тесты в CI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Справочник

### `strategy`

| Ключ | Значение | По умолчанию |
|---|---|---|
| `matrix.<ключ>` | список значений (строки, числа, объекты) | — |
| `matrix.include` | список объектов: дополнить или добавить комбинации | — |
| `matrix.exclude` | список объектов: убрать комбинации, применяется до `include` | — |
| `matrix` целиком | выражение `${{ fromJSON(…) }}` — динамическая матрица ([05 · Синтаксис workflow](../05-workflow-syntax/advanced.ru.md)) | — |
| `fail-fast` | `true`/`false` или выражение | `true` |
| `max-parallel` | число одновременных jobs | без ограничения |
| Предел | 256 jobs на запуск workflow | — |

### `actions/cache@v6`

| Вход / выход | Смысл |
|---|---|
| `path` | файлы и папки, glob, несколько строк |
| `key` | точный ключ записи |
| `restore-keys` | префиксы для частичного совпадения, по порядку |
| `enableCrossOsArchive` | разрешить восстановление записи, сохранённой на другой ОС |
| `fail-on-cache-miss` | падать, если ни точного, ни частичного совпадения |
| `lookup-only` | только проверить наличие, не скачивать |
| выход `cache-hit` | `'true'` — точное совпадение, `'false'` — по `restore-keys`, пусто — промах |

### Политика кэша на GitHub

| Что | Значение |
|---|---|
| Объём на репозиторий | 10 ГБ по умолчанию (может быть увеличен; сверх — платно) |
| Вытеснение | записи без обращений 7 дней удаляются; при переполнении — от самых давно использованных |
| Доступ | текущая ветка и ветка по умолчанию; для PR — ещё базовая ветка |
| Недоступно | дочерние и соседние ветки, другие теги |
| Изменение | запись с существующим ключом не перезаписывается |
| Недоверенные триггеры | `pull_request_target`, `issue_comment`, `workflow_run` и другие события с payload извне по умолчанию только **читают** кэш ветки по умолчанию: сохранение не выполняется, в лог пишется предупреждение |
| `cache-mode` | ключ уровня workflow или job: `write`, `write-only`, `read`, `none`; значение job перекрывает значение workflow |

### Артефакты

| Что | Значение |
|---|---|
| `upload-artifact@v7`: `name`, `path`, `retention-days`, `if-no-files-found`, `compression-level`, `overwrite`, `include-hidden-files` | основные входы |
| `download-artifact@v8`: `name`, `pattern`, `merge-multiple`, `path`, `run-id`, `github-token` | основные входы |
| Срок хранения | 90 дней по умолчанию, 1–90 через `retention-days` (для приватных репозиториев максимум настраивается) |
| Неизменяемость | с v4: имя уникально в запуске, замена — только `overwrite: true` |
| Скрытые файлы | с v4.4 по умолчанию не загружаются (`include-hidden-files: true`) |

## Внутреннее устройство

1. **Раскрытие матрицы** происходит до запуска jobs: строится декартово произведение ключей, удаляются комбинации, совпавшие с объектами `exclude`, затем применяется `include`.
2. **Алгоритм `include`:** пары объекта добавляются к каждой комбинации, где они не перезаписывают **исходные** значения матрицы (добавленные `include` значения перезаписывать можно). Если ни к одной комбинации добавить нельзя, объект становится новой комбинацией.
3. **Ключ кэша** вычисляется как выражение до шага; `hashFiles()` считает SHA-256 по найденным файлам в `GITHUB_WORKSPACE` (пустая строка, если ни один не найден).
4. **`actions/cache`** — JavaScript action с post-шагом: восстановление в основном шаге, сохранение — в post-шаге в конце job и только если не было точного попадания и job успешен.
5. **Права на кэш** выдаются job токеном с областью действия: эффективный режим (`cache-mode` или значение по умолчанию для триггера) runner передаёт JavaScript- и Docker-actions в переменной `ACTIONS_CACHE_MODE`, и `actions/cache` пропускает запрещённое восстановление или сохранение. Явный `cache-mode: write` на недоверенном триггере возвращает риск отравления кэша (cache poisoning).
6. **Артефакты** загружаются zip-архивом через сервис артефактов; `download-artifact` распаковывает. act поднимает свой сервер артефактов только с `--artifact-server-path` и не поддерживает новые версии actions.

## Подвохи

### `cache-hit` бывает пустым

Условие `if: steps.cache.outputs.cache-hit == 'false'` при **полном промахе** не сработает: в первом запуске `cache-hit=` — пустая строка. Правильно — `!= 'true'` (см. таблицу запусков в [продвинутой теории](advanced.ru.md#actionscache-key-и-restore-keys)).

### Ключ без хеша — кэш навсегда

`key: deps-${{ runner.os }}` создаётся один раз и больше не обновляется: запись с существующим ключом не перезаписывается. Зависимости меняются, а кэш остаётся старым и каждый раз доустанавливается разница.

### Одно имя артефакта в матрице

```yaml
- uses: actions/upload-artifact@v7
  with:
    name: report          # the same in every matrix job
    path: report.xml
```

С v4 второй job матрицы упадёт: артефакт `report` уже существует. Решение — значение матрицы в имени (`report-${{ matrix.python }}`), а при скачивании — `pattern: report-*` и `merge-multiple: true`.

### fail-fast маскирует падения

С `fail-fast: true` (по умолчанию) отменённые jobs показываются как **cancelled**, а не failed: видна только первая сломанная версия. В act отмены нет вовсе (см. [продвинутую теорию](advanced.ru.md#fail-fast-max-parallel-continue-on-error)).

### `continue-on-error` у шага прячет красные тесты

Шаг тестов с `continue-on-error: true` даёт зелёный job при упавших тестах. Если нужно продолжить ради отчёта — используют `if: always()` у следующих шагов, а не `continue-on-error` у тестов.

### Кэш между ветками

Кэш, сохранённый в ветке фичи, не виден соседним веткам. Если `main` никогда не сохраняет кэш (например, workflow запускается только на PR), каждый PR начинает с промаха. Решение — запускать workflow и на `push` в `main`.

## Компромиссы и альтернативы

- **Широкая матрица или минимальная:** все поддерживаемые версии ловят несовместимости, но умножают минуты. Частый компромисс — полная матрица ночью по `schedule`, на PR — крайние версии.
- **Кэш `setup-*` или `actions/cache`:** встроенный проще и правильно строит ключ; `actions/cache` гибче (свои пути, раздельные restore/save).
- **Кэшировать загрузки или установленное окружение:** кэш загрузок (`~/.cache/pip`) переносим между версиями; готовый `.venv` быстрее, но привязан к версии интерпретатора и ОС — ключ должен это учитывать.
- **Артефакт или реестр пакетов:** артефакт — для запуска и отладки, реестр — для релизов ([10 · Релизы и версии](../10-releases-and-versioning/overview.ru.md)).

## Вопросы с собеседований

<details><summary>1. Чем матрица отличается от нескольких одинаковых jobs?</summary>

Матрица — один job, размноженный по комбинациям значений: шаги пишутся один раз, значения доступны через `matrix.*`, комбинации добавляются строкой в YAML. До 256 jobs на запуск.

→ [advanced](advanced.ru.md#матрица-include-и-exclude)

</details>

<details><summary>2. Как работает `include` в матрице?</summary>

Для каждого объекта `include` его пары добавляются ко всем комбинациям, где они не перезаписывают исходные значения матрицы. Если такой комбинации нет, создаётся новая. `exclude` применяется раньше `include`.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>3. Что делает `fail-fast` и какое у него значение по умолчанию?</summary>

`true`: при падении любого job матрицы GitHub отменяет её выполняющиеся и ожидающие jobs. Для тестов на разных версиях обычно ставят `false`, чтобы видеть все падения сразу.

→ [advanced](advanced.ru.md#fail-fast-max-parallel-continue-on-error)

</details>

<details><summary>4. Чем отличаются `continue-on-error` у job и `fail-fast: false`?</summary>

`fail-fast: false` не отменяет остальные jobs матрицы, но упавший job всё равно делает запуск красным. `continue-on-error: true` делает падение этого job допустимым для итогового статуса.

→ [advanced](advanced.ru.md#fail-fast-max-parallel-continue-on-error)

</details>

<details><summary>5. Почему ключ кэша обычно содержит `hashFiles` lock-файла?</summary>

Запись кэша с существующим ключом не перезаписывается. Хеш lock-файла даёт новый ключ при каждом изменении зависимостей, а без изменений — точное попадание.

→ [advanced](advanced.ru.md#actionscache-key-и-restore-keys)

</details>

<details><summary>6. Что такое `restore-keys` и чем это грозит?</summary>

Префиксы для частичного совпадения: восстанавливается самая свежая запись с таким префиксом. Кэш может быть устаревшим, поэтому зависимости всё равно ставятся, а `cache-hit` равен `false`.

→ [advanced](advanced.ru.md#actionscache-key-и-restore-keys)

</details>

<details><summary>7. Какие значения принимает `cache-hit`?</summary>

`'true'` — точное совпадение ключа, `'false'` — восстановлено по `restore-keys`, пустая строка — промах. Поэтому условие пишут `cache-hit != 'true'`.

→ [expert](expert.ru.md#cache-hit-бывает-пустым)

</details>

<details><summary>8. Из каких веток запуск может восстановить кэш?</summary>

Из текущей ветки и ветки по умолчанию; запуск для PR — ещё из базовой ветки. Кэши дочерних и соседних веток и других тегов недоступны.

→ [expert](expert.ru.md#справочник)

</details>

<details><summary>9. Чем кэш отличается от артефакта?</summary>

Кэш ускоряет будущие запуски (зависимости), может быть вытеснен и не гарантирован. Артефакт — результат конкретного запуска (сборка, отчёт), его скачивают и передают между jobs; хранится 90 дней по умолчанию.

→ [basics](basics.ru.md#артефакты)

</details>

<details><summary>10. Почему `upload-artifact` в матрице с одним именем артефакта падает?</summary>

С v4 артефакты неизменяемы, а имя уникально в рамках запуска: второй job не может загрузить артефакт с тем же именем. В имя добавляют значение матрицы, например `report-${{ matrix.python }}`.

→ [expert](expert.ru.md#одно-имя-артефакта-в-матрице)

</details>

<details><summary>11. Почему шаг загрузки отчёта ставят с `if: always()`?</summary>

Отчёт нужен именно тогда, когда тесты упали, а без условия шаг после упавшего пропускается.

→ [basics](basics.ru.md#типовой-ci-job)

</details>

<details><summary>12. Зачем `timeout-minutes` у job, если есть лимит 6 часов?</summary>

Зависший тест иначе съест до 360 минут раннера. Лимит, близкий к реальному времени, быстрее даёт обратную связь и экономит минуты.

→ [basics](basics.ru.md#типовой-ci-job)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Дальше: [05 · Синтаксис workflow](../05-workflow-syntax/overview.ru.md)
- Подвохи act и артефактов: [01 · Что такое CI/CD](../01-what-is-cicd/expert.ru.md#подвохи)

## Источники

- [GitHub Docs: Workflow syntax — `jobs.<job_id>.strategy.matrix.include`](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#jobsjob_idstrategymatrixinclude)
- [GitHub Docs: Dependency caching reference](https://docs.github.com/en/actions/reference/workflows-and-actions/dependency-caching)
- [GitHub Docs: Workflow artifacts](https://docs.github.com/en/actions/concepts/workflows-and-actions/workflow-artifacts)
- [GitHub Docs: Actions limits](https://docs.github.com/en/actions/reference/limits)
- [actions/cache](https://github.com/actions/cache), [actions/upload-artifact](https://github.com/actions/upload-artifact), [actions/download-artifact](https://github.com/actions/download-artifact)
