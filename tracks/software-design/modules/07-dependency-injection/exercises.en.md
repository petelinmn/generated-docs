---
title: "Exercises: dependency injection"
lang: en
track: software-design
kind: module
doc: exercises
slug: 07-dependency-injection
part: 2
tags: [dependency-injection,inversion-of-control,ioc-container,composition-root,service-locator,lifetimes]
versions: "C# 15 (.NET 11, Microsoft.Extensions.DependencyInjection 11.0.0); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: dependency injection

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself in C# or Python; hints and solutions are under spoilers. Rely on the examples from the [basics](basics.en.md).

## 1. 🟢 Inject the clock

**Task:** the class `Greeter` calls `datetime.now()` inside. Rewrite it so that the time is passed from outside, and check the behaviour with a fixed clock.

**Expected result:** with the clock at 09:00 — `Good morning`, at 20:00 — `Good evening`.

<details><summary>Hint</summary>

Pass a function or an object returning the current hour into the constructor.

</details>

<details><summary>Solution</summary>

```python
class Greeter:
    def __init__(self, hour):
        self._hour = hour           # a function returning the current hour

    def greet(self):
        return "Good morning" if self._hour() < 12 else "Good evening"

print(Greeter(lambda: 9).greet(), "|", Greeter(lambda: 20).greet())
# Good morning | Good evening
```

</details>

## 2. 🟢 The composition root

**Task:** there are `Logger`, `Repo(logger)` and `Service(repo, logger)`. Assemble the graph in one function `main` so that `Logger` is the same object.

**Expected result:** `service.logger is service.repo.logger` is true.

<details><summary>Hint</summary>

Create `Logger` once and pass it to both constructors.

</details>

<details><summary>Solution</summary>

```python
class Logger: pass
class Repo:
    def __init__(self, logger): self.logger = logger
class Service:
    def __init__(self, repo, logger): self.repo, self.logger = repo, logger

def main():
    logger = Logger()
    return Service(Repo(logger), logger)

service = main()
print(service.logger is service.repo.logger)   # True
```

</details>

## 3. 🟡 Substitution in a test

**Task:** `Notifier(sender)` sends a message through `sender.send(text)`. Write a stub that remembers messages and check that exactly one was sent.

**Expected result:** `fake.sent == ["hello"]`.

<details><summary>Hint</summary>

The stub is a class with a `send` method and a list.

</details>

<details><summary>Solution</summary>

```python
class Notifier:
    def __init__(self, sender): self.sender = sender
    def hello(self): self.sender.send("hello")

class FakeSender:
    def __init__(self): self.sent = []
    def send(self, text): self.sent.append(text)

fake = FakeSender()
Notifier(fake).hello()
print(fake.sent)   # ['hello']
```

</details>

## 4. 🟡 A mini container with lifetimes

**Task:** add to the mini container from the basics a `resolve` method that supports singleton and transient. Show that a singleton is created once.

**Expected result:** two calls of `resolve("repo")` give one object, two calls of `resolve("service")` give different ones.

<details><summary>Hint</summary>

Keep created singletons in a dictionary.

</details>

<details><summary>Solution</summary>

```python
class Container:
    def __init__(self): self._f, self._s = {}, {}
    def register(self, name, factory, singleton=False): self._f[name] = (factory, singleton)
    def resolve(self, name):
        factory, single = self._f[name]
        if not single:
            return factory(self)
        if name not in self._s:
            self._s[name] = factory(self)
        return self._s[name]

c = Container()
c.register("repo", lambda c: object(), singleton=True)
c.register("service", lambda c: object())
print(c.resolve("repo") is c.resolve("repo"), c.resolve("service") is c.resolve("service"))   # True False
```

</details>

## 5. 🔴 Find the capture

**Task:** the code registers `DbContext` (scoped) and `ReportCache(DbContext)` (singleton). Explain what will go wrong and propose two fixes.

**Expected result:** a description of the problem and two options.

<details><summary>Hint</summary>

Think about how long each object lives and how many requests one `DbContext` will serve.

</details>

<details><summary>Solution</summary>

`ReportCache` lives for the whole application and holds one `DbContext` designed for a single request: it is shared between requests (thread safety, stale data, unreleased resources). Fixes: (1) make `ReportCache` scoped; (2) inject a factory into the singleton (`IServiceScopeFactory` or a context factory) and create a context per operation. Enable `ValidateScopes` so the container finds the error.

</details>
