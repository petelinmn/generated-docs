---
title: "rabbitmqctl: экспертный уровень"
lang: ru
track: rabbitmq
kind: library
doc: expert
slug: rabbitmqctl
part: 2
tags: [rabbitmq,rabbitmqctl,rabbitmq-diagnostics,rabbitmqadmin,policy,permissions]
versions: "RabbitMQ 4.4.1; rabbitmqadmin 2.35.0"
status: draft
updated: 2026-12-01
---

# rabbitmqctl: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Справочник

| Группа | Команды |
|---|---|
| Узел | `status`, `stop_app`, `start_app`, `reset`, `stop`, `await_startup` |
| Кластер | `cluster_status`, `join_cluster`, `forget_cluster_node`, `force_boot` |
| Пользователи | `add_user`, `change_password`, `set_user_tags`, `delete_user`, `authenticate_user` |
| Доступ | `set_permissions`, `set_topic_permissions`, `clear_permissions` |
| Vhost | `add_vhost`, `delete_vhost`, `set_vhost_limits` |
| Политики и параметры | `set_policy`, `set_operator_policy`, `set_parameter` |
| Очереди | `list_queues`, `purge_queue`, `delete_queue` |
| Соединения | `close_connection`, `close_all_connections`, `suspend_listeners`, `resume_listeners` |
| Функции | `list_feature_flags`, `enable_feature_flag`, `list_deprecated_features` |
| Конфигурация | `export_definitions`, `import_definitions`, `set_log_level` |

Смежные инструменты: `rabbitmq-diagnostics` (проверки), `rabbitmq-queues` (участники quorum-очередей, `rebalance`), `rabbitmq-plugins`, `rabbitmq-upgrade` (`drain`, ожидание кворума), `rabbitmq-streams`.

## Подвохи

1. **Несуществующий vhost в `list_queues -p`** не дал ошибки: пустой список и код 0. Опечатка в скрипте выглядит как «очередей нет».
2. **`reset` стирает узел** до начального состояния. `purge_queue` и `delete_queue` не спрашивают подтверждения.
3. **Нет `-p` — значит vhost `/`.**
4. **Политики не складываются.**
5. **`set_log_level` действует до перезапуска узла.**
6. **CLI от root до создания cookie** может помешать узлу стартовать (см. [модуль 13](../../modules/13-internals/expert.ru.md#подвохи)).
7. **Табличный вывод** содержит управляющие символы терминала; для разбора берите `--formatter json`.
8. **Пароль в аргументах** виден в истории команд; в `add_user` его можно не указывать и ввести по запросу.

## Вопросы с собеседований

<details><summary>1. Что такое Erlang cookie?</summary>

Общий секрет CLI и узлов.

</details>
<details><summary>2. Чем `rabbitmqctl` отличается от `rabbitmqadmin`?</summary>

Первый использует распределение Erlang, второй — HTTP API.

</details>
<details><summary>3. Как дать пользователю доступ только на публикацию?</summary>

Пустые `^$` для configure и read, шаблон для write.

</details>
<details><summary>4. Зачем политики?</summary>

Менять TTL, лимиты, DLX и другое без переобъявления очередей.

</details>
<details><summary>5. Что входит в export_definitions?</summary>

Топология и пользователи, не сообщения.

</details>
<details><summary>6. Как проверить здоровье узла в скрипте?</summary>

`rabbitmq-diagnostics check_running` и `check_local_alarms`, по коду выхода.

</details>
<details><summary>7. Как вывести узел из обслуживания?</summary>

`rabbitmq-upgrade drain`.

</details>
<details><summary>8. Что делает `forget_cluster_node`?</summary>

Удаляет из кластера узел, который не вернётся.

</details>
<details><summary>9. Как управлять удалённым узлом?</summary>

`-n rabbit@host` с тем же cookie и доступными портами, либо HTTP API.

</details>
<details><summary>10. Вопрос с подвохом: `delete_user` уберёт пользователя из LDAP?</summary>

Нет, только из внутренней базы.

</details>

## Связанные материалы

- [Кластеризация](../../modules/08-clustering/overview.ru.md)

## Источники

- [rabbitmqctl](https://www.rabbitmq.com/docs/man/rabbitmqctl.8)
- [Management HTTP API CLI](https://www.rabbitmq.com/docs/management-cli)
