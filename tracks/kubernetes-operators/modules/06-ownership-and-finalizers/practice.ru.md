---
title: "Практикум: 06 · Владение и финализаторы"
lang: ru
track: kubernetes-operators
kind: module
doc: practice
slug: 06-ownership-and-finalizers
part: 2
tags: [kubernetes, operator, owner-references, finalizers, garbage-collection]
versions: "Kubernetes 1.34"
status: draft
updated: 2027-01-02
---

# Практикум: 06 · Владение и финализаторы

🌐 **Русский** · [English](practice.en.md)

Связи владения и финализаторы задаются вручную, без кода оператора: так видно, что делает сам кластер.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен кластер kind `learn` из [практикума Kubernetes](../../../kubernetes/modules/03-local-cluster-and-kubectl/practice.ru.md).

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-op6
kubectl config set-context --current --namespace=learn-op6
```

```text
Switched to context "kind-learn".
namespace/learn-op6 created
Context "kind-learn" modified.
```

## Часть 1. Владелец

```bash
kubectl create configmap shop; U=$(kubectl get configmap shop -o jsonpath='{.metadata.uid}')
child() { printf 'apiVersion: v1\nkind: ConfigMap\nmetadata:\n  name: %s\n  ownerReferences:\n    - {apiVersion: v1, kind: ConfigMap, name: shop, uid: %s, blockOwnerDeletion: true}\n' "$1" "$2"; }
child page "$U" | kubectl apply -f -; child prices "$U" | kubectl apply -f -
kubectl delete configmap shop; sleep 3
kubectl get configmap --field-selector metadata.name!=kube-root-ca.crt
```

```text
configmap/shop created
configmap/page created
configmap/prices created
configmap "shop" deleted from learn-op6 namespace
No resources found in learn-op6 namespace.
```

**Проверка:** удалён только владелец, остальное убрал сборщик мусора кластера.

## Часть 2. Оставить детей

```bash
kubectl create configmap shop; U=$(kubectl get configmap shop -o jsonpath='{.metadata.uid}')
child page "$U" | kubectl apply -f -
kubectl delete configmap shop --cascade=orphan; sleep 2
kubectl get configmap page -o jsonpath='{.metadata.name} owners={.metadata.ownerReferences}{"\n"}'
```

```text
configmap/shop created
configmap/page created
configmap "shop" deleted from learn-op6 namespace
page owners=
```

## Часть 3. Чужой uid

```bash
child lost 00000000-0000-0000-0000-000000000000 | kubectl apply -f -
for i in $(seq 1 30); do kubectl get configmap lost >/dev/null 2>&1 || { echo "removed by the garbage collector"; break; }; sleep 1; done
```

```text
configmap/lost created
removed by the garbage collector
```

**Проверка:** объект со ссылкой на несуществующего владельца исчез. Поэтому ссылку берут с прочитанного владельца, а не пишут вручную.

## Часть 4. Финализатор

```bash
kubectl create configmap bucket
kubectl patch configmap bucket --type=merge -p '{"metadata":{"finalizers":["example.com/cleanup"]}}'
kubectl delete configmap bucket --wait=false
kubectl get configmap bucket -o jsonpath='deleting={.metadata.deletionTimestamp} finalizers={.metadata.finalizers}{"\n"}' | sed -E 's/=[0-9-]+T[0-9:]+Z/=<time>/'
```

```text
configmap/bucket created
configmap/bucket patched
configmap "bucket" deleted from learn-op6 namespace
deleting=<time> finalizers=["example.com/cleanup"]
```

**Проверка:** объект помечен на удаление, но остаётся: кластер ждёт, пока оператор уберёт внешние ресурсы.

## Часть 5. Пока объект удаляется

```bash
kubectl patch configmap bucket --type=json -p '[{"op":"add","path":"/metadata/finalizers/-","value":"example.com/late"}]' 2>&1 | grep -oE 'Forbidden: .*'
kubectl create configmap bucket 2>&1 | grep -oE 'object is being deleted.*|already exists'
```

```text
Forbidden: no new finalizers can be added if the object is being deleted, found new finalizers []string{"example.com/late"}
object is being deleted: configmaps "bucket" already exists
```

## Часть 6. Оператор закончил

```bash
echo "external bucket removed"                                # an operator would do real work here
kubectl patch configmap bucket --type=json -p '[{"op":"remove","path":"/metadata/finalizers"}]'
kubectl get configmap bucket 2>&1 | head -1
```

```text
external bucket removed
configmap/bucket patched
Error from server (NotFound): configmaps "bucket" not found
```

> ⚠️ Проверить: если снять финализатор вручную у зависшего объекта, внешний ресурс останется без хозяина. Сначала выясняют, почему оператор этого не сделал.

## Часть 7. Зависшее пространство имён

```bash
kubectl create namespace learn-op6b
kubectl create configmap stuck -n learn-op6b
kubectl patch configmap stuck -n learn-op6b --type=merge -p '{"metadata":{"finalizers":["example.com/cleanup"]}}'
kubectl delete namespace learn-op6b --wait=false; sleep 8
kubectl get namespace learn-op6b -o jsonpath='{range .status.conditions[?(@.status=="True")]}{.type}: {.message}{"\n"}{end}'
kubectl patch configmap stuck -n learn-op6b --type=merge -p '{"metadata":{"finalizers":null}}'
kubectl wait --for=delete namespace/learn-op6b --timeout=60s && echo gone
```

```text
namespace/learn-op6b created
configmap/stuck created
configmap/stuck patched
namespace "learn-op6b" deleted
NamespaceContentRemaining: Some resources are remaining: configmaps. has 1 resource instances
NamespaceFinalizersRemaining: Some content in the namespace has finalizers remaining: example.com/cleanup in 1 resource instances
configmap/stuck patched
namespace/learn-op6b condition met
gone
```

**Проверка:** условие пространства имён само называет объект и финализатор, которые держат удаление.

## Убрать за собой

```bash
kubectl config set-context --current --namespace=default
kubectl delete namespace learn-op6
```

```text
Context "kind-learn" modified.
namespace "learn-op6" deleted
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
