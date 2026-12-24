---
title: "structlog: basics"
lang: en
track: python
kind: library
doc: basics
slug: structlog
part: 2
tags: [structlog,logging,structured-logging,contextvars]
versions: "structlog 26.1.0, Python 3.15"
status: draft
updated: 2026-12-24
---

# structlog: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Exceptions](../../modules/06-exceptions-and-context-managers/basics.en.md), [10 · Decorators](../../modules/10-decorators-and-closures/basics.en.md) · **Time:** ~1.5 h

## What this library is about

When a service runs in production, the only way to understand what happened is its log. A log of strings like "user ann logged in after 2 attempts" is convenient to read by eye but hard to search: "all logins with more than one attempt" requires regular expressions. Structlog proposes storing records as a set of fields: an event, a user, a number of attempts. Such records are easy to send to a log collection system, filter and count (more about this in the [observability track](../../../observability/overview.en.md)).

By the end the reader can:

- configure structlog and write records with fields instead of glued strings;
- bind context (a request identifier) to all records;
- add custom record handlers, for example to mask secrets;
- choose a format: readable for development and JSON for production.

## How the recording pipeline works

An analogy: a conveyor at a post office. A letter (a record) moves along the belt; at each station something is done to it: a time stamp is put on, it is checked, extra is painted over, and at the end it is packed into an envelope of the needed format. Structlog is such a belt: a record starts as a dictionary, passes a chain of **processors** and at the last step turns into a string.

```mermaid
flowchart LR
    A["log.info('payment_started', order_id=17)"] --> B["Dict: event + fields"]
    B --> C["merge_contextvars: add request context"]
    C --> D["add_log_level: level"]
    D --> E["mask_secrets: hide secrets"]
    E --> F["JSONRenderer: string"]
    F --> G["Output"]
```

New terms:

- **Structured log** — a record as a set of named fields rather than one string.
- **Processor** — a function that receives the record's dictionary and returns a modified one; the last processor turns the dictionary into a string.
- **Binding (bind)** — adding fields that will get into all following records of this logger.
- **Context variables (contextvars)** — a Python mechanism that stores a value separately for each request or asynchronous task; it keeps one request's data from getting into another's records.
- **Level** — the importance of a record: `debug`, `info`, `warning`, `error`.

Installation: `pip install structlog`. The examples were run on Python 3.15.2, structlog 26.1.0.

## Installation

```console
uv add structlog
```

## Why structured logs

The string `user ann logged in after 2 attempts` is readable by a human, but it is hard to search "all logins with attempts > 1". A structured record keeps the fields separate: `{"event": "user_login", "user": "ann", "attempts": 2}`.

## First configuration

```python
import logging

import structlog

structlog.configure(
    processors=[
        structlog.processors.add_log_level,
        structlog.processors.JSONRenderer(sort_keys=True),
    ],
    wrapper_class=structlog.make_filtering_bound_logger(logging.INFO),
    logger_factory=structlog.PrintLoggerFactory(),
)

log = structlog.get_logger()
log.info("user_login", user="ann", attempts=2)
log.debug("hidden: below INFO")
request_log = log.bind(request_id="r1")
request_log.warning("slow_request", ms=1200)
```

```text
{"attempts": 2, "event": "user_login", "level": "info", "user": "ann"}
{"event": "slow_request", "level": "warning", "ms": 1200, "request_id": "r1"}
```

- `add_log_level` adds the `level` field.
- `JSONRenderer` is the last processor: it turns the dict into a string.
- `make_filtering_bound_logger(logging.INFO)` drops records below INFO — `debug` is not printed.
- The event is the first argument (`event`), the fields are keyword arguments.

## Output for a developer

```python
import structlog

structlog.configure(
    processors=[structlog.processors.add_log_level, structlog.dev.ConsoleRenderer(colors=False)],
    logger_factory=structlog.PrintLoggerFactory(),
)
structlog.get_logger().info("dev_message", x=1, name="a b")
```

```text
[info     ] dev_message                    name='a b' x=1
```

`ConsoleRenderer` prints a readable line (`colors=True` by default; keys are sorted — `sort_keys=True`). Usually it is used in development and JSON in production.

## bind and context

```python
import structlog

log = structlog.get_logger().bind(service="api")
child = log.bind(user="ann")
print(log._context, child._context)         # bind returns a new logger; the old one is unchanged
print(child.unbind("user")._context)
print(child.try_unbind("missing")._context)  # no error for a missing key
print(child.new(request_id="r1")._context)   # new() drops the old context
```

