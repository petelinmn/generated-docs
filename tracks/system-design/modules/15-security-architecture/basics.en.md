---
title: "Security architecture: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 15-security-architecture
part: 3
tags: [system-design, security, threat-modeling, stride, authorization, password-hashing, zero-trust]
versions: ".NET 11, C# 15 (code verified on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Security architecture: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · API design](../05-api-design/basics.en.md), [11 · Architecture styles](../11-architecture-styles/basics.en.md) · **Time:** ~2 h

## What this module is about

The earlier modules added parts to the system: services, queues, caches, replicas. Every part and every link between parts is a place where a vulnerability can appear. Fixing an insecure architecture after an incident is far more expensive than asking the questions in advance. This module gives a way to ask those questions (threat modeling) and covers two of the most common mistakes: checking permissions without considering the particular object, and storing passwords incorrectly.

A **threat model** describes what is protected and from whom, where the trust boundaries run and what can go wrong. The module answers these questions:

1. **How to look for threats systematically** (STRIDE).
2. **Why checking that the user is logged in is not enough**, and how to check access to a particular object.
3. **How to store passwords** so that a database leak does not reveal them.

After the module you can review an architecture with STRIDE, write an access check that accounts for the tenant and the owner, and hash passwords without the typical mistakes. For attacks and code-level defence see the tracks [Application Security](../../../application-security/overview.en.md), [Cryptography](../../../cryptography/overview.en.md) and [Identity](../../../identity/overview.en.md).

## Preparation

A .NET SDK is required (the track targets .NET 11; the examples were verified on .NET 10). Create a console project:

```bash
dotnet new console -o security
cd security
```

Put the files `Ex01_Passwords.cs` and `Ex03_ObjectAuthorization.cs` from the sections below next to `Program.cs`; ready-made versions are in [code/Examples/](code/Examples/), tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts. No extra packages are needed. The running example is a multi-tenant application with documents: each tenant organization has its own users and documents.

## Trust boundaries and STRIDE

An analogy: a building with passes. The front door checks the pass, but that is not enough: you need to know which rooms the holder may enter, who watches the entry log and what happens if a pass is lost. A threat model is a walk around the building asking "what could go wrong here?".

Start with **trust boundaries**: lines where data passes from a less trusted area into a more trusted one. The user's browser, an external API, a neighboring service and a database are all different areas. Data that arrived across a boundary is not considered safe until it has been checked.

```mermaid
flowchart LR
    U[User's browser] -- trust boundary: internet --> G[API gateway]
    G -- boundary: internal network --> S[Order service]
    S --> D[(Database)]
    P[External payment API] -- trust boundary --> S
```

At each boundary and in each component six questions are asked using **STRIDE**, named after the first letters of the threats:

| Threat | Essence | Typical defence |
|---|---|---|
| Spoofing | pretending to be someone else | authentication |
| Tampering | changing data in transit or at rest | signatures, access rights, TLS |
| Repudiation | denying that an action was performed | audit log |
| Information disclosure | obtaining data not meant for you | encryption, authorization |
| Denial of service | making the system unavailable | limits, [rate limiting](../09-reliability-patterns/basics.en.md) |
| Elevation of privilege | gaining more rights than allowed | least privilege |

