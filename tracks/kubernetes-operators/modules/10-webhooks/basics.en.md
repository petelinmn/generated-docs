---
title: "10 · Webhooks and API versions: basics"
lang: en
track: kubernetes-operators
kind: module
doc: basics
slug: 10-webhooks
part: 3
tags: [kubernetes, operator, webhooks, admission-control, crd-versioning]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 10 · Webhooks and API versions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-custom-resources/basics.en.md), [module 09](../09-testing/basics.en.md) · **Time:** ~2 h

## What this module is about

The CRD schema from [module 03](../03-custom-resources/basics.en.md) checks the fields of one object. It cannot count the shops in a namespace or add a registry address to an image. The operator notices a mistake late: the object is already saved. By the end of the module you can:

- complete and reject objects before they are saved;
- choose between the schema, a policy and a webhook;
- introduce a new API version without breaking old manifests.

## The model: goods acceptance

A delivery of tea goes through acceptance. The storekeeper first fills in what is missing in the delivery note: the warehouse number. Then an inspector checks it against the rules and either stamps it or sends the goods back. Only accepted goods reach the shelf.

An **admission webhook** is such an employee living outside the API server. The server sends it the object over HTTPS and waits for an answer.

```mermaid
flowchart LR
  U[kubectl apply] --> A[API server: access rights]
  A --> M[mutating webhook: complete]
  M --> S[schema and CEL]
  S --> V[validating webhook: accept or reject]
  V --> E[(etcd)]
  E --> O[operator: Reconcile]
```

| Kind | What it can do | Order |
|---|---|---|
| mutating | add and correct fields | first |
| validating | accept, warn, reject | last, sees the result |

## Setup

The `teashop` project after [module 09](../09-testing/basics.en.md) and the `KUBEBUILDER_ASSETS` variable from the same module. In your own project the webhook skeleton is created with `kubebuilder create webhook --group shop --version v1 --kind TeaShop --defaulting --programmatic-validation`.

## Two rules of a shop

- A short image name gets the registry address: `tea-shop:1.0` → `registry.example.com/tea-shop:1.0`.
- A namespace has at most two shops. A single object knows nothing about that: a list is needed.

The file `internal/webhook/v1/teashop_webhook.go`:

```go
package v1

import (
	"context"
	"fmt"
	"strings"

	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/webhook/admission"

	shopv1 "example.com/teashop/api/v1"
)

const (
	defaultRegistry = "registry.example.com"
	maxShops        = 2
)

// SetupTeaShopWebhookWithManager registers the webhooks of TeaShop.
func SetupTeaShopWebhookWithManager(mgr ctrl.Manager) error {
	return ctrl.NewWebhookManagedBy(mgr, &shopv1.TeaShop{}).
		WithDefaulter(&TeaShopDefaulter{}).
		WithValidator(&TeaShopValidator{Reader: mgr.GetClient()}).
		Complete()
}

// +kubebuilder:webhook:path=/mutate-shop-example-com-v1-teashop,mutating=true,failurePolicy=fail,sideEffects=None,groups=shop.example.com,resources=teashops,verbs=create;update,versions=v1,name=mteashop-v1.kb.io,admissionReviewVersions=v1

// TeaShopDefaulter adds the registry to a short image name.
type TeaShopDefaulter struct{}

func (d *TeaShopDefaulter) Default(_ context.Context, shop *shopv1.TeaShop) error {
	if !strings.Contains(shop.Spec.Image, "/") {
		shop.Spec.Image = defaultRegistry + "/" + shop.Spec.Image
	}
	return nil
}

// +kubebuilder:webhook:path=/validate-shop-example-com-v1-teashop,mutating=false,failurePolicy=fail,sideEffects=None,groups=shop.example.com,resources=teashops,verbs=create,versions=v1,name=vteashop-v1.kb.io,admissionReviewVersions=v1

// TeaShopValidator limits the number of shops in a namespace.
type TeaShopValidator struct {
	Reader client.Reader
}

func (v *TeaShopValidator) ValidateCreate(ctx context.Context, shop *shopv1.TeaShop) (admission.Warnings, error) {
	var shops shopv1.TeaShopList
	if err := v.Reader.List(ctx, &shops, client.InNamespace(shop.Namespace)); err != nil {
		return nil, err
	}
	if len(shops.Items) >= maxShops {
		return nil, fmt.Errorf("namespace %s already has %d shops, the limit is %d",
			shop.Namespace, len(shops.Items), maxShops)
	}
	if shop.Spec.Replicas != nil && *shop.Spec.Replicas == 1 {
		return admission.Warnings{"one replica: the shop closes during updates"}, nil
	}
	return nil, nil
}

func (v *TeaShopValidator) ValidateUpdate(context.Context, *shopv1.TeaShop, *shopv1.TeaShop) (admission.Warnings, error) {
	return nil, nil
}

func (v *TeaShopValidator) ValidateDelete(context.Context, *shopv1.TeaShop) (admission.Warnings, error) {
	return nil, nil
}
```

