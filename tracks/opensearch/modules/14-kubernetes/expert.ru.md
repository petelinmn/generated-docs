---
title: "OpenSearch в Kubernetes: экспертная теория"
lang: ru
track: opensearch
kind: module
doc: expert
slug: 14-kubernetes
part: 3
tags: [opensearch, kubernetes, statefulset, operator, persistent-volume]
versions: "OpenSearch 3.10.1; opensearch-k8s-operator 3.0.0"
status: draft
updated: 2026-12-08
---

# OpenSearch в Kubernetes: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Ресурсы оператора

| Ресурс | Описывает |
|---|---|
| `OpenSearchCluster` | узлы, Dashboards, TLS, мониторинг, репозитории снимков |
| `OpensearchUser`, `OpensearchRole`, `OpensearchUserRoleBinding` | пользователей и права |
| `OpensearchActionGroup`, `OpensearchTenant` | группы действий и тенантов |
| `OpenSearchISMPolicy` | жизненный цикл индексов |
| `OpensearchIndexTemplate`, `OpensearchComponentTemplate` | шаблоны индексов |
| `OpensearchSnapshotPolicy` | расписание снимков |

Регистр букв в названиях непоследователен — копируйте его из CRD: `kubectl api-resources | grep -i opensearch`.

> ⚠️ Проверить: 

## Обновления и масштабирование

- Версию меняют в `general.version`; узлы перезапускаются по одному.
- Понижение версии и прыжок через мажорную версию не поддерживаются. Откат — это восстановление из снимка в новый кластер.
- SmartScaler (`spec.confMgmt.smartScaler`) у новых кластеров включён и освобождает узел перед удалением; без него узел удаляется без drain.
- Узлы с ролью cluster manager удаляются по одному с исключением из голосования (`_cluster/voting_config_exclusions`).
- Изменение `additionalConfig` вызывает поэтапный перезапуск.

> ⚠️ Проверить: 

## Переход с версии 2 оператора

В версии 3.0 группа API сменилась с `opensearch.opster.io` на `opensearch.org`. Пока существуют ресурсы старой группы, не отключайте `legacyAPI.enabled`: вместе с CRD удалились бы и объекты. Обновление оператора с 2.x перезапускает все узлы по очереди, а OpenSearch до этого должен быть не старше 2.19.2. Прочитайте руководство по миграции в репозитории оператора.

> ⚠️ Проверить: 

## Секреты и доступ

Пароль администратора и конфигурация безопасности передаются через Secret. Для рабочих кластеров настройте собственные или выпускаемые оператором сертификаты (`security.tls.transport.generate`, `security.tls.http.generate`), свои пароли и не публикуйте порт 9200 наружу. Сам Secret в git не кладут.

## Зоны и подвохи

- Anti-affinity по узлам у оператора мягкая: два узла OpenSearch могут оказаться на одной машине.
- Зоны мало развести подами: задайте атрибут узла и `cluster.routing.allocation.awareness.attributes`, иначе обе копии шарда окажутся в одной зоне.
- Лимит CPU вызывает throttling и долгие паузы; лимит памяти ниже кучи с накладными расходами — OOMKill.
- Проверка liveness, завязанная на `green`, превратит деградацию в каскад перезапусков.
- Локальные диски быстры, но после потери машины узел восстанавливается только из реплик.
- PDB не защищает от аварии машины — только от добровольного вытеснения.

## Вопросы с собеседований

<details><summary>1. Почему StatefulSet, а не Deployment?</summary>

Нужны постоянные имена и свои тома.

→ [основы](basics.ru.md#что-нужно-кластеру-от-kubernetes)

</details>

<details><summary>2. Зачем `vm.max_map_count`?</summary>

Lucene отображает много файлов в память.

→ [основы](basics.ru.md#что-нужно-кластеру-от-kubernetes)

</details>

<details><summary>3. Зачем оператору cert-manager?</summary>

Для сертификата webhook.

→ [основы](basics.ru.md#установка-оператора)

</details>

<details><summary>4. Поддерживает ли оператор один узел?</summary>

Нет.

→ [основы](basics.ru.md#минимальный-кластер)

</details>

<details><summary>5. Зачем выделенные cluster manager?</summary>

Управление не зависит от нагрузки на данные.

→ [продвинутая](advanced.ru.md#раздельные-пулы-узлов)

</details>

<details><summary>6. Сколько памяти отдать куче?</summary>

Около половины, но меньше ~32 ГБ.

→ [продвинутая](advanced.ru.md#память-и-кворум)

</details>

<details><summary>7. Почему не 2 и не 4 управляющих узла?</summary>

Не выдерживают больше отказов, чем 1 и 3.

→ [продвинутая](advanced.ru.md#память-и-кворум)

</details>

<details><summary>8. Что сделать перед плановым перезапуском?</summary>

`allocation.enable: primaries` и flush.

→ [продвинутая](advanced.ru.md#перезапуск-узла)

</details>

<details><summary>9. Почему drain может не закончиться?</summary>

Шардам некуда переехать.

→ [продвинутая](advanced.ru.md#вывод-узла-из-кластера)

</details>

<details><summary>10. Как откатить версию?</summary>

Восстановить снимок в новый кластер.

→ [эксперт](expert.ru.md#обновления-и-масштабирование)

</details>

<details><summary>11. Что изменилось в API оператора 3.0?</summary>

Группа стала `opensearch.org`.

→ [эксперт](expert.ru.md#переход-с-версии-2-оператора)

</details>

<details><summary>12. Достаточно ли разнести поды по зонам?</summary>

Нет, нужна allocation awareness.

→ [эксперт](expert.ru.md#зоны-и-подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [07 · Кластер и шарды](../../modules/07-cluster-and-shards/overview.ru.md)
- [12 · Мониторинг и снимки](../../modules/12-monitoring-and-snapshots/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [Kubernetes: хранилище](../../../kubernetes/modules/08-storage/overview.ru.md)
- [Kubernetes: нагрузки](../../../kubernetes/modules/12-workloads/overview.ru.md)
- [Kubernetes: CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)

## Источники

- [OpenSearch operator user guide 3.0.0](https://github.com/opensearch-project/opensearch-k8s-operator/blob/v3.0.0/docs/userguide/main.md)
- [OpenSearch Kubernetes Operator 3.0 GA](https://opensearch.org/blog/opensearch-kubernetes-operator-3-0-is-now-generally-available/)
- [Cluster formation: voting and quorums](https://docs.opensearch.org/latest/tuning-your-cluster/index/)
- [Rolling upgrade](https://docs.opensearch.org/latest/install-and-configure/upgrade-opensearch/rolling-upgrade/)
