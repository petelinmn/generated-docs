---
title: "Стратегии развёртывания: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 11-deployment-strategies
part: 2
tags: [cd,deployment-strategies,blue-green,canary,rolling-update,feature-flags,database-migrations,rollback]
versions: "GitHub Actions, nginx 1.27, Kubernetes Deployment, Argo Rollouts 1.10, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Стратегии развёртывания: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник

### Сравнение стратегий

| Стратегия | Простой | Версии одновременно | Доп. ресурсы | Скорость отката | Риск для пользователей |
|---|---|---|---|---|---|
| Recreate | да | нет | нет | новая выкладка | все сразу |
| Rolling update | нет | да, при выкладке | `maxSurge` | новая выкладка в обратную сторону | растёт по мере выкладки |
| Blue-green | нет | нет (переключение целиком) | ×2 на время выкладки | мгновенно | все сразу после переключения |
| Canary | нет | да, долго | доля копий | мгновенно (вес) | доля трафика |
| Shadow (зеркалирование) | нет | да | ×2 | не нужен — ответы новой версии не отдаются | нет, но побочные эффекты (запись в БД) опасны |
| Feature flag | нет | одна версия кода | нет | выключить флаг | сегмент пользователей |

### Rolling update в Kubernetes

| Поле | По умолчанию | Смысл |
|---|---|---|
| `strategy.type` | `RollingUpdate` | или `Recreate` |
| `maxSurge` | 25%, округление вверх | подов сверх `replicas` |
| `maxUnavailable` | 25%, округление вниз | подов, которых может не хватать |
| `minReadySeconds` | 0 | сколько под должен быть ready, чтобы считаться доступным |
| `progressDeadlineSeconds` | 600 | после — условие `Progressing=False`, причина `ProgressDeadlineExceeded` |
| `revisionHistoryLimit` | 10 | старых ReplicaSet для отката |

| `replicas` | `maxSurge` 25% (вверх) | `maxUnavailable` 25% (вниз) | Подов во время обновления |
|---|---|---|---|
| 4 | 1 | 1 | от 3 до 5 |
| 3 | 1 | 0 | от 3 до 4 |
| 10 | 3 | 2 | от 8 до 13 |
| 1 | 1 | 0 | от 1 до 2 |

При превышении `progressDeadlineSeconds` Kubernetes только сообщает статус, а `kubectl rollout status` завершается с ненулевым кодом. Откат (`kubectl rollout undo`) делает конвейер.

### Argo Rollouts

| Поле | Смысл |
|---|---|
| `canary.steps[].setWeight` | доля новой версии, % |
| `canary.steps[].pause` | `{duration: 10m}` (единицы `s`, `m`, `h`, по умолчанию секунды) или `{}` — бессрочно |
| `canary.analysis` | фоновый анализ; неуспех — прерывание rollout |
| `blueGreen.activeService` | обязательный Service, на который идёт трафик |
| `blueGreen.previewService` | Service для проверки новой версии без трафика пользователей |
| `blueGreen.autoPromotionEnabled` | по умолчанию `true` — переключение, как только новый ReplicaSet готов |
| `blueGreen.scaleDownDelaySeconds` | 30 — сколько ждать перед уменьшением старого ReplicaSet |

### Категории feature toggles

| Категория | Зачем | Срок жизни |
|---|---|---|
| Release | выкатить незавершённый код выключенным | дни, неделя-две |
| Experiment | A/B-тесты | до статистически значимого результата |
| Ops | управление поведением системы, kill switch | обычно недолго; kill switch — долго |
| Permissioning | функции для отдельных пользователей (премиум, бета) | годы |

## Внутреннее устройство

