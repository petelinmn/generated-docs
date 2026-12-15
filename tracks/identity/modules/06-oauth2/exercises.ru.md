---
title: "Упражнения: oAuth 2.0"
lang: ru
track: identity
kind: module
doc: exercises
slug: 06-oauth2
part: 2
tags: [oauth2, authorization-code, pkce, client-credentials, scopes, redirect-uri, state, refresh-token, rfc-9700]
status: draft
updated: 2026-12-15
---

# Упражнения: oAuth 2.0

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Вектор PKCE

Вычислите `code_challenge` для verifier из RFC 7636 и сверьте с ожидаемым.

<details><summary>Подсказка</summary>

SHA-256, затем Base64url без `=`.

</details>

<details><summary>Решение</summary>

См. пример в обзоре и базовой теории: результат `E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM`.

</details>

## 2. Выбор потока

Выберите поток: (а) SPA с входом пользователя, (б) демон-сервис, вызывающий внутренний API, (в) телевизор с приложением.

<details><summary>Подсказка</summary>

Есть ли пользователь и браузер?

</details>

<details><summary>Решение</summary>

(а) код авторизации + PKCE; (б) client credentials; (в) device authorization grant (RFC 8628).

</details>

## 3. Валидатор `redirect_uri`

Что неверно в проверке `uri.startswith(registered)`? Приведите пример атаки и исправление.

<details><summary>Подсказка</summary>

Подумайте о `https://app.example/cb/evil` и домене-двойнике.

</details>

<details><summary>Решение</summary>

Префикс пропускает `https://app.example/cb/evil` и `https://app.example/cbx`; код уйдёт на адрес атакующего. Исправление: `uri in registered_set` (точное совпадение), как в модели.

</details>

## 4. Повторное использование кода

Почему сервер должен удалять код при первой попытке обмена, даже неудачной?

<details><summary>Подсказка</summary>

Подумайте о переборе верификатора.

</details>

<details><summary>Решение</summary>

Иначе вор может перебирать `code_verifier` на одном коде. В модели `codes.pop` удаляет запись сразу: следующая попытка — `invalid_grant`.

</details>
