---
title: "Упражнения: атаки на OAuth и защита"
lang: ru
track: identity
kind: module
doc: exercises
slug: 13-oauth-attacks-and-defences
part: 3
tags: [oauth-attacks, redirect-uri, code-interception, pkce-downgrade, login-csrf, mix-up, token-leakage, rfc-9700, rfc-9207, sender-constrained-tokens]
status: draft
updated: 2026-12-15
---

# Упражнения: атаки на OAuth и защита

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Сравнение адресов

Что вернёт `evil.startswith(registered)` и `evil == registered` для `https://app.example/cb/../../evil`?

<details><summary>Подсказка</summary>

Префикс и равенство.

</details>

<details><summary>Решение</summary>

`True False`: префиксная проверка пропустит адрес, точная — нет.

</details>

## 2. Цепочка атаки

Опишите цепочку из двух недостатков, дающую кражу кода.

<details><summary>Подсказка</summary>

Редирект и сравнение.

</details>

<details><summary>Решение</summary>

Открытый редирект на доверенном домене + префиксное сравнение `redirect_uri`: код уходит на адрес атакующего.

</details>

## 3. Понижение

Что должен сделать сервер, получив запрос без `code_challenge`, если политика требует PKCE?

<details><summary>Подсказка</summary>

Отказ.

</details>

<details><summary>Решение</summary>

Отвергнуть запрос (`PKCE required`); иначе атакующий снимет защиту.

</details>

## 4. Ревью настроек

Составьте список из пяти пунктов для проверки конфигурации клиента в консоли провайдера.

<details><summary>Подсказка</summary>

Адреса, PKCE, потоки, срок, секрет.

</details>

<details><summary>Решение</summary>

Точные `redirect_uri`; обязательный PKCE; отключены implicit и пароль владельца; короткий срок токенов; секрет клиента не в публичном клиенте.

</details>
