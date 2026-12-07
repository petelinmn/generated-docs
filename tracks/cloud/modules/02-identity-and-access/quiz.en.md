---
title: "Quiz: 02 · Identity and access"
lang: en
track: cloud
kind: module
doc: quiz
slug: 02-identity-and-access
part: 1
tags: [identity, rbac, entra-id, managed-identity, workload-identity]
versions: "Azure RBAC; Azure.Identity 1.21.0; Azure.Storage.Blobs 12.30.2; Azure.Security.KeyVault.Secrets 4.12.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Quiz: 02 · Identity and access

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A role on a resource group applies to:

- A) Only new resources
- B) The group and all resources in it
- C) Only the group
- D) The whole subscription

<details><summary>Answer</summary>

**B.** Permissions inherit downwards.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Who manages a managed identity's secret?

- A) An administrator by hand
- B) Your Key Vault
- C) The Azure platform
- D) The developer

<details><summary>Answer</summary>

**C.** You never see it.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A system-assigned identity after its resource is deleted:

- A) Remains
- B) Moves to the group
- C) Is disabled for 90 days
- D) Is deleted

<details><summary>Answer</summary>

**D.** They share a lifecycle.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Role A excludes an action via `NotActions`, role B grants it. Result:

- A) Allowed
- B) Denied
- C) Depends on order
- D) An assignment error

<details><summary>Answer</summary>

**A.** The model is additive.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Which variable limits the credential chain?

- A) `DOTNET_ENVIRONMENT`
- B) `AZURE_TOKEN_CREDENTIALS`
- C) `AZURE_AUTH_MODE`
- D) `AZURE_CLI_ONLY`

<details><summary>Answer</summary>

**B.** Values `prod`, `dev` or a class name.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Does a Resource Manager token work for storage?

- A) Yes if you are Owner
- B) Only for reads
- C) No, the scope differs
- D) Yes

<details><summary>Answer</summary>

**C.** A token is issued for a resource.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The best way to give an Azure app access to blobs:

- A) An account key in `appsettings`
- B) `Owner` on the subscription
- C) An admin password
- D) Managed identity plus a data role

<details><summary>Answer</summary>

**D.** No secrets and least privilege.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 What does Entra ID check in federation?

- A) Issuer, subject and audience of the external token
- B) The repository password
- C) The developer's IP
- D) Only the expiry

<details><summary>Answer</summary>

**A.** Trust is built on them.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A deny assignment against `Owner`:

- A) Only warns
- B) Blocks the action
- C) Is ignored
- D) Is removed

<details><summary>Answer</summary>

**B.** A deny beats assignments.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A subscription approaches 5000 assignments. What to do?

- A) Give everyone `Owner`
- B) Disable RBAC
- C) Consolidate with groups and higher scopes
- D) Request an increase

<details><summary>Answer</summary>

**C.** The limit is fixed.
→ [Expert theory](expert.en.md)

</details>
