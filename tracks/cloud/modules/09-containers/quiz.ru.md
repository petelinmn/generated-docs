---
title: "Квиз: 09 · Контейнеры в Azure"
lang: ru
track: cloud
kind: module
doc: quiz
slug: 09-containers
part: 2
tags: [containers, container-registry, container-apps, aks, health-checks]
versions: "Azure Container Registry; Azure Container Apps; AKS; Docker; .NET 11"
status: draft
updated: 2026-12-07
---

# Квиз: 09 · Контейнеры в Azure

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой SKU реестра поддерживает geo-репликацию?

- A) Любой
- B) Premium
- C) Basic
- D) Standard

<details><summary>Ответ</summary>

**B.** Только Premium.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Дважды отправили разные образы с тегом `v1`. `v1` указывает:

- A) На оба
- B) Ни на что
- C) На последний
- D) На первый

<details><summary>Ответ</summary>

**C.** Тег переназначается.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Контейнеры с масштабированием до нуля без Kubernetes:

- A) AKS
- B) Container Instances
- C) Виртуальные машины
- D) Container Apps

<details><summary>Ответ</summary>

**D.** Serverless-платформа.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Изменили только распределение трафика. Новая ревизия:

- A) Не создаётся
- B) Создаётся
- C) Заменяет все
- D) Удаляет старые

<details><summary>Ответ</summary>

**A.** Это изменение конфигурации.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Приложение прогревается 30 секунд. Как не получать трафик раньше?

- A) Другой тег
- B) Readiness probe
- C) Liveness probe
- D) Увеличить реплики

<details><summary>Ответ</summary>

**B.** Трафик идёт только готовым.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Частая неудача liveness приводит к:

- A) Только записи в лог
- B) Остановке кластера
- C) Перезапуску контейнера
- D) Удалению образа

<details><summary>Ответ</summary>

**C.** Так платформа «лечит» зависший процесс.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Канареечная выкладка в Container Apps требует режима:

- A) Single
- B) Off
- C) Static
- D) Multiple

<details><summary>Ответ</summary>

**D.** Нужны две активные ревизии.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что обязательно на поде для workload identity?

- A) Метка `azure.workload.identity/use`
- B) Пароль в Secret
- C) Привилегированный режим
- D) Публичный IP

<details><summary>Ответ</summary>

**A.** Webhook меняет только помеченные поды.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 За что вы платите в AKS как минимум?

- A) Ни за что на Free
- B) За узлы-машины
- C) Только за поды
- D) Только за запросы API

<details><summary>Ответ</summary>

**B.** Узлы — обычные машины.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Кто отвечает за обновление версии Kubernetes?

- A) Только разработчики образа
- B) Реестр
- C) Вы, пусть и с автоматизацией Azure
- D) Никто

<details><summary>Ответ</summary>

**C.** Планируйте обновления.
→ [Экспертная теория](expert.ru.md)

</details>
