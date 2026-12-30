---
title: "Exercises: 03 · Custom resources"
lang: en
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

# Exercises: 03 · Custom resources

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A string constraint

**Task:** `image` must contain a tag.

<details>
<summary>Hint</summary>


`pattern` or CEL `self.contains(':')`.


</details>

<details>
<summary>Solution</summary>


```yaml
image:
  type: string
  maxLength: 200
  x-kubernetes-validations:
    - rule: "self.contains(':')"
      message: "image must have a tag"
```


</details>

## 2. Upwards only

**Task:** `maxReplicas` cannot be decreased.

<details>
<summary>Hint</summary>


`self >= oldSelf`.


</details>

<details>
<summary>Solution</summary>


```yaml
maxReplicas:
  type: integer
  x-kubernetes-validations:
    - rule: "self >= oldSelf"
      message: "maxReplicas cannot decrease"
```


</details>

## 3. A readiness column

**Task:** show `status.ready` in `kubectl get`.

<details>
<summary>Hint</summary>


`additionalPrinterColumns`.


</details>

<details>
<summary>Solution</summary>


```yaml
additionalPrinterColumns:
  - name: Ready
    type: integer
    jsonPath: .status.ready
```


</details>

## 4. A pointer in a type

**Task:** explain what is serialised for an unset and a zero `Replicas`.

<details>
<summary>Hint</summary>


`omitempty` and a pointer.


</details>

<details>
<summary>Solution</summary>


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
