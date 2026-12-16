---
title: "Интеграционные тесты: экспертная теория"
lang: ru
track: testing
kind: module
doc: expert
slug: 06-integration-tests
part: 2
tags: [integration-testing, testcontainers, webapplicationfactory, test-database]
versions: "Python 3.15, pytest 9, FastAPI 0.168, testcontainers 4.15, PostgreSQL 17, xUnit v3, .NET 11"
status: draft
updated: 2026-12-16
---

# Интеграционные тесты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Как работает тестовый клиент

`TestClient` FastAPI вызывает ASGI-приложение напрямую, `TestServer` передаёт запрос в конвейер ASP.NET Core без сокетов. Поэтому не проверяются TLS, прокси, ограничения сервера и реальная сеть.

## Почему не заменять СУБД другой

In-memory провайдер EF Core — не реляционная база: нет ограничений и транзакций, и Microsoft не рекомендует использовать его для тестов. SQLite ближе, но диалект, типы, блокировки и сортировка отличаются. Надёжнее всего та же СУБД той же версии, что и в production.

## Testcontainers

Библиотека через API Docker запускает контейнер, ждёт готовности, отдаёт адрес с случайным портом и удаляет контейнер. Отдельный служебный контейнер (Ryuk) убирает остатки, если процесс тестов убит.

## Справочник

| Задача | Python | .NET |
|---|---|---|
| API в процессе | `TestClient`, `httpx.ASGITransport` | `TestServer`, `WebApplicationFactory` |
| замена зависимости | `app.dependency_overrides` | `ConfigureTestServices` |
| контейнеры | `testcontainers` | `Testcontainers` |
| внешние HTTP | `respx`, `responses` | WireMock.Net |
| очистка БД | откат, `truncate` | Respawn |
| общий контейнер | fixture `session` | `IClassFixture` / assembly fixture |

## Подвохи

### Подвох 1. Ожидание готовности

Порт открыт раньше, чем база принимает запросы. Используйте стратегии ожидания Testcontainers, а не `sleep`.

### Подвох 2. Общая база разработчика

Тесты зависят от чужих данных и портят их. Только одноразовое окружение.

### Подвох 3. Откат скрывает ошибки commit

Отложенные ограничения и триггеры при commit не проверятся, если теста заканчивается rollback.

## Чек-лист code review

- [ ] Та же СУБД и версия, что в production
- [ ] Каждый тест сам создаёт свои данные
- [ ] Нет фиксированных портов и `sleep`
- [ ] Контейнеры переиспользуются на уровне набора
- [ ] Проверяются коды ответов и тело
- [ ] Внешние сервисы подменены на границе

## Вопросы с собеседований

**1. Чем интеграционный тест отличается от юнит-теста?**

<details><summary>Ответ</summary>

Участвуют настоящие внешние компоненты или конвейер фреймворка.

</details>

**2. Что такое `WebApplicationFactory`?**

<details><summary>Ответ</summary>

Фабрика, запускающая приложение в памяти для тестов.

</details>

**3. Зачем Testcontainers?**

<details><summary>Ответ</summary>

Настоящие зависимости в одноразовых контейнерах.

</details>

**4. Почему не in-memory провайдер EF?**

<details><summary>Ответ</summary>

Он не ведёт себя как реляционная база.

</details>

**5. Подвох: проверяет ли `TestServer` настройки Kestrel?**

<details><summary>Ответ</summary>

Нет, Kestrel не участвует.

</details>

**6. Как изолировать тесты с базой?**

<details><summary>Ответ</summary>

Откат, очистка, отдельная схема.

</details>

**7. Как подменить платёжный сервис?**

<details><summary>Ответ</summary>

Заменой в DI или заглушкой HTTP.

</details>

**8. Где их запускать?**

<details><summary>Ответ</summary>

Локально и в CI с Docker.

</details>

**9. Как ускорить?**

<details><summary>Ответ</summary>

Один контейнер на набор, параллельные схемы.

</details>

**10. Что не покрывают эти тесты?**

<details><summary>Ответ</summary>

Сеть, TLS, настройки окружения — это E2E и проверки после деплоя.

</details>

## Шпаргалка

```text
in process: TestClient / WebApplicationFactory
real database: Testcontainers, same engine and version
isolation: rollback | truncate | schema per test
never: shared dev database, sleep instead of readiness
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [FastAPI: Testing](https://fastapi.tiangolo.com/tutorial/testing/)
- [Testcontainers for Python](https://testcontainers-python.readthedocs.io/en/latest/)
- [ASP.NET Core: Integration tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)
- [EF Core: Choosing a testing strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy)
