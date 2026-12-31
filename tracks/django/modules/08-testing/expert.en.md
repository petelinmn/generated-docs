---
title: "08 · Testing: expert"
lang: en
track: django
kind: module
doc: expert
slug: 08-testing
part: 2
tags: [django, testing, pytest, test-data, integration-tests]
versions: "Django 6.1, pytest-django 4.14, factory_boy 3.3; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## How isolation works

`TestCase` opens a transaction per class (for `setUpTestData`) and a savepoint per test. So an `atomic` inside the code becomes a savepoint too, and there is no real `COMMIT`. `TransactionTestCase` clears the tables instead of a rollback and is therefore slower; Django runs such tests after the ordinary ones.

## Speed

| Technique | Why it helps |
|---|---|
| `--parallel` | a process and a database per core |
| `--keepdb` | the database is not created anew |
| `PASSWORD_HASHERS = [MD5PasswordHasher]` in test settings | a real hash is slow on purpose |
| `setUpTestData` instead of `setUp` | data is created once per class |
| `SimpleTestCase` | no transactions |

## Migrations

An ordinary run creates the tables with migrations: an error in them is noticed at once. A forgotten migration is caught by `python manage.py makemigrations --check` in CI. Moving data is checked with `MigrationExecutor`: apply up to the previous one, create data, apply the next.

## Gotchas

- SQLite in tests and PostgreSQL in production are different databases: other types, letter case in `LIKE`, `select_for_update` silently does not lock. Test on the same DBMS.
- `Client` does not check CSRF by default: `Client(enforce_csrf_checks=True)`.
- `DEBUG` in tests is always `False`, whatever the settings say.
- The client passes an exception in a view on to the test; checking the 500 page needs `raise_request_exception=False`.
- The cache is not cleared between tests: `cache.clear()` or `DummyCache`.
- After an `IntegrityError` inside `TestCase` no queries can be made: wrap the expected error in `transaction.atomic()`.
- The first letter of a run may cost seconds: Django learns the computer's name through DNS. The run from the basics spent almost all of its time on this, while pytest-django substitutes a ready name, so similar checks took less than a second.
- The order of tests is not guaranteed; `--shuffle` finds dependent ones.

## Interview questions

<details>
<summary>How does `TestCase` differ from `TransactionTestCase`?</summary>


The former rolls a transaction back, the latter really commits and clears the tables.


</details>

<details>
<summary>Why does `on_commit` not fire in `TestCase`?</summary>


The outer transaction is never committed.


</details>

<details>
<summary>`setUp` or `setUpTestData`?</summary>


The latter creates data once per class, which is faster.


</details>

<details>
<summary>How to check that a letter is sent?</summary>


`mail.outbox`: in tests the mail backend keeps letters in memory.


</details>

<details>
<summary>How to check permissions?</summary>


`force_login` with different users and expecting 403, 404 or a redirect.


</details>

<details>
<summary>How to catch N+1?</summary>


`assertNumQueries` with different numbers of objects.


</details>

<details>
<summary>Factories or JSON fixtures?</summary>


Factories: the data is next to the test and survives a model change.


</details>

<details>
<summary>What to replace and what not?</summary>


External services and time yes; your own database and ORM no.


</details>

<details>
<summary>How to speed the suite up?</summary>


Parallelism, a fast password hash, less database, `--keepdb`.


</details>

<details>
<summary>How to check a data migration?</summary>


Apply the schema up to it, create rows, apply and compare.


</details>

## Code review checklist

- A refusal and permissions are checked and not only success.
- The test fails if the fix is removed.
- No external network or current time.
- The DBMS is the same as in production.
- Data is created next to the test.

## Related materials

- [Django REST framework](../07-rest-framework/overview.en.md)
- [Forms and the admin](../05-forms-and-admin/overview.en.md)
- [Integration tests in ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.en.md)

## Sources

- [Django: TransactionTestCase](https://docs.djangoproject.com/en/6.1/topics/testing/tools/#transactiontestcase)
- [Django: speeding up the tests](https://docs.djangoproject.com/en/6.1/topics/testing/overview/#speeding-up-the-tests)
