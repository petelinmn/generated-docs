---
title: "Practicum: CRDs and operators"
lang: en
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

# Practicum: CRDs and operators

🌐 [Русский](practice.ru.md) · **English**

Here all the module's commands go in a row: from an empty terminal to cleaning up. The theory is in the [basic](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the exercises are in the [exercises](exercises.en.md).

> How to read: run the blocks top to bottom in one terminal. Lines after `#` are comments, you don't need to type them. The output is trimmed; times, UIDs and pod names will differ for you.

## Part 0. Preparation

**Terminal.** Ubuntu in WSL or Git Bash, Docker Desktop running, the kind cluster `learn` from the [module 03 practicum](../03-local-cluster-and-kubectl/practice.en.md), Helm 4 from the [module 13 practicum](../13-helm/practice.en.md), `openssl` (Git Bash has it), internet access. CRDs, ClusterRoles and cert-manager are cluster-level objects: we remove them explicitly at the end.

```bash
kubectl config use-context kind-learn   # work with the learn cluster, not another one
kubectl create namespace learn-19       # widgets and certificates live here
mkdir -p /tmp/k8s19 && cd /tmp/k8s19    # all manifests below go here
```

```text
Switched to context "kind-learn".
namespace/learn-19 created
```

## Part 1. A CRD and the first object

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

**Check:** `replicas: 1` was filled in by the API server from the schema `default`; `Phase` is empty, nobody wrote a status.

## Part 2. Schema checks and kubectl explain

The `bad` function creates a widget with the given `spec` (it lives only in this terminal):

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

## Part 3. CEL rules and the optional-field gotcha

We add the rule "the `free` tier has at most two replicas" with a JSON patch from a file:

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

Without `tier` the rule fails by itself and blocks even harmless changes. Fix it with `has()`:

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

## Part 4. Pruning, the status subresource and ownerReferences

A field that is not in the schema:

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

The server silently dropped `color`. Now the status: a plain patch does not change it, a patch through `/status` does:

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

A ConfigMap "owned" by the widget is deleted together with it:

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

This heredoc has no quotes (`<<EOF`): that is how `$W1_UID` gets substituted into the manifest.

## Part 5. A toy operator

An `sh` script in the `alpine/k8s:1.35.0` image (it has `kubectl` and `jq`) reads all `Widget` objects every 3 seconds, creates or updates a `widget-<name>` Deployment with `ownerReferences` and writes `status.phase`. The permissions are a ServiceAccount and a ClusterRole; the first version deliberately lacks `get` on `widgets/status`.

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

`kubectl patch --subresource=status` reads the object first, so `get` is needed too. Add it and apply again:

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

A `spec` change, a "drift" and the deletion:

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

**Check:** the operator brought the Deployment in line with the widget `spec`, undid the manual `scale`, and after the widget was deleted the garbage collector removed the Deployment.

## Part 6. A real operator: cert-manager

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

Lines like `Warning: unrecognized format "int64"` during the install are client warnings and do not affect the result.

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

The operator keeps the desired state — delete the Secret:

```bash
kubectl -n learn-19 delete secret demo-tls
for i in 1 2 3 4 5 6; do sleep 2; kubectl -n learn-19 get secret demo-tls --no-headers 2>/dev/null && break; done
```

```text
secret "demo-tls" deleted from learn-19 namespace
demo-tls   kubernetes.io/tls   3     2s
```

## Cleaning up

The cert-manager chart deliberately keeps its CRDs on `helm uninstall` (otherwise every certificate in the cluster would vanish), so we delete them separately.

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

## Related materials

- [Basic theory](basics.en.md), [advanced](advanced.en.md), [expert](expert.en.md), [exercises](exercises.en.md)
- Previous practicum: [pod scheduling](../18-scheduling/practice.en.md)
