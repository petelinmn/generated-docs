---
title: "stern: экспертная теория"
lang: ru
track: kubernetes
kind: library
doc: expert
slug: stern
part: 2
tags: [stern,logs,kubernetes,observability]
versions: "stern 1.35.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# stern: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Кластер kind, Kubernetes 1.37.0.

## Справочник флагов

| Флаг | Назначение | Значение по умолчанию |
|---|---|---|
| `pod-query` (аргумент) | регулярное выражение для имени пода | — (обязателен, если не задан `-l`) |
| `-n`, `--namespace` | пространства имён (повторяется или список) | пространство имён контекста |
| `-A`, `--all-namespaces` | все пространства имён | выкл. |
| `-l`, `--selector` | выбор по меткам | — |
| `--field-selector` | выбор по полям | — |
| `--node` | поды на узле | — |
| `-c`, `--container` | контейнеры (регулярное выражение) | `.*` |
| `-E`, `--exclude-container` | исключить контейнеры | — |
| `--exclude-pod` | исключить поды | — |
| `--init-containers` | включать init-контейнеры | `true` |
| `--ephemeral-containers` | включать эфемерные контейнеры | `true` |
| `--container-state` | состояния контейнеров: `running`, `waiting`, `terminated`, `all` | `all` |
| `--condition` | фильтр по условию пода (только с `--tail=0` или `--no-follow`) | — |
| `-i`, `--include` | включить строки (регулярное выражение) | — |
| `-e`, `--exclude` | исключить строки | — |
| `-H`, `--highlight` | подсветить строки | — |
| `-s`, `--since` | читать логи за интервал | `48h` |
| `--tail` | последние N строк | `-1` (все) |
| `-t`, `--timestamps` | метки времени: `default` или `short` | выкл. |
| `--timezone` | часовой пояс меток | `Local` |
| `--no-follow` | завершиться после вывода | выкл. |
| `-o`, `--output` | `default`, `raw`, `json`, `extjson`, `ppextjson` | `default` |
| `--template`, `-T` | Go-шаблон строки (текст или файл) | — |
| `--only-log-lines` | только строки лога | выкл. |
| `--color` | `auto`, `always`, `never` | `auto` |
| `--pod-colors`, `--container-colors` | цвета SGR | — |
| `-d`, `--diff-container` | разные цвета для контейнеров | выкл. |
| `--max-log-requests` | число одновременных запросов | `50` (`5` с `--no-follow`) |
| `--qps`, `--burst` | ограничение частоты запросов к API | по умолчанию client-go |
| `--context`, `--kubeconfig` | контекст и файл kubeconfig | из окружения |
| `-p`, `--prompt` | интерактивный выбор по метке `app.kubernetes.io/instance` | выкл. |
| `--stdin` | разбирать логи из stdin (флаги Kubernetes игнорируются) | выкл. |
| `--config` | файл конфигурации | `~/.config/stern/config.yaml` |
| `--completion` | код автодополнения: `bash`, `zsh`, `fish` | — |
| `--pager` | передать вывод в пейджер (только в терминале) | — |

> ⚠️ Проверить: `--condition`, `--node`, `--field-selector`, `--container-state`, `--stdin`, `--config`, `-p`, `--pager`, цвета и `-T` — таблица составлена по `stern --help` этой версии; перечисленные флаги в примерах не запускались.

## Внутреннее устройство

`stern` использует API Kubernetes: список подов получает через **watch** (так подхватываются новые поды), а логи каждого контейнера читает отдельным запросом `GET …/pods/<имя>/log?follow=true` — то же, что `kubectl logs -f`. Поэтому число параллельных потоков ограничено `--max-log-requests`, а нагрузка на API-сервер растёт с числом контейнеров. Префиксы и цвета добавляются на стороне клиента.

## Подвохи

- **Без `--no-follow` процесс не завершается:** в скриптах задавайте `--no-follow` или `timeout`.
- **Без совпадающих подов код возврата `0`:** вывод пуст (проверено выше).
- **Порядок строк между подами не гарантирован:** потоки независимы; для сортировки по времени используйте `-t` и внешнюю сортировку.
- **Выражение — подстрока:** `api` совпадает с любым именем, содержащим `api`.
- **Состояние контейнера:** по умолчанию читаются и завершённые контейнеры (`--container-state all`).
- **Права:** нужен доступ `get`, `list`, `watch` на поды и `get` на `pods/log`.

## Компромиссы и альтернативы

- **`kubectl logs -l app=web --all-containers`:** без установки, но нет следования за новыми подами и цветов.
- **k9s:** интерактивные логи в терминале.
- **Централизованный сбор (Loki, OpenSearch):** поиск и хранение, но нужна инфраструктура.

> ⚠️ Проверить: полный перечень прав RBAC и поведение при большом числе подов — по документации; не проверялось.

## Вопросы с собеседований

<details><summary>1. Чем stern лучше `kubectl logs`?</summary>

Следит за несколькими подами и контейнерами сразу по регулярному выражению, помечает строки, подхватывает новые поды.

→ [basics](basics.ru.md#поды-по-имени)

</details>

<details><summary>2. Что означает аргумент `stern api`?</summary>

Регулярное выражение — подстрока в имени пода; совпадут все поды, чьё имя содержит `api`.

→ [advanced](advanced.ru.md#частые-ошибки)

</details>

<details><summary>3. Как выбрать поды по меткам?</summary>

`-l app=api`.

→ [basics](basics.ru.md#выбор-по-меткам)

</details>

<details><summary>4. Как исключить контейнер-sidecar?</summary>

`-E sidecar`; чтобы читать только его — `-c sidecar`.

→ [basics](basics.ru.md#контейнеры)

</details>

<details><summary>5. Чем `-i`/`-e` отличаются от `-c`/`-E`?</summary>

Первые фильтруют строки лога, вторые — контейнеры.

→ [advanced](advanced.ru.md#фильтры-строк)

</details>

<details><summary>6. Почему stern «висит» в скрипте?</summary>

По умолчанию он следит за логом бесконечно; нужны `--no-follow` или `timeout`.

→ [basics](basics.ru.md#режим-follow)

</details>

<details><summary>7. Какой код возврата, если подов нет?</summary>

`0` с `--no-follow`: пустой результат не считается ошибкой.

→ [advanced](advanced.ru.md#что-происходит-когда-подов-нет)

</details>

<details><summary>8. Как получить разбираемый вывод?</summary>

`-o json` (поля `message`, `podName`, …) или `-o raw`, `--only-log-lines`; для своего формата — `--template`.

→ [advanced](advanced.ru.md#форматы-вывода)

</details>

<details><summary>9. Как stern находит новые поды?</summary>

Через watch на поды и отдельный запрос логов для каждого контейнера.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>10. Что ограничивает число одновременных потоков?</summary>

`--max-log-requests` (50, а при `--no-follow` — 5).

→ [expert](expert.ru.md#справочник-флагов)

</details>

<details><summary>11. Гарантирован ли порядок строк между подами?</summary>

Нет: потоки независимы; для порядка используйте метки времени и внешнюю сортировку.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>12. Какие права нужны stern?</summary>

`get`/`list`/`watch` на поды и `get` на `pods/log`.

→ [expert](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [10 · Пространства имён и RBAC](../../modules/10-namespaces-and-rbac/overview.ru.md)
- [16 · Наблюдаемость](../../modules/16-observability/overview.ru.md)

## Источники

- [stern: README](https://github.com/stern/stern#readme)
- [Kubernetes: Logging architecture](https://kubernetes.io/docs/concepts/cluster-administration/logging/)
