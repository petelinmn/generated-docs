---
title: "rabbitmqctl: expert"
lang: en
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

# rabbitmqctl: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reference

| Group | Commands |
|---|---|
| Node | `status`, `stop_app`, `start_app`, `reset`, `stop`, `await_startup` |
| Cluster | `cluster_status`, `join_cluster`, `forget_cluster_node`, `force_boot` |
| Users | `add_user`, `change_password`, `set_user_tags`, `delete_user`, `authenticate_user` |
| Access | `set_permissions`, `set_topic_permissions`, `clear_permissions` |
| Vhosts | `add_vhost`, `delete_vhost`, `set_vhost_limits` |
| Policies and parameters | `set_policy`, `set_operator_policy`, `set_parameter` |
| Queues | `list_queues`, `purge_queue`, `delete_queue` |
| Connections | `close_connection`, `close_all_connections`, `suspend_listeners`, `resume_listeners` |
| Features | `list_feature_flags`, `enable_feature_flag`, `list_deprecated_features` |
| Configuration | `export_definitions`, `import_definitions`, `set_log_level` |

Neighbouring tools: `rabbitmq-diagnostics` (checks), `rabbitmq-queues` (quorum queue members, `rebalance`), `rabbitmq-plugins`, `rabbitmq-upgrade` (`drain`, waiting for quorum), `rabbitmq-streams`.

## Pitfalls

1. **A missing vhost in `list_queues -p`** gave no error: an empty list and exit code 0. A typo in a script looks like "no queues".
2. **`reset` wipes the node** back to a virgin state. `purge_queue` and `delete_queue` ask no confirmation.
3. **No `-p` means the `/` vhost.**
4. **Policies do not stack.**
5. **`set_log_level` lasts until the node restarts.**
6. **A root CLI call before the cookie exists** can stop the node from starting (see [module 13](../../modules/13-internals/expert.en.md#pitfalls)).
7. **Table output** contains terminal control characters; parse `--formatter json` instead.
8. **A password in arguments** stays in shell history; `add_user` can prompt for it instead.

## Interview questions

<details><summary>1. What is the Erlang cookie?</summary>

A secret shared by CLI tools and nodes.

</details>
<details><summary>2. How does `rabbitmqctl` differ from `rabbitmqadmin`?</summary>

The first uses Erlang distribution, the second the HTTP API.

</details>
<details><summary>3. How do you give a user publish-only access?</summary>

Empty `^$` for configure and read, a pattern for write.

</details>
<details><summary>4. Why policies?</summary>

To change TTL, limits, DLX and more without redeclaring queues.

</details>
<details><summary>5. What does export_definitions include?</summary>

Topology and users, not messages.

</details>
<details><summary>6. How do you health-check a node in a script?</summary>

`rabbitmq-diagnostics check_running` and `check_local_alarms`, by exit code.

</details>
<details><summary>7. How do you take a node out of service?</summary>

`rabbitmq-upgrade drain`.

</details>
<details><summary>8. What does `forget_cluster_node` do?</summary>

Removes from the cluster a node that will not return.

</details>
<details><summary>9. How do you manage a remote node?</summary>

`-n rabbit@host` with the same cookie and reachable ports, or the HTTP API.

</details>
<details><summary>10. Trick question: does `delete_user` remove an LDAP user?</summary>

No, only from the internal database.

</details>

## Related materials

- [Clustering](../../modules/08-clustering/overview.en.md)

## Sources

- [rabbitmqctl](https://www.rabbitmq.com/docs/man/rabbitmqctl.8)
- [Management HTTP API CLI](https://www.rabbitmq.com/docs/management-cli)
