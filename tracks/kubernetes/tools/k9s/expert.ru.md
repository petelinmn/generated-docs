---
title: "k9s: экспертная теория"
lang: ru
track: kubernetes
kind: library
doc: expert
slug: k9s
part: 1
tags: [k9s,tui,kubernetes,kubectl]
versions: "k9s 0.51.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# k9s: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

> ⚠️ Проверить: справочник составлен по README v0.51.0; интерактивные действия не запускались.

## Справочник клавиш

| Клавиша | Действие | Где |
|---|---|---|
| `?` | справка | везде |
| `ctrl-a` | все алиасы | везде |
| `[`, `]` | история команд назад и вперёд | везде |
| `ctrl-s` | сохранить в файл | таблицы |
| `ctrl-w` | широкие колонки | таблицы |
| `ctrl-e`, `ctrl-g` | заголовок, «хлебные крошки» | везде |
| `shift-o`, `shift-n`, `shift-a`, `shift-s` | сортировка по колонке, имени, возрасту, статусу | таблицы |
| `c`, `n` | копировать имя, пространство имён | таблицы |
| `space`, `ctrl-space`, `ctrl-\` | отметить, диапазон, снять отметки | таблицы |
| `ctrl-d`, `ctrl-k` | удалить с подтверждением, убить без него | ресурсы |
| `a` | attach | поды |
| `f` / `shift-f` | список пробросов портов / создать | поды, сервисы |
| `shift-j` | перейти к владельцу | ресурсы с owner |
| `u` | выбрать пространство имён / UsedBy / cordon | `ns` / SA, PVC, Secret, ConfigMap / узлы |
| `r` | restart / drain | Deployment, DaemonSet, StatefulSet / узлы |
| `ctrl-l` | rollback | ReplicaSet |
| `z` | показать ReplicaSet | Deployment |
| `t` | запустить CronJob / метки времени | CronJob / логи |
| `w` | перенос строк / переход в пространство имён | логи / таблицы |
| `b` | нагрузочный тест | сервисы, пробросы |
| `ctrl-r` | обновить | везде |
| `:pulses`, `:xray`, `:popeye`, `:sd` | сводка, дерево, анализ, сохранённые файлы | команды |

## Параметры конфигурации

| Ключ `config.yaml` | Значение по умолчанию |
|---|---|
| `refreshRate` | 2 секунды (минимум 2) |
| `apiServerTimeout` | 120s |
| `maxConnRetry` | 15 |
| `readOnly` | `false` |
| `noExitOnCtrlC` | `false` |
| `liveViewAutoRefresh` | `false` |
| `ui.enableMouse`, `ui.headless`, `ui.logoless`, `ui.crumbsless`, `ui.splashless` | `false` |

## Внутреннее устройство

k9s — клиент API Kubernetes, как `kubectl`: он берёт кластер и пользователя из kubeconfig, получает списки и подписывается на изменения (watch), кэшируя ресурсы в памяти. Поэтому таблицы «живые», на больших кластерах первое заполнение занимает время, а запрещённые RBAC действия возвращают ошибку API. Для некоторых действий он вызывает внешние программы (например, редактор для `e`).

> ⚠️ Проверить: детали кэширования и вызова внешних программ — по исходному коду; не проверялись.

## Подвохи

- **`ctrl-k` не спрашивает подтверждения.**
- **`:pod @ctx1` переключает контекст всего k9s**, а не только этот запрос.
- **`--readonly` — настройка клиента:** `kubectl` в соседнем окне всё ещё может менять кластер.
- **Метрики CPU и памяти** появляются, только если в кластере установлен metrics-server.
- **Правки через `e`** не попадают в Git и будут перезаписаны GitOps-контроллером.

> ⚠️ Проверить: зависимость метрик от metrics-server — по документации; не проверялась.

## Компромиссы и альтернативы

- **`kubectl`:** воспроизводимо и скриптуемо.
- **Графические клиенты (Lens, Headlamp):** удобнее мышью, тяжелее.
- **[stern](../stern/overview.ru.md):** лучше для потока логов многих подов.

## Вопросы с собеседований

<details><summary>1. Что такое k9s?</summary>

Терминальный интерфейс-клиент API Kubernetes с живыми таблицами и действиями по клавишам.

→ [basics](basics.ru.md#навигация)

</details>

<details><summary>2. Откуда k9s берёт права?</summary>

Из пользователя kubeconfig: действуют правила RBAC кластера.

→ [advanced](advanced.ru.md#только-чтение)

</details>

<details><summary>3. Как открыть Deployment в другом пространстве имён?</summary>

`:deploy ns-x` ⏎ или выбрать пространство через `:ns`.

→ [basics](basics.ru.md#навигация)

</details>

<details><summary>4. Как отфильтровать поды по метке?</summary>

`/-l app=web` ⏎ или `:pod app=web` ⏎.

→ [basics](basics.ru.md#фильтры)

</details>

<details><summary>5. Чем `ctrl-d` отличается от `ctrl-k`?</summary>

`ctrl-d` удаляет с подтверждением, `ctrl-k` убивает сразу, без диалога.

→ [advanced](advanced.ru.md#массовые-действия)

</details>

<details><summary>6. Как защититься от случайных изменений?</summary>

`--readonly` или `readOnly: true`; настоящая защита — права RBAC.

→ [advanced](advanced.ru.md#только-чтение)

</details>

<details><summary>7. Что делают алиасы?</summary>

Дают свои имена ресурсам и сложным запросам (`:pp`).

→ [advanced](advanced.ru.md#алиасы)

</details>

<details><summary>8. Для чего плагины?</summary>

Запускать внешние команды (например stern) с данными выбранной строки.

→ [advanced](advanced.ru.md#плагины)

</details>

<details><summary>9. Почему таблицы обновляются сами?</summary>

k9s подписывается на изменения ресурсов через API (watch).

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>10. Почему правка через `e` может исчезнуть?</summary>

GitOps-контроллер приводит кластер к состоянию из Git.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>11. Что значит `:pod @ctx1`?</summary>

Показать поды контекста `ctx1`, переключив на него весь k9s.

→ [expert](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [16 · Наблюдаемость](../../modules/16-observability/overview.ru.md)
- [17 · Безопасность](../../modules/17-security/overview.ru.md)

## Источники

- [k9s: Key Bindings](https://github.com/derailed/k9s/blob/v0.51.0/README.md#key-bindings)
- [k9s: K9s Configuration](https://github.com/derailed/k9s/blob/v0.51.0/README.md#k9s-configuration)
- [k9s: RBAC](https://github.com/derailed/k9s/blob/v0.51.0/README.md#k9s-rbac-fu)
