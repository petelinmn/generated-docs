---
title: "Квиз: Образ Docker в GHCR"
lang: ru
track: cicd
kind: recipe
doc: quiz
slug: docker-image-to-ghcr
part: 2
tags: [cicd, docker, ghcr, container-registry, supply-chain, buildkit]
versions: "Docker 29.6.1 (BuildKit 0.31), docker/metadata-action 6, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Квиз: Образ Docker в GHCR

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что нужно для входа в GHCR из workflow?

- A) Ничего
- B) `GITHUB_TOKEN`
- C) Пароль от аккаунта
- D) SSH-ключ

<details><summary>Ответ</summary>

**B.** Токен выдаётся на запуск.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какое имя образа допустимо?

- A) `ghcr.io/demo`
- B) `github.com/octo/demo`
- C) `ghcr.io/octo/demo`
- D) `ghcr.io/Octo/Demo`

<details><summary>Ответ</summary>

**C.** Только нижний регистр.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Надёжнее всего указывает на образ:

- A) Тег `latest`
- B) Тег версии
- C) Имя без тега
- D) Дайджест

<details><summary>Ответ</summary>

**D.** Он неизменяем.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `push: false` в pull request?

- A) Проверяет сборку без публикации
- B) Отключает сборку
- C) Публикует приватно
- D) Ничего не меняет

<details><summary>Ответ</summary>

**A.** Непроверенный код не попадает в registry.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какие теги даёт `v1.3.0-rc.1`?

- A) Никаких
- B) Полную версию и `sha-…`
- C) `latest` и `1.3`
- D) Только `latest`

<details><summary>Ответ</summary>

**B.** Предрелиз не считается стабильным.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Зачем метка `image.source`?

- A) Подписать образ
- B) Задать платформу
- C) Связать пакет с репозиторием
- D) Ускорить сборку

<details><summary>Ответ</summary>

**C.** GHCR читает метку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает `mode=max` кэша?

- A) Сжимает сильнее
- B) Собирает все платформы
- C) Отключает кэш
- D) Сохраняет слои всех стадий

<details><summary>Ответ</summary>

**D.** `min` сохраняет только итоговые.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что нужно для аттестации?

- A) `id-token: write` и `attestations: write`
- B) `contents: write`
- C) Личный ключ GPG
- D) Ничего

<details><summary>Ответ</summary>

**A.** Подпись основана на OIDC.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `ARG TOKEN` и `--build-arg`:

- A) Доступно только в CI
- B) Значение видно в `docker history`
- C) Значение шифруется
- D) Удаляется после сборки

<details><summary>Ответ</summary>

**B.** История образа хранит аргументы.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Изменили `app.py`. Что пересоберётся?

- A) Только `FROM`
- B) Ничего
- C) `COPY` и всё после
- D) Все слои

<details><summary>Ответ</summary>

**C.** Кэш инвалидируется с изменённого слоя.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Как доставить в production проверенный образ?

- A) Пересобрать из того же коммита
- B) Взять `latest`
- C) Скопировать Dockerfile
- D) Назначить тег его дайджесту

<details><summary>Ответ</summary>

**D.** Пересборка может дать другое содержимое.
→ [Экспертная теория](expert.ru.md)

</details>
