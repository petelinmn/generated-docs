---
title: "Quiz: 11 · Secrets and configuration"
lang: en
track: cloud
kind: module
doc: quiz
slug: 11-secrets-and-configuration
part: 2
tags: [secrets, key-vault, app-configuration, rotation, configuration]
versions: "Azure Key Vault; Azure App Configuration; Azure.Security.KeyVault.Secrets 4.12.0; Azure.Extensions.AspNetCore.Configuration.Secrets 1.5.2; .NET 11"
status: draft
updated: 2026-12-07
---

# Quiz: 11 · Secrets and configuration

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The secret `Logging--Level` in .NET configuration:

- A) `Level`
- B) `Logging:Level`
- C) `Logging--Level`
- D) `Logging.Level`

<details><summary>Answer</summary>

**B.** `--` is replaced by `:`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Soft delete in a new vault:

- A) Premium only
- B) Disabled by a tag
- C) On and cannot be disabled
- D) Off

<details><summary>Answer</summary>

**C.** Protection against mistakes.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The default access model for new vaults:

- A) Access policies
- B) A shared key
- C) SAS
- D) Azure RBAC

<details><summary>Answer</summary>

**D.** Access policies are legacy.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 A secret changed in the vault and `ReloadInterval` is unset:

- A) The app sees the old value
- B) It sees the new one at once
- C) It crashes
- D) It deletes the secret

<details><summary>Answer</summary>

**A.** Values were read at startup.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 With two keys, rotation regenerates:

- A) Neither
- B) The one not in use
- C) The one in use
- D) Both at once

<details><summary>Answer</summary>

**B.** Otherwise clients break.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 App Configuration and an idle application:

- A) It restarts
- B) It loses settings
- C) No refresh happens
- D) Refreshes every 30 seconds

<details><summary>Answer</summary>

**C.** Requests trigger refresh.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 For code to see a new setting value:

- A) `IOptions<T>`
- B) A `static readonly` field
- C) A constant
- D) `IOptionsSnapshot<T>` or `IOptionsMonitor<T>`

<details><summary>Answer</summary>

**D.** `IOptions<T>` does not update.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A thousand instances read a secret on every request:

- A) Hits throttling limits
- B) Gets faster
- C) Changes nothing
- D) The vault scales itself

<details><summary>Answer</summary>

**A.** Cache it.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Regenerating a storage account key also:

- A) Disables managed identities
- B) Revokes account SAS signed with it
- C) Deletes data
- D) Renames the account

<details><summary>Answer</summary>

**B.** The SAS was signed with the key.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A vault's soft-delete interval:

- A) Is always 7 days
- B) Is unlimited
- C) Is set only at creation
- D) Changes any time

<details><summary>Answer</summary>

**C.** Between 7 and 90 days.
→ [Expert theory](expert.en.md)

</details>
