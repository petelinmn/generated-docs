---
title: "Configuration management: scale and edges"
lang: en
track: python
kind: recipe
doc: expert
slug: config-management
part: 2
tags: [configuration,pydantic-settings,environment-variables,twelve-factor,secrets]
versions: "Python 3.15, pydantic-settings 2.16.4"
status: draft
updated: 2026-12-04
---

# Configuration management: scale and edges

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [minimum](basics.en.md) and [production](advanced.en.md). The examples were run on Python 3.15.2, pydantic-settings 2.16.4.

## Secrets in a cluster

In Kubernetes secrets are mounted as files into a directory (for example `/run/secrets`) — then `secrets_dir="/run/secrets"` reads them without environment variables, and the values are not visible in `docker inspect`/the pod description and are not inherited by child processes. Non-secret settings come from a ConfigMap as environment variables. A secret file often ends with a newline — pydantic-settings trims it (in the example above `from-a-file` without `\n`).

## Edges and gotchas

- **An empty string is a value.** `APP_TOKEN=""` gives an empty string, not the default; `env_ignore_empty=True` ignores empty variables.
- **`.env` is looked up relative to the current folder**, not the code file: running from another folder "loses" the file. In production the file is not needed; for development give an absolute path.
- **A comma-separated list does not work by default:** `APP_HOSTS=a,b` → `SettingsError`; use JSON or `NoDecode` with your own validator.
- **Boolean strings:** `yes`, `on`, `1`, `true` → `True`; `no`, `off`, `0`, `false` → `False`; anything else is an error.
- **The `get_settings()` cache in tests.** If the cache is not reset, the previous test's values remain.
- **Side effects on import.** `settings = Settings()` at module level fails on import (including in tests and when building documentation); prefer a factory.
- **Leaks in logs and errors.** `hide_input_in_errors`, `SecretStr`, and do not log the whole `model_dump()`.
- **Case.** Variable names are case-insensitive by default (`case_sensitive=False`); on Linux with `case_sensitive=True` `APP_x` and `APP_X` are different variables.

## Hot reload

`Settings` are read on creation. Changing settings on the fly is possible, but it is a separate task: you need a signal (`SIGHUP`), file polling or an external service; objects already created (connection pools) must be recreated. A restart is often more reliable: Kubernetes does it for free when the Deployment changes.

## Alternatives

- **`os.environ`/`os.getenv`**: zero dependencies for small scripts.
- **Dynaconf**: many formats, profiles, layers.
- **Hydra/OmegaConf**: hierarchical configuration with composition, popular in ML.
- **python-decouple, environs**: light libraries for `.env` and type conversion.
- **Configuration services** (Consul, etcd, Parameter Store): shared settings for many services.

## Interview questions

<details><summary>1. What is 12-factor configuration?</summary>

Settings that change between environments (addresses, keys) are kept in environment variables, not in code; the same artifact runs in dev, test and prod.

→ [basics](basics.en.md#the-task)

</details>

<details><summary>2. In what order does pydantic-settings take values?</summary>

Constructor arguments, environment variables, the `.env` file, secret files, defaults — an earlier source overrides later ones.

→ [advanced](advanced.en.md#source-order)

</details>

<details><summary>3. What happens when a required setting is missing?</summary>

A `ValidationError` when `Settings()` is created — the application fails at startup, not in the middle of work. This is the desired behavior (fail fast).

→ [basics](basics.en.md#configuration-errors)

</details>

<details><summary>4. Why `SecretStr`?</summary>

The value does not get into `repr`, logs and messages; it can only be obtained explicitly through `get_secret_value()`.

→ [advanced](advanced.en.md#secrets)

</details>

<details><summary>5. How do you pass nested settings through environment variables?</summary>

`env_nested_delimiter="__"`: `APP_DB__PORT=6543` goes into `settings.db.port`; lists and dicts — as a JSON string.

→ [advanced](advanced.en.md#nested-settings)

</details>

<details><summary>6. Why `lru_cache` on `get_settings()`?</summary>

The settings are read once and shared between calls (convenient as a FastAPI dependency). In tests the cache is reset with `cache_clear()`.

→ [advanced](advanced.en.md#cache-and-tests)

</details>

<details><summary>7. Why does `Settings()` fail with `extra_forbidden` when `.env` has foreign keys?</summary>

`BaseSettings` has `extra="forbid"` by default: unknown keys from `.env` are an error. Fixed by `extra="ignore"` or a prefix.

→ [advanced](advanced.en.md#source-gotchas)

</details>

<details><summary>8. How do you avoid keeping secrets in environment variables?</summary>

Secret files (`secrets_dir`, for example mounted from a Kubernetes Secret): the file name is the field name, the content is the value.

→ [expert](expert.en.md#secrets-in-a-cluster)

</details>

<details><summary>9. Can settings be changed without a restart?</summary>

Usually not: `Settings` are read at startup. Hot reload needs a separate mechanism (a signal, polling, an external configuration service) and care with objects already created.

→ [expert](expert.en.md#hot-reload)

</details>

<details><summary>10. When is pydantic-settings not the best choice?</summary>

You need layered hierarchical configuration with composition (Hydra), many formats and profiles (Dynaconf), or a few `os.environ.get` calls in a small script are enough.

→ [expert](expert.en.md#alternatives)

</details>


## Related materials

- [Production](advanced.en.md)
- [Pydantic](../../libraries/pydantic/overview.en.md)
- [Kubernetes: ConfigMap and Secret](../../../kubernetes/overview.en.md)

## Sources

- [pydantic-settings: Settings Management](https://docs.pydantic.dev/latest/concepts/pydantic_settings/)
- [pydantic-settings: Parsing environment variable values](https://docs.pydantic.dev/latest/concepts/pydantic_settings/#parsing-environment-variable-values)
- [Kubernetes: Secrets](https://kubernetes.io/docs/concepts/configuration/secret/)
- [The Twelve-Factor App: Config](https://12factor.net/config)
