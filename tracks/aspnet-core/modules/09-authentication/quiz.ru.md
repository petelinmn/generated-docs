---
title: "Квиз: аутентификации"
lang: ru
track: aspnet-core
kind: module
doc: quiz
slug: 09-authentication
part: 2
tags: [aspnet-core, authentication, cookie, jwt, claims]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: аутентификации

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что создаёт успешная аутентификация?

<details><summary>Ответ</summary>

`ClaimsPrincipal` в `HttpContext.User`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Может ли клиент изменить claims в cookie ASP.NET Core?

<details><summary>Ответ</summary>

Нет: содержимое зашифровано и защищено от изменения. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что не так с `new ClaimsIdentity(claims)`?

<details><summary>Ответ</summary>

Нет типа аутентификации, `IsAuthenticated` равно `false`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что вернёт API на токен для другого `audience`?

<details><summary>Ответ</summary>

`401`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что вернуть из `HandleAuthenticateAsync`, если ключа в запросе нет?

- A) `Success`
- B) `NoResult`
- C) исключение

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку

```csharp
new TokenValidationParameters { ValidateIssuer = false, ValidateAudience = false, ValidateLifetime = false };
```

<details><summary>Ответ</summary>

Принимается любой и вечный токен с подходящей подписью, в том числе выданный для другого сервиса. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Где держать секрет подписи?

<details><summary>Ответ</summary>

В хранилище секретов или переменных окружения, не в репозитории. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Можно ли положить пароль в JWT?

<details><summary>Ответ</summary>

Нет: содержимое читается. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Какой тип claim получает `sub` по умолчанию?

<details><summary>Ответ</summary>

`ClaimTypes.NameIdentifier`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Токен истёк минуту назад. Что будет по умолчанию?

<details><summary>Ответ</summary>

Будет принят из-за `ClockSkew`. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Чем Challenge отличается от Forbid?

<details><summary>Ответ</summary>

Challenge для анонимного, Forbid для опознанного без прав. → [Экспертная теория](expert.ru.md)

</details>
