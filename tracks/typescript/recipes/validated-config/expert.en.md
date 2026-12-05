---
title: "Validated configuration: expert"
lang: en
track: typescript
kind: recipe
doc: expert
slug: validated-config
part: 2
tags: [configuration,environment-variables,zod,validation,twelve-factor,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Validated configuration: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced levels](advanced.en.md). Version: zod 4.6.7, TypeScript 7.0.2, Node.js 24.15.

## Reference

| Topic | Solution | Verified |
|---|---|---|
| A type from the schema | `z.infer<typeof Env>` | yes |
| A string to a number | `z.coerce.number()` | yes |
| A default value | `.default(...)` | yes |
| An enumeration | `z.enum([...])` | yes |
| A URL | `z.url()` | yes |
| All errors at once | `safeParse` and `issues` | yes |
| Immutability | `Object.freeze` | yes |
| A `.env` file | `node --env-file=.env` | yes |
| Nested configuration | an object schema and a mapping function | yes |
| Boolean flags | an explicit string conversion | not run |

## Nested configuration

It is convenient to map flat variables to a nested form in one place and to describe the schema for the final structure:

```ts
import { z } from "zod";

const Config = z.object({
  http: z.object({ port: z.coerce.number().default(3000) }),
  db: z.object({
    url: z.url(),
    pool: z.coerce.number().int().positive().default(10),
  }),
});

// Map flat variables to a nested shape in one place
const raw = (e: Record<string, string | undefined>) => ({
  http: { port: e.PORT },
  db: { url: e.DB_URL, pool: e.DB_POOL },
});

console.log(Config.parse(raw({ DB_URL: "postgres://db.example/app", DB_POOL: "20" })));
```

```text
{
  http: { port: 3000 },
  db: { url: 'postgres://db.example/app', pool: 20 }
}
```

## Internals

`Env.parse` walks the schema and collects problems per field; on an error a `ZodError` with an `issues` array is thrown. The `Config` type is computed at compile time and does not exist at run time (see [zod](../../libraries/zod/overview.en.md)).

## Gotchas

- **An empty value is not "unset":** verified in the advanced level (`PORT=` gives `0`).
- **Coercion hides errors:** `z.coerce` turns many inputs into a number; add bounds (`min`, `max`).
- **A check once at start-up:** a change of a variable later goes unnoticed.
- **`.env` is not for production:** secrets are delivered by platform means (see [Kubernetes Secret](../../../kubernetes/overview.en.md)).

## Trade-offs and alternatives

- **zod or manual checks:** a schema is shorter and gives a type; manual means no dependency.
- **One flat object or a nested one:** nested is clearer, flat is easier to load.
- **A configuration file or environment variables:** variables follow 12-factor; a file is handier for complex structures.

> ⚠️ Check: the comparison with `envalid`, `t3-env` and other libraries — see their documentation; not run.

## Interview questions

<details><summary>1. Why validate the configuration with a schema?</summary>

Environment variables are untyped strings: a schema converts them, sets defaults, gives a type and reports all errors at start-up.

→ [basics](basics.en.md#schema-type-and-parsing)

</details>

<details><summary>2. What does `z.coerce.number()` do?</summary>

It converts a string to a number; bounds are set by `min`/`max`.

→ [basics](basics.en.md#schema-type-and-parsing)

</details>

<details><summary>3. How do you get the configuration type?</summary>

`z.infer<typeof Env>`.

→ [basics](basics.en.md#schema-type-and-parsing)

</details>

<details><summary>4. How do you load `.env`?</summary>

`node --env-file=.env app.ts`; the file is not added to the repository.

→ [basics](basics.en.md#loading-from-a-env-file)

</details>

<details><summary>5. Why does the function take the environment as a parameter?</summary>

It is easy to test without changing `process.env`.

→ [advanced level](advanced.en.md#the-production-version)

</details>

<details><summary>6. How do you avoid exposing secrets in logs?</summary>

Do not log the whole object; print only safe fields and mask keys.

→ [advanced level](advanced.en.md#the-production-version)

</details>

<details><summary>7. What happens to an empty variable?</summary>

It arrives as `""`; `z.coerce.number()` gives `0`, the default is not applied.

→ [advanced level](advanced.en.md#a-pitfall-the-empty-string)

</details>

<details><summary>8. Why is `z.coerce.boolean()` dangerous for flags?</summary>

Any non-empty string, including `"false"`, counts as `true`; an explicit parse is needed.

→ [advanced level](advanced.en.md#common-mistakes)

</details>

<details><summary>9. How do you handle nested configuration?</summary>

Map flat variables to the structure in one function and describe the schema of the final shape.

→ [expert level](expert.en.md#nested-configuration)

</details>

<details><summary>10. Why is the configuration checked once at start-up?</summary>

The error shows at once and the rest of the code gets a checked immutable object; dynamic changes need another mechanism.

→ [expert level](expert.en.md#gotchas)

</details>


## Related materials

- [Advanced level](advanced.en.md)
- [zod](../../libraries/zod/overview.en.md)
- [13 · Errors and validation](../../modules/13-errors-and-validation/overview.en.md)

## Sources

- [Zod: Basic usage](https://zod.dev/basics)
- [Node.js: Environment variables](https://nodejs.org/api/environment_variables.html)
- [The Twelve-Factor App: Config](https://12factor.net/config)
