---
title: "Практикум: 01 · API и цикл согласования"
lang: ru
track: kubernetes-operators
kind: module
doc: practice
slug: 01-api-and-controllers
part: 1
tags: [kubernetes, operator, controller, reconciliation, kubernetes-api]
versions: "Kubernetes 1.34"
status: draft
updated: 2027-01-02
---

# Практикум: 01 · API и цикл согласования

🌐 **Русский** · [English](practice.en.md)

Объекты создаются и меняются через API, а контроллеры исправляют расхождения. Видно, кто из них что делает и как сервер разрешает споры.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен кластер kind `learn` из [практикума Kubernetes](../../../kubernetes/modules/03-local-cluster-and-kubectl/practice.ru.md).

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-op1
kubectl config set-context --current --namespace=learn-op1
```

```text
Switched to context "kind-learn".
namespace/learn-op1 created
Context "kind-learn" modified.
```

## Часть 1. Желаемое и настоящее

```bash
kubectl create deployment shop --image=nginx:1.29 --replicas=2
kubectl rollout status deployment/shop | tail -1
kubectl get deployment shop -o jsonpath='want={.spec.replicas} have={.status.readyReplicas}{"\n"}'
kubectl get rs,pods -o custom-columns='KIND:.kind,OWNER:.metadata.ownerReferences[0].kind'
```

```text
deployment.apps/shop created
deployment "shop" successfully rolled out
want=2 have=2
KIND         OWNER
ReplicaSet   Deployment
Pod          ReplicaSet
Pod          ReplicaSet
```

**Проверка:** вы создали один объект. ReplicaSet создал контроллер Deployment, Pod — контроллер ReplicaSet.

## Часть 2. Контроллер исправляет

```bash
kubectl delete pod -l app=shop --wait=false >/dev/null
kubectl rollout status deployment/shop | tail -1
RS=$(kubectl get rs -o name | head -1)
kubectl scale $RS --replicas=5; sleep 3
kubectl get $RS -o jsonpath='replicas={.spec.replicas}{"\n"}'
```

```text
deployment "shop" successfully rolled out
replicaset.apps/shop-bb79654b4 scaled
replicas=2
```

**Проверка:** Pod созданы заново. Правка ReplicaSet отменена: число копий ему задаёт Deployment.

## Часть 3. Номер изменений

```bash
V='generation={.metadata.generation} observed={.status.observedGeneration}{"\n"}'
kubectl get deployment shop -o jsonpath="$V"
kubectl label deployment shop team=core; kubectl get deployment shop -o jsonpath="$V"
kubectl scale deployment shop --replicas=3; sleep 1; kubectl get deployment shop -o jsonpath="$V"
```

```text
generation=1 observed=1
deployment.apps/shop labeled
generation=1 observed=1
deployment.apps/shop scaled
generation=2 observed=2
```

**Проверка:** `generation` растёт только при изменении `spec`, метка его не меняет. Когда `observedGeneration` догнал его, контроллер уже видел вашу правку.

## Часть 4. Два автора

```bash
kubectl create configmap settings --from-literal=colour=red
kubectl get configmap settings -o yaml > old.yaml
kubectl patch configmap settings --type=merge -p '{"data":{"colour":"blue"}}'
sed -i 's/colour: red/colour: green/' old.yaml
kubectl replace -f old.yaml 2>&1 | grep -oE 'Conflict|the object has been modified'
kubectl get configmap settings -o jsonpath='{.data.colour}{"\n"}'
```

```text
configmap/settings created
configmap/settings patched
Conflict
the object has been modified
blue
```

**Проверка:** сохранение старой версии отклонено по `resourceVersion`. Оператор в таком случае читает объект заново и повторяет.

## Часть 5. Кто владеет полем

```bash
cm() { printf 'apiVersion: v1\nkind: ConfigMap\nmetadata: {name: shared}\ndata: {%s}\n' "$1"; }
cm 'size: "1"' | kubectl apply --server-side --field-manager=anna -f -
cm 'mode: fast' | kubectl apply --server-side --field-manager=bob -f -
cm 'size: "9"' | kubectl apply --server-side --field-manager=bob -f - 2>&1 | grep -oE 'conflict with .*'
kubectl get configmap shared -o jsonpath='{.data}{"\n"}'
```

```text
configmap/shared serverside-applied
configmap/shared serverside-applied
conflict with "anna": .data.size
{"mode":"fast","size":"1"}
```

**Проверка:** авторы меняют разные поля и не мешают друг другу. Чужое поле без `--force-conflicts` не изменить.

## Часть 6. Подписка на изменения

```bash
kubectl get configmap settings -w --output-watch-events > events.txt & sleep 1
for c in one two; do kubectl patch configmap settings --type=merge -p "{\"data\":{\"colour\":\"$c\"}}" >/dev/null; done
kubectl delete configmap settings; sleep 1; kill $!; cat events.txt
```

```text
configmap "settings" deleted from learn-op1 namespace
EVENT      NAME       DATA   AGE
ADDED      settings   1      <age>
MODIFIED   settings   1      <age>
MODIFIED   settings   1      <age>
DELETED    settings   1      <age>
```

Так контроллеры узнают об изменениях: сервер сам присылает события.

## Убрать за собой

```bash
rm old.yaml events.txt
kubectl config set-context --current --namespace=default
kubectl delete namespace learn-op1
```

```text
Context "kind-learn" modified.
namespace "learn-op1" deleted
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
