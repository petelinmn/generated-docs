---
title: "Квиз: вход с Identity"
lang: ru
track: blazor
kind: recipe
doc: quiz
slug: identity-auth
part: 2
tags: [blazor, aspnet-identity, authentication, authorization, roles, cookie]
versions: ".NET 11, Microsoft.AspNetCore.Identity.EntityFrameworkCore 11.0.1"
status: draft
updated: 2026-12-14
---

# Квиз: вход с Identity

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Что отвечает за проверку пароля при входе? A. `UserManager.CreateAsync` B. `SignInManager.PasswordSignInAsync` C. `AuthorizeView`

<details><summary>Ответ</summary>

B. → [Продвинутая теория](advanced.ru.md)

</details>

## 2. 🟢 Что увидит гость на странице с `[Authorize]`?

<details><summary>Ответ</summary>

Переход на страницу входа с `ReturnUrl`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что увидит пользователь без нужной роли?

<details><summary>Ответ</summary>

Переход на `AccessDeniedPath`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Почему нельзя войти из интерактивного компонента?

<details><summary>Ответ</summary>

Нет HTTP-ответа, в который записать cookie. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какую длину пароля Identity требует по умолчанию?

<details><summary>Ответ</summary>

6 символов; в рецепте 10. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что вернёт `Safe("//evil.example")`?

<details><summary>Ответ</summary>

`/`: два слеша означают другой сайт. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что верно? (несколько) A. Открытый circuit сам узнаёт о смене роли. B. Нужна периодическая проверка метки. C. По умолчанию cookie проверяет метку раз в 30 минут.

<details><summary>Ответ</summary>

B и C. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Меняет ли `AddToRoleAsync` метку безопасности?

<details><summary>Ответ</summary>

Нет. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что случится без общих ключей Data Protection на двух экземплярах?

<details><summary>Ответ</summary>

Cookie одного экземпляра не прочитает другой. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Отзывает ли выход копию cookie?

<details><summary>Ответ</summary>

Нет; нужна смена метки. → [Экспертная теория](expert.ru.md)

</details>
