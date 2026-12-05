---
title: "Quiz: kubeconform"
lang: en
track: kubernetes
kind: library
doc: quiz
slug: kubeconform
part: 2
tags: [kubeconform,validation,json-schema,manifests,ci]
versions: "kubeconform 0.8.0, Kubernetes 1.37"
status: draft
updated: 2026-12-05
---

# Quiz: kubeconform

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does kubeconform check?

- A) RBAC permissions
- B) That a manifest matches the resource's JSON schema
- C) That the application will start in a cluster
- D) Image vulnerabilities

<details><summary>Answer</summary>

**B.** It is an offline schema check with no cluster.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What exit code is returned for an invalid manifest?

- A) `2`
- B) Depends on the number of errors
- C) `1`
- D) `0`

<details><summary>Answer</summary>

**C.** Any invalidity gives code `1`; CI stops.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How do you validate the output of `kubectl kustomize .`?

- A) `kubeconform kustomize`
- B) You cannot
- C) `kubeconform --helm`
- D) `kubectl kustomize . | kubeconform -`

<details><summary>Answer</summary>

**D.** A dash reads stdin.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What does `-summary` do?

- A) Prints a final line with counters
- B) Prints nothing
- C) Compresses the output
- D) Fixes the errors

<details><summary>Answer</summary>

**A.** A line like `Valid: 1, Invalid: 0, Errors: 0, Skipped: 0`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A typo `imagePullPolcy` passes with exit code 0. What do you enable?

- A) `-n 1`
- B) `-strict`
- C) `-verbose`
- D) `-summary`

<details><summary>Answer</summary>

**B.** Only `-strict` forbids unknown fields.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What happens to a `Certificate` resource with no extra settings?

- A) Skipped silently
- B) Removed from the output
- C) An error: no schema for Certificate
- D) It will be validated

<details><summary>Answer</summary>

**C.** The default schemas cover only built-in resources.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How do you skip CRD resources that have no schema?

- A) `-strict`
- B) `-n 100`
- C) `-verbose`
- D) `-ignore-missing-schemas`

<details><summary>Answer</summary>

**D.** Resources without a schema go to `Skipped`; `-strict`, `-n` and `-verbose` do not add a schema.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What is the difference between `-skip` and `-reject`?

- A) `-skip` skips a kind, `-reject` counts it as an error
- B) They are synonyms
- C) `-reject` skips, `-skip` prohibits
- D) `-skip` works only for CRDs

<details><summary>Answer</summary>

**A.** The `Skipped` and `Errors` counters show the difference.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What happens with `-cache ./cache` if the directory does not exist?

- A) Schemas are taken from memory
- B) The error `failed opening cache folder`
- C) The directory is created
- D) The cache is silently disabled

<details><summary>Answer</summary>

**B.** The directory must be created beforehand.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 A Deployment whose `selector` does not match the template labels. What will kubeconform say?

- A) Error: no schema
- B) Skipped
- C) Valid: the schema does not check this
- D) Invalid: the selector does not match

<details><summary>Answer</summary>

**C.** That rule is enforced by the API server (`--dry-run=server`).
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why is `-ignore-missing-schemas` risky in CI?

- A) It slows the check
- B) It disables `-strict`
- C) It changes the exit code to 0 for all errors
- D) It also hides typos in `kind`; such resources are simply skipped

<details><summary>Answer</summary>

**D.** A resource with a wrong kind lands in `Skipped`, not in errors.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 Why can the result with the default version differ in a year?

- A) The `master` branch of schemas is used and it changes
- B) The binary itself changes
- C) The cache expires
- D) The system time changes

<details><summary>Answer</summary>

**A.** Pin `-kubernetes-version`.
→ [Expert theory](expert.en.md)

</details>
