---
title: "Квиз: Контейнеры в CI"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 08-containers-in-ci
part: 2
tags: [ci,docker,github-actions,buildx,ghcr,service-containers,container-registry]
versions: "GitHub Actions, docker/build-push-action@v7, setup-buildx-action@v4, login-action@v4, metadata-action@v6, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Квиз: Контейнеры в CI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `build-push-action` без `push` и `load`. Что будет с образом?

- A) Сборка упадёт
- B) Только соберётся, никуда не попадёт
- C) Отправится в Docker Hub
- D) Загрузится в локальный Docker

<details><summary>Ответ</summary>

**B.** Оба входа по умолчанию `false`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какое право нужно `GITHUB_TOKEN` для публикации в GHCR?

- A) `deployments: write`
- B) `id-token: write`
- C) `packages: write`
- D) `contents: write`

<details><summary>Ответ</summary>

**C.** `contents: read` — для checkout.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какие теги даст metadata-action для тега `v1.2.3` с шаблонами semver `version` и `major.minor`?

- A) `v1.2.3`, `v1`
- B) Только `1.2.3`
- C) `1`, `1.2`, `1.2.3`
- D) `1.2.3`, `1.2`, `latest`

<details><summary>Ответ</summary>

**D.** Шаблона только `major` нет; `latest` — автоматически для semver.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Job выполняется в `container:`. Как обратиться к сервису `postgres`?

- A) По имени `postgres`
- B) `localhost:5432`
- C) По IP раннера
- D) Через `ports` и `127.0.0.1`

<details><summary>Ответ</summary>

**A.** Метка сервиса — сетевой алиас.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Как не дать тестам стартовать раньше, чем база готова?

- A) `timeout-minutes`
- B) Health check в `options` сервиса
- C) `sleep 30` в первом шаге
- D) `needs: postgres`

<details><summary>Ответ</summary>

**B.** Раннер ждёт статуса healthy.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Чем `mode=max` отличается от `mode=min`?

- A) Сжимает сильнее
- B) Ничем
- C) Кэширует все слои, включая промежуточные стадии
- D) Хранит кэш дольше

<details><summary>Ответ</summary>

**C.** `min` — только слои итогового образа (по умолчанию).
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Шаг перед сборкой сгенерировал файл, но в образе его нет. Причина?

- A) Файл в `.gitignore`
- B) Нет `load: true`
- C) Кэш `type=gha`
- D) Git context по умолчанию игнорирует изменения рабочей папки

<details><summary>Ответ</summary>

**D.** Нужен `context: .`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Можно ли `load: true` для образа под `linux/amd64,linux/arm64`?

- A) Нет, мультиплатформенный образ публикуют в реестр
- B) Да, всегда
- C) Да, только с QEMU
- D) Да, только на arm-раннере

<details><summary>Ответ</summary>

**A.** Классическое хранилище Docker хранит одну платформу.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Почему на PR из форка экспорт кэша может падать с `failed to reserve cache`?

- A) Неверный `scope`
- B) Недоверенные триггеры имеют кэш только для чтения
- C) Кэш переполнен
- D) Нет `packages: write`

<details><summary>Ответ</summary>

**B.** `ignore-error=true` делает экспорт необязательным.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Два образа с `cache-to: type=gha` без `scope` в одном репозитории. Что будет?

- A) Сборка падает
- B) Второй кэш не сохраняется
- C) Перезаписывают кэш друг друга
- D) Кэш делится автоматически

<details><summary>Ответ</summary>

**C.** `scope` по умолчанию — `buildkit`.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Push в `ghcr.io/Acme/Shop` падает. Почему?

- A) Нет `latest`
- B) GHCR не поддерживает организации
- C) Нужен Docker Hub
- D) Имя образа должно быть в нижнем регистре

<details><summary>Ответ</summary>

**D.** metadata-action приводит имя к нижнему регистру.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему service containers не работают на `windows-latest`?

- A) Они поддерживаются только на Linux-раннерах
- B) Нужен `ports`
- C) Нужен health check
- D) Работают, но медленно

<details><summary>Ответ</summary>

**A.** То же для job-контейнеров и Docker actions.
→ [Экспертная теория](expert.ru.md)

</details>
