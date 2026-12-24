---
title: "GitOps и Argo CD: базовая теория"
lang: ru
track: kubernetes
kind: module
doc: basics
slug: 20-gitops
part: 3
tags: [gitops, argocd, application, sync, declarative, drift]
versions: "Kubernetes 1.37.0 (kind v0.34), Argo CD v3.6.2, kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# GitOps и Argo CD: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · Deployment](../05-deployments/overview.ru.md), [19 · CRD и операторы](../19-crd-and-operators/overview.ru.md) · **Время:** ~2 ч

**Практикум:** все команды по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md). Здесь команды только упоминаются.

Все примеры выполнены в kind (Kubernetes 1.37.0), Argo CD v3.6.2. Источник манифестов — публичный репозиторий `argoproj/argocd-example-apps` (приложение `guestbook`), поэтому собственный репозиторий для опытов не нужен.

## О чём этот модуль

Модули 13–14 описали, как собрать манифесты для разных сред, а [модуль 05](../05-deployments/basics.ru.md) показал, как обновить Deployment. Остаётся вопрос процесса: кто и когда применяет манифесты и что делать, если состояние кластера разошлось с описанием. GitOps отвечает на него: источником истины служит Git, а в кластере работает контроллер, сводящий фактическое состояние к описанному.

К концу модуля читатель умеет:

- сформулировать четыре принципа GitOps и объяснить, чем «тянущая» схема отличается от запуска `kubectl apply` из CI;
- описать цикл сверки (reconciliation) и обнаружение дрейфа;
- откатывать изменение откатом коммита;
- создать приложение в Argo CD и прочитать его статусы Sync и Health.

## Зачем это нужно

Без GitOps выкладка выглядит так: кто-то запускает `kubectl apply` или CI-скрипт. Потом непонятно, что именно сейчас в кластере, кто и когда это менял, и как вернуть прежнее состояние. GitOps отвечает: «то, что в Git, и есть правда; кластер обязан ему соответствовать». Из этого следуют аудит (история коммитов), откат (revert), воспроизводимость (тот же репозиторий создаёт тот же кластер) и самовосстановление.

## Принципы

1. **Декларативность:** желаемое состояние описано манифестами, а не командами.
2. **Версионирование:** манифесты хранятся в Git, у каждого изменения есть автор и история.
3. **Автоматический pull:** контроллер в кластере сам забирает изменения.
4. **Непрерывная сверка:** контроллер постоянно сравнивает фактическое состояние с желаемым и устраняет расхождения.

## Установка Argo CD

```text
$ kubectl create namespace argocd
$ kubectl apply -n argocd --server-side \
    -f https://raw.githubusercontent.com/argoproj/argo-cd/stable/manifests/install.yaml
$ kubectl -n argocd get pods
argocd-application-controller-0                    1/1   Running
argocd-applicationset-controller-76c9bbbc9f-kkk82  1/1   Running
argocd-dex-server-c5c68fc58-mtbvs                  1/1   Running
argocd-notifications-controller-67bf66d585-78dmn   1/1   Running
argocd-redis-665bf4467d-wb62t                      1/1   Running
argocd-repo-server-7fb4dfb7fb-s92mr                1/1   Running
argocd-server-7c54fc4fd9-qhrxs                     1/1   Running
$ kubectl get crd | grep argoproj
applications.argoproj.io   applicationsets.argoproj.io   appprojects.argoproj.io
```

