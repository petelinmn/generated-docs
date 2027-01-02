---
title: "Практикум: 03 · Свои ресурсы"
lang: ru
track: kubernetes-operators
kind: module
doc: practice
slug: 03-custom-resources
part: 1
tags: [kubernetes, crd, openapi-schema, cel, api-versioning]
versions: "Kubernetes 1.34"
status: draft
updated: 2027-01-02
---

# Практикум: 03 · Свои ресурсы

🌐 **Русский** · [English](practice.en.md)

В кластере появляется свой тип объекта с проверками, статусом и двумя версиями.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен кластер kind `learn` из [практикума Kubernetes](../../../kubernetes/modules/03-local-cluster-and-kubectl/practice.ru.md).

```bash
kubectl config use-context kind-learn                        # the learning cluster, not another one
kubectl create namespace learn-op3
kubectl config set-context --current --namespace=learn-op3
```

```text
Switched to context "kind-learn".
namespace/learn-op3 created
Context "kind-learn" modified.
```

## Часть 1. Новый тип

```bash
cat > crd.yaml <<'EOT'
apiVersion: apiextensions.k8s.io/v1
kind: CustomResourceDefinition
metadata:
  name: teashops.shop.example.com
spec:
  group: shop.example.com
  scope: Namespaced
  names: {kind: TeaShop, plural: teashops, singular: teashop, shortNames: [ts]}
  versions:
    - name: v1
      served: true
      storage: true
      subresources:
        status: {}
        scale:
          specReplicasPath: .spec.replicas
          statusReplicasPath: .status.ready
      additionalPrinterColumns:
        - {name: Image, type: string, jsonPath: .spec.image}
        - {name: Replicas, type: integer, jsonPath: .spec.replicas}
      schema:
        openAPIV3Schema:
          type: object
          required: [spec]
          properties:
            spec:
              type: object
              required: [image]
              x-kubernetes-validations:
                - rule: "self.tier != 'free' || self.replicas <= 3"
                  message: "the free tier allows at most 3 replicas"
              properties:
                image: {type: string, minLength: 1}
                replicas: {type: integer, minimum: 0, maximum: 10, default: 2}
                tier: {type: string, enum: [free, paid], default: free}
            status:
              type: object
              properties:
                ready: {type: integer}
EOT
kubectl get teashops 2>&1 | head -1
kubectl apply -f crd.yaml
kubectl wait --for=condition=Established crd/teashops.shop.example.com
kubectl api-resources --api-group=shop.example.com --no-headers
```

```text
error: the server doesn't have a resource type "teashops"
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com created
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com condition met
teashops   ts    shop.example.com/v1   true   TeaShop
```

## Часть 2. Первый объект

```bash
shop() { printf 'apiVersion: shop.example.com/v1\nkind: TeaShop\nmetadata: {name: %s}\nspec: {%s}\n' "$1" "$2"; }
shop main 'image: "tea:1.0"' | kubectl apply -f -
kubectl get ts
kubectl get ts main -o jsonpath='{.spec}{"\n"}'
kubectl explain ts.spec.replicas | head -6
```

```text
teashop.shop.example.com/main created
NAME   IMAGE     REPLICAS
main   tea:1.0   2
{"image":"tea:1.0","replicas":2,"tier":"free"}
GROUP:      shop.example.com
KIND:       TeaShop
VERSION:    v1
FIELD: replicas <integer>
```

**Проверка:** значения по умолчанию записаны в объект, но Pod не появились: тип без контроллера только хранит данные.

## Часть 3. Плохие объекты

```bash
shop bad 'replicas: 50, tier: gold' | kubectl apply -f - 2>&1 | grep -oE 'spec\.[a-z]+: .*'
shop bad 'image: x, replicas: 5' | kubectl apply -f - 2>&1 | grep -oE 'the free tier.*'
shop typo 'image: x, replica: 3' | kubectl apply -f - 2>&1 | grep -oE 'unknown field.*'
```

```text
spec.replicas: Invalid value: 50: spec.replicas in body should be less than or equal to 10
spec.tier: Unsupported value: "gold": supported values: "free", "paid"
spec.image: Required value
the free tier allows at most 3 replicas
unknown field "spec.replica"
```

**Проверка:** сервер сам отклонил неверные значения, нарушенное правило и опечатку.

## Часть 4. Статус отдельно

```bash
S='status={.status} generation={.metadata.generation}{"\n"}'
kubectl patch ts main --type=merge -p '{"status":{"ready":2}}'; kubectl get ts main -o jsonpath="$S"
kubectl patch ts main --type=merge --subresource=status -p '{"status":{"ready":2}}'; kubectl get ts main -o jsonpath="$S"
kubectl scale ts main --replicas=3; kubectl get ts main -o jsonpath="$S"
```

```text
teashop.shop.example.com/main patched (no change)
status= generation=1
teashop.shop.example.com/main patched
status={"ready":2} generation=1
teashop.shop.example.com/main scaled
status={"ready":2} generation=2
```

**Проверка:** обычная запись статус не меняет, для него есть отдельный адрес. Запись статуса не увеличивает `generation`.

## Часть 5. Новая версия

```bash
sed 's/- name: v1$/- name: v2/; s/storage: true/storage: false/' crd.yaml | sed -n '/- name: v2/,$p' > v2.part
cat crd.yaml v2.part > crd2.yaml; kubectl apply -f crd2.yaml
sleep 2; kubectl get teashops.v2.shop.example.com main -o jsonpath='{.apiVersion} {.spec.image}{"\n"}'
kubectl get crd teashops.shop.example.com -o jsonpath='stored: {.status.storedVersions}{"\n"}'
```

```text
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com configured
shop.example.com/v2 tea:1.0
stored: ["v1"]
```

**Проверка:** объект один, а читать его можно в обеих версиях. Хранится он в `v1`.

## Часть 6. Права

```bash
kubectl create serviceaccount viewer
kubectl create role ts-view --verb=get,list --resource=teashops.shop.example.com
kubectl create rolebinding ts-view --role=ts-view --serviceaccount=learn-op3:viewer
for v in list delete; do echo "$v: $(kubectl auth can-i $v teashops.shop.example.com --as=system:serviceaccount:learn-op3:viewer 2>/dev/null)"; done
```

```text
serviceaccount/viewer created
role.rbac.authorization.k8s.io/ts-view created
rolebinding.rbac.authorization.k8s.io/ts-view created
list: yes
delete: no
```

## Убрать за собой

> ⚠️ Проверить: удаление CRD удаляет все объекты этого типа во всём кластере.

```bash
rm crd.yaml crd2.yaml v2.part
kubectl delete crd teashops.shop.example.com
kubectl config set-context --current --namespace=default
kubectl delete namespace learn-op3
```

```text
customresourcedefinition.apiextensions.k8s.io "teashops.shop.example.com" deleted
Context "kind-learn" modified.
namespace "learn-op3" deleted
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
