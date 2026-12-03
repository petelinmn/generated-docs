---
title: "Квиз: Мультиплатформенность и цепочка поставки"
lang: ru
track: docker
kind: module
doc: quiz
slug: 15-multi-platform-and-supply-chain
part: 3
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-03
---

# Квиз: Мультиплатформенность и цепочка поставки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что выбирает вариант образа под платформу?

- A) Имя контейнера
- B) Индекс манифестов
- C) Файл `.dockerignore`
- D) Тип тома

<details><summary>Ответ</summary>

**B.** Клиент получает подходящий образ.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что показал `uname -m` с `--platform linux/arm64` на amd64-хосте?

- A) Ошибку
- B) `i386`
- C) `aarch64`
- D) `x86_64`

<details><summary>Ответ</summary>

**C.** Процесс шёл под эмуляцией QEMU.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что означает `exec format error`?

- A) Нет места на диске
- B) Занят порт
- C) Ошибка сети
- D) Бинарный файл под другую архитектуру

<details><summary>Ответ</summary>

**D.** Платформы хоста и образа не совпали.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Эмуляция быстрее нативного запуска?

- A) Нет, медленнее
- B) Да
- C) Одинакова
- D) Зависит от имени образа

<details><summary>Ответ</summary>

**A.** Трансляция инструкций стоит времени.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Чем собрать образ сразу для двух платформ?

- A) `docker commit`
- B) `docker buildx build --platform linux/amd64,linux/arm64 --push`
- C) `docker build --two`
- D) `docker run --platform`

<details><summary>Ответ</summary>

**B.** Индекс отправляется в реестр.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что такое записи `unknown/unknown`?

- A) Старые теги
- B) Тома
- C) Аттестации (provenance/SBOM)
- D) Битые образы

<details><summary>Ответ</summary>

**C.** Они хранятся как манифесты индекса.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что описывает SBOM?

- A) Время сборки
- B) Сетевые порты
- C) Права пользователя
- D) Состав образа (компоненты)

<details><summary>Ответ</summary>

**D.** Provenance — это как собрано.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Каким флагом включить SBOM?

- A) `--sbom=true`
- B) `--bom`
- C) `--scan`
- D) `--audit`

<details><summary>Ответ</summary>

**A.** Provenance — `--provenance=mode=max`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Как проверить опубликованный индекс?

- A) `docker diff`
- B) `docker buildx imagetools inspect`
- C) `docker ps`
- D) `docker top`

<details><summary>Ответ</summary>

**B.** Команда показывает платформы и аттестации.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Почему `--load` не подходит для нескольких платформ в классическом хранилище?

- A) Мало места
- B) Нет сети
- C) Оно не хранит индексы
- D) Нет прав

<details><summary>Ответ</summary>

**C.** Нужен `--push` или containerd image store.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Как ускорить сборку под чужую архитектуру?

- A) Больше слоёв
- B) Убрать `FROM`
- C) Отключить кэш
- D) Нативные узлы или кросс-компиляция

<details><summary>Ответ</summary>

**D.** Эмуляция QEMU медленная.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Подпись образа и аттестация — одно и то же?

- A) Нет: аттестация описывает сборку, подпись подтверждает автора
- B) Да
- C) Подписи не существуют
- D) Только в Compose

<details><summary>Ответ</summary>

**A.** Они дополняют друг друга.
→ [Экспертная теория](expert.ru.md)

</details>
