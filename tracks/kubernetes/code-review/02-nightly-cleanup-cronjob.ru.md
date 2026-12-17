---
title: "02 · Ночная очистка: CronJob и права"
lang: ru
track: kubernetes
kind: code-review
doc: task
slug: 02-nightly-cleanup-cronjob
part: 2
tags: [code-review]
versions: "Kubernetes 1.34 manifests (kubeconform, PyYAML); nothing is applied to a cluster"
status: draft
updated: 2026-12-16
---


# 02 · Ночная очистка: CronJob и права 🟡

🌐 **Русский** · [English](02-nightly-cleanup-cronjob.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Каждую ночь в 02:00 по московскому времени в пространстве имён `shop` нужно удалять завершившиеся (`Succeeded`) поды. CronJob запускает `kubectl` и работает от своего ServiceAccount.

Требования:

- Права — **минимально необходимые**: удалять и перечислять только поды и только в `shop`.
- Расписание — 02:00 по Москве независимо от часового пояса кластера.
- Если предыдущий запуск ещё идёт, новый не стартует; зависший запуск прерывается через 10 минут.
- Образ закреплён на версии.

## Код

`manifest.yaml`:

```yaml
apiVersion: v1
kind: ServiceAccount
metadata:
  name: cleaner
  namespace: shop
---
apiVersion: rbac.authorization.k8s.io/v1
kind: ClusterRoleBinding
metadata:
  name: cleaner
subjects:
  - kind: ServiceAccount
    name: cleaner
    namespace: shop
roleRef:
  kind: ClusterRole
  name: cluster-admin
  apiGroup: rbac.authorization.k8s.io
---
apiVersion: batch/v1
kind: CronJob
metadata:
  name: cleanup
  namespace: shop
spec:
  schedule: "0 2 * * *"
  jobTemplate:
    spec:
      template:
        spec:
          serviceAccountName: cleaner
          restartPolicy: OnFailure
          containers:
            - name: cleanup
              image: registry.example.com/tools/kubectl:latest
              command: ["kubectl", "delete", "pods", "--field-selector=status.phase=Succeeded"]
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 1 блокер, 2 важные и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 17 · блокер · сервисному аккаунту выданы права `cluster-admin` на весь кластер**

Для удаления подов в одном пространстве имён задание получает полный доступ ко всему кластеру: чтение секретов всех пространств, создание любых ресурсов, управление узлами. Любая уязвимость в образе `kubectl` или в команде превращается в захват кластера. Нужны `Role` в `shop` с правилами `list` и `delete` на `pods` и `RoleBinding` в том же пространстве. `ClusterRoleBinding` здесь не нужен совсем.

**Комментарий к PR:** «Блокер: `Role` и `RoleBinding` в `shop` вместо `cluster-admin`»

</details>

<details><summary>Проблема 2</summary>

**Строка 26 · важно · расписание без `timeZone`**

Без `spec.timeZone` расписание считается по часовому поясу `kube-controller-manager`, а это обычно UTC: задание сработает в 05:00 по Москве, а не в 02:00. Поле `timeZone: Europe/Moscow` (стабильно с Kubernetes 1.27) указывает пояс явно, и переход на летнее время учитывается.

**Комментарий к PR:** «Задай `timeZone: Europe/Moscow`»

</details>

<details><summary>Проблема 3</summary>

**Строка 27 · важно · запуски могут накладываться друг на друга**

По умолчанию `concurrencyPolicy: Allow`: если ночной запуск не закончился, стартует следующий, и два `kubectl delete` работают одновременно. Требование — не стартовать. Нужно `concurrencyPolicy: Forbid`, а чтобы зависший запуск не блокировал расписание навсегда, — `activeDeadlineSeconds: 600` у Job.

**Комментарий к PR:** «Добавь `concurrencyPolicy: Forbid` и `activeDeadlineSeconds`»

</details>

<details><summary>Проблема 4</summary>

**Строка 35 · мелочь · образ с тегом `latest`**

Версия `kubectl` меняется между запусками без ведома команды, а клиент должен быть совместим с версией API-сервера. Закрепи версию (`1.34.1`).

**Комментарий к PR:** «Закрепи версию образа»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 31.** Токен ServiceAccount монтируется в под по умолчанию, и это нужно: `kubectl` внутри задания ходит в API с этим токеном. Отключать `automountServiceAccountToken` здесь не надо, хотя для обычных подов это хорошая практика.

</details>

<details><summary>Замечания вне счёта</summary>

Полезно добавить `successfulJobsHistoryLimit` и `failedJobsHistoryLimit`; по умолчанию (3 и 1) это уже приемлемо.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/nightly-cleanup-cronjob/manifest.yaml](code/fixed/nightly-cleanup-cronjob/manifest.yaml), [code/tests/nightly-cleanup-cronjob.bats](code/tests/nightly-cleanup-cronjob.bats).

```bash
cd tracks/kubernetes/code-review/code
bats tests/nightly-cleanup-cronjob.bats
```

</details>

<details><summary>Связанные материалы</summary>

- [Namespace и RBAC](../modules/10-namespaces-and-rbac/overview.ru.md)
- [Другие workload-ы: StatefulSet, DaemonSet, Job, CronJob](../modules/12-workloads/overview.ru.md)
- [Безопасность подов и сети](../modules/17-security/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Kubernetes: CronJob](https://kubernetes.io/docs/concepts/workloads/controllers/cron-jobs/)
- [Kubernetes: Using RBAC authorization](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [Kubernetes: Job (activeDeadlineSeconds)](https://kubernetes.io/docs/concepts/workloads/controllers/job/#job-termination-and-cleanup)

</details>
