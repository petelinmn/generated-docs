---
title: "Администрирование кластера: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 21a-cluster-administration
part: 3
tags: [kubeadm, etcd, backup, cluster-upgrade, certificates]
versions: "Kubernetes 1.34–1.37, kubeadm 1.34.0, etcd 3.6.4"
status: draft
updated: 2026-12-29
---

# Администрирование кластера: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [архитектура](../02-architecture/basics.ru.md) · **Время:** ~2 ч

**Практикум:** все команды по шагам — в [практикуме](practice.ru.md).

## О чём этот модуль

До сих пор кластер был данностью: kind создавал его одной командой. Здесь — что происходит внутри на настоящих серверах. К концу модуля читатель знает, где лежат манифесты и сертификаты, и делает резервную копию etcd.

## Модель: здание и его архив

Ноды — помещения, control plane — дирекция, etcd — архив. Здание можно перестроить, а потерянный архив не восстановить.

```mermaid
flowchart TB
  subgraph CP["control plane node"]
    A["kube-apiserver"] --> E[("etcd")]
    C["controller-manager"] --> A
    S["scheduler"] --> A
    K1["kubelet"] -.starts static pods.-> A
  end
  W["worker: kubelet, kube-proxy"] --> A
```

Только API server обращается к etcd.

## Что делает kubeadm

`kubeadm` превращает подготовленную машину (container runtime и `kubelet` уже стоят) в ноду кластера.

| Команда | Действие |
|---|---|
| `kubeadm init` | создать первую control plane ноду |
| `kubeadm join` | присоединить ноду |
| `kubeadm token create --print-join-command` | получить новую команду присоединения |
| `kubeadm upgrade` | обновить кластер |
| `kubeadm reset` | снять с машины то, что сделал `kubeadm` |

Сеть подов (CNI) `kubeadm` не ставит: пока плагина нет, ноды остаются `NotReady`.

## Статические поды

`kubelet` сам запускает поды из файлов в `/etc/kubernetes/manifests`, без API server. Так поднимается сам API server. Изменили файл — под пересоздан; убрали файл — под остановлен.

```text
etcd.yaml
kube-apiserver.yaml
```

Это фрагмент: на настоящей ноде там ещё `kube-controller-manager.yaml` и `kube-scheduler.yaml`. В манифесте etcd видно `--data-dir=/var/lib/etcd`, а API server ходит в него по `https://127.0.0.1:2379` с клиентским сертификатом.

## Сертификаты

```text
CERTIFICATE                  EXPIRES                  RESIDUAL TIME   CERTIFICATE AUTHORITY
apiserver                    Dec 29, 2027 17:32 UTC   364d            ca
etcd-server                  Dec 29, 2027 17:32 UTC   364d            etcd-ca
...
CERTIFICATE AUTHORITY   EXPIRES                  RESIDUAL TIME
ca                      Dec 26, 2036 17:32 UTC   9y
```

Рабочие сертификаты действуют год, центры сертификации — десять. Если кластер не обновляют и не продлевают сертификаты, через год `kubectl` перестанет подключаться. `kubeadm upgrade` продлевает их сам.

## Резервная копия etcd

```bash
etcdctl snapshot save /tmp/snap.db          # from a live member
etcdutl snapshot status /tmp/snap.db -w table
```

```text
+----------+----------+------------+------------+---------+
|   HASH   | REVISION | TOTAL KEYS | TOTAL SIZE | VERSION |
+----------+----------+------------+------------+---------+
| f1d4f732 |        3 |          2 |      20 kB |   3.6.0 |
+----------+----------+------------+------------+---------+
```

`etcdctl` работает с живым сервером по сети, `etcdutl` — с файлами. В настоящем кластере к `etcdctl` добавляют `--cacert`, `--cert`, `--key` из `/etc/kubernetes/pki/etcd`. Снимок содержит все Secret, поэтому его шифруют и уносят с ноды.

## Когда что использовать

| Задача | Инструмент |
|---|---|
| учёба и тесты | kind |
| свой кластер | kubeadm или дистрибутив (k3s, RKE2) |
| не хочется обслуживать control plane | управляемый сервис |
| переносимые копии объектов и томов | Velero |

## Попробуйте сами

<details>
<summary>Уберите <code>etcd.yaml</code> из папки манифестов (только на учебном кластере).</summary>

kubelet остановит etcd, API server перестанет отвечать на запросы. Уже запущенные поды продолжат работать. Вернув файл, получите кластер обратно.

</details>

<details>
<summary>Сделайте снимок, создайте объект, восстановите снимок.</summary>

Объекта в восстановленных данных не будет: снимок — состояние на момент создания.

</details>

## Ошибки новичка

- ❌ Считать манифесты в Git заменой копии etcd: в них нет того, что создано вручную и контроллерами.
- ❌ Хранить снимок на той же ноде.
- ❌ Ни разу не пробовать восстановление.

## Итоги

- Control plane `kubeadm` — статические поды.
- etcd — единственное место состояния.
- Сертификаты истекают через год.

**Дальше:** обновление и восстановление — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Локальный кластер](../03-local-cluster-and-kubectl/basics.ru.md)

## Источники

- [Creating a cluster with kubeadm](https://kubernetes.io/docs/setup/production-environment/tools/kubeadm/create-cluster-kubeadm/)
- [Certificate management with kubeadm](https://kubernetes.io/docs/tasks/administer-cluster/kubeadm/kubeadm-certs/)
- [Operating etcd clusters](https://kubernetes.io/docs/tasks/administer-cluster/configure-upgrade-etcd/)
