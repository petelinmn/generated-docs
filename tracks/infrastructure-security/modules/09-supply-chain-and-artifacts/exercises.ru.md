---
title: "Упражнения: цепочка поставок и артефакты"
lang: ru
track: infrastructure-security
kind: module
doc: exercises
slug: 09-supply-chain-and-artifacts
part: 2
tags: [supply-chain-security, sbom, cyclonedx, cosign, slsa, provenance, digest-pinning, dependency-confusion, artifact-signing, ed25519]
status: draft
updated: 2026-12-15
---

# Упражнения: цепочка поставок и артефакты

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Digest

Вычислите digest двух версий артефакта и убедитесь в различии.

<details><summary>Подсказка</summary>

`hashlib.sha256`.

</details>

<details><summary>Решение</summary>

`sha256(b'v1')` и `sha256(b'v1 ')` дают разные значения.

</details>

## 2. Подпись

Подпишите digest и проверьте подпись чужим ключом.

<details><summary>Подсказка</summary>

`Ed25519PrivateKey`.

</details>

<details><summary>Решение</summary>

`InvalidSignature`.

</details>

## 3. Provenance

Добавьте в проверку условие: коммит должен быть на защищённой ветке или теге.

<details><summary>Подсказка</summary>

Поле `source`.

</details>

<details><summary>Решение</summary>

Проверять, что `source` заканчивается на `@refs/tags/…` или `@refs/heads/main`; иначе `unprotected ref`.

</details>

## 4. Зависимости

Опишите, как защитить сборку от подмены зависимости в Python.

<details><summary>Подсказка</summary>

Реестр и хэши.

</details>

<details><summary>Решение</summary>

Один доверенный индекс (прокси) для всех пакетов, `--require-hashes` с lock-файлом, внутренние имена зарезервированы во внешнем реестре.

</details>
