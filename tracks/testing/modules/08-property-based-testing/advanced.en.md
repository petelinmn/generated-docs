---
title: "Property-based testing: advanced theory"
lang: en
track: testing
kind: module
doc: advanced
slug: 08-property-based-testing
part: 2
tags: [property-based-testing, hypothesis, fscheck, shrinking]
versions: "Hypothesis 6, FsCheck 3, Python 3.15, .NET 11"
status: draft
updated: 2026-12-16
---

# Property-based testing: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Which properties to look for

| Pattern | Example |
|---|---|
| there and back | `decode(encode(x)) == x` |
| invariant | after sorting the elements are the same |
| idempotence | `sorted(sorted(x)) == sorted(x)` |
| comparison with a simple model | a fast implementation against a naive one |
| does not crash | no input raises an exception |

```python
from collections import Counter

from hypothesis import example, given, settings, strategies as st


@settings(derandomize=True, database=None)
@given(st.lists(st.integers()))
@example([])  # always tried in addition to generated cases
def test_sort_properties(items):
    result = sorted(items)
    assert all(a <= b for a, b in zip(result, result[1:]))  # ordered
    assert Counter(result) == Counter(items)                # same elements
    assert sorted(result) == result                         # idempotent
```

```text
.                                                                        [100%]
1 passed in 0.71s
```

## Stateful tests

Not values but **sequences of actions** are generated and the object is compared with a model:

```python
from hypothesis import settings, strategies as st
from hypothesis.stateful import RuleBasedStateMachine, rule


class Stack:
    def __init__(self):
        self.items = []

    def push(self, x):
        self.items.append(x)

    def pop(self):
        return self.items.pop(0) if self.items else None  # bug: pops the oldest


class StackMachine(RuleBasedStateMachine):
    def __init__(self):
        super().__init__()
        self.real, self.model = Stack(), []

    @rule(x=st.integers())
    def push(self, x):
        self.real.push(x)
        self.model.append(x)

    @rule()
    def pop(self):
        expected = self.model.pop() if self.model else None
        assert self.real.pop() == expected


StackMachine.TestCase.settings = settings(derandomize=True, database=None)
TestStack = StackMachine.TestCase
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
______________________________ TestStack.runTest ______________________________
..\..\venv\Lib\site-packages\hypothesis\stateful.py:569: in runTest
    run_state_machine_as_test(cls, settings=self.settings)
..\..\venv\Lib\site-packages\hypothesis\stateful.py:312: in run_state_machine_as_test
    state_machine_test()
..\..\venv\Lib\site-packages\hypothesis\stateful.py:154: in run_state_machine
    @given(st.data())
               ^^^
test_stateful.py:29: in pop
    assert self.real.pop() == expected
E   assert 0 == 1
E    +  where 0 = pop()
E    +    where pop = <test_stateful.Stack object at 0x00000264EA4906E0>.pop
E    +      where <test_stateful.Stack object at 0x00000264EA4906E0> = StackMachine({}).real
E   Failing test case: <state machine>
E   state = StackMachine()
E   state.push(x=0)
E   state.push(x=1)
E   state.pop()
E   state.teardown()
=========================== short test summary info ===========================
FAILED test_stateful.py::TestStack::runTest - assert 0 == 1
1 failed in 1.00s
```

The shortest sequence that breaks the stack is found.

## FsCheck in C#

```csharp
#:package xunit.v3@4.*
#:package FsCheck.Xunit.v3@3.*
#:property OutputType=Exe
#:property PublishAot=false

using FsCheck.Xunit;

public class ReverseTests
{
    [Property]
    public bool Reverse_twice_is_identity(int[] items) =>
        items.Reverse().Reverse().SequenceEqual(items);
}
```

```text
xUnit.net v3 In-Process Runner v4.0.4+bc682a7565 (64-bit .NET 11.0.0)
  Discovering: prop_tests
  Discovered:  prop_tests
  Starting:    prop_tests
  Finished:    prop_tests (ID = '5219ccdc0635a808bfaf304e95b60f413e3c710bd950c0bf1e75009bb53d1abc')
=== TEST EXECUTION SUMMARY ===
   prop_tests  Total: 1, Errors: 0, Failed: 0, Skipped: 0, Not Run: 0, Time: 0,382s
```

The `xunit.v3` package of version 4 is needed: with 3.x the latest `FsCheck.Xunit.v3` failed with `TypeLoadException`.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Hypothesis documentation](https://hypothesis.readthedocs.io/en/latest/)
- [FsCheck documentation](https://fscheck.github.io/FsCheck/)
