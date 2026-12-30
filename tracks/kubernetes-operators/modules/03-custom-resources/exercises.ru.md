---
title: "Упражнения: 03 · Свои ресурсы"
lang: ru
track: kubernetes-operators
kind: module
doc: exercises
slug: 03-custom-resources
part: 1
tags: [kubernetes, crd, openapi-schema, cel, api-versioning]
versions: "Kubernetes 1.38"
status: draft
updated: 2026-12-30
---

# Упражнения: 03 · Свои ресурсы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Ограничение строки

**Задача:** `image` должен содержать тег.

<details>
<summary>Подсказка</summary>


`pattern` или CEL `self.contains(':')`.


</details>

<details>
<summary>Решение</summary>


```yaml
image:
  type: string
  maxLength: 200
  x-kubernetes-validations:
    - rule: "self.contains(':')"
      message: "image must have a tag"
```


</details>

## 2. Только вверх

**Задача:** `maxReplicas` нельзя уменьшать.

<details>
<summary>Подсказка</summary>


`self >= oldSelf`.


</details>

<details>
<summary>Решение</summary>


```yaml
maxReplicas:
  type: integer
  x-kubernetes-validations:
    - rule: "self >= oldSelf"
      message: "maxReplicas cannot decrease"
```


</details>

## 3. Столбец готовности

**Задача:** покажите `status.ready` в `kubectl get`.

<details>
<summary>Подсказка</summary>


`additionalPrinterColumns`.


</details>

<details>
<summary>Решение</summary>


```yaml
additionalPrinterColumns:
  - name: Ready
    type: integer
    jsonPath: .status.ready
```


</details>

## 4. Указатель в типе

**Задача:** объясните, что сериализуется для неуказанного и нулевого `Replicas`.

<details>
<summary>Подсказка</summary>


`omitempty` и указатель.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"encoding/json"
	"fmt"
)

type BrewSpec struct {
	Tea      string `json:"tea"`
	Replicas int32  `json:"replicas"`
}

type Optional struct {
	Tea      string `json:"tea"`
	Replicas *int32 `json:"replicas,omitempty"`
}

func main() {
	plain, _ := json.Marshal(BrewSpec{Tea: "sencha"})
	fmt.Println(string(plain))
	unset, _ := json.Marshal(Optional{Tea: "sencha"})
	fmt.Println(string(unset))
	zero := int32(0)
	explicit, _ := json.Marshal(Optional{Tea: "sencha", Replicas: &zero})
	fmt.Println(string(explicit))
}
```

```text
{"tea":"sencha","replicas":0}
{"tea":"sencha"}
{"tea":"sencha","replicas":0}
```


</details>
