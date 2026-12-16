---
title: "Exercises: integration tests"
lang: en
track: testing
kind: module
doc: exercises
slug: 06-integration-tests
part: 2
tags: [integration-testing, testcontainers, webapplicationfactory, test-database]
status: draft
updated: 2026-12-16
---

# Exercises: integration tests

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Deletion

Add `delete` to the repository and check that the user is gone.

<details><summary>Hint</summary>

`find` returns `None`.

</details>

<details><summary>Solution</summary>

```python
def delete(self, email: str) -> None:
    with self.db:
        self.db.execute("delete from users where email = ?", (email,))


def test_deleted_user_is_gone(users):
    users.add("a@example.com")
    users.delete("a@example.com")
    assert users.find("a@example.com") is None
```

</details>

## 2. API isolation

The API tests depend on the shared `USERS`. Reset it with a fixture.

<details><summary>Hint</summary>

`autouse=True`.

</details>

<details><summary>Solution</summary>

```python
@pytest.fixture(autouse=True)
def clean():
    USERS.clear()
```

</details>

## 3. Email case

Make the email unique regardless of case in PostgreSQL and check it with a test.

<details><summary>Hint</summary>

A unique index on `lower(email)`.

</details>

<details><summary>Solution</summary>

```sql
create unique index users_email_ci on users (lower(email));
```

</details>
