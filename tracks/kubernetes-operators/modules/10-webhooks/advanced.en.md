---
title: "10 · Webhooks and API versions: advanced"
lang: en
track: kubernetes-operators
kind: module
doc: advanced
slug: 10-webhooks
part: 3
tags: [kubernetes, operator, webhooks, admission-control, crd-versioning]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 10 · Webhooks and API versions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~40 min

## Availability of a webhook

| Setting | Default | Advice |
|---|---|---|
| `failurePolicy` | `Fail` | `Fail` for security rules, `Ignore` for conveniences |
| `timeoutSeconds` | 10 | 2–5: the time is added to every request |
| `namespaceSelector`, `objectSelector` | everything | exclude the operator's own namespace and `kube-system` |
| `matchConditions` | none | a CEL condition that avoids needless calls |

A dangerous loop: a webhook with `Fail` watches Pods, its only Pod has crashed, and a new one is not created because the webhook does not answer. Exclude your own namespace and keep at least two replicas.

## The mutating webhook

- It must be idempotent: the server may call it again (`reinvocationPolicy: IfNeeded`), and the order of webhooks is undefined.
- Do not change what the user set: GitOps tools will see an eternal difference from the manifest.
- Set a constant default in the schema with the `default` marker: a webhook is needed only for a computed one.

## Losses in conversion

The functions must survive the round trip `v1 → v2 → v1` without losses. A check of three images:

```go
package main

import (
	"context"
	"fmt"

	shopv1 "example.com/teashop/api/v1"
	shopv2 "example.com/teashop/api/v2"
	webhookv2 "example.com/teashop/internal/webhook/v2"
)

func main() {
	ctx := context.Background()
	for _, image := range []string{"tea-shop:1.0", "localhost:5000/tea-shop", "tea-shop@sha256:0a1b"} {
		before := &shopv1.TeaShop{Spec: shopv1.TeaShopSpec{Image: image}}
		var middle shopv2.TeaShop
		var after shopv1.TeaShop
		_ = webhookv2.V1ToV2(ctx, before, &middle)
		_ = webhookv2.V2ToV1(ctx, &middle, &after)
		fmt.Println(image, "->", after.Spec.Image, before.Spec.Image == after.Spec.Image)
	}
}
```

```text
tea-shop:1.0 -> tea-shop:1.0 true
localhost:5000/tea-shop -> localhost:5000/tea-shop:latest false
tea-shop@sha256:0a1b -> tea-shop@sha256:0a1b true
```

The second image got a `latest` tag the user never wrote: reading and writing in `v2` changes the object in `v1`. The third survived by accident. In `v2` it looks like `repository: tea-shop@sha256` and `tag: 0a1b`, and whoever changes the tag in `v2` gets an image that does not exist.

Ways not to lose data:

1. give `v2` a place for everything `v1` can express (`digest`, an optional `tag`);
2. keep the original value in an annotation and restore it on the way back;
3. refuse with an error, the worst option: the object can no longer be read.

## Changing the stored version

1. Release `v2` with `served: true`, still storing `v1`.
2. Move the users and mark `v1` as deprecated: `+kubebuilder:deprecatedversion`.
3. Make `v2` the stored version. Old objects stay in `v1` until they are rewritten.
4. Rewrite all objects and remove `v1` from `status.storedVersions`.
5. Only now stop serving `v1` and delete it.

Step 4 is covered in [module 12](../12-delivery/overview.en.md).

## Related materials

- [Custom resources (CRD)](../03-custom-resources/overview.en.md)
- [Testing operators](../09-testing/overview.en.md)
- [cert-manager](../../../kubernetes/tools/cert-manager/overview.en.md)
- [Kubernetes security](../../../kubernetes/modules/17-security/overview.en.md)

## Sources

- [Admission webhook good practices](https://kubernetes.io/docs/concepts/cluster-administration/admission-webhooks-good-practices/)
- [Hubs, spokes, and other wheel metaphors](https://book.kubebuilder.io/multiversion-tutorial/conversion-concepts.html)
- [webhook/conversion](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/webhook/conversion)
