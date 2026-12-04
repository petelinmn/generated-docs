---
title: "Квиз: Цепочка поставок"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 15-supply-chain
part: 3
tags: [ci,supply-chain,slsa,sbom,provenance,attestation,sigstore,cosign]
versions: "GitHub Actions, actions/attest@v4, cosign 3.1, Syft (anchore/sbom-action@v0), Docker BuildKit 0.31, SLSA 1.x"
status: draft
updated: 2026-12-04
---

# Квиз: Цепочка поставок

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Атакующий подменил файл релиза и `SHA256SUMS`. Что покажет `sha256sum -c`?

- A) Предупреждение о подписи
- B) `OK`: сумма из того же источника не защищает от подмены
- C) `FAILED`
- D) Ошибку формата

<details><summary>Ответ</summary>

**B.** Нужна подпись или attestation.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чем SBOM отличается от provenance?

- A) SBOM — подпись, provenance — список пакетов
- B) Provenance нужен только для npm
- C) SBOM — из чего состоит артефакт; provenance — как и где собран
- D) Это одно и то же

<details><summary>Ответ</summary>

**C.** В provenance — базовый образ с дайджестом и сборщик.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что такое purl `pkg:pypi/pip@25.0.1`?

- A) URL для скачивания
- B) Подпись пакета
- C) Путь в образе
- D) Идентификатор пакета pip версии 25.0.1 из PyPI

<details><summary>Ответ</summary>

**D.** По purl сканеры сопоставляют SBOM с базами уязвимостей.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой уровень SLSA Build требует только наличия provenance?

- A) L1
- B) L0
- C) L2
- D) L3

<details><summary>Ответ</summary>

**A.** L2 — подписанное платформой, L3 — укреплённая платформа.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Почему `price.py` нет в SBOM образа?

- A) Нужен `mode=max`
- B) SBOM перечисляет пакеты менеджеров, а не отдельные файлы
- C) Ошибка сканера
- D) Файл слишком мал

<details><summary>Ответ</summary>

**B.** 47 пакетов: apk и pip.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Какие права нужны `actions/attest` для файла?

- A) `packages: write`
- B) Никаких
- C) `id-token: write`, `attestations: write`, `contents: read`
- D) `contents: write`

<details><summary>Ответ</summary>

**C.** Для образа ещё `packages: write`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что хранит keyless-подпись cosign вместо ключа?

- A) Секрет `COSIGN_KEY`
- B) Ничего
- C) Хэш образа в теге
- D) Короткоживущий сертификат Fulcio на личность workflow и запись в Rekor

<details><summary>Ответ</summary>

**D.** Ключ одноразовый и выбрасывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как проверить attestation образа в GHCR?

- A) `gh attestation verify oci://ghcr.io/acme/shop:1.5.0 -R acme/shop`
- B) `docker pull --verify`
- C) `sha256sum` образа
- D) `gh release view`

<details><summary>Ответ</summary>

**A.** Префикс `oci://` для образов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что рекомендуют вместо `actions/attest-build-provenance` в новых workflow?

- A) Ничего: он не изменился
- B) `actions/attest`
- C) cosign
- D) `anchore/sbom-action`

<details><summary>Ответ</summary>

**B.** С v4 это обёртка над `actions/attest`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Где создаются attestations для частного репозитория без Enterprise Cloud?

- A) В GHES
- B) В артефактах workflow
- C) Нигде: функция для частных репозиториев требует Enterprise Cloud
- D) В публичном Rekor

<details><summary>Ответ</summary>

**C.** Публичные — на всех тарифах.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Почему образ подписывают по `@sha256:…`, а не по тегу?

- A) cosign не принимает теги
- B) Так быстрее
- C) Тег длиннее
- D) Тег можно переставить на другой образ

<details><summary>Ответ</summary>

**D.** Дайджест — хэш содержимого.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему опасен `--build-arg TOKEN=…` при `provenance: mode=max`?

- A) Значения build-args попадают в provenance образа
- B) Сборка падает
- C) Токен попадает в SBOM
- D) Не опасен

<details><summary>Ответ</summary>

**A.** Секреты — через secret mounts.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 `cosign verify --certificate-identity-regexp '.*' --certificate-oidc-issuer https://token.actions.githubusercontent.com`. В чём проблема?

- A) Нужен ключ
- B) Пройдёт подпись любого workflow GitHub
- C) Неверный издатель
- D) Нет проблемы

<details><summary>Ответ</summary>

**B.** Проверяют конкретный репозиторий, workflow и ветку.
→ [Экспертная теория](expert.ru.md)

</details>