Манифест взят из ветки `stable`, и в опыте это образ `quay.io/argoproj/argocd:v3.6.2`. Для воспроизводимости в production фиксируйте версию, а не ветку. Установились семь компонентов и три CRD; их роли — в [экспертной теории](expert.ru.md#внутреннее-устройство).

## Первый Application

```yaml
apiVersion: argoproj.io/v1alpha1
kind: Application
metadata: {name: guestbook, namespace: argocd}
spec:
  project: default
  source:
    repoURL: https://github.com/argoproj/argocd-example-apps.git
    targetRevision: HEAD
    path: guestbook
  destination: {server: https://kubernetes.default.svc, namespace: learn-20}
  syncPolicy:
    syncOptions: [CreateNamespace=true]
```

- `source` — где лежат манифесты (репозиторий, ревизия, путь).
- `destination` — куда применять: `https://kubernetes.default.svc` означает «тот кластер, где работает Argo CD».
- `project: default` — проект Argo CD (границы: какие репозитории и кластеры разрешены).
- `syncOptions: [CreateNamespace=true]` — создать namespace назначения, если его нет.

Application — объект в namespace `argocd`, а не в namespace приложения.

## Статусы: Sync и Health

Сразу после создания:

```text
$ kubectl -n argocd get app guestbook --no-headers
guestbook   OutOfSync   Missing
$ kubectl -n argocd get app guestbook -o jsonpath='{range .status.resources[*]}{.kind}/{.name} {.status}{"\n"}{end}'
Service/guestbook-ui OutOfSync
Deployment/guestbook-ui OutOfSync
```

- **Sync status:** `Synced` — кластер совпадает с Git, `OutOfSync` — нет.
- **Health status:** `Healthy`, `Progressing`, `Degraded`, `Missing` (объекта нет в кластере) и другие.

Argo CD прочитал Git, увидел два объекта, но в кластере их нет: `OutOfSync` и `Missing`. Автоматической синхронизации по умолчанию нет, поэтому пока ничего не применено.

## Синхронизация

Синхронизация применяет манифесты из Git. Её запускают командой `argocd app sync` (CLI) или в интерфейсе. Без CLI то же делает запись в поле `operation` приложения:

```text
$ kubectl -n argocd patch app guestbook --type=merge \
    -p '{"operation":{"sync":{"syncOptions":["CreateNamespace=true"]}}}'
$ kubectl -n argocd get app guestbook --no-headers
guestbook   Synced   Progressing
$ kubectl -n learn-20 get deploy,svc --no-headers
deployment.apps/guestbook-ui   0/1
service/guestbook-ui           ClusterIP
$ kubectl -n argocd get app guestbook -o jsonpath='{.status.operationState.phase}'
Succeeded
```

`Synced` — манифесты применены; `Progressing` — Deployment ещё запускает под; затем `Healthy`.

Первая попытка синхронизации в опыте закончилась ошибкой:

```text
one or more objects failed to apply, reason: namespaces "learn-20" not found
```

Причина: в ручной операции опцию `CreateNamespace=true` нужно указать явно (политика приложения в операции не наследуется), подробнее — в [продвинутой теории](advanced.ru.md#опции-синхронизации-и-операции).

## Сценарий: цикл сверки из десяти строк

Принцип GitOps проще понять на модели, чем на готовом инструменте. Репозиторий содержит манифест `web.yaml`, а скрипт `sync.sh` выполняет один проход сверки: `kubectl diff` сравнивает файл с кластером, при расхождении скрипт печатает отличающиеся строки и применяет манифест. Argo CD и Flux делают то же самое постоянно и с обработкой множества нюансов.

`web.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  replicas: 2
  selector: {matchLabels: {app: web}}
  template:
    metadata: {labels: {app: web}}
    spec:
      containers:
        - name: web
          image: nginx:1.28
          imagePullPolicy: IfNotPresent
```

`sync.sh`:

```bash
#!/usr/bin/env bash
# One reconcile pass: report drift, then make the cluster match Git.
set -euo pipefail
ctx=(--context kind-learn -n learn-20)
if kubectl "${ctx[@]}" diff -f web.yaml >drift.txt; then
  echo "in sync"
else
  echo "drift detected:"; grep -E '^[+-] .*(replicas|image):' drift.txt || true
  kubectl "${ctx[@]}" apply -f web.yaml
fi
```

Пять шагов: первая синхронизация, ручное вмешательство (дрейф), плохой коммит, откат коммита (`git revert`):

```text
$ git init && git add web.yaml && git commit -m "web: 2 replicas, nginx 1.28"
$ ./sync.sh
drift detected:
+  replicas: 2
+      - image: nginx:1.28
deployment.apps/web created
$ kubectl -n learn-20 scale deploy web --replicas=5      # a manual change
deployment.apps/web scaled
$ ./sync.sh
drift detected:
-  replicas: 5
+  replicas: 2
deployment.apps/web configured
$ sed -i 's/nginx:1.28/nginx:9.9.9/' web.yaml && git commit -am "bump nginx to 9.9.9"
$ ./sync.sh
drift detected:
-      - image: nginx:1.28
+      - image: nginx:9.9.9
deployment.apps/web configured
$ kubectl -n learn-20 get pods
web-54df7b54ff-7482z   0/1   ErrImagePull
web-5c4f6f6d4f-khghk   1/1   Running
web-5c4f6f6d4f-pbcdz   1/1   Running
$ git revert --no-edit HEAD && git log --oneline
8583074 Revert "bump nginx to 9.9.9"
6342aad bump nginx to 9.9.9
aef6225 web: 2 replicas, nginx 1.28
$ ./sync.sh
drift detected:
-      - image: nginx:9.9.9
+      - image: nginx:1.28
deployment.apps/web configured
$ kubectl -n learn-20 get deploy web
web   2/2   2     2
```

### Разбор

- Первый проход: кластер пуст, `diff` видит добавление всех строк, скрипт применяет манифест. Повторный запуск без изменений сообщает `in sync` и ничего не делает: сверка идемпотентна.
- Ручное `scale --replicas=5` создало дрейф: фактические 5 реплик расходятся с `replicas: 2` в Git. Проход сверки показал строки `-  replicas: 5` и `+  replicas: 2` и вернул кластер к описанию. В этом самовосстановление (self-heal): ручные правки в кластере не живут дольше следующей сверки, поэтому менять состояние нужно коммитом.
- Плохой коммит с несуществующим тегом образа применился, но Deployment не уронил сервис: новый Pod завис в `ErrImagePull`, а две старые реплики продолжили работать ([модуль 05](../05-deployments/basics.ru.md)). GitOps не заменяет безопасные стратегии выкладки, а использует их.
- Откат — обычный `git revert`: новый коммит возвращает прежнее содержимое, а сверка применяет его. В истории остались и плохой коммит, и его откат, поэтому видно, кто, когда и что менял. Это и есть аудит, ради которого вводят GitOps.
- Настоящие инструменты отличаются от модели в деталях: они сами забирают изменения из удалённого репозитория (pull), работают непрерывно, удаляют объекты, исчезнувшие из Git (prune), показывают статусы Sync и Health и умеют шаблоны Helm и Kustomize ([модуль 13](../13-helm/basics.ru.md), [модуль 14](../14-kustomize/basics.ru.md)).

## Тянущая и толкающая схемы

В толкающей (push) схеме CI после сборки сам выполняет `kubectl apply`, для чего ему нужны учётные данные кластера. Они хранятся в системе CI, то есть за пределами кластера и, как правило, с широкими правами. В тянущей (pull) схеме CI только собирает образ и обновляет манифесты в Git, а контроллер внутри кластера забирает изменения сам: наружу кластер не открывается, а права контроллера ограничены его namespace или набором ресурсов. Это уменьшает поверхность атаки и делает кластер единственным местом, где решается, что применять.

Вторая разница в сверке. Скрипт CI запускается один раз по событию и о последующих ручных правках не знает, а контроллер сравнивает состояние постоянно. Поэтому GitOps обнаруживает дрейф, а не только применяет новое. Цена этого подхода: изменение идёт в два шага (коммит и ожидание сверки), а секреты нельзя хранить в Git открытым текстом: нужны шифрование (Sealed Secrets, SOPS) или внешние хранилища ([модуль 07](../07-config-and-secrets/basics.ru.md)).

## Когда что использовать

| Подход | Подходит | Не подходит |
|---|---|---|
| `kubectl apply` вручную | эксперименты, один разработчик | команда, продакшен: нет аудита |
| `kubectl apply` из CI («толкающая» схема) | простые проекты | кластер вне досягаемости CI, дрейф не лечится |
| GitOps: Argo CD или Flux («тянущая» схема) | несколько сред и кластеров, аудит, самовосстановление | быстрые эксперименты: каждое изменение идёт через Git |
| Helm без GitOps | установка чужого ПО | нет сверки: дрейф остаётся |
| Terraform | облачная инфраструктура, сами кластеры | частые изменения приложений |

Сравнение: Argo CD и Flux решают одну задачу. Argo CD даёт веб-интерфейс и наглядные статусы, Flux состоит из набора контроллеров без собственного интерфейса и ближе к «чистому» Kubernetes. Выбор часто определяется привычками команды. Трек CI/CD ([CI/CD](../../../cicd/overview.ru.md)) разбирает, как собирать образы и обновлять репозиторий манифестов, после чего GitOps-контроллер выкладывает результат.

## Попробуйте сами

1. Запустите `sync.sh` дважды подряд без изменений. Что напечатает второй запуск?
2. Измените число реплик вручную через `kubectl scale`, затем запустите `sync.sh`. Что останется в кластере?
3. Сделайте коммит с опечаткой в теге образа и откатите его. Сколько коммитов будет в истории?

<details>
<summary>Ответы</summary>

1. `in sync`: различий нет, и скрипт ничего не применяет.
2. Число реплик из Git (2): сверка обнаружила дрейф и перезаписала ручное изменение.
3. Три: исходный, плохой и откат; `git revert` не удаляет историю, а добавляет коммит.

</details>

## Ошибки новичка

- ❌ Ждать, что `Application` сам применит манифесты → ✅ нужна синхронизация (вручную или `automated`).
- ❌ Путать `OutOfSync` (расхождение с Git) и `Degraded` (приложение нездорово).
- ❌ Брать манифесты из `HEAD` без фиксации в production → ✅ тег или коммит в `targetRevision`.
- ❌ Создавать `Application` не в `argocd` → ✅ по умолчанию Argo CD следит за своим namespace.
- ❌ Править объекты в кластере вручную → ✅ менять Git.

## Итоги

- GitOps: желаемое состояние лежит в Git, контроллер в кластере тянет изменения и непрерывно сверяет фактическое состояние с описанным.
- Ручные правки в кластере считаются дрейфом и отменяются сверкой, поэтому меняют состояние коммитом.
- Откат — `git revert`: история сохраняется, а предыдущее состояние возвращается сверкой.
- GitOps не отменяет безопасную выкладку: плохой образ по-прежнему останавливает перекат на Pod'ах, которые не стали готовыми.
- Argo CD показывает статусы Sync (совпадает ли с Git) и Health (здоров ли ресурс).

**Дальше:** остался разбор типичных сбоев. [Модуль 21](../21-troubleshooting/basics.ru.md) собирает рабочие приёмы диагностики кластера.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — автосинхронизация, self-heal, Helm, удаление
- CRD и операторы: [19 · CRD и операторы](../19-crd-and-operators/overview.ru.md)
- Deployment: [05 · Deployment](../05-deployments/overview.ru.md)

## Источники

- [Argo CD: Getting Started](https://argo-cd.readthedocs.io/en/stable/getting_started/)
- [Argo CD: Declarative Setup](https://argo-cd.readthedocs.io/en/stable/operator-manual/declarative-setup/)
- [Argo CD: Automated Sync Policy](https://argo-cd.readthedocs.io/en/stable/user-guide/auto_sync/)
- [argocd-example-apps](https://github.com/argoproj/argocd-example-apps)
- [OpenGitOps: principles](https://opengitops.dev/)
