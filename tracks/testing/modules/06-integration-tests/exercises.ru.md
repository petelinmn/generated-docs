---
title: "Упражнения: интеграционные тесты"
lang: ru
track: testing
kind: module
doc: exercises
slug: 06-integration-tests
part: 2
tags: [integration-testing, testcontainers, webapplicationfactory, test-database]
status: draft
updated: 2026-12-16
---

# Упражнения: интеграционные тесты

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Удаление

Добавьте `delete` в репозиторий и проверьте, что пользователь исчез.

<details><summary>Подсказка</summary>

`find` вернёт `None`.

</details>

<details><summary>Решение</summary>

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

## 2. Изоляция API

Тесты API зависят от общего `USERS`. Сбросьте его фикстурой.

<details><summary>Подсказка</summary>

`autouse=True`.

</details>

<details><summary>Решение</summary>

```python
@pytest.fixture(autouse=True)
def clean():
    USERS.clear()
```

</details>

## 3. Регистр email

Сделайте email уникальным без учёта регистра в PostgreSQL и проверьте тестом.

<details><summary>Подсказка</summary>

Уникальный индекс по `lower(email)`.

</details>

<details><summary>Решение</summary>

```sql
create unique index users_email_ci on users (lower(email));
```

</details>
