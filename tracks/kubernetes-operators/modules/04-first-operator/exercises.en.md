---
title: "Exercises: 04 · The first operator"
lang: en
track: kubernetes-operators
kind: module
doc: exercises
slug: 04-first-operator
part: 1
tags: [kubernetes, operator, kubebuilder, controller-runtime, reconcile]
versions: "Go 1.27, Kubebuilder 4.16, controller-runtime 0.25, controller-gen 0.22, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Exercises: 04 · The first operator

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Container port

**Task:** add an optional `port` to `spec` with a default of 80 and pass it to the container.

<details>
<summary>Solution</summary>


```go
// +optional
// +kubebuilder:default=80
Port int32 `json:"port,omitempty"`
```

```go
dep.Spec.Template.Spec.Containers[0].Ports = []corev1.ContainerPort{
	{ContainerPort: shop.Spec.Port, Protocol: corev1.ProtocolTCP},
}
```

Then run generation again. `Protocol` is set explicitly so that a server-filled value is not seen as a change on every pass.


</details>

## 2. Service

**Task:** create a Service for the shop.

<details>
<summary>Hint</summary>


One more `CreateOrUpdate`, an RBAC marker and `Owns`.


</details>

<details>
<summary>Solution</summary>


```go
svc := corev1.Service{ObjectMeta: metav1.ObjectMeta{Name: shop.Name, Namespace: shop.Namespace}}
_, err = controllerutil.CreateOrUpdate(ctx, r.Client, &svc, func() error {
	svc.Spec.Selector = map[string]string{"app": shop.Name}
	svc.Spec.Ports = []corev1.ServicePort{{Port: 80, Protocol: corev1.ProtocolTCP, TargetPort: intstr.FromInt32(80)}}
	return controllerutil.SetControllerReference(&shop, &svc, r.Scheme)
})
```

Add `// +kubebuilder:rbac:groups="",resources=services,verbs=get;list;watch;create;update;patch` and `.Owns(&corev1.Service{})`.


</details>

## 3. Passes without writes

**Task:** make sure a repeated pass writes nothing.

<details>
<summary>Solution</summary>


Compare the Deployment's `metadata.resourceVersion` before and after changing an annotation on the `TeaShop`: a pass runs, and the Deployment version stays the same. No `deployment updated` appears in the log.


</details>