`Default` changes the object it is given, `ValidateCreate` returns warnings and an error. An error means a refusal, and the user sees its text. Updates and deletions are not checked here, so the validating webhook's marker has only `verbs=create`.

The `+kubebuilder:webhook` markers become a manifest that tells the server for which requests and at which path to call the webhook.

```bash
controller-gen webhook paths=./internal/webhook/v1 output:webhook:artifacts:config=config/webhook
grep -E '^kind|name:|path:|failurePolicy|operations|- (CREATE|UPDATE)|timeout' config/webhook/manifests.yaml
```

```text
kind: MutatingWebhookConfiguration
  name: mutating-webhook-configuration
      name: webhook-service
      path: /mutate-shop-example-com-v1-teashop
  failurePolicy: Fail
  name: mteashop-v1.kb.io
    operations:
    - CREATE
    - UPDATE
kind: ValidatingWebhookConfiguration
  name: validating-webhook-configuration
      name: webhook-service
      path: /validate-shop-example-com-v1-teashop
  failurePolicy: Fail
  name: vteashop-v1.kb.io
    operations:
    - CREATE
```

## A check on a real server

The server calls a webhook only over HTTPS with a trusted certificate. envtest creates the certificate itself, so everything can be tried without a cluster. The program `demo/main.go` starts an API server and the webhook and creates three shops:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"

	"github.com/go-logr/logr"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	"k8s.io/client-go/rest"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/envtest"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
	"sigs.k8s.io/controller-runtime/pkg/webhook"

	shopv1 "example.com/teashop/api/v1"
	webhookv1 "example.com/teashop/internal/webhook/v1"
)

type printWarnings struct{}

func (printWarnings) HandleWarningHeaderWithContext(_ context.Context, _ int, _ string, text string) {
	fmt.Println("  warning:", text)
}

