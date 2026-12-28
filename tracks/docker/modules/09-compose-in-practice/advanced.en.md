---
title: "Compose in practice: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 09-compose-in-practice
part: 2
tags: [docker,docker-compose,healthcheck,profiles,env-file,override]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Compose in practice: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The fragments of this section were not run as separate projects; the syntax follows the Compose Specification.

## Variable precedence

From highest to lowest (for `${VAR}` substitution in the file): shell variables; values from `--env-file`/`.env`; the default in the expression itself (`:-`). In the run above `GREETING=shell` overrode `.env`. The detailed order is in the documentation.

## Several files and include

- `-f compose.yaml -f compose.prod.yaml` — merge in the given order; later files override earlier ones.
- `include:` attaches other compose files as part of the project (useful for shared services).
- `extends:` reuses a service description.

## Secrets and configs

```yaml
services:
  app:
    image: learn/app:1
    secrets:
      - db_password
secrets:
  db_password:
    file: ./db_password.txt
```

The secret is mounted into the container as the file `/run/secrets/db_password`: it does not go into environment variables or the image. The secret file is not committed.

## Resources and restart

```yaml
services:
  app:
    restart: unless-stopped
    deploy:
      resources:
        limits:
          cpus: "0.5"
          memory: 256M
```

`restart` sets the policy ([module 01](../01-containers-and-docker/advanced.en.md#restart-policies)), `deploy.resources` sets limits.

## Best practices

- A `healthcheck` for every service someone depends on.
- Profiles for debugging, an override file for dev, a separate file for prod.
- Secrets through `secrets`, not through environment variables.
- `docker compose config` in CI to validate the file.

## Common mistakes

- ❌ Too frequent a health check that loads the service → ✅ sensible `interval` and `retries`.
- ❌ The default project name coincides for different folders → ✅ `name:`.
- ❌ A secret in `environment` → ✅ `secrets`.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Secrets in Compose — Docker Docs](https://docs.docker.com/compose/how-tos/use-secrets/)
- [Include — Docker Docs](https://docs.docker.com/compose/how-tos/multiple-compose-files/include/)
- [Extend — Docker Docs](https://docs.docker.com/compose/how-tos/multiple-compose-files/extends/)
