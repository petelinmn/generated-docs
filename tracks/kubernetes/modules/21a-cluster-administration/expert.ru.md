---
title: "Администрирование кластера: экспертная теория"
lang: ru
track: kubernetes
kind: module
doc: expert
slug: 21a-cluster-administration
part: 3
tags: [kubeadm, etcd, backup, cluster-upgrade, certificates]
versions: "Kubernetes 1.34–1.37, kubeadm 1.34.0, etcd 3.6.4"
status: draft
updated: 2026-12-29
---

# Администрирование кластера: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом: кворум

etcd использует консенсус [Raft](../../../distributed-systems/overview.ru.md): запись подтверждает большинство членов.

| Членов | Кворум | Переживает отказов |
|---|---|---|
| 1 | 1 | 0 |
| 3 | 2 | 1 |
| 4 | 3 | 1 |
| 5 | 3 | 2 |

Чётное число не повышает устойчивость. Без кворума кластер не принимает изменения, но запущенные поды работают.

HA-кластер `kubeadm` требует общего адреса API: `kubeadm init --control-plane-endpoint <lb>:6443 --upload-certs`. etcd либо на control plane нодах (stacked), либо отдельно (external) — дороже, но отказ ноды не уносит сразу два компонента.

## Version skew

| Компонент | Относительно kube-apiserver |
|---|---|
| другие apiserver в HA | не более 1 минорной |
| controller-manager, scheduler | не новее, старше не более чем на 1 |
| kubelet, kube-proxy | не новее, старше не более чем на 3 |
| kubectl | ±1 |

## Справочник

| Путь или команда | Что там |
|---|---|
| `/etc/kubernetes/manifests` | статические поды |
| `/etc/kubernetes/pki` | CA и сертификаты |
| `/etc/kubernetes/*.conf` | kubeconfig компонентов |
| `/var/lib/etcd` | данные etcd |
| `/var/lib/kubelet` | состояние kubelet |
| `kubeadm init phase …` | отдельные шаги установки |
| `etcdctl endpoint status -w table` | лидер, размер базы |
| `etcdctl member list` | члены кластера |
| `etcdctl defrag` | вернуть место в файле базы |

## Подвохи

- `kubeadm certs check-expiration` не показывает сертификат kubelet: он ротируется отдельно.
- Изменение `kubeadm-config` не меняет уже созданные манифесты само по себе.
- База etcd имеет квоту; при её достижении кластер переходит в режим только чтения и удаления — нужны compaction и defrag.
- `kubectl delete pod` не перезапускает статический под: удаляется лишь его зеркальный объект.
- Ключ `ca.key` на ноде позволяет выпустить любого администратора.

## Code review

Плохо:

```bash
# nightly cron on the control plane node
etcdctl snapshot save /var/lib/etcd/backup.db
```

Замечания: копия лежит внутри каталога данных на той же ноде, перезаписывается, не проверяется и не шифруется; не указаны сертификаты.

Лучше: имя с датой в отдельном каталоге, проверка `etcdutl snapshot status`, шифрование, отправка во внешнее хранилище, удаление старых копий и оповещение о сбое.

## Чек-лист code review

- Копия уходит за пределы ноды и шифруется?
- Есть ли проверка восстановления?
- Позволяют ли PDB выселить поды?
- Не пропускается ли минорная версия?
- Перезапускаются ли компоненты после продления сертификатов?
- Нет ли снимков и ключей в репозитории?

## Вопросы с собеседований

**1. Что такое статический под?**

<details><summary>Ответ</summary>

Под, который kubelet запускает из локального файла.

</details>

**2. Что потеряется без etcd?**

<details><summary>Ответ</summary>

Всё описание кластера; работающие контейнеры некоторое время продолжат работать.

</details>

**3. Почему нечётное число членов?**

<details><summary>Ответ</summary>

Чётное не увеличивает допустимое число отказов.

</details>

**4. `cordon` против `drain`?**

<details><summary>Ответ</summary>

Запрет планирования против запрета и выселения.

</details>

**5. Порядок обновления?**

<details><summary>Ответ</summary>

apiserver, затем остальные компоненты control plane, затем kubelet.

</details>

**6. Почему через год всё сломалось?**

<details><summary>Ответ</summary>

Истекли сертификаты.

</details>

**7. Нужны ли копии etcd в управляемом кластере?**

<details><summary>Ответ</summary>

Доступа к etcd нет; копируют объекты и данные приложений.

</details>

**8. Почему `drain` завис?**

<details><summary>Ответ</summary>

PodDisruptionBudget не разрешает выселение.

</details>

**9. `etcdctl` или `etcdutl` для восстановления?**

<details><summary>Ответ</summary>

`etcdutl`.

</details>

**10. Почему нода `NotReady` сразу после `init`?**

<details><summary>Ответ</summary>

Не установлен CNI.

</details>

## Шпаргалка

- Копия до любого обслуживания.
- Одна минорная версия за раз.
- drain → работа → uncordon.

## Связанные материалы

- [Диагностика](../21-troubleshooting/expert.ru.md)

## Источники

- [Version skew policy](https://kubernetes.io/releases/version-skew-policy/)
- [HA topology](https://kubernetes.io/docs/setup/production-environment/tools/kubeadm/ha-topology/)