func main() {
	env := &envtest.Environment{
		CRDDirectoryPaths:     []string{"config/crd/bases"},
		WebhookInstallOptions: envtest.WebhookInstallOptions{Paths: []string{"config/webhook"}},
	}
	cfg, err := env.Start()
	must(err)
	defer func() { _ = env.Stop() }()

	scheme := runtime.NewScheme()
	must(errors.Join(clientgoscheme.AddToScheme(scheme), shopv1.AddToScheme(scheme)))
	hooks := env.WebhookInstallOptions
	mgr, err := ctrl.NewManager(cfg, ctrl.Options{
		Scheme: scheme, Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
		WebhookServer: webhook.NewServer(webhook.Options{
			Host: hooks.LocalServingHost, Port: hooks.LocalServingPort, CertDir: hooks.LocalServingCertDir,
		}),
	})
	must(err)
	must(webhookv1.SetupTeaShopWebhookWithManager(mgr))
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	go func() { must(mgr.Start(ctx)) }()
	for mgr.GetWebhookServer().StartedChecker()(nil) != nil {
		time.Sleep(100 * time.Millisecond)
	}

	userConfig := rest.CopyConfig(cfg)
	userConfig.WarningHandlerWithContext = printWarnings{}
	c, err := client.New(userConfig, client.Options{Scheme: scheme})
	must(err)
	one := int32(1)
	for _, shop := range []*shopv1.TeaShop{
		{ObjectMeta: metav1.ObjectMeta{Name: "north"}, Spec: shopv1.TeaShopSpec{Image: "tea-shop:1.0"}},
		{ObjectMeta: metav1.ObjectMeta{Name: "south"}, Spec: shopv1.TeaShopSpec{Image: "ghcr.io/tea:1.0", Replicas: &one}},
		{ObjectMeta: metav1.ObjectMeta{Name: "west"}, Spec: shopv1.TeaShopSpec{Image: "tea-shop:1.0"}},
	} {
		shop.Namespace = "default"
		if err := c.Create(ctx, shop); err != nil {
			fmt.Println(shop.Name, "rejected:", err)
		} else {
			fmt.Println(shop.Name, "created, image", shop.Spec.Image)
		}
		time.Sleep(300 * time.Millisecond) // let the cache of the webhook catch up
	}
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
north created, image registry.example.com/tea-shop:1.0
  warning: one replica: the shop closes during updates
south created, image ghcr.io/tea:1.0
west rejected: admission webhook "vteashop-v1.kb.io" denied the request: namespace default already has 2 shops, the limit is 2
```

What happened:

- `north` was sent with a short name and saved with the full one: the client received the object after completion.
- `south` already has an address, and the webhook left it alone. The warning does not prevent creation; `kubectl` prints such lines itself.
- `west` was rejected, and the message names the webhook, the rule and the limit.

## In a cluster

Three things are needed: a `Service` in front of the operator's Pod, a certificate, and its root in the manifest's `caBundle` field. Kubebuilder relies on [cert-manager](../../../kubernetes/tools/cert-manager/overview.en.md): uncomment the `[WEBHOOK]` and `[CERTMANAGER]` sections in `config/default/kustomization.yaml`.

The price of a webhook is availability. With `failurePolicy: Fail` no shop can be created while the operator does not answer. With `Ignore` the write goes through unchecked. So a webhook answers fast, runs in two instances and touches only its own type.

## When a webhook is not needed

Forbidding the `latest` tag looks only at the object itself. **ValidatingAdmissionPolicy** exists for that: a rule in the CEL language run by the API server itself. The file `policy.yaml`:

```yaml
apiVersion: admissionregistration.k8s.io/v1
kind: ValidatingAdmissionPolicy
metadata:
  name: teashop-image
spec:
  failurePolicy: Fail
  matchConstraints:
    resourceRules:
      - apiGroups: ["shop.example.com"]
        apiVersions: ["v1"]
        operations: ["CREATE", "UPDATE"]
        resources: ["teashops"]
  validations:
    - expression: "!object.spec.image.endsWith(':latest')"
      messageExpression: "'use an exact version instead of ' + object.spec.image"
---
apiVersion: admissionregistration.k8s.io/v1
kind: ValidatingAdmissionPolicyBinding
metadata:
  name: teashop-image
spec:
  policyName: teashop-image
  validationActions: ["Deny"]
```

The file `shop.yaml`:

```yaml
apiVersion: shop.example.com/v1
kind: TeaShop
metadata:
  name: fresh
spec:
  image: tea-shop:latest
```

```bash
kubectl apply -f policy.yaml
sleep 5   # the server picks up a new policy within seconds
kubectl apply -f shop.yaml || true
```

```text
validatingadmissionpolicy.admissionregistration.k8s.io/teashop-image created
validatingadmissionpolicybinding.admissionregistration.k8s.io/teashop-image created
The teashops "fresh" is invalid: : ValidatingAdmissionPolicy 'teashop-image' with binding 'teashop-image' denied request: use an exact version instead of tea-shop:latest
```

No server and no certificates: the policy and its binding are ordinary objects.

## A new API version

An `image` field with a string is inconvenient: the tag has to be cut out. In `v2` it becomes a structure of `repository` and `tag`. `v1` cannot be removed: users' manifests rely on it. So the server serves both versions, stores one and translates between them through a **conversion webhook**.

One version is made the central one, the **hub**; the others are translated to it and from it. Three versions take two pairs of functions instead of three.

```mermaid
flowchart LR
  A[client v2] -->|v2| S[API server]
  S -->|/convert| W[webhook]
  W -->|v1| S
  S --> E[(etcd: v1)]
```

The file `api/v2/teashop_types.go`; copy `groupversion_info.go` from `api/v1` and change the version:

```go
package v2

import (
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"

	shopv1 "example.com/teashop/api/v1"
)

type Image struct {
	// +required
	// +kubebuilder:validation:MinLength=1
	Repository string `json:"repository"`

	// +required
	// +kubebuilder:validation:MinLength=1
	Tag string `json:"tag"`
}

type TeaShopSpec struct {
	// +required
	Image Image `json:"image"`

	// +optional
	// +kubebuilder:default=2
	// +kubebuilder:validation:Minimum=0
	// +kubebuilder:validation:Maximum=10
	Replicas *int32 `json:"replicas,omitempty"`
}

// +kubebuilder:object:root=true
// +kubebuilder:subresource:status
// +kubebuilder:resource:shortName=ts

// TeaShop is one shop of the chain.
type TeaShop struct {
	metav1.TypeMeta `json:",inline"`

	// +optional
	metav1.ObjectMeta `json:"metadata,omitzero"`

	// +required
	Spec TeaShopSpec `json:"spec"`

	// +optional
	Status shopv1.TeaShopStatus `json:"status,omitzero"`
}

// +kubebuilder:object:root=true

// TeaShopList contains a list of TeaShop.
type TeaShopList struct {
	metav1.TypeMeta `json:",inline"`
	metav1.ListMeta `json:"metadata,omitzero"`
	Items           []TeaShop `json:"items"`
}

func init() {
	SchemeBuilder.Register(func(s *runtime.Scheme) error {
		s.AddKnownTypes(SchemeGroupVersion, &TeaShop{}, &TeaShopList{})
		return nil
	})
}
```

Add the marker `// +kubebuilder:storageversion` above the `v1` type: objects are stored in this version. The file `internal/webhook/v2/conversion.go`:

```go
package v2

import (
	"context"
	"strings"

	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/webhook/conversion"

	shopv1 "example.com/teashop/api/v1"
	shopv2 "example.com/teashop/api/v2"
)

// SetupConversionWithManager registers the /convert endpoint; v1 is the hub.
func SetupConversionWithManager(mgr ctrl.Manager) error {
	return ctrl.NewWebhookManagedBy(mgr, &shopv1.TeaShop{}).
		WithConverter(conversion.NewHubSpokeConverter(&shopv1.TeaShop{},
			conversion.NewSpokeConverter(&shopv2.TeaShop{}, V1ToV2, V2ToV1))).
		Complete()
}

func V1ToV2(_ context.Context, src *shopv1.TeaShop, dst *shopv2.TeaShop) error {
	dst.ObjectMeta, dst.Status = src.ObjectMeta, src.Status
	dst.Spec.Replicas = src.Spec.Replicas
	repository, tag := src.Spec.Image, "latest"
	// a colon before the last slash belongs to the port of the registry
	if i := strings.LastIndex(repository, ":"); i > strings.LastIndex(repository, "/") {
		repository, tag = repository[:i], repository[i+1:]
	}
	dst.Spec.Image = shopv2.Image{Repository: repository, Tag: tag}
	return nil
}

func V2ToV1(_ context.Context, src *shopv2.TeaShop, dst *shopv1.TeaShop) error {
	dst.ObjectMeta, dst.Status = src.ObjectMeta, src.Status
	dst.Spec.Replicas = src.Spec.Replicas
	dst.Spec.Image = src.Spec.Image.Repository + ":" + src.Spec.Image.Tag
	return nil
}
```

```bash
controller-gen object crd paths=./api/v1 paths=./api/v2 output:crd:artifacts:config=config/crd/bases
grep -E '^  (- |  )name: v|served:|storage:' config/crd/bases/shop.example.com_teashops.yaml
```

```text
    name: v1
    served: true
    storage: true
  - name: v2
    served: true
    storage: false
```

The check creates a shop in `v1` and reads and changes it in `v2`:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"

	"github.com/go-logr/logr"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/envtest"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
	"sigs.k8s.io/controller-runtime/pkg/webhook"

	shopv1 "example.com/teashop/api/v1"
	shopv2 "example.com/teashop/api/v2"
	webhookv2 "example.com/teashop/internal/webhook/v2"
)

