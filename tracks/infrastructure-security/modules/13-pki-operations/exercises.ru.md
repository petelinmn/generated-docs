---
title: "Упражнения: операции PKI"
lang: ru
track: infrastructure-security
kind: module
doc: exercises
slug: 13-pki-operations
part: 3
tags: [pki, certificate-authority, mtls, certificate-rotation, openssl, cert-manager, san, certificate-expiry, x509]
status: draft
updated: 2026-12-15
---

# Упражнения: операции PKI

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Проверка

Выпустите сертификат с SAN `a.internal` и проверьте с `b.internal`.

<details><summary>Подсказка</summary>

`-verify_hostname`.

</details>

<details><summary>Решение</summary>

`hostname mismatch`.

</details>

## 2. Срок

Проверьте, действует ли сертификат ещё 10 и 40 дней, командой `-checkend`.

<details><summary>Подсказка</summary>

Секунды.

</details>

<details><summary>Решение</summary>

`-checkend $((10*86400))` — 0 (действует), `-checkend $((40*86400))` — ненулевой код.

</details>

## 3. mTLS

Что изменится, если выдать клиентский сертификат от другого CA?

<details><summary>Подсказка</summary>

Сервер знает только свой `-CAfile`.

</details>

<details><summary>Решение</summary>

Сервер отвергнет клиента: цепочка не ведёт к доверенному корню.

</details>

## 4. План

Опишите план действий при подозрении на утечку ключа промежуточного CA.

<details><summary>Подсказка</summary>

Отзыв и замена.

</details>

<details><summary>Решение</summary>

Отозвать промежуточный; выпустить новый; перевыпустить затронутые листья; обновить доверие и мониторинг; разбор.

</details>
