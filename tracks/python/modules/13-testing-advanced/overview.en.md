---
title: "Advanced testing"
lang: en
track: python
kind: module
doc: overview
slug: 13-testing-advanced
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [testing,mocking,test-doubles,property-based-testing,hypothesis,integration-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2, Hypothesis 6.170"
status: draft
updated: 2026-12-09
---

# Advanced testing

🌐 [Русский](overview.ru.md) · **English**

> Testing code with external dependencies: test doubles and `unittest.mock`, async tests, property-based testing with Hypothesis, integration tests, time and network.

## In short

Real code calls the network and the database and reads the time. In unit tests such dependencies are replaced with **test doubles**: stubs, mocks (`unittest.mock`) or fakes. Best of all is to pass the dependency as a parameter and substitute a fake. **Property-based** tests (Hypothesis) check properties on hundreds of generated examples. **Integration** tests work with real services and are skipped if the service is unavailable.

## Key ideas

- `Mock`: `return_value`, `side_effect`, `assert_called_once_with`.
- `patch` where the name is looked up, not where it is defined.
- `autospec`/`spec` protect against typos and wrong signatures.
- A fake + dependency injection is more reliable than a mock.
- `@pytest.mark.asyncio` and `AsyncMock` for asynchronous code.
- Hypothesis: `@given(strategies)`, a minimal counterexample on failure.

## Minimal example

```python
from unittest.mock import Mock

sender = Mock()
sender.send.return_value = True             # configure a result

ok = sender.send("ann@example.com", subject="Hi")
print(ok, sender.send.called, sender.send.call_count)
sender.send.assert_called_once_with("ann@example.com", subject="Hi")
print(sender.send.call_args)
print(isinstance(sender.anything.at.all, Mock))   # a Mock invents attributes on demand
```

```text
True True 1
call('ann@example.com', subject='Hi')
True
```

## When to use and when not

| Dependency | Approach |
|---|---|
| Your own logic | no doubles |
| Time, randomness | a clock/generator as a parameter |
| An external API, SMTP | a fake or `patch` with `autospec` |
| A database | a fake repository in unit tests + integration tests with a real DB |
| Parsers, codecs, transformations | property-based tests |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | test doubles, unittest.mock: Mock, return_value, side_effect, patch, async tests, first property-based tests |
| [2. Advanced theory](advanced.en.md) | autospec, AsyncMock, patch.object/patch.dict, fakes instead of mocks, Hypothesis strategies, integration tests, time and HTTP |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- Before: [12 · Testing with pytest](../12-testing-pytest/overview.en.md)
- Next: [14 · Asyncio](../14-asyncio/overview.en.md)
- Analogues: [C#: integration testing](../../../csharp/modules/17-testing-integration/overview.en.md), [JavaScript: testing](../../../javascript/modules/15-testing/overview.en.md)
- [09 · Testing (FastAPI)](../../../fastapi/modules/09-testing/overview.en.md)
