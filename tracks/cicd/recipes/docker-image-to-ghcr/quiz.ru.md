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
updated: 2026-12-07
---

# Квиз: Образ Docker в GHCR

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какое имя образа допустимо?

- A) `github.com/octo/demo`
- B) `ghcr.io/octo/demo`
- C) `ghcr.io/Octo/Demo`
- D) `ghcr.io/demo`

<details><summary>Ответ</summary>

**B.** Только нижний регистр.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Надёжнее всего указывает на образ:

- A) Тег версии
- B) Имя без тега
- C) Дайджест
- D) Тег `latest`

<details><summary>Ответ</summary>

**C.** Он неизменяем.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `push: false` в pull request?

- A) Отключает сборку
- B) Публикует приватно
- C) Ничего не меняет
- D) Проверяет сборку без публикации

<details><summary>Ответ</summary>

**D.** Непроверенный код не попадает в registry.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Какие теги даёт `v1.3.0-rc.1`?

- A) Полную версию и `sha-…`
- B) `latest` и `1.3`
- C) Только `latest`
- D) Никаких

<details><summary>Ответ</summary>

**A.** Предрелиз не считается стабильным.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Зачем метка `image.source`?

- A) Задать платформу
- B) Связать пакет с репозиторием
- C) Ускорить сборку
- D) Подписать образ

<details><summary>Ответ</summary>

**B.** GHCR читает метку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `mode=max` кэша?

- A) Собирает все платформы
- B) Отключает кэш
- C) Сохраняет слои всех стадий
- D) Сжимает сильнее

<details><summary>Ответ</summary>

**C.** `min` сохраняет только итоговые.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что нужно для аттестации?

- A) `contents: write`
- B) Личный ключ GPG
- C) Ничего
- D) `id-token: write` и `attestations: write`

<details><summary>Ответ</summary>

**D.** Подпись основана на OIDC.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `ARG TOKEN` и `--build-arg`:

- A) Значение видно в `docker history`
- B) Значение шифруется
- C) Удаляется после сборки
- D) Доступно только в CI

<details><summary>Ответ</summary>

**A.** История образа хранит аргументы.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Изменили `app.py`. Что пересоберётся?

- A) Ничего
- B) `COPY` и всё после
- C) Все слои
- D) Только `FROM`

<details><summary>Ответ</summary>

**B.** Кэш инвалидируется с изменённого слоя.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как доставить в production проверенный образ?

- A) Взять `latest`
- B) Скопировать Dockerfile
- C) Назначить тег его дайджесту
- D) Пересобрать из того же коммита

<details><summary>Ответ</summary>

**C.** Пересборка может дать другое содержимое.
→ [Экспертная теория](expert.ru.md)

</details>