func main() {
	scheme := runtime.NewScheme()
	must(errors.Join(clientgoscheme.AddToScheme(scheme), shopv1.AddToScheme(scheme), shopv2.AddToScheme(scheme)))
	env := &envtest.Environment{
		Scheme:                scheme,
		CRDDirectoryPaths:     []string{"config/crd/bases"},
		WebhookInstallOptions: envtest.WebhookInstallOptions{IgnoreSchemeConvertible: true},
	}
	cfg, err := env.Start()
	must(err)
	defer func() { _ = env.Stop() }()
	hooks := env.WebhookInstallOptions
	mgr, err := ctrl.NewManager(cfg, ctrl.Options{
		Scheme: scheme, Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
		WebhookServer: webhook.NewServer(webhook.Options{
			Host: hooks.LocalServingHost, Port: hooks.LocalServingPort, CertDir: hooks.LocalServingCertDir,
		}),
	})
	must(err)
	must(webhookv2.SetupConversionWithManager(mgr))
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	go func() { must(mgr.Start(ctx)) }()
	for mgr.GetWebhookServer().StartedChecker()(nil) != nil {
		time.Sleep(100 * time.Millisecond)
	}

	c, err := client.New(cfg, client.Options{Scheme: scheme})
	must(err)
	key := client.ObjectKey{Namespace: "default", Name: "main"}
	must(c.Create(ctx, &shopv1.TeaShop{
		ObjectMeta: metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name},
		Spec:       shopv1.TeaShopSpec{Image: "registry.example.com:5000/tea-shop:1.0"},
	}))

	var v2 shopv2.TeaShop
	must(c.Get(ctx, key, &v2))
	fmt.Printf("read as v2: %+v\n", v2.Spec.Image)

	v2.Spec.Image.Tag = "2.0"
	must(c.Update(ctx, &v2))
	var v1 shopv1.TeaShop
	must(c.Get(ctx, key, &v1))
	fmt.Println("read as v1:", v1.Spec.Image)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
