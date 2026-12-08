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
updated: 2026-12-08
---

# Квиз: 09 · Контейнеры в Azure

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где хранят приватные образы в Azure?

- A) App Configuration
- B) Container Registry
- C) Key Vault
- D) Table Storage

<details><summary>Ответ</summary>

**B.** Это его назначение.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой SKU реестра поддерживает geo-репликацию?

- A) Standard
- B) Любой
- C) Premium
- D) Basic

<details><summary>Ответ</summary>

**C.** Только Premium.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Дважды отправили разные образы с тегом `v1`. `v1` указывает:

- A) На первый
- B) На оба
- C) Ни на что
- D) На последний

<details><summary>Ответ</summary>

**D.** Тег переназначается.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Контейнеры с масштабированием до нуля без Kubernetes:

- A) Container Apps
- B) AKS
- C) Container Instances
- D) Виртуальные машины

<details><summary>Ответ</summary>

**A.** Serverless-платформа.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Изменили только распределение трафика. Новая ревизия:

- A) Удаляет старые
- B) Не создаётся
- C) Создаётся
- D) Заменяет все

<details><summary>Ответ</summary>

**B.** Это изменение конфигурации.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Приложение прогревается 30 секунд. Как не получать трафик раньше?

- A) Увеличить реплики
- B) Другой тег
- C) Readiness probe
- D) Liveness probe

<details><summary>Ответ</summary>

**C.** Трафик идёт только готовым.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Частая неудача liveness приводит к:

- A) Удалению образа
- B) Только записи в лог
- C) Остановке кластера
- D) Перезапуску контейнера

<details><summary>Ответ</summary>

**D.** Так платформа «лечит» зависший процесс.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Канареечная выкладка в Container Apps требует режима:

- A) Multiple
- B) Single
- C) Off
- D) Static

<details><summary>Ответ</summary>

**A.** Нужны две активные ревизии.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что обязательно на поде для workload identity?

- A) Публичный IP
- B) Метка `azure.workload.identity/use`
- C) Пароль в Secret
- D) Привилегированный режим

<details><summary>Ответ</summary>

**B.** Webhook меняет только помеченные поды.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 За что вы платите в AKS как минимум?

- A) Только за запросы API
- B) Ни за что на Free
- C) За узлы-машины
- D) Только за поды

<details><summary>Ответ</summary>

**C.** Узлы — обычные машины.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Кто отвечает за обновление версии Kubernetes?

- A) Никто
- B) Только разработчики образа
- C) Реестр
- D) Вы, пусть и с автоматизацией Azure

<details><summary>Ответ</summary>

**D.** Планируйте обновления.
→ [Экспертная теория](expert.ru.md)

</details>
