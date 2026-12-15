---
title: "Упражнения: тестирование"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 14-testing
part: 3
tags: [ef-core, testing, sqlite-in-memory, inmemory-provider, testcontainers, test-isolation, timeprovider]
status: draft
updated: 2026-12-15
---

# Упражнения: тестирование

🌐 **Русский** · [English](exercises.en.md)

Решения — в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`.

## 1. Ограничение на двух провайдерах

Напишите функцию: падает ли сохранение дубля `Email` на выбранном провайдере (InMemory или SQLite).

<details><summary>Подсказка</summary>

Ловите `DbUpdateException`.

</details>

<details><summary>Решение</summary>

```csharp
try { context.SaveChanges(); return false; }
catch (DbUpdateException) { return true; }
```

InMemory: `false`, SQLite: `true`.

</details>

## 2. Повторная регистрация

Проверьте, что `Register` с тем же адресом возвращает `false` и в базе остаётся одна строка.

<details><summary>Подсказка</summary>

Один контекст, два вызова, затем `Count()`.

</details>

<details><summary>Решение</summary>

```csharp
var s = new BlogService(context, TimeProvider.System);
(s.Register("a@x"), s.Register("a@x"), context.Users.Count());
```

Результат: `(true, false, 1)`.

</details>

## 3. Фиксированное время

Проверьте, что дата публикации равна времени `FixedClock`.

<details><summary>Подсказка</summary>

Передайте `new FixedClock(now)` в `BlogService`.

</details>

<details><summary>Решение</summary>

```csharp
var service = new BlogService(context, new FixedClock(now));
service.Register("a@x");
service.Publish("a@x", "t").CreatedAt;
```

Результат: равно `now`.

</details>

## 4. Охранный тест N+1

Посчитайте команды для медленной и быстрой версии подсчёта постов у трёх пользователей.

<details><summary>Подсказка</summary>

`db.Create(_ => n++)` и счётчик.

</details>

<details><summary>Решение</summary>

```csharp
int n = 0;
using var c = db.Create(_ => n++);
new BlogService(c, TimeProvider.System).PostCountsSlow();
```

Результат: `(4, 1)`.

</details>
