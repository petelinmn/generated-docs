---
title: "Упражнения: провайдеры идентификации"
lang: ru
track: identity
kind: module
doc: exercises
slug: 08-identity-providers
part: 2
tags: [identity-provider, idp, keycloak, entra-id, auth0, realm, tenant, discovery, issuer, mix-up]
status: draft
updated: 2026-12-15
---

# Упражнения: провайдеры идентификации

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Адрес обнаружения

Постройте адрес документа обнаружения для `https://id.example/realms/learn/`.

<details><summary>Подсказка</summary>

Уберите хвостовую `/`.

</details>

<details><summary>Решение</summary>

`https://id.example/realms/learn/.well-known/openid-configuration` (функция `discovery_url`).

</details>

## 2. Mix-up

Приложение работает с двумя провайдерами. Какие данные хранить отдельно для каждого?

<details><summary>Подсказка</summary>

Издатель, ключи, клиент.

</details>

<details><summary>Решение</summary>

`issuer`, `jwks_uri`/ключи, `client_id` и секрет; `iss` токена сверяется с издателем, у которого он был запрошен.

</details>

## 3. Выбор

Команда небольшая, компания в Microsoft 365, нужен вход сотрудников. Что выберете и почему?

<details><summary>Подсказка</summary>

Эксплуатация и интеграции.

</details>

<details><summary>Решение</summary>

Entra ID: уже есть каталог, не нужно эксплуатировать сервер; при необходимости других пользователей — отдельный провайдер для клиентов.

</details>

## 4. Безопасность запуска

Что нужно изменить в команде `docker run ... start-dev`, прежде чем она окажется в production?

<details><summary>Подсказка</summary>

Режим, пароль, порт.

</details>

<details><summary>Решение</summary>

Не использовать `start-dev`, задать надёжный секрет через защищённое хранилище, включить HTTPS и не публиковать порт в открытую сеть.

</details>
