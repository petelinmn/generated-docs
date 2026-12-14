---
title: "Dependencies and supply chain: advanced"
lang: en
track: application-security
kind: module
doc: advanced
slug: 10-supply-chain
part: 2
tags: [security, application-security, supply-chain, sbom, dependency-scanning]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Dependencies and supply chain: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Pinning versions

A lock file records exact versions of the whole tree and their hashes.

| Ecosystem | File | Strict install |
|---|---|---|
| NuGet | `packages.lock.json` (`RestorePackagesWithLockFile`) | `dotnet restore --locked-mode` |
| npm | `package-lock.json` | `npm ci` |
| uv | `uv.lock` | `uv sync --locked` |
| pip | `requirements.txt` with `--hash` | `pip install --require-hashes` |

## Attacks on registries

| Attack | Essence | Defence |
|---|---|---|
| typosquatting | a name that looks like a popular one | check the name, review new packages |
| dependency confusion | a public package with an internal one's name | map packages to sources, reserve the name |
| account takeover | a malicious version of a legitimate package | lock file, a delay before updating, MFA for authors |
| malicious install scripts | code runs during installation | turn scripts off, isolate the build |

## Integrity check

```python
import hashlib

expected = hashlib.sha256(b"package contents").hexdigest()
for data in [b"package contents", b"package contents + backdoor"]:
    print(hashlib.sha256(data).hexdigest() == expected)
```

```text
True
False
```

A hash proves you got the same file as before, not that it is harmless.

## SBOM, signatures, provenance

- **SBOM** is the list of a build's components (SPDX, CycloneDX formats). When a vulnerability is announced, it shows which apps are affected.
- A **signature** proves who released the artifact.
- **Provenance** describes from which code and by which pipeline it was built (the SLSA framework).

## Protecting the pipeline

- Pin third-party CI actions by commit hash.
- Give build tokens minimal rights.
- Do not pass secrets to builds from foreign forks.
- Protect the main branch and require review.

## Best practices

- Automated update PRs and tests you trust to judge them.
- Scan on every build and on a schedule: new CVEs appear for old code.
- Minimal base images.

## Common mistakes

- ❌ `npm install` in CI instead of `npm ci`.
- ❌ The `latest` tag for an image → ✅ a digest.
- ❌ Scanning only direct dependencies.

## Related materials

- [Supply chain in CI/CD](../../../cicd/modules/15-supply-chain/overview.en.md)

## Sources

- [NuGet: lock file](https://learn.microsoft.com/en-us/nuget/consume-packages/package-references-in-project-files#locking-dependencies)
- [pip: secure installs](https://pip.pypa.io/en/stable/topics/secure-installs/)
- [SLSA](https://slsa.dev/spec/)
- [CycloneDX](https://cyclonedx.org/specification/overview/)