Example: for the link "API gateway → Order service" STRIDE gives: spoofing (can anyone on the network call the service?), tampering (is the channel encrypted?), repudiation (is it recorded who called?), disclosure (what ends up in the logs?), denial of service (are there limits?), elevation (can the service do only what it needs?). For each threat found, a defence is chosen based on the cost of the damage and the cost of the defence; the rest are accepted knowingly. Authentication between services and the "zero trust" principle are covered in the [advanced theory](advanced.en.md#between-services).

## Object-level authorization

**Authentication** answers "who is this?", **authorization** answers "what is this user allowed to do?". A common mistake is to check only that the user is logged in: the user is authenticated, so they may request `GET /documents/42`. But they can substitute another id, and if the server does not check whose document it is, it returns someone else's data. This vulnerability is called **BOLA** (broken object level authorization) and is first in the OWASP API Security Top 10.

The rule: access is checked on the server for every pair "user — object", and everything not explicitly allowed is denied by default. The file `Ex03_ObjectAuthorization.cs`:

```csharp
// Example: object level authorization: check the object, not only the login.
// Module: system-design/15-security-architecture (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Authorization"
namespace SecurityDesign.Examples;

public sealed record User(string Id, string Tenant, bool IsAdmin = false);
public sealed record Document(int Id, string Tenant, string OwnerId);

public static class DocumentAccess
{
    // Deny by default: access exists only where a rule grants it.
    public static bool CanRead(User user, Document document) =>
        user.Tenant == document.Tenant && (user.Id == document.OwnerId || user.IsAdmin);

    // "Not found" for a forbidden object does not reveal that it exists.
    public static Document? Find(User user, int id, IReadOnlyDictionary<int, Document> documents) =>
        documents.TryGetValue(id, out Document? d) && CanRead(user, d) ? d : null;
}
```

`CanRead` grants access only if the user is from the same tenant and is either the owner or an administrator. `Find` returns the document or `null`: for a forbidden and for a non-existent object the answer is identical, so an attacker does not learn that the object exists. The beginning of `Program.cs`:

```csharp
using SecurityDesign.Examples;

// Object-level authorization.
var docs = new Dictionary<int, Document>
{
    [1] = new(1, "acme", "alice"),
    [2] = new(2, "acme", "bob"),
    [3] = new(3, "globex", "carol"),
};
var alice = new User("alice", "acme");
var adminAcme = new User("root", "acme", IsAdmin: true);
var adminGlobex = new User("root2", "globex", IsAdmin: true);
Console.WriteLine($"alice reads own #1: {DocumentAccess.Find(alice, 1, docs) is not null}");
Console.WriteLine($"alice reads bob's #2: {DocumentAccess.Find(alice, 2, docs) is not null}");
Console.WriteLine($"alice reads other tenant #3: {DocumentAccess.Find(alice, 3, docs) is not null}");
Console.WriteLine($"admin of acme reads #2: {DocumentAccess.Find(adminAcme, 2, docs) is not null}");
Console.WriteLine($"admin of acme reads #3: {DocumentAccess.Find(adminAcme, 3, docs) is not null}");
Console.WriteLine($"admin of globex reads #2: {DocumentAccess.Find(adminGlobex, 2, docs) is not null}");
Console.WriteLine($"missing #99 and forbidden #3 look the same: {DocumentAccess.Find(alice, 99, docs) == DocumentAccess.Find(alice, 3, docs)}");
```

```text
alice reads own #1: True
alice reads bob's #2: False
alice reads other tenant #3: False
admin of acme reads #2: True
admin of acme reads #3: False
admin of globex reads #2: False
missing #99 and forbidden #3 look the same: True
```

Walk-through. Alice reads her own document but not someone else's (`#2` belongs to Bob) and not a document of another organization (`#3`). The administrator of `acme` reads any document of their organization (`#2`) but not another's (`#3`): administrator rights are bounded by the tenant. The administrator of `globex` does not see `#2`. The last line: a request for the non-existent `#99` and the forbidden `#3` yields the same `null`, so the response cannot be used to enumerate which ids are taken. In a web API this result becomes a 404, not a 403. The check is performed on the server: a hidden button in the UI is not protection.

## Storing passwords

If the database leaks, plaintext passwords are fully exposed, and an unsalted hash (`SHA256(password)`) is looked up in ready-made tables and brute-forced at billions of guesses per second. What is stored is not the password but the result of a **slow** key-derivation function with a **salt**:

- the **salt** is a random string unique per password: equal passwords give different records, and precomputed tables are useless;
- a **slow function** (PBKDF2, scrypt, Argon2id) is tuned so that one check takes a fraction of a second: invisible to the user, but an unaffordable price for trying billions of guesses;
- the **parameters are stored with the hash** so they can be raised later;
- comparison runs in **constant time** (`CryptographicOperations.FixedTimeEquals`), otherwise the response time can be used to guess bytes.

The file `Ex01_Passwords.cs` implements this with PBKDF2 from the .NET standard library:

```csharp
// Example: password hashing with PBKDF2, a random salt and a constant-time comparison.
// Module: system-design/15-security-architecture (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Password"
// In an ASP.NET Core application use ASP.NET Core Identity instead of your own code.
using System.Security.Cryptography;

namespace SecurityDesign.Examples;

public static class Passwords
{
    private const int Iterations = 600_000; // OWASP recommendation for PBKDF2-HMAC-SHA256

    public static string Hash(string password, int iterations = Iterations)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, 32);

        // The parameters are stored with the hash, so they can be raised later.
        return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
    }

    public static bool Verify(string password, string stored)
    {
        string[] parts = stored.Split('.');
        byte[] expected = Convert.FromBase64String(parts[2]);
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
            password, Convert.FromBase64String(parts[1]), int.Parse(parts[0]), HashAlgorithmName.SHA256, expected.Length);

        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
```

This is a teaching example: in ASP.NET Core use Identity, which does the same and can upgrade parameters. The continuation of `Program.cs`:

```csharp
// Hashing: the same password gives different records; the parameters travel with the hash.
string h1 = Passwords.Hash("correct horse");
string h2 = Passwords.Hash("correct horse");
Console.WriteLine($"same password, same record: {h1 == h2}");
string[] parts = h1.Split('.');
Console.WriteLine($"iterations: {parts[0]}, salt bytes: {Convert.FromBase64String(parts[1]).Length}, key bytes: {Convert.FromBase64String(parts[2]).Length}");
Console.WriteLine($"verify right: {Passwords.Verify("correct horse", h1)}, wrong: {Passwords.Verify("battery staple", h1)}");
```

```text
same password, same record: False
iterations: 600000, salt bytes: 16, key bytes: 32
verify right: True, wrong: False
```

Walk-through. The same password produced two different records (`False`): the salt is random. A record has three parts, `600000.<salt>.<key>`: the iteration count, 16 bytes of salt and 32 bytes of key. The right password verifies, the wrong one does not. If more iterations are needed one day, new records are created with the new count while old ones keep verifying with the stored one.

| Algorithm (OWASP recommendations) | Parameters |
|---|---|
| Argon2id (preferred) | at least 19 MiB of memory, 2 iterations, 1 thread |
| scrypt | N=2^17, r=8, p=1 |
| PBKDF2-HMAC-SHA256 (when FIPS is required) | 600,000 iterations |

## When to use

| Situation | What to choose |
|---|---|
| Designing a new system or a major change | threat modeling with STRIDE on a diagram with trust boundaries |
| Any access to an object by an id from the request | a permission check on the object, on the server |
| Multi-tenant application | the tenant id in every check and query |
| Your own system stores passwords | Argon2id or PBKDF2 with a salt; better a ready subsystem (Identity) |
| Users sign in through an external provider | do not store passwords at all: OIDC ([Identity](../../../identity/overview.en.md)) |
| Secrets (keys, connection strings) | a secret store, not the repository |

| Approach | Strengths | Weaknesses |
|---|---|---|
| Check on every request to an object | precise, accounts for the owner | must not be forgotten anywhere |
| Check only the login | simple | BOLA: access to others' data |
| Role-based rights without the object | compact | the "admin" role sees everything, including other organizations |
| Centralized policy (for example middleware, filters) | a single place | object rules are harder to express |
| Own hashing implementation | control | high risk of mistakes |
| Ready subsystem (ASP.NET Core Identity, external provider) | proven, updated | a dependency and configuration |

See also [Application Security](../../../application-security/overview.en.md) and [JWT authentication in ASP.NET Core](../../../csharp/recipes/jwt-auth/overview.en.md).

## Try it yourself

<details>
<summary>1. What happens to the result for <code>adminAcme</code> and document #3 if the tenant comparison is removed from <code>CanRead</code>?</summary>

The administrator of `acme` would start reading a document of `globex`: the `user.IsAdmin` condition would grant access to any document. This is a typical leak between tenants; the tenant comparison goes first and is mandatory.

</details>

<details>
<summary>2. Why does <code>Find</code> return <code>null</code> for both a forbidden and a non-existent object instead of different results?</summary>

Different answers ("no access" and "not found") let someone enumerate ids and find out which objects exist. An identical answer does not reveal that. The price: diagnostics for a legitimate user are less clear, so the reason is written to a log and not shown to the client.

</details>

<details>
<summary>3. What changes if only the hash is stored in the record, without the iteration count?</summary>

The iteration count becomes a constant in the code. Changing it breaks verification of all old records: you would have to keep the old value forever or reset passwords. Parameters in the record allow creating new records with more iterations while old ones are verified with the stored value.

</details>

## Common beginner mistakes

- ❌ `SHA256(password)` → ✅ a slow function with a unique salt.
- ❌ Checking only that the user is logged in → ✅ check rights on the object on every access.
- ❌ A secret in the repository → ✅ a secret store and environment variables.
- ❌ Hiding a button instead of checking on the server → ✅ check on the server.
- ❌ Administrator rights without a tenant boundary → ✅ the tenant in every condition.
- ❌ Different answers for "forbidden" and "not found" → ✅ the same answer for both.
- ❌ A homemade encryption or hashing algorithm → ✅ proven libraries.

## Summary

- A threat model starts with trust boundaries; STRIDE asks six questions about each component and link.
- Authentication answers "who is this", authorization "what is allowed"; every pair "user — object" is checked on the server.
- Access is denied by default; the answer for a forbidden and a non-existent object is the same.
- Passwords are stored as the result of a slow function with a unique salt, parameters sit next to the hash, comparison runs in constant time.
- Secrets are not kept in the repository, and ready subsystems (Identity, an external provider) are more reliable than your own.

**Next:** all earlier modules assumed a single region. What to do when a whole region is unavailable is covered by [multi-region and disaster recovery](../16-multi-region-and-dr/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md): between services, request signing, zero trust, SSRF
- Before: [14 · Observability and SLOs](../14-observability-and-slo/basics.en.md)
- Next module: [16 · Multi-region and DR](../16-multi-region-and-dr/basics.en.md)
- Analog: [Application Security](../../../application-security/overview.en.md)
- Analog: [Cryptography](../../../cryptography/overview.en.md)
- Analog: [JWT authentication](../../../csharp/recipes/jwt-auth/overview.en.md)

## Sources

- [OWASP: Password Storage](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- [STRIDE](https://learn.microsoft.com/azure/security/develop/threat-modeling-tool-threats)
- [OWASP API Security Top 10: BOLA](https://owasp.org/API-Security/editions/2023/en/0xa1-broken-object-level-authorization/)
