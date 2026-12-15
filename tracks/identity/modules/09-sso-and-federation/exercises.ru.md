---
title: "Упражнения: sSO и федерация"
lang: ru
track: identity
kind: module
doc: exercises
slug: 09-sso-and-federation
part: 2
tags: [sso, saml, federation, scim, assertion, provisioning, idp-initiated, replay, signature-wrapping]
status: draft
updated: 2026-12-15
---

# Упражнения: sSO и федерация

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Проверки утверждения

Перечислите проверки, которые SP делает над утверждением, и укажите, какую из них нельзя пропускать первой.

<details><summary>Подсказка</summary>

Подпись.

</details>

<details><summary>Решение</summary>

Подпись IdP (до разбора), издатель, `Audience`, окно, повтор, соответствие запросу. Первой — подпись: без неё остальным данным нельзя верить.

</details>

## 2. Окно

Утверждение действует с 12:00:00 до 12:05:00. Какие из моментов 12:01, 12:09 принимаются?

<details><summary>Подсказка</summary>

`NotOnOrAfter` — граница не включена.

</details>

<details><summary>Решение</summary>

12:01 — да (если повтор не обнаружен); 12:09 — нет (`outside validity window`).

</details>

## 3. Увольнение

Сотрудник уволен и отключён в каталоге. Что ещё нужно сделать, чтобы он потерял доступ в приложениях?

<details><summary>Подсказка</summary>

Канал, сессии, токены.

</details>

<details><summary>Решение</summary>

Отправить SCIM PATCH `active=false`, завершить активные сессии, отозвать refresh-токены; учесть срок access-токенов.

</details>

## 4. Выбор протокола

Покупаете корпоративное ПО, поддерживающее только SAML, и пишете собственный SPA. Что выберете для каждого?

<details><summary>Подсказка</summary>

Что поддерживает потребитель?

</details>

<details><summary>Решение</summary>

SAML для корпоративного ПО; OIDC (код + PKCE) для SPA; один IdP обслуживает оба.

</details>
