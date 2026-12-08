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
updated: 2026-12-08
---

# Quiz: 02 · Identity and access

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a scope in RBAC?

- A) The user type
- B) Where the assignment applies
- C) A list of actions
- D) The validity period

<details><summary>Answer</summary>

**B.** What is the role, where is the scope.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A role on a resource group applies to:

- A) The whole subscription
- B) Only new resources
- C) The group and all resources in it
- D) Only the group

<details><summary>Answer</summary>

**C.** Permissions inherit downwards.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Who manages a managed identity's secret?

- A) The developer
- B) An administrator by hand
- C) Your Key Vault
- D) The Azure platform

<details><summary>Answer</summary>

**D.** You never see it.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 A system-assigned identity after its resource is deleted:

- A) Is deleted
- B) Remains
- C) Moves to the group
- D) Is disabled for 90 days

<details><summary>Answer</summary>

**A.** They share a lifecycle.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Role A excludes an action via `NotActions`, role B grants it. Result:

- A) An assignment error
- B) Allowed
- C) Denied
- D) Depends on order

<details><summary>Answer</summary>

**B.** The model is additive.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which variable limits the credential chain?

- A) `AZURE_CLI_ONLY`
- B) `DOTNET_ENVIRONMENT`
- C) `AZURE_TOKEN_CREDENTIALS`
- D) `AZURE_AUTH_MODE`

<details><summary>Answer</summary>

**C.** Values `prod`, `dev` or a class name.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Does a Resource Manager token work for storage?

- A) Yes
- B) Yes if you are Owner
- C) Only for reads
- D) No, the scope differs

<details><summary>Answer</summary>

**D.** A token is issued for a resource.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 The best way to give an Azure app access to blobs:

- A) Managed identity plus a data role
- B) An account key in `appsettings`
- C) `Owner` on the subscription
- D) An admin password

<details><summary>Answer</summary>

**A.** No secrets and least privilege.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does Entra ID check in federation?

- A) Only the expiry
- B) Issuer, subject and audience of the external token
- C) The repository password
- D) The developer's IP

<details><summary>Answer</summary>

**B.** Trust is built on them.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A deny assignment against `Owner`:

- A) Is removed
- B) Only warns
- C) Blocks the action
- D) Is ignored

<details><summary>Answer</summary>

**C.** A deny beats assignments.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A subscription approaches 5000 assignments. What to do?

- A) Request an increase
- B) Give everyone `Owner`
- C) Disable RBAC
- D) Consolidate with groups and higher scopes

<details><summary>Answer</summary>

**D.** The limit is fixed.
→ [Expert theory](expert.en.md)

</details>
