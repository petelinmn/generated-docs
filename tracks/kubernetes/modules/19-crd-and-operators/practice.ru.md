---
title: "Практикум: CRD и операторы"
lang: ru
track: kubernetes
kind: module
doc: practice
slug: 19-crd-and-operators
part: 3
tags: [kubernetes, crd, operator, controller, cel, cert-manager, practice]
versions: "kind v0.30, Kubernetes 1.34.0, kubectl 1.34.1, Helm 4.3.3, cert-manager v1.21.3"
status: draft
updated: 2026-12-19
---

# Практикум: CRD и операторы

🌐 **Русский** · [English](practice.en.md)

Здесь все команды модуля идут подряд: от пустого терминала до очистки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, упражнения — в [упражнениях](exercises.ru.md).

> Как читать: выполняйте блоки сверху вниз в одном терминале. Строки после `#` — комментарии, их набирать не нужно. Вывод сокращён; время, UID и имена подов у вас будут другими.

## Часть 0. Подготовка

**Терминал.** Ubuntu в WSL или Git Bash, запущенный Docker Desktop, кластер kind `learn` из [практикума модуля 03](../03-local-cluster-and-kubectl/practice.ru.md), Helm 4 из [практикума модуля 13](../13-helm/practice.ru.md), `openssl` (есть в Git Bash), доступ в интернет. CRD, ClusterRole и cert-manager — объекты уровня кластера: в конце их удаляем явно.

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl create namespace learn-19       # widgets and certificates live here
mkdir -p /tmp/k8s19 && cd /tmp/k8s19    # all manifests below go here
```

```text
Switched to context "kind-learn".
namespace/learn-19 created
```

## Часть 1. CRD и первый объект

```bash
cat > crd.yaml <<'EOF'
apiVersion: apiextensions.k8s.io/v1
kind: CustomResourceDefinition
metadata: {name: widgets.example.com}
spec:
  group: example.com
  scope: Namespaced
  names: {kind: Widget, listKind: WidgetList, plural: widgets, singular: widget, shortNames: [wg]}
  versions:
  - name: v1
    served: true
    storage: true
    subresources: {status: {}}
    additionalPrinterColumns:
    - {name: Replicas, type: integer, jsonPath: .spec.replicas}
    - {name: Phase, type: string, jsonPath: .status.phase}
    schema:
      openAPIV3Schema:
        type: object
        properties:
          spec:
            type: object
            required: [image]
            properties:
              image: {type: string}
              replicas: {type: integer, minimum: 1, maximum: 5, default: 1}
              tier: {type: string, enum: [free, pro]}
          status:
            type: object
            properties:
              phase: {type: string}
EOF
kubectl apply -f crd.yaml
kubectl wait --for=condition=Established crd/widgets.example.com --timeout=30s
kubectl get crd widgets.example.com
kubectl api-resources --api-group=example.com
```

```text
customresourcedefinition.apiextensions.k8s.io/widgets.example.com created
customresourcedefinition.apiextensions.k8s.io/widgets.example.com condition met
NAME                  CREATED AT
widgets.example.com   2026-12-19T18:40:54Z
NAME      SHORTNAMES   APIVERSION       NAMESPACED   KIND
widgets   wg           example.com/v1   true         Widget
```

```bash
cat > w1.yaml <<'EOF'
apiVersion: example.com/v1
kind: Widget
metadata: {name: w1}
spec: {image: nginx:1.29}
EOF
kubectl -n learn-19 apply -f w1.yaml
kubectl -n learn-19 get wg
kubectl -n learn-19 get widget w1 -o jsonpath='{.spec}{"\n"}'
```

```text
widget.example.com/w1 created
NAME   REPLICAS   PHASE
w1     1
{"image":"nginx:1.29","replicas":1}
```

**Проверка:** `replicas: 1` подставил API-сервер из `default` схемы; `Phase` пуст, статус никто не писал.

## Часть 2. Проверки схемы и kubectl explain

Функция `bad` создаёт виджет с заданным `spec` (живёт только в этом терминале):

```bash
bad() { printf 'apiVersion: example.com/v1\nkind: Widget\nmetadata: {name: bad}\nspec: %s\n' "$1" | kubectl -n learn-19 apply -f - ; }
bad '{image: nginx, replicas: 9}'
bad '{replicas: 2}'
bad '{image: nginx, tier: gold}'
bad '{image: nginx, replicas: "two"}'
kubectl -n learn-19 explain widget.spec
```

```text
The Widget "bad" is invalid: spec.replicas: Invalid value: 9: spec.replicas in body should be less than or equal to 5
The Widget "bad" is invalid: spec.image: Required value
The Widget "bad" is invalid: spec.tier: Unsupported value: "gold": supported values: "free", "pro"
The Widget "bad" is invalid: spec.replicas: Invalid value: "string": spec.replicas in body must be of type integer: "string"
GROUP:      example.com
KIND:       Widget
VERSION:    v1

