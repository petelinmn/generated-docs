---
title: "Practicum: 03 · Custom resources"
lang: en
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

# Practicum: 03 · Custom resources

🌐 [Русский](practice.ru.md) · **English**

The cluster gets its own object type with validation, a status and two versions.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

The kind cluster `learn` from the [Kubernetes practicum](../../../kubernetes/modules/03-local-cluster-and-kubectl/practice.en.md) is needed.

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

## Part 1. A new type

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

## Part 2. The first object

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

**Check:** the default values were written to the object, but no Pods appeared: a type without a controller only stores data.

## Part 3. Bad objects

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

**Check:** the server itself refused wrong values, a broken rule and a typo.

## Part 4. Status separately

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

**Check:** an ordinary write does not change the status, which has an address of its own. Writing the status does not increase `generation`.

## Part 5. A new version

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

**Check:** there is one object, and it can be read in both versions. It is stored as `v1`.

## Part 6. Permissions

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

## Cleaning up

> ⚠️ Verify: deleting a CRD deletes all objects of that type in the whole cluster.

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

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
