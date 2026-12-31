---
title: "Упражнения: 05 · Шаблоны согласования"
lang: ru
track: kubernetes-operators
kind: module
doc: exercises
slug: 05-reconcile-patterns
part: 2
tags: [kubernetes, operator, idempotency, optimistic-concurrency, server-side-apply]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Упражнения: 05 · Шаблоны согласования

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Безопасное добавление метки

**Задача:** добавьте метку объекту так, чтобы не затереть чужие изменения.

<details>
<summary>Решение</summary>


```go
before := dep.DeepCopy()
if dep.Labels == nil {
	dep.Labels = map[string]string{}
}
dep.Labels["team"] = "tea"
err := c.Patch(ctx, dep, client.MergeFrom(before))
```


</details>

## 2. Неверный spec

**Задача:** образ без тега не должен вызывать повторы.

<details>
<summary>Решение</summary>


```go
if !strings.Contains(shop.Spec.Image, ":") {
	return ctrl.Result{}, reconcile.TerminalError(errors.New("image must have a tag"))
}
```

Проход запустится снова, когда пользователь исправит объект. Лучше запретить такое значение правилом в CRD.


</details>

## 3. Периодическая проверка

**Задача:** проверяйте внешний сайт раз в 30 секунд.

<details>
<summary>Решение</summary>


```go
return ctrl.Result{RequeueAfter: 30 * time.Second}, nil
```

События по объекту всё равно запускают проход сразу.


</details>