FIELD: spec <Object>
...
FIELDS:
  image	<string> -required-
    <no description>

  replicas	<integer>
    <no description>

  tier	<string>
  enum: free, pro
    <no description>
```

## Часть 3. Правила CEL и подвох с необязательным полем

Правило «у `free` не больше двух реплик» добавляем JSON-патчем из файла:

```bash
cat > cel-add.json <<'EOF'
[{"op":"add","path":"/spec/versions/0/schema/openAPIV3Schema/properties/spec/x-kubernetes-validations",
  "value":[{"rule":"self.tier != 'free' || self.replicas <= 2","message":"free tier allows at most 2 replicas"}]}]
EOF
kubectl patch crd widgets.example.com --type=json --patch-file cel-add.json
sleep 2
bad '{image: nginx, tier: free, replicas: 4}'
bad '{image: nginx, replicas: 9}'                                # no tier at all
kubectl -n learn-19 patch widget w1 --type=merge -p '{"spec":{"replicas":3}}'   # existing object without tier
```

```text
customresourcedefinition.apiextensions.k8s.io/widgets.example.com patched
The Widget "bad" is invalid: spec: Invalid value: "object": free tier allows at most 2 replicas
The Widget "bad" is invalid:
* spec.replicas: Invalid value: 9: spec.replicas in body should be less than or equal to 5
* spec: Invalid value: "object": no such key: tier evaluating rule: free tier allows at most 2 replicas
The Widget "w1" is invalid: spec: Invalid value: "object": no such key: tier evaluating rule: free tier allows at most 2 replicas
```

Без `tier` правило падает само и блокирует даже безобидные изменения. Исправляем через `has()`:

```bash
cat > cel-fix.json <<'EOF'
[{"op":"replace","path":"/spec/versions/0/schema/openAPIV3Schema/properties/spec/x-kubernetes-validations/0/rule",
  "value":"!has(self.tier) || self.tier != 'free' || self.replicas <= 2"}]
EOF
kubectl patch crd widgets.example.com --type=json --patch-file cel-fix.json
sleep 2
kubectl -n learn-19 patch widget w1 --type=merge -p '{"spec":{"replicas":3}}'
bad '{image: nginx, tier: free, replicas: 4}'                   # still rejected
```

```text
customresourcedefinition.apiextensions.k8s.io/widgets.example.com patched
widget.example.com/w1 patched
The Widget "bad" is invalid: spec: Invalid value: "object": free tier allows at most 2 replicas
```

## Часть 4. Pruning, status subresource и ownerReferences

Поле, которого нет в схеме:

```bash
cat > w2.yaml <<'EOF'
apiVersion: example.com/v1
kind: Widget
metadata: {name: w2}
spec: {image: nginx, color: red}
EOF
kubectl -n learn-19 apply -f w2.yaml                    # expect: strict decoding error
kubectl -n learn-19 apply --validate=false -f w2.yaml
kubectl -n learn-19 get widget w2 -o jsonpath='{.spec}{"\n"}'
kubectl -n learn-19 delete widget w2
```

```text
Error from server (BadRequest): error when creating "w2.yaml": Widget in version "v1" cannot be handled as a Widget: strict decoding error: unknown field "spec.color"
widget.example.com/w2 created
{"image":"nginx","replicas":1}
widget.example.com "w2" deleted from learn-19 namespace
```

`color` молча отброшен сервером. Теперь статус: обычный patch его не меняет, а patch через `/status` — меняет:

```bash
kubectl -n learn-19 patch widget w1 --type=merge -p '{"status":{"phase":"Ready"}}'
kubectl -n learn-19 patch widget w1 --subresource=status --type=merge -p '{"status":{"phase":"Ready"}}'
kubectl -n learn-19 get wg
```

```text
widget.example.com/w1 patched (no change)
widget.example.com/w1 patched
NAME   REPLICAS   PHASE
w1     3          Ready
```

ConfigMap, которым «владеет» виджет, удаляется вместе с ним:

```bash
W1_UID=$(kubectl -n learn-19 get widget w1 -o jsonpath='{.metadata.uid}')
cat > owned.yaml <<EOF
apiVersion: v1
kind: ConfigMap
metadata:
  name: owned
  ownerReferences:
  - {apiVersion: example.com/v1, kind: Widget, name: w1, uid: $W1_UID, controller: true, blockOwnerDeletion: true}
