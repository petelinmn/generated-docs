---
title: "Secrets and configuration: expert"
lang: en
track: application-security
kind: module
doc: expert
slug: 09-secrets-and-configuration
part: 2
tags: [security, application-security, secrets, security-headers, misconfiguration]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Secrets and configuration: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Configuration is layers: defaults, files, environment variables, arguments, a store. The last layer wins, so a "safe value in the file" may be overridden by an environment variable on the server. Check the effective configuration, not the file.

```mermaid
flowchart LR
    D[Defaults] --> F[Files] --> E[Environment] --> A[Arguments] --> R[Effective config]
    V[Secret store] --> R
```

## Reference

### Headers

| Header | OWASP recommendation |
|---|---|
| `Strict-Transport-Security` | `max-age=63072000; includeSubDomains; preload` |
| `X-Content-Type-Options` | `nosniff` |
| `Referrer-Policy` | `strict-origin-when-cross-origin` |
| `Permissions-Policy` | turn off what is not needed, for example `geolocation=(), camera=(), microphone=()` |
| `X-XSS-Protection` | do not set, or `0` |
| `Content-Security-Policy` | see [XSS](../03-xss/advanced.en.md) |

`preload` and `includeSubDomains` are hard to undo: turn them on once every subdomain works over HTTPS.

### Where secrets leak

The repository and its history, image layers, build artifacts, logs, dumps, error messages, chats and tickets, client code, backups.

## Gotchas

### Masking in CI is incomplete

The build system hides the exact secret value, but not its parts or a transformed form (Base64, a line break).

### A secret in a URL

The query string gets into proxy logs, browser history and `Referer`. Pass tokens in headers.

### Comparing keys

Check a received key with a constant-time comparison (`hmac.compare_digest`, `CryptographicOperations.FixedTimeEquals`), and store a hash where possible.

### A default value in code

`os.environ.get("JWT_KEY", "dev-secret")` in production without the variable silently uses a key everyone knows. Failing at start-up is better.

## Trade-offs and alternatives

- Environment variables are simple but visible to the whole process; mounted files are handier for rotation.
- A secret store gives audit and revocation but becomes a critical dependency.
- A short lifetime reduces damage but needs reliable renewal.
- Encrypted secrets in the repository (SOPS, sealed secrets) suit GitOps, but the decryption key still has to be kept elsewhere.

## Interview questions

**1. What do you do if a key reached a public repository?**

<details><summary>Answer</summary>

Revoke it and issue a new one at once, check usage logs, then clean the history.

</details>

**2. Are environment variables safe?**

<details><summary>Answer</summary>

Better than a file in the repository, but the process, its children and diagnostics can read them.

</details>

**3. Does `dotnet user-secrets` encrypt?**

<details><summary>Answer</summary>

No.

</details>

**4. How do you rotate a key without downtime?**

<details><summary>Answer</summary>

Keep two valid values while switching.

</details>

**5. Why a managed identity?**

<details><summary>Answer</summary>

The app gets a temporary token, and no long-lived secret needs storing.

</details>

**6. What is HSTS?**

<details><summary>Answer</summary>

A header telling the browser to reach the site over HTTPS only.

</details>

**7. Why must a secret not go into `ENV` of an image?**

<details><summary>Answer</summary>

The value is visible in metadata and layers to anyone who has the image.

</details>

**8. What is security misconfiguration? Examples.**

<details><summary>Answer</summary>

Debugging in production, default passwords, open service pages, public storage.

</details>

**9. Why is a fallback default key dangerous?**

<details><summary>Answer</summary>

The app runs with a known key and nobody notices.

</details>

**10. Can a secret be kept in an SPA?**

<details><summary>Answer</summary>

No: everything the browser received is available to the user.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| locally | user secrets or `.env` outside git |
| production | a managed identity or a store |
| leak | revoke, replace, investigate |
| errors | a generic answer, details in the log |

## Related materials

- [Configuration and Key Vault](../../../cloud/modules/11-secrets-and-configuration/overview.en.md)
- [13 · Logging and error handling](../13-logging-and-errors/overview.en.md)

## Sources

- [OWASP: Secrets Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
- [GitHub: Removing sensitive data from a repository](https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/removing-sensitive-data-from-a-repository)
