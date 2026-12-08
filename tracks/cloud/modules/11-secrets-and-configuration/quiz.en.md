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
updated: 2026-12-08
---

# Quiz: 11 · Secrets and configuration

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where to keep a third-party system's password?

- A) A resource tag
- B) Key Vault
- C) App Configuration
- D) The repository

<details><summary>Answer</summary>

**B.** It is a secret.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The secret `Logging--Level` in .NET configuration:

- A) `Logging.Level`
- B) `Level`
- C) `Logging:Level`
- D) `Logging--Level`

<details><summary>Answer</summary>

**C.** `--` is replaced by `:`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Soft delete in a new vault:

- A) Off
- B) Premium only
- C) Disabled by a tag
- D) On and cannot be disabled

<details><summary>Answer</summary>

**D.** Protection against mistakes.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 The default access model for new vaults:

- A) Azure RBAC
- B) Access policies
- C) A shared key
- D) SAS

<details><summary>Answer</summary>

**A.** Access policies are legacy.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 A secret changed in the vault and `ReloadInterval` is unset:

- A) It deletes the secret
- B) The app sees the old value
- C) It sees the new one at once
- D) It crashes

<details><summary>Answer</summary>

**B.** Values were read at startup.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 With two keys, rotation regenerates:

- A) Both at once
- B) Neither
- C) The one not in use
- D) The one in use

<details><summary>Answer</summary>

**C.** Otherwise clients break.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 App Configuration and an idle application:

- A) Refreshes every 30 seconds
- B) It restarts
- C) It loses settings
- D) No refresh happens

<details><summary>Answer</summary>

**D.** Requests trigger refresh.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 For code to see a new setting value:

- A) `IOptionsSnapshot<T>` or `IOptionsMonitor<T>`
- B) `IOptions<T>`
- C) A `static readonly` field
- D) A constant

<details><summary>Answer</summary>

**A.** `IOptions<T>` does not update.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A thousand instances read a secret on every request:

- A) The vault scales itself
- B) Hits throttling limits
- C) Gets faster
- D) Changes nothing

<details><summary>Answer</summary>

**B.** Cache it.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Regenerating a storage account key also:

- A) Renames the account
- B) Disables managed identities
- C) Revokes account SAS signed with it
- D) Deletes data

<details><summary>Answer</summary>

**C.** The SAS was signed with the key.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 A vault's soft-delete interval:

- A) Changes any time
- B) Is always 7 days
- C) Is unlimited
- D) Is set only at creation

<details><summary>Answer</summary>

**D.** Between 7 and 90 days.
→ [Expert theory](expert.en.md)

</details>