data: {a: "1"}
EOF
kubectl -n learn-19 apply -f owned.yaml
kubectl -n learn-19 delete widget w1
sleep 3
kubectl -n learn-19 get cm owned                        # expect: NotFound
```

```text
configmap/owned created
widget.example.com "w1" deleted from learn-19 namespace
Error from server (NotFound): configmaps "owned" not found
```

Здесь у heredoc нет кавычек (`<<EOF`): так в манифест подставляется `$W1_UID`.

## Часть 5. Игрушечный оператор

Скрипт `sh` в образе `alpine/k8s:1.35.0` (в нём есть `kubectl` и `jq`) каждые 3 секунды читает все `Widget`, создаёт или обновляет Deployment `widget-<имя>` с `ownerReferences` и пишет `status.phase`. Права — ServiceAccount и ClusterRole; в первой версии у `widgets/status` намеренно нет `get`.

```bash
cat > operator.yaml <<'EOF'
apiVersion: v1
kind: ServiceAccount
metadata: {name: widget-operator, namespace: learn-19}
---
apiVersion: rbac.authorization.k8s.io/v1
kind: ClusterRole
metadata: {name: widget-operator-19}
rules:
- {apiGroups: [example.com], resources: [widgets], verbs: [get, list, watch]}
- {apiGroups: [example.com], resources: [widgets/status], verbs: [patch, update]}
- {apiGroups: [apps], resources: [deployments], verbs: [get, list, create, patch, update]}
---
apiVersion: rbac.authorization.k8s.io/v1
kind: ClusterRoleBinding
metadata: {name: widget-operator-19}
roleRef: {apiGroup: rbac.authorization.k8s.io, kind: ClusterRole, name: widget-operator-19}
subjects: [{kind: ServiceAccount, name: widget-operator, namespace: learn-19}]
---
apiVersion: v1
kind: ConfigMap
metadata: {name: op-script, namespace: learn-19}
data:
  reconcile.sh: |
    # Toy operator: poll all Widgets every 3 s and reconcile a Deployment for each.
    while true; do
      kubectl get widgets.example.com -A -o json | jq -c '.items[]' | while read -r w; do
        ns=$(echo "$w" | jq -r .metadata.namespace)
        name=$(echo "$w" | jq -r .metadata.name)
        uid=$(echo "$w" | jq -r .metadata.uid)
        image=$(echo "$w" | jq -r .spec.image)
        replicas=$(echo "$w" | jq -r .spec.replicas)
        kubectl apply -f - <<DEP
    apiVersion: apps/v1
    kind: Deployment
    metadata:
      name: widget-$name
      namespace: $ns
      ownerReferences:
      - {apiVersion: example.com/v1, kind: Widget, name: $name, uid: $uid, controller: true, blockOwnerDeletion: true}
    spec:
      replicas: $replicas
      selector: {matchLabels: {widget: $name}}
      template:
        metadata: {labels: {widget: $name}}
        spec:
          containers: [{name: app, image: $image}]
    DEP
        avail=$(kubectl -n "$ns" get deploy "widget-$name" -o jsonpath='{.status.availableReplicas}')
        if [ "${avail:-0}" = "$replicas" ]; then phase=Ready; else phase=Progressing; fi
        kubectl -n "$ns" patch widget "$name" --subresource=status --type=merge -p "{\"status\":{\"phase\":\"$phase\"}}"
      done
      sleep 3
    done
---
apiVersion: apps/v1
kind: Deployment
metadata: {name: operator, namespace: learn-19}
spec:
  selector: {matchLabels: {app: operator}}
  template:
    metadata: {labels: {app: operator}}
    spec:
      serviceAccountName: widget-operator
      containers:
      - name: op
        image: alpine/k8s:1.35.0
        command: ["sh", "/op/reconcile.sh"]
        volumeMounts: [{name: op, mountPath: /op}]
      volumes: [{name: op, configMap: {name: op-script}}]
