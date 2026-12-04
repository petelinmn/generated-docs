---
title: "structlog: expert"
lang: en
track: python
kind: library
doc: expert
slug: structlog
part: 2
tags: [structlog,logging,structured-logging,contextvars]
versions: "structlog 26.1.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# structlog: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2, structlog 26.1.0.

## Reference

| Processor | What it does |
|---|---|
| `merge_contextvars` | mixes in the `contextvars` fields (put it first) |
| `add_log_level` / `stdlib.add_log_level` | the `level` field |
| `stdlib.add_logger_name` | the logger name |
| `TimeStamper(fmt, utc, key)` | a timestamp |
| `StackInfoRenderer` | `stack_info=True` → the `stack` field |
| `format_exc_info` | `exc_info` → a traceback string |
| `dict_tracebacks` | `exc_info` → a structure |
| `set_exc_info` | `exception()` → `exc_info=True` |
| `CallsiteParameterAdder` | file, function, line of the call |
| `UnicodeDecoder`, `EventRenamer`, `ExceptionRenderer` | service ones |
| `JSONRenderer`, `KeyValueRenderer`, `LogfmtRenderer` | renderers |
| `dev.ConsoleRenderer` | readable output |
| `stdlib.ProcessorFormatter.wrap_for_formatter` | hand the record to a `logging` formatter |

| `configure` item | Meaning |
|---|---|
| `processors` | the pipeline |
| `wrapper_class` | the logger class: `make_filtering_bound_logger(level)`, `stdlib.BoundLogger`, `AsyncBoundLogger` |
| `logger_factory` | `PrintLoggerFactory`, `WriteLoggerFactory`, `BytesLoggerFactory`, `stdlib.LoggerFactory` |
| `context_class` | the type of the context dict (`dict` by default) |
| `cache_logger_on_first_use` | fix the logger at the first call |

Logger methods: `debug`, `info`, `warning`, `error`, `critical`, `exception`, `log(level, ...)`; the filtering logger also has async variants `ainfo`, `awarning`…

## Internals

`structlog.get_logger()` returns a lazy proxy: the real logger is built at the first record by the current configuration. A call `log.info("x", a=1)` builds the `event_dict` from the context and the arguments, then passes it along the chain: each processor receives `(logger, method_name, event_dict)`. The last processor returns a string (or bytes, or a tuple of arguments) — it is passed to the method of the **wrapped logger** (`print`, `write`, `logging.Logger.info`). The filtering logger (`make_filtering_bound_logger`) replaces the methods below the threshold with empty functions: a disabled level costs almost nothing.

## Gotchas

- **Processor order.** The renderer last; `format_exc_info` before it; `merge_contextvars` first, otherwise the context fields do not reach the output.
- **`cache_logger_on_first_use=True`** fixes the configuration at the logger's first call; a later `configure` will not affect loggers already created (especially noticeable in tests).
- **`bind` returns a new logger:** `log.bind(a=1)` without assignment changes nothing.
- **`contextvars` context does not clear itself:** without `clear_contextvars()` at the request entry the fields of the previous request land in the next one's logs (in threads and pools).
- **Time and key order:** `TimeStamper` and the order of fields make output nondeterministic; in tests use `capture_logs` or `sort_keys=True` without time.
- **Secrets:** any field goes into the log — mask them in a processor.
- **Your own type in JSON:** `JSONRenderer` falls back to `repr` for unknown types (`default=`); pass simple values.

## Trade-offs and alternatives

- **The standard `logging` + a JSON formatter** (`python-json-logger`): fewer new concepts, but context and processors you build yourself.
- **loguru**: a simple API, fewer settings, but a different approach to the standard `logging`.
- **OpenTelemetry logs**: the tracing standard; structlog carries `trace_id` as an ordinary field.
- **structlog**: a flexible pipeline and context at the cost of setup and processor order.

## Interview questions

<details><summary>1. What is structured logging?</summary>

Each record is an event with named fields (`event`, `user`, `ms`) rather than a string; the output is JSON or `key=value`, easy to search and aggregate.

→ [basics](basics.en.md#why-structured-logs)

</details>

<details><summary>2. What does `bind` do?</summary>

Returns a **new** logger with added context; the original is unchanged. The context goes into every following record.

→ [basics](basics.en.md#bind-and-context)

</details>

<details><summary>3. What is a processor?</summary>

A function `(logger, method_name, event_dict) -> event_dict | str | bytes`: the pipeline transforms the record step by step; the last must return what the logger accepts (a string to print).

→ [basics](basics.en.md#the-processor-pipeline)

</details>

<details><summary>4. How do you avoid passing the logger through every function?</summary>

`structlog.contextvars`: `bind_contextvars(...)` at the request entry and the `merge_contextvars` processor — the fields land in all records of this request/task, including in async code.

→ [advanced](advanced.en.md#request-context-through-contextvars)

</details>

<details><summary>5. How do you combine structlog and the standard `logging`?</summary>

`structlog.stdlib.ProcessorFormatter` on the handler: records from structlog and from other libraries are printed by one renderer (`foreign_pre_chain` — for the foreign ones).

→ [advanced](advanced.en.md#integration-with-logging)

</details>

<details><summary>6. How do you test logs?</summary>

`structlog.testing.capture_logs()` — a list of event dicts; `LogCapture` as a processor.

→ [advanced](advanced.en.md#tests)

</details>

<details><summary>7. How do you drop a record in a processor?</summary>

`raise structlog.DropEvent`.

→ [advanced](advanced.en.md#custom-processors)

</details>

<details><summary>8. Why does processor order matter?</summary>

Each sees the result of the previous one: the renderer must be **last**, `format_exc_info` before it, `merge_contextvars` first.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>9. What does `cache_logger_on_first_use` mean?</summary>

The logger's configuration is fixed at the first call (faster); a later `configure` will not affect loggers already created.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. When is structlog overkill?</summary>

A small script where `logging` is enough; an application with no log aggregator and no need for context fields.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- Recipe: logging setup
- Analogues: [C#: Serilog](../../../csharp/libraries/serilog/overview.en.md)

## Sources

- [structlog: API Reference](https://www.structlog.org/en/stable/api.html)
- [structlog: Configuration](https://www.structlog.org/en/stable/configuration.html)
- [structlog: Performance](https://www.structlog.org/en/stable/performance.html)
- [structlog: Processors](https://www.structlog.org/en/stable/processors.html)
