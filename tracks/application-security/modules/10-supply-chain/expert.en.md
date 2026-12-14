---
title: "Dependencies and supply chain: expert"
lang: en
track: application-security
kind: module
doc: expert
slug: 10-supply-chain
part: 2
tags: [security, application-security, supply-chain, sbom, dependency-scanning]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Dependencies and supply chain: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

An artifact passes through a chain: source code, dependencies, build, registry, deployment. Any link can be attacked, and verification must happen where the artifact is accepted, not only where it is created.

```mermaid
flowchart LR
    S[Source] --> B[Build] --> R[Registry] --> D[Deploy]
    P[Dependencies] --> B
    B -->|signature, provenance, SBOM| R
    D -->|verify| R
```

## Reference

| Protects with | Against | Does not protect against |
|---|---|---|
| lock file and hash | file substitution | a malicious version picked during an update |
| signature | a forged publisher | a malicious publisher, a stolen key |
| provenance | an unknown build | vulnerabilities in the code |
| SBOM | "we do not know where it is used" | the vulnerability itself |
| CVE scanner | known vulnerabilities | unknown ones and deliberate backdoors |

## Gotchas

### Version resolution

A version range (`^1.2.0`, `>=1.2`) may pick up a new release on the next build. NuGet takes the lowest matching version, but floating `1.*` takes the latest.

### Several sources

With several package sources and no mapping, the same identifier may come from the wrong one. NuGet configures this with Package Source Mapping.

### A vulnerability without a path

A scanner reports a package, not a call to the vulnerable function. Assess reachability, but remember that it changes with the code.

### No CVE

An abandoned package without an advisory is not safe: there is nobody to fix it.

## Trade-offs and alternatives

- Fast updates close CVEs but raise the risk of getting a fresh malicious version; a delay of a few days is a compromise.
- Copying code into the project (vendoring) gives control, but fixes become your job.
- An internal registry mirror adds control and resilience but needs maintenance.

## Interview questions

**1. What is a transitive dependency?**

<details><summary>Answer</summary>

A package brought in by another package rather than by you directly.

</details>

**2. Why a lock file?**

<details><summary>Answer</summary>

The same versions and hashes in every build.

</details>

**3. What is dependency confusion?**

<details><summary>Answer</summary>

The build takes from a public registry a package named like an internal one.

</details>

**4. How does a signature differ from a hash?**

<details><summary>Answer</summary>

A hash checks that nothing changed; a signature also proves the publisher.

</details>

**5. What is an SBOM?**

<details><summary>Answer</summary>

A machine-readable list of an artifact's components and versions.

</details>

**6. What if there is no fix?**

<details><summary>Answer</summary>

Assess reachability, add measures around it, replace it or accept the risk with a date.

</details>

**7. Why pin CI actions by hash?**

<details><summary>Answer</summary>

A tag can be moved to other code.

</details>

**8. What is provenance?**

<details><summary>Answer</summary>

Signed information on how and from what an artifact was built.

</details>

**9. Will a CVE scanner detect a malicious package?**

<details><summary>Answer</summary>

Only if it has already been reported.

</details>

**10. Why are install scripts dangerous?**

<details><summary>Answer</summary>

They run code on a developer or build machine before the application ever starts.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| reproducibility | lock file and strict install |
| vulnerabilities | audit on restore and on a schedule |
| inventory | SBOM |
| trust in an artifact | signature and provenance, verified |

## Related materials

- [SBOM and attestation in Docker](../../../docker/modules/15-multi-platform-and-supply-chain/overview.en.md)
- [14 · Secure development](../14-secure-sdlc/overview.en.md)

## Sources

- [OWASP: Software Supply Chain Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Software_Supply_Chain_Security_Cheat_Sheet.html)
- [NuGet: Package Source Mapping](https://learn.microsoft.com/en-us/nuget/consume-packages/package-source-mapping)
- [GitHub Actions: security hardening](https://docs.github.com/en/actions/security-for-github-actions/security-guides/security-hardening-for-github-actions)
