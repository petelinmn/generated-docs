---
title: "Упражнения: внедрение зависимостей"
lang: ru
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

# Упражнения: внедрение зависимостей

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами на C# или Python; подсказки и решения — под спойлерами. Опирайтесь на примеры из [основ](basics.ru.md).

## 1. 🟢 Внедрить часы

**Задача:** класс `Greeter` вызывает `datetime.now()` внутри. Перепишите так, чтобы время передавалось снаружи, и проверьте поведение с фиксированными часами.

**Ожидаемый результат:** при часах 09:00 — `Good morning`, при 20:00 — `Good evening`.

<details><summary>Подсказка</summary>

Передайте в конструктор функцию или объект, возвращающий текущий час.

</details>

<details><summary>Решение</summary>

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

## 2. 🟢 Корень композиции

**Задача:** есть `Logger`, `Repo(logger)` и `Service(repo, logger)`. Соберите граф в одной функции `main` так, чтобы `Logger` был один и тот же объект.

**Ожидаемый результат:** `service.logger is service.repo.logger` истинно.

<details><summary>Подсказка</summary>

Создайте `Logger` один раз и передайте в оба конструктора.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 Подмена в тесте

**Задача:** `Notifier(sender)` отправляет сообщение через `sender.send(text)`. Напишите заглушку, которая запоминает сообщения, и проверьте, что отправлено ровно одно.

**Ожидаемый результат:** `fake.sent == ["hello"]`.

<details><summary>Подсказка</summary>

Заглушка — класс с методом `send` и списком.

</details>

<details><summary>Решение</summary>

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

## 4. 🟡 Мини-контейнер с временем жизни

**Задача:** добавьте в мини-контейнер из основ метод `resolve`, поддерживающий singleton и transient. Покажите, что singleton создаётся один раз.

**Ожидаемый результат:** два вызова `resolve("repo")` дают один объект, два вызова `resolve("service")` — разные.

<details><summary>Подсказка</summary>

Хранить созданные singleton в словаре.

</details>

<details><summary>Решение</summary>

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

## 5. 🔴 Найти захват

**Задача:** в коде зарегистрированы `DbContext` (scoped) и `ReportCache(DbContext)` (singleton). Объясните, что пойдёт не так, и предложите два исправления.

**Ожидаемый результат:** описание проблемы и два варианта.

<details><summary>Подсказка</summary>

Подумайте, сколько живёт каждый объект и сколько запросов обслужит один `DbContext`.

</details>

<details><summary>Решение</summary>

`ReportCache` живёт всё приложение и держит один `DbContext`, рассчитанный на один запрос: он разделяется между запросами (потокобезопасность, устаревшие данные, неосвобождённые ресурсы). Исправления: (1) сделать `ReportCache` scoped; (2) внедрить в singleton фабрику (`IServiceScopeFactory` или фабрику контекстов) и создавать контекст на каждую операцию. Включите `ValidateScopes`, чтобы ошибку находил контейнер.

</details>
