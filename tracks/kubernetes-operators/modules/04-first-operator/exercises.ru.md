---
title: "Упражнения: 04 · Первый оператор"
lang: ru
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

# Упражнения: 04 · Первый оператор

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Порт контейнера

**Задача:** добавьте в `spec` необязательный `port` со значением по умолчанию 80 и передайте его в контейнер.

<details>
<summary>Решение</summary>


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

Затем заново выполнить генерацию. `Protocol` указан явно, чтобы значение, заполняемое сервером, не считалось изменением на каждом проходе.


</details>

## 2. Service

**Задача:** создавайте Service для магазина.

<details>
<summary>Подсказка</summary>


Ещё один `CreateOrUpdate`, маркер RBAC и `Owns`.


</details>

<details>
<summary>Решение</summary>


```go
svc := corev1.Service{ObjectMeta: metav1.ObjectMeta{Name: shop.Name, Namespace: shop.Namespace}}
_, err = controllerutil.CreateOrUpdate(ctx, r.Client, &svc, func() error {
	svc.Spec.Selector = map[string]string{"app": shop.Name}
	svc.Spec.Ports = []corev1.ServicePort{{Port: 80, Protocol: corev1.ProtocolTCP, TargetPort: intstr.FromInt32(80)}}
	return controllerutil.SetControllerReference(&shop, &svc, r.Scheme)
})
```

Добавить `// +kubebuilder:rbac:groups="",resources=services,verbs=get;list;watch;create;update;patch` и `.Owns(&corev1.Service{})`.


</details>

## 3. Изменения без записи

**Задача:** убедитесь, что повторный проход ничего не пишет.

<details>
<summary>Решение</summary>


Сравнить `metadata.resourceVersion` у Deployment до и после изменения аннотации `TeaShop`: проход выполнится, а версия Deployment останется прежней. В журнале не появится `deployment updated`.


</details>
