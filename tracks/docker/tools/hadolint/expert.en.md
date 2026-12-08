---
title: "hadolint: expert"
lang: en
track: docker
kind: library
doc: expert
slug: hadolint
part: 2
tags: [docker, hadolint, dockerfile, linting, best-practices]
versions: "hadolint 2.16.0 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# hadolint: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). BuildKit checks and the trap DL4006 warns about.

## What else BuildKit finds

```dockerfile
FROM alpine:3.22
ENV API_PASSWORD=demo
expose 80
FROM alpine:3.22 as final
COPY --from=0 /etc/alpine-release $MISSING/
ENTRYPOINT echo start
```

```console
$ docker build --check . 2>&1 | grep -E '^(WARNING|Check complete)'; echo "exit=${PIPESTATUS[0]}"
Check complete, 5 warnings have been found!
WARNING: SecretsUsedInArgOrEnv - https://docs.docker.com/go/dockerfile/rule/secrets-used-in-arg-or-env/
WARNING: ConsistentInstructionCasing - https://docs.docker.com/go/dockerfile/rule/consistent-instruction-casing/
WARNING: FromAsCasing - https://docs.docker.com/go/dockerfile/rule/from-as-casing/
WARNING: UndefinedVar - https://docs.docker.com/go/dockerfile/rule/undefined-var/
WARNING: JSONArgsRecommended - https://docs.docker.com/go/dockerfile/rule/json-args-recommended/
exit=1
```

## Turning checks into errors

```dockerfile
# syntax=docker/dockerfile:1
# check=error=true
FROM alpine:3.22
ENV API_PASSWORD=demo
expose 80
FROM alpine:3.22 as final
COPY --from=0 /etc/alpine-release $MISSING/
ENTRYPOINT echo start
```

```console
$ docker build -t learn/strict:1 . 2>&1 | grep -E '^ERROR|lint violation|^WARNING|Check complete' | head -5; echo "exit=${PIPESTATUS[0]}"
ERROR: failed to build: failed to solve: lint violation found for rules: FromAsCasing, ConsistentInstructionCasing, SecretsUsedInArgOrEnv, UndefinedVar, JSONArgsRecommended
exit=1
```

The `# check=error=true` directive stops a normal build on findings; `# check=skip=RuleName` disables a single rule.

## A pipe in RUN

```dockerfile
FROM alpine:3.22
RUN false | echo "build continues"
```

```console
$ docker build -q -t learn/pipe:1 . >/dev/null; echo "exit=$?"
exit=0
```

The build succeeds although the first command failed: a pipeline's status is that of its last command. That is what `DL4006` reports:

```dockerfile
FROM alpine:3.22
SHELL ["/bin/ash", "-o", "pipefail", "-c"]
RUN false | echo "build continues"
```

```console
$ docker build -q -t learn/pipe:2 . >/dev/null 2>&1; echo "exit=$?"
exit=1
```

## Reference of common rules

| Rule | Severity | What it asks |
|---|---|---|
| `DL3002` | warning | the last `USER` is not root |
| `DL3006` | warning | an explicit image tag |
| `DL3008` | warning | package versions in `apt-get install` |
| `DL3009` | info | delete apt lists |
| `DL3015` | info | `--no-install-recommends` |
| `DL3018` | warning | package versions in `apk add` |
| `DL3026` | error | allowed registries only |
| `DL3059` | info | merge consecutive `RUN` instructions |

Pinning exact system package versions improves reproducibility but means updating them by hand, and old versions vanish from repositories. It is a deliberate trade-off: settle it in the configuration rather than with comments in every file.

> ⚠️ Check: hadolint and `hadolint-action` were not run: rules, options, configuration and the expected findings for the example come from the documentation.

## Interview questions

<details><summary>1. What do the `DL` and `SC` prefixes mean?</summary>

hadolint and ShellCheck rules.

→ [basics](basics.en.md#what-is-wrong-with-this-file)

</details>

<details><summary>2. Does `--check` replace hadolint?</summary>

No, the rules differ.

→ [basics](basics.en.md#dockers-built-in-check)

</details>

<details><summary>3. What is the default threshold?</summary>

`info`.

→ [advanced](advanced.en.md#command-line-options)

</details>

<details><summary>4. Are config files merged?</summary>

No, the first one wins.

→ [advanced](advanced.en.md#configuration-file)

</details>

<details><summary>5. How to disable a rule for one instruction?</summary>

With `# hadolint ignore=`.

→ [advanced](advanced.en.md#inline-exceptions)

</details>

<details><summary>6. How to make BuildKit findings errors?</summary>

`# check=error=true`.

→ [expert](expert.en.md#turning-checks-into-errors)

</details>

<details><summary>7. Why does `false | echo` not fail the build?</summary>

The last command's status counts.

→ [expert](expert.en.md#a-pipe-in-run)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Dockerfile](../../modules/03-dockerfile/overview.en.md)
- [08 · Image optimization and security](../../modules/08-image-optimization-and-security/overview.en.md)
- [dive](../../tools/dive/overview.en.md)
- [actionlint](../../../cicd/tools/actionlint/overview.en.md)
- [pre-commit](../../../cicd/tools/pre-commit/overview.en.md)

## Sources

- [hadolint README](https://github.com/hadolint/hadolint/blob/v2.16.0/README.md)
- [hadolint-action](https://github.com/hadolint/hadolint-action)
- [Docker build checks](https://docs.docker.com/build/checks/)
- [Dockerfile check directive](https://docs.docker.com/reference/dockerfile/#check)