read as v2: {Repository:registry.example.com:5000/tea-shop Tag:1.0}
read as v1: registry.example.com:5000/tea-shop:2.0
```

It is one object. The port in the registry address was not taken for a tag, and the tag changed in `v2` is visible to those who read `v1`.

## When to use it

| Way | Fits | Does not fit |
|---|---|---|
| the schema and CEL in a CRD | properties of one object of your type | other types, other objects |
| `ValidatingAdmissionPolicy` | a team's rules for any types | changing the object, listing other objects |
| a webhook | computations, other objects, external data | what CEL can express |
| a check in `Reconcile` | what changes over time | a refusal before saving |
| [Kyverno, Gatekeeper](../../../kubernetes/modules/17-security/overview.en.md) | cluster-wide policies without code | the logic of one operator |

## Try it yourself

1. Create `south` with `replicas: 11`. Who rejects the request?

<details>
<summary>Answer</summary>


The CRD schema: `Maximum=10`. The validating webhook is not called: the schema is checked earlier.


</details>

2. Remove the 300 ms pause from the program. What may change?

<details>
<summary>Answer</summary>


The webhook reads a cache, which lags behind. The third shop may pass: the webhook sees only one shop or none. A limit counted this way is not strict.


</details>

3. Create a shop in `v2` and read it with `kubectl get teashops.v1.shop.example.com`. What is returned?

<details>
<summary>Answer</summary>


The same object with `image` as one string: the server called the conversion.


</details>

## Beginner mistakes

- ❌ Create other objects in a webhook → ✅ that is the job of `Reconcile`: the request may be rejected after the webhook or be a `--dry-run`.
- ❌ `resources: ["*"]` in a webhook → ✅ only your own type: a broken webhook stops the whole cluster.
- ❌ Rely on the webhook as the only protection → ✅ the operator still checks the object: it may have been created before the rule.
- ❌ Rename a field within the same version → ✅ a new version and a conversion.

## Summary

- A mutating webhook completes the object, a validating one decides the request's fate.
- First the schema, then CEL and a policy, and only then a webhook.
- A webhook needs a certificate, a fast answer and a considered `failurePolicy`.
- One version is stored, the others come through the hub.
- A conversion there and back must not lose data.

## Next

The webhook and the operator read a cache, while shops grow to thousands. What happens to memory and speed, and how to run two instances that do not fight over objects, is covered in [module 11](../11-performance-and-ha/overview.en.md).

## Related materials

- [Custom resources (CRD)](../03-custom-resources/overview.en.md)
- [Testing operators](../09-testing/overview.en.md)
- [cert-manager](../../../kubernetes/tools/cert-manager/overview.en.md)
- [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md)

## Sources

- [Dynamic admission control](https://kubernetes.io/docs/reference/access-authn-authz/extensible-admission-controllers/)
- [Validating admission policy](https://kubernetes.io/docs/reference/access-authn-authz/validating-admission-policy/)
- [Versions in CustomResourceDefinitions](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definition-versioning/)