```text
{'service': 'api'} {'service': 'api', 'user': 'ann'}
{'service': 'api'}
{'service': 'api', 'user': 'ann'}
{'request_id': 'r1'}
```

`bind` does not change the original logger but returns a new one — it is safe to share a logger between threads. `unbind` and `try_unbind` remove keys, `new` replaces the whole context.

## The default configuration

```python
import structlog

print(structlog.is_configured())
log = structlog.get_logger()
print(type(log).__name__)            # a lazy proxy: the real logger is created on the first call
print(type(log.bind(a=1)).__name__)  # filtering logger with the default config
```

```text
False
BoundLoggerLazyProxy
BoundLoggerFilteringAtNotset
```

Without `configure` structlog works with colored console output and a filtering logger — fine for experiments; configure an application explicitly.

## A scenario: a payment-processing log

Processing a request pays for an order. The log needs: the request identifier in every record (to gather the whole history of one request), the card number must under no circumstances land in a file, the format is JSON.

```python
import logging

import structlog


def mask_secrets(logger, method_name, event_dict):
    """Processor: hide sensitive values before rendering."""
    for key in ("card", "password"):
        if key in event_dict:
            event_dict[key] = "***"
    return event_dict


structlog.configure(
    processors=[
        structlog.contextvars.merge_contextvars,
        structlog.processors.add_log_level,
        mask_secrets,
        structlog.processors.JSONRenderer(sort_keys=True),
    ],
    wrapper_class=structlog.make_filtering_bound_logger(logging.INFO),
    logger_factory=structlog.PrintLoggerFactory(),
)
log = structlog.get_logger()


def pay(order_id: int, card: str) -> bool:
    log.info("payment_started", order_id=order_id, card=card)
    ok = card.endswith("1")
    if not ok:
        log.warning("payment_declined", order_id=order_id, reason="bad_card")
    return ok


def handle_request(request_id: str, order_id: int, card: str) -> None:
    structlog.contextvars.bind_contextvars(request_id=request_id)   # added to every record below
    try:
        pay(order_id, card)
        log.info("request_done")
    finally:
        structlog.contextvars.clear_contextvars()


handle_request("r-1", 17, "4111-1111")
handle_request("r-2", 18, "4000-0002")
log.info("outside_request")
```

```text
{"card": "***", "event": "payment_started", "level": "info", "order_id": 17, "request_id": "r-1"}
{"event": "request_done", "level": "info", "request_id": "r-1"}
{"card": "***", "event": "payment_started", "level": "info", "order_id": 18, "request_id": "r-2"}
{"event": "payment_declined", "level": "warning", "order_id": 18, "reason": "bad_card", "request_id": "r-2"}
{"event": "request_done", "level": "info", "request_id": "r-2"}
{"event": "outside_request", "level": "info"}
```

### Walkthrough

- `bind_contextvars(request_id=...)` is called once at the start of the request, but the `request_id` field appeared in **all** records of the request, including those written by the function `pay`, to which the identifier was not passed. This is the work of the `merge_contextvars` processor.
- After `clear_contextvars()` at the end of the request the context is cleared: the `outside_request` record has no `request_id`. Forgetting the cleanup means getting someone else's identifier in other records.
- The `mask_secrets` processor is an ordinary function with three parameters that returns a dictionary. The `card` field is replaced with `***` in all records, while the calling code passes the number as usual. The protection stands in one place, not in every call.
- The order of processors matters: `mask_secrets` stands **before** `JSONRenderer`, otherwise there would be nothing to hide — the dictionary would already be a string.
- Records of the `warning` level (`payment_declined`) contain the reason for refusal in a separate field `reason`: one can search "all refusals with reason `bad_card`" without parsing text.
- `sort_keys=True` makes the field order stable so that output is convenient to compare.

## What to write to the log

An event is a short stable name of what happened (`payment_declined`), not a sentence with substituted values. Values go as fields: `order_id=18`, `reason="bad_card"`. Then a query in the log system looks like a filter by a field, not a regular expression, and the event name can be used for counters and alerts.

Levels are chosen by meaning for operations. `info` is regular milestones (the start and end of processing). `warning` is an abnormal but handled situation (a payment refusal, a retry). `error` is a failure that needs attention. `debug` is detail for development; in production it is cut off by `make_filtering_bound_logger(logging.INFO)`, and records below the threshold cost nothing but the function call.