EOF
kubectl apply -f operator.yaml
kubectl -n learn-19 rollout status deploy/operator --timeout=300s
cat > shop.yaml <<'EOF'
apiVersion: example.com/v1
kind: Widget
metadata: {name: shop}
spec: {image: nginx:1.29, replicas: 2}
EOF
kubectl -n learn-19 apply -f shop.yaml
sleep 10
kubectl -n learn-19 logs deploy/operator --tail=2
```

```text
serviceaccount/widget-operator created
clusterrole.rbac.authorization.k8s.io/widget-operator-19 created
clusterrolebinding.rbac.authorization.k8s.io/widget-operator-19 created
configmap/op-script created
deployment.apps/operator created
deployment "operator" successfully rolled out
widget.example.com/shop created
deployment.apps/widget-shop unchanged
Error from server (Forbidden): widgets.example.com "shop" is forbidden: User "system:serviceaccount:learn-19:widget-operator" cannot get resource "widgets/status" in API group "example.com" in the namespace "learn-19"
```

`kubectl patch --subresource=status` сначала читает объект, поэтому нужен ещё `get`. Добавляем и применяем снова:

```bash
sed -i 's/resources: \[widgets\/status\], verbs: \[patch, update\]/resources: [widgets\/status], verbs: [get, patch, update]/' operator.yaml
grep 'widgets/status' operator.yaml
kubectl apply -f operator.yaml
sleep 10
kubectl -n learn-19 get wg
kubectl -n learn-19 get deploy widget-shop
kubectl -n learn-19 get deploy widget-shop -o jsonpath='{.metadata.ownerReferences[0].kind}/{.metadata.ownerReferences[0].name}{"\n"}'
```

```text
- {apiGroups: [example.com], resources: [widgets/status], verbs: [get, patch, update]}
serviceaccount/widget-operator unchanged
clusterrole.rbac.authorization.k8s.io/widget-operator-19 configured
...
NAME   REPLICAS   PHASE
shop   2          Ready
NAME          READY   UP-TO-DATE   AVAILABLE   AGE
widget-shop   2/2     2            2           14s
Widget/shop
```

Изменение `spec`, «дрейф» и удаление:

```bash
kubectl -n learn-19 patch widget shop --type=merge -p '{"spec":{"replicas":3}}'
sleep 10
kubectl -n learn-19 get wg shop --no-headers
kubectl -n learn-19 get deploy widget-shop --no-headers
kubectl -n learn-19 scale deploy widget-shop --replicas=1        # manual drift
sleep 8
kubectl -n learn-19 get deploy widget-shop --no-headers           # the operator put 3 back
kubectl -n learn-19 delete widget shop
sleep 5
kubectl -n learn-19 get deploy widget-shop                        # expect: NotFound
```

```text
widget.example.com/shop patched
shop   3     Ready
widget-shop   3/3   3     3     25s
deployment.apps/widget-shop scaled
widget-shop   3/3   3     3     33s
widget.example.com "shop" deleted from learn-19 namespace
Error from server (NotFound): deployments.apps "widget-shop" not found
```

**Проверка:** оператор привёл Deployment к `spec` виджета, отменил ручное `scale`, а после удаления виджета Deployment удалил сборщик мусора.

## Часть 6. Настоящий оператор: cert-manager

```bash
helm repo add jetstack https://charts.jetstack.io
helm repo update
helm install cm jetstack/cert-manager --version v1.21.3 -n cert-manager --create-namespace \
  --set crds.enabled=true --wait --timeout 10m | grep STATUS
kubectl get crd | grep cert-manager | awk '{print $1}'
kubectl -n cert-manager get pods
```

```text
"jetstack" has been added to your repositories
...
STATUS: deployed
certificaterequests.cert-manager.io
certificates.cert-manager.io
challenges.acme.cert-manager.io
clusterissuers.cert-manager.io
issuers.cert-manager.io
orders.acme.cert-manager.io
NAME                                          READY   STATUS    RESTARTS   AGE
cm-cert-manager-7c56d9fdc7-86p2c              1/1     Running   0          46s
cm-cert-manager-cainjector-57bb6fb95d-nm58x   1/1     Running   0          46s
cm-cert-manager-webhook-5c758887b9-4d72l      1/1     Running   0          46s
```

Строки вида `Warning: unrecognized format "int64"` при установке — предупреждения клиента, на результат они не влияют.

```bash
cat > cert.yaml <<'EOF'
apiVersion: cert-manager.io/v1
kind: Issuer
metadata: {name: selfsigned}
spec: {selfSigned: {}}
---
apiVersion: cert-manager.io/v1
kind: Certificate
metadata: {name: demo}
spec:
  secretName: demo-tls
  commonName: demo.example.test
  dnsNames: [demo.example.test]
  issuerRef: {name: selfsigned, kind: Issuer}
