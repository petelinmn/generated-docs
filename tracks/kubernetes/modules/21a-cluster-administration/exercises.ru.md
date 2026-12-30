---
title: "Упражнения: Администрирование кластера"
lang: ru
track: kubernetes
kind: module
doc: exercises
slug: 21a-cluster-administration
part: 3
tags: [kubeadm, etcd, backup, cluster-upgrade, certificates]
versions: "Kubernetes 1.34–1.37, kubeadm 1.34.0, etcd 3.6.4"
status: draft
updated: 2026-12-29
---

# Упражнения: Администрирование кластера

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Срок сертификатов

**Задача:** в контейнере из практикума узнать, когда истекают сертификаты.

**Ожидаемый результат:** таблица с остатком около года.

<details><summary>Подсказка</summary>

`kubeadm certs`.

</details>

<details><summary>Решение</summary>

```bash
docker exec learn-kubeadm kubeadm certs check-expiration
```

</details>

## 2. 🟡 Копия с датой

**Задача:** сохранить снимок etcd в файл с датой в имени и проверить его.

**Ожидаемый результат:** таблица `snapshot status`.

<details><summary>Подсказка</summary>

`date` вычисляется на хосте.

</details>

<details><summary>Решение</summary>

```bash
F=/tmp/snap-$(date +%F).db
MSYS_NO_PATHCONV=1 docker exec learn-etcd etcdctl snapshot save "$F"
MSYS_NO_PATHCONV=1 docker exec learn-etcd etcdutl snapshot status "$F" -w table
```

</details>

## 3. 🔴 План обслуживания

**Задача:** составить порядок замены памяти на одной рабочей ноде.

**Ожидаемый результат:** шаги с проверками.

<details><summary>Подсказка</summary>

PDB и свободные ресурсы.

</details>

<details><summary>Решение</summary>

1. Проверить, что остальным нодам хватит ресурсов, и что PDB допускают выселение.
2. `kubectl drain <node> --ignore-daemonsets`.
3. Выключить машину, заменить память, включить.
4. Дождаться `Ready`, выполнить `kubectl uncordon <node>`.

</details>
