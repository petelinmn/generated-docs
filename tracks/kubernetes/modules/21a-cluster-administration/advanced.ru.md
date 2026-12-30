---
title: "Администрирование кластера: продвинутая теория"
lang: ru
track: kubernetes
kind: module
doc: advanced
slug: 21a-cluster-administration
part: 3
tags: [kubeadm, etcd, backup, cluster-upgrade, certificates]
versions: "Kubernetes 1.34–1.37, kubeadm 1.34.0, etcd 3.6.4"
status: draft
updated: 2026-12-29
---

# Администрирование кластера: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Обновление кластера

Правило: не перепрыгивать минорные версии. Порядок: первая control plane нода → остальные control plane → рабочие ноды по одной. Пример 1.36 → 1.37 на Ubuntu с репозиторием `pkgs.k8s.io` нужной минорной версии:

```bash
# first control plane node
sudo apt-mark unhold kubeadm && sudo apt-get update && sudo apt-get install -y kubeadm='1.37.x-*' && sudo apt-mark hold kubeadm
sudo kubeadm upgrade plan
sudo kubeadm upgrade apply v1.37.x

# every node, one at a time
kubectl drain <node> --ignore-daemonsets
sudo kubeadm upgrade node          # not needed on the first control plane node
sudo apt-mark unhold kubelet kubectl && sudo apt-get install -y kubelet='1.37.x-*' kubectl='1.37.x-*' && sudo apt-mark hold kubelet kubectl
sudo systemctl daemon-reload && sudo systemctl restart kubelet
kubectl uncordon <node>
```

> ⚠️ Проверить: команды обновления взяты из документации и не запускались; `x` — номер патч-версии.

Перед обновлением: копия etcd, заметки к релизу, поиск удаляемых API в своих манифестах.

## drain и PodDisruptionBudget

`cordon` запрещает новые поды на ноде, `drain` вдобавок выселяет имеющиеся. Выселение уважает [PodDisruptionBudget](../../recipes/zero-downtime-deploy/overview.ru.md): если бюджет не позволяет, `drain` ждёт. Бюджет `minAvailable`, равный числу реплик, заблокирует обслуживание навсегда. Данные `emptyDir` при выселении теряются — `drain` требует флага `--delete-emptydir-data`; под без контроллера требует `--force` и не вернётся.

> ⚠️ Проверить: поведение `drain` описано по документации.

## Продление сертификатов

```bash
kubeadm certs renew all            # on every control plane node
```

Команда `kubeadm certs renew apiserver` отвечает `certificate for serving the Kubernetes API renewed`. Компоненты не все перечитывают сертификаты на лету, поэтому статические поды перезапускают: вынести манифест, подождать около 20 секунд, вернуть. Копию `admin.conf` в `~/.kube/config` обновить.

## Восстановление etcd

```bash
etcdutl --data-dir /var/lib/etcd-restored snapshot restore /tmp/snap.db
```

Восстановление создаёт **новый** каталог; в непустой писать отказывается:

```text
Error: data-dir "/var/lib/etcd-restored" not empty or could not be read
```

Порядок на кластере:

1. Остановить все API server (вынести манифесты).
2. Восстановить данные на всех членах etcd.
3. Направить etcd на новый каталог (`hostPath` тома `etcd-data` в `etcd.yaml`).
4. Вернуть манифесты; перезапустить scheduler, controller-manager и kubelet, чтобы они не опирались на устаревшие данные.

Объекты, созданные после снимка, исчезнут из API, а их контейнеры и внешние ресурсы могут остаться.

## Лучшие практики

- Копии по расписанию, вне кластера, с проверкой восстановления.
- Обновляться не реже раза в год — заодно продлеваются сертификаты.
- Сначала обновить тестовый кластер.

## Частые ошибки

- ❌ Обновить `kubelet` раньше API server.
- ❌ `drain` всех нод разом.
- ❌ Восстановить etcd при работающем API server.

## Сравнение с другими треками

Копия etcd — аналог [физической копии PostgreSQL](../../../postgresql/modules/12-backups-and-recovery/overview.ru.md): целиком и на момент времени, без выборочного восстановления.

## Связанные материалы

- [Планирование](../18-scheduling/advanced.ru.md)

## Источники

- [Upgrading kubeadm clusters](https://kubernetes.io/docs/tasks/administer-cluster/kubeadm/kubeadm-upgrade/)
- [Safely drain a node](https://kubernetes.io/docs/tasks/administer-cluster/safely-drain-node/)