- **Переключение в nginx.** `nginx -s reload` проверяет конфигурацию, стартует новые worker-процессы с новой конфигурацией, а старым посылает команду завершиться: они перестают принимать новые соединения и дообслуживают текущие запросы. Поэтому переключение blue-green не теряет запросов.
- **Веса в upstream.** Балансировщик распределяет запросы пропорционально `weight`; доля определяется по запросам, а не по пользователям.
- **Откат в Kubernetes.** Каждое изменение шаблона пода создаёт новый ReplicaSet; `rollout undo` масштабирует прошлый ReplicaSet обратно тем же rolling update.
- **Анализ канарейки.** Канарейка и control (остальная система) получают одинаковый по природе трафик; сравниваются несколько ключевых метрик за интервал, не длиннее самой канарейки, плюс абсолютные пороги SLO.

## Подвохи

### Канарейка без привязки к пользователю

Веса nginx работают по запросам: один пользователь попадает то на 1.0, то на 2.0 (в стенде все 1000 запросов шли от одного клиента — `901 1.0` и `99 2.0`). Для функций с состоянием в интерфейсе нужна привязка: `hash $cookie_user consistent;` в upstream, заголовок или cookie в маршрутизации ingress/mesh.

### Contract, пока старый код пишет

Удалили столбец, когда работает версия, которая ещё пишет в него, — ошибка (`v2: ERROR table users has no column named name` в [примере](advanced.ru.md#миграции-бд-expand-и-contract)). Сначала выкладка версии, которая не трогает старый столбец, потом contract.

### Backfill до конца выкладки

Строки, записанные старой версией **во время** выкладки, не имеют значения в новом столбце (`(None,)` в примере). Backfill повторяют после того, как старая версия ушла, или ставят триггер, который заполняет новый столбец.

### Откат кода не откатывает схему

Миграция «удалить столбец» в одной выкладке с кодом: откат кода вернёт версию, которой нужен этот столбец. Миграции должны быть совместимы и с текущей, и с предыдущей версией кода.

### Канарейка без трафика

Ночью канарейка получила 140 запросов и 0 ошибок. Это не «0% ошибок», а отсутствие данных:

```console
$ python scripts/canary_check.py metrics/quiet.json    # {"canary": {"requests": 140, "errors": 0}, …}
ROLLBACK: not enough traffic: 140 < 500
```

Минимальный объём трафика — обязательная часть анализа.

### Smoke test через прокси

Проверка `curl https://example.com/health` до переключения blue-green проверяет **старую** версию. Проверять нужно новый цвет напрямую (как `wget http://learn-app-$target:8000/` в `switch.sh`) или через preview-адрес.

### Случайный флаг вместо хеша

`random.random() < 0.1` при каждом запросе включает функцию 10% **запросов**, а не пользователей: интерфейс мигает между версиями. Нужен детерминированный хеш от пользователя.

## Компромиссы и альтернативы

- **Rolling** — бесплатно и по умолчанию, но откат так же медленный, как выкладка.
- **Blue-green** — мгновенный откат и проверка до трафика; цена — двойные ресурсы и общая БД, которая всё равно требует совместимых миграций.
- **Canary** — минимальный ущерб, но нужны метрики, достаточный трафик и автоматизация анализа.
- **Feature flags** — отделяют релиз от выкладки и дают самый быстрый откат; цена — ветвления в коде и долг из забытых флагов.
- **Progressive delivery** (Argo Rollouts, Flagger) — канарейка и анализ как контроллер в кластере вместо шагов в CI; хорошо сочетается с GitOps ([13 · GitOps](../13-gitops/overview.ru.md)).

## Вопросы с собеседований

<details><summary>1. Чем развёртывание отличается от релиза?</summary>

Развёртывание — установка новой версии на серверы; релиз — момент, когда пользователи получают изменение. Feature flags и канарейки разделяют их: код уже в production, но функция включена не всем.

→ [basics](basics.ru.md#развёртывание-и-релиз)

</details>

<details><summary>2. Сравните recreate и rolling update.</summary>

Recreate останавливает все старые копии, потом запускает новые — простой, но без смешения версий. Rolling заменяет копии порциями — без простоя, но какое-то время работают обе версии.

→ [basics](basics.ru.md#recreate-и-rolling-update)

</details>

<details><summary>3. Как работает blue-green и сколько стоит?</summary>

Две одинаковые среды; новая версия ставится в простаивающую, проверяется, затем трафик переключается целиком. Откат — переключение обратно. Цена — двойные ресурсы на время выкладки.

→ [basics](basics.ru.md#blue-green)

</details>

<details><summary>4. Чем канарейка отличается от blue-green?</summary>

Канарейка переводит на новую версию малую долю трафика и сравнивает метрики с остальными, затем увеличивает долю. Blue-green переключает всё сразу.

→ [basics](basics.ru.md#канареечный-релиз)

</details>

<details><summary>5. Как CI решает, продвигать канарейку или откатывать?</summary>

Анализ сравнивает метрики канарейки с базовой версией (ошибки, задержки) по порогам; job падает при ухудшении, job отката срабатывает по `if: failure()`.

→ [advanced](advanced.ru.md#автоматический-анализ-канарейки)

</details>

<details><summary>6. Почему нельзя переименовать столбец одной миграцией при rolling update?</summary>

Во время выкладки работают старая и новая версии; старая обращается к старому имени и падает. Нужна последовательность expand → migrate → contract.

→ [advanced](advanced.ru.md#миграции-бд-expand-и-contract)

</details>

<details><summary>7. Когда можно удалять старый столбец?</summary>

Когда ни одна работающая версия его не читает и не пишет — обычно после ещё одной выкладки, которая перестала его трогать.

→ [expert](expert.ru.md#contract-пока-старый-код-пишет)

</details>

<details><summary>8. Как сделать процентную раскатку флага стабильной для пользователя?</summary>

Детерминированное хеширование `флаг:пользователь` в корзину 0–99 и сравнение с процентом. При росте процента включённые пользователи остаются включёнными.

→ [advanced](advanced.ru.md#feature-flags)

</details>

<details><summary>9. Какие категории feature toggles выделяет Pete Hodgson?</summary>

Release, experiment, ops и permissioning; они различаются сроком жизни и тем, насколько динамично меняются.

→ [expert](expert.ru.md#категории-feature-toggles)

</details>

<details><summary>10. Откат кода откатывает базу данных?</summary>

Нет. Если миграция несовместима со старым кодом, откат приложения сломает его. Поэтому миграции делают обратно совместимыми и отделяют от выкладки кода.

→ [expert](expert.ru.md#откат-кода-не-откатывает-схему)

</details>

<details><summary>11. Почему канарейке нужен минимальный объём трафика?</summary>

На малой выборке доля ошибок случайна: 0 ошибок на 140 запросах ничего не доказывает. Анализ без минимума даёт ложное «всё хорошо».

→ [expert](expert.ru.md#канарейка-без-трафика)

</details>

<details><summary>12. Что делает Kubernetes при превышении `progressDeadlineSeconds`?</summary>

Ставит условие `Progressing=False` с причиной `ProgressDeadlineExceeded`, и `kubectl rollout status` завершается с ненулевым кодом. Сам он не откатывает: это делает конвейер.

→ [expert](expert.ru.md#rolling-update-в-kubernetes)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Kubernetes: Deployments](../../../kubernetes/modules/05-deployments/expert.ru.md)
- [System design: паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [Kubernetes: Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
- [Argo Rollouts: Canary](https://argo-rollouts.readthedocs.io/en/stable/features/canary/)
- [Argo Rollouts: BlueGreen](https://argo-rollouts.readthedocs.io/en/stable/features/bluegreen/)
- [Pete Hodgson: Feature Toggles](https://martinfowler.com/articles/feature-toggles.html)
- [Martin Fowler: ParallelChange](https://martinfowler.com/bliki/ParallelChange.html)
- [nginx: Controlling nginx](https://nginx.org/en/docs/control.html)
- [Google SRE Workbook: Canarying releases](https://sre.google/workbook/canarying-releases/)