EOF
kubectl -n learn-19 apply -f cert.yaml
kubectl -n learn-19 wait --for=condition=Ready certificate/demo --timeout=60s
kubectl -n learn-19 get issuer,certificate
kubectl -n learn-19 get certificaterequest
kubectl -n learn-19 get secret demo-tls -o jsonpath='{.type}{"\n"}'
kubectl -n learn-19 get secret demo-tls -o jsonpath='{.data.tls\.crt}' | base64 -d | openssl x509 -noout -subject -issuer
kubectl -n learn-19 get certificaterequest -o jsonpath='{.items[0].metadata.ownerReferences[0].kind}{"\n"}'
kubectl -n learn-19 get events --field-selector involvedObject.name=demo,involvedObject.kind=Certificate \
  --sort-by=.lastTimestamp -o custom-columns=REASON:.reason,MSG:.message
```

```text
issuer.cert-manager.io/selfsigned created
certificate.cert-manager.io/demo created
certificate.cert-manager.io/demo condition met
NAME                                READY   AGE
issuer.cert-manager.io/selfsigned   True    1s

NAME                               READY   SECRET     AGE
certificate.cert-manager.io/demo   True    demo-tls   1s
NAME     APPROVED   DENIED   READY   ISSUER       REQUESTER                                            AGE
demo-1   True                True    selfsigned   system:serviceaccount:cert-manager:cm-cert-manager   1s
kubernetes.io/tls
subject=CN=demo.example.test
issuer=CN=demo.example.test
Certificate
REASON      MSG
Issuing     Issuing certificate as Secret does not exist
Generated   Stored new private key in temporary Secret resource "demo-p8j65"
Requested   Created new CertificateRequest resource "demo-1"
Issuing     The certificate has been successfully issued
```

Оператор поддерживает желаемое состояние — удалим Secret:

```bash
kubectl -n learn-19 delete secret demo-tls
for i in 1 2 3 4 5 6; do sleep 2; kubectl -n learn-19 get secret demo-tls --no-headers 2>/dev/null && break; done
```

```text
secret "demo-tls" deleted from learn-19 namespace
demo-tls   kubernetes.io/tls   3     2s
```

## Убрать за собой

Чарт cert-manager намеренно оставляет свои CRD при `helm uninstall` (иначе пропали бы все сертификаты кластера), поэтому их удаляем отдельно.

```bash
kubectl delete namespace learn-19               # widgets, operator, certificate
helm uninstall cm -n cert-manager
kubectl delete crd certificaterequests.cert-manager.io certificates.cert-manager.io \
  challenges.acme.cert-manager.io clusterissuers.cert-manager.io issuers.cert-manager.io orders.acme.cert-manager.io
kubectl delete namespace cert-manager
kubectl delete crd widgets.example.com
kubectl delete clusterrolebinding widget-operator-19
kubectl delete clusterrole widget-operator-19
helm repo remove jetstack
cd ~ && rm -rf /tmp/k8s19
kubectl get crd                                  # expect: No resources found
```

```text
namespace "learn-19" deleted
These resources were kept due to the resource policy:
[CustomResourceDefinition] challenges.acme.cert-manager.io
...
release "cm" uninstalled
customresourcedefinition.apiextensions.k8s.io "certificaterequests.cert-manager.io" deleted
...
namespace "cert-manager" deleted
customresourcedefinition.apiextensions.k8s.io "widgets.example.com" deleted
clusterrolebinding.rbac.authorization.k8s.io "widget-operator-19" deleted
clusterrole.rbac.authorization.k8s.io "widget-operator-19" deleted
"jetstack" has been removed from your repositories
No resources found
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md), [упражнения](exercises.ru.md)
- Предыдущий практикум: [планирование подов](../18-scheduling/practice.ru.md)
