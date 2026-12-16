---
title: "E2E и UI-тесты: экспертная теория"
lang: ru
track: testing
kind: module
doc: expert
slug: 12-e2e-and-ui-tests
part: 3
tags: [e2e-testing, playwright, ui-testing, selectors, page-object]
versions: "Playwright 1.66, Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# E2E и UI-тесты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Авто-ожидание

Перед действием Playwright проверяет, что элемент виден, стабилен (не анимируется), получает события и доступен; `click` ждёт этих условий. Контексты изолированы на уровне браузера и создаются быстро, поэтому тесты можно параллелить.

## Что собирать при падении

**Trace viewer** сохраняет снимки DOM, сеть и консоль по шагам: `--tracing retain-on-failure` в `pytest-playwright`. Это заменяет попытки повторить падение локально.

## Сколько E2E

Немного: вход, покупка, главный сценарий. Остальное проверяют ниже по пирамиде. Для сервисов без UI E2E — это сценарии через публичный API.

## Справочник

| Действие | Playwright (Python) |
|---|---|
| перейти | `page.goto` |
| ввести | `locator.fill` |
| нажать | `locator.click` |
| проверить | `expect(locator).to_have_text / to_be_visible` |
| сеть | `page.route`, `page.wait_for_response` |
| авторизация | `context.storage_state` |
| отладка | `PWDEBUG=1`, `page.pause()`, codegen |
| .NET | пакет `Microsoft.Playwright` |

## Подвохи

### Подвох 1. `sleep` между шагами

Медленно и всё равно нестабильно; нужны `expect` и ожидание событий.

### Подвох 2. Локатор находит два элемента

Действие упадёт из-за strict mode; уточните локатор.

### Подвох 3. Тесты зависят друг от друга

«Сначала зарегистрируй, потом войди» ломается при параллельном запуске.

## Чек-лист code review

- [ ] Только ключевые сценарии
- [ ] Локаторы по роли, подписи или test id
- [ ] Ожидания через `expect`, без `sleep`
- [ ] Чистый контекст и свои данные
- [ ] Trace или скриншот при падении
- [ ] Внешние зависимости управляемы

## Вопросы с собеседований

**1. Что такое E2E-тест?**

<details><summary>Ответ</summary>

Проверка сценария через всю систему.

</details>

**2. Почему их мало?**

<details><summary>Ответ</summary>

Медленные, дорогие в поддержке и нестабильные.

</details>

**3. Что делает авто-ожидание?**

<details><summary>Ответ</summary>

Ждёт, пока элемент готов к действию.

</details>

**4. Какие локаторы предпочтительны?**

<details><summary>Ответ</summary>

Роль, подпись, test id.

</details>

**5. Подвох: `is_visible()` ждёт?**

<details><summary>Ответ</summary>

Нет, возвращает текущее состояние.

</details>

**6. Что такое Page Object?**

<details><summary>Ответ</summary>

Класс с действиями и локаторами страницы.

</details>

**7. Как ускорить вход?**

<details><summary>Ответ</summary>

Сохранить `storage_state` после API-логина.

</details>

**8. Как разбирать падения в CI?**

<details><summary>Ответ</summary>

Trace viewer, скриншоты, видео.

</details>

**9. Чем E2E отличается от интеграционного?**

<details><summary>Ответ</summary>

Проходит через UI и всю развёрнутую систему.

</details>

**10. Нужен ли headless?**

<details><summary>Ответ</summary>

В CI — да; локально с окном удобнее отладка.

</details>

## Шпаргалка

```text
locators: get_by_role > get_by_label > get_by_test_id > css
expect(...) retries; assert on a value does not
new context per test, login via API + storage_state
--tracing retain-on-failure
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Playwright for Python: Writing tests](https://playwright.dev/python/docs/writing-tests)
- [Playwright: Locators](https://playwright.dev/python/docs/locators)
- [Playwright: Auto-waiting](https://playwright.dev/python/docs/actionability)
- [Playwright: Trace viewer](https://playwright.dev/python/docs/trace-viewer)
