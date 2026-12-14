---
title: "Квиз: межсайтовые запросы"
lang: ru
track: application-security
kind: module
doc: quiz
slug: 04-cross-site-requests
part: 1
tags: [security, application-security, csrf, cors, same-origin-policy, cookies, clickjacking]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Квиз: межсайтовые запросы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 У `https://app.example.com` и `https://api.example.com`

- A) один origin и один site
- B) разные origin, один site
- C) один origin, разные site
- D) разные origin и site

<details><summary>Ответ</summary>

**B.** Хосты разные, регистрируемый домен один. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что позволяет CSRF атакующему?

- A) прочитать ответ сервера
- B) выполнить действие от имени пользователя
- C) получить значение cookie
- D) выполнить скрипт на странице жертвы

<details><summary>Ответ</summary>

**B.** Ответ и cookie ему недоступны, скрипт на странице — это уже XSS. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Cookie с `SameSite=Lax` уйдёт с чужого сайта

- A) при отправке формы методом `POST`
- B) при переходе по ссылке
- C) при загрузке картинки
- D) при вызове `fetch`

<details><summary>Ответ</summary>

**B.** Это навигация верхнего уровня безопасным методом. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Какие ответы приведут к preflight? Выбери все

- [ ] A) `POST` с `Content-Type: text/plain`
- [ ] B) `POST` с `Content-Type: application/json`
- [ ] C) `DELETE`
- [ ] D) `GET` без особых заголовков

<details><summary>Ответ</summary>

**B, C.** A и D — простые запросы. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что вернёт приложение .NET 11 без настроек на отправку формы с `Sec-Fetch-Site: same-site`?

<details><summary>Ответ</summary>

**400.** Свой только `same-origin` и `none`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку

```csharp
p.SetIsOriginAllowed(_ => true).AllowCredentials()
```

<details><summary>Ответ</summary>

Любой origin может читать ответы с учётными данными пользователя. Перечисли origin через `WithOrigins`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чужой origin не в списке CORS вызывает `GET /me`. Выполнит ли сервер запрос?

<details><summary>Ответ</summary>

Да: сервер ответит телом без разрешающего заголовка, а браузер не отдаст ответ скрипту. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что запрещает `frame-ancestors 'none'`?

<details><summary>Ответ</summary>

Встраивание страницы во фреймы — защиту от clickjacking. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что требует префикс `__Host-`? Выбери все

- [ ] A) `Secure`
- [ ] B) `Path=/`
- [ ] C) `Domain` равен имени хоста
- [ ] D) без `Domain`

<details><summary>Ответ</summary>

**A, B, D.** → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Защищает ли same-origin policy WebSocket?

<details><summary>Ответ</summary>

Нет, сервер должен сам проверить `Origin`. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что выведет код?

```python
print("https://bank.example.evil.net".startswith("https://bank.example"))
```

<details><summary>Ответ</summary>

```text
True
```

Поэтому origin сравнивают целиком. → [Экспертная теория](expert.ru.md)

</details>
