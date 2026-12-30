---
title: "Упражнения: 01 · API и цикл согласования"
lang: ru
track: kubernetes-operators
kind: module
doc: exercises
slug: 01-api-and-controllers
part: 1
tags: [kubernetes, operator, controller, reconciliation, kubernetes-api]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# Упражнения: 01 · API и цикл согласования

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. План согласования

**Задача:** функция по желаемым и действительным объектам (имя → версия) возвращает, что создать, обновить и удалить.

<details>
<summary>Подсказка</summary>


Два прохода и сортировка ключей.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"fmt"
	"maps"
	"slices"
)

// plan compares desired and actual objects by name and version.
func plan(desired, actual map[string]string) (create, update, remove []string) {
	for _, name := range slices.Sorted(maps.Keys(desired)) {
		current, ok := actual[name]
		switch {
		case !ok:
			create = append(create, name)
		case current != desired[name]:
			update = append(update, name)
		}
	}
	for _, name := range slices.Sorted(maps.Keys(actual)) {
		if _, ok := desired[name]; !ok {
			remove = append(remove, name)
		}
	}
	return create, update, remove
}

func main() {
	desired := map[string]string{"web": "v2", "api": "v1"}
	actual := map[string]string{"web": "v1", "old": "v1"}
	fmt.Println(plan(desired, actual))
	fmt.Println(plan(desired, desired))
}
```

```text
[api] [web] [old]
[] [] []
```


</details>

## 2. Устарел ли статус

**Задача:** одной командой `kubectl` выведите `generation` и `observedGeneration` Deployment.

<details>
<summary>Подсказка</summary>


`-o jsonpath`.


</details>

<details>
<summary>Решение</summary>


```bash
kubectl get deployment shop -o jsonpath='{.metadata.generation} {.status.observedGeneration}{"\n"}'
```

Если числа различаются, контроллер ещё не обработал изменение.


</details>

## 3. Застрявший объект

**Задача:** объект не удаляется. Как найти причину?

<details>
<summary>Подсказка</summary>


Смотрите `metadata`.


</details>

<details>
<summary>Решение</summary>


`kubectl get <тип> <имя> -o yaml`: если есть `deletionTimestamp` и `finalizers`, ждут контроллер, указанный финализатором. Снимать финализатор вручную — только понимая, какая уборка не выполнится.


</details>

## 4. Чьё поле

**Задача:** узнайте, кто задал поля объекта.

<details>
<summary>Подсказка</summary>


`managedFields` скрыты по умолчанию.


</details>

<details>
<summary>Решение</summary>


```bash
kubectl get configmap owned -o yaml --show-managed-fields
```


</details>