For exceptions `log.exception("boom")` is used inside `except`. Without the `format_exc_info` processor the record will contain only `"exc_info": true`; with it an `exception` field with the traceback text appears (the last line is `ZeroDivisionError: division by zero`). So `format_exc_info` is included in the production configuration.

Data that must not be written to a log — passwords, tokens, card numbers, personal data. Masking is done with a processor, not with hope for developers' discipline: one forgotten call reveals a secret forever, because logs are copied to storage systems.

## A log together with the standard logging

Most libraries write to the standard `logging`, and in production their messages must land in the same stream and the same format as the application's records. Structlog can work on top of `logging`: the application writes through `structlog.get_logger()`, and the final string goes to the ordinary handlers with their levels and destinations. This gives a single control point: levels, files and sending to a server are configured as always, and the field structure is preserved. Details are in the [advanced theory](advanced.en.md).

For asynchronous code context variables are especially important: hundreds of tasks run in one thread, and an ordinary global context would mix their records, while `contextvars` stores the value separately for each task ([module 14](../../modules/14-asyncio/basics.en.md)).

Finally, a log is needed by both the developer and operations, and their needs differ. A developer reads output in a terminal and finds colour and aligned columns convenient (`ConsoleRenderer`). A log collection system reads JSON and needs stable field names. The configuration is made dependent on the environment: if output goes to a terminal, a readable format is switched on, otherwise JSON. This way the same `log.info(...)` calls work everywhere.

## When to use what

| Task | Tool | Why |
|---|---|---|
| a service in production, logs collected by a system | structlog + JSON | fields, search, request context |
| development, reading by eye | `ConsoleRenderer` | colour and alignment |
| a simple script, a couple of messages | `logging` ([recipe](../../recipes/logging-setup/overview.en.md)) | the standard library |
| a pretty report output for a user | [Rich](../rich/overview.en.md) | this is not a log |
| metrics and request tracing | OpenTelemetry ([track](../../../observability/overview.en.md)) | a log answers "what happened", metrics "how often" |
| a library used by others | standard `logging` | do not force a dependency |

Comparison: in C# the analogue is Serilog ([material](../../../csharp/libraries/serilog/overview.en.md)) with message templates and properties; the idea is the same — a record as a set of fields.

## Try it yourself

1. Call `log.exception("boom")` inside `except ZeroDivisionError`. What lands in the record without `format_exc_info` and what with it?
2. Pass nested data to a record: `log.info("msg", user={"id": 1}, items=[1, 2])`. How will `JSONRenderer` show it?
3. Put `mask_secrets` after `JSONRenderer`. What happens?
4. Forget `clear_contextvars()`. Where will it show?

<details>
<summary>Answers</summary>

1. Without the processor: `{"exc_info": true, "event": "boom"}` — no traceback. With `format_exc_info` before `JSONRenderer`: the fields `event` and `exception`, where the last line of the text is `ZeroDivisionError: division by zero`.
2. As nested JSON: `{"user": {"id": 1}, "items": [1, 2], "event": "msg"}` (without `sort_keys` the field order is by insertion, `event` at the end).
3. A processor after the renderer receives a string instead of a dictionary, and the assignment `event_dict[key] = "***"` fails: `TypeError: 'str' object does not support item assignment`. The order "handlers, then renderer" is mandatory.
4. In records of the next request handled by the same thread or task, the previous `request_id` stays until it is overwritten: the error is visible only by wrong identifiers in the log.

</details>

## Summary

- Structlog stores log records as dictionaries with fields; a pipeline of processors handles a record and as the last step turns it into a string.
- An event is a stable name, values are fields; queries by fields replace regular expressions.
- `bind` and context variables add `request_id` to all records of a request; the context is cleared at the end.
- A processor hides secrets before the renderer; exceptions need `format_exc_info`.
- In development — `ConsoleRenderer`, in production — `JSONRenderer`.

**Next:** the [advanced level](advanced.en.md) connects structlog with the standard `logging` and asynchronous code; the records themselves become the basis of observability in the [track of that name](../../../observability/overview.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [Rich](../rich/overview.en.md)
- Analogues: [C#: Serilog](../../../csharp/libraries/serilog/overview.en.md)

## Sources

- [structlog: Getting Started](https://www.structlog.org/en/stable/getting-started.html)
- [structlog: Basics](https://www.structlog.org/en/stable/basics.html)
- [structlog: Configuration](https://www.structlog.org/en/stable/configuration.html)
- [structlog: Processors](https://www.structlog.org/en/stable/processors.html)
