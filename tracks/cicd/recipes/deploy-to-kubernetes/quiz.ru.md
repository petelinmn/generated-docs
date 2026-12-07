---
title: "Квиз: Развёртывание в Kubernetes"
lang: ru
track: cicd
kind: recipe
doc: quiz
slug: deploy-to-kubernetes
part: 2
tags: [cicd, deployment, kubernetes, kustomize, rollback, github-actions]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Квиз: Развёртывание в Kubernetes

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как конвейер узнаёт об успехе?

- A) Никак
- B) `rollout status`
- C) Код `apply` достаточно
- D) `kubectl version`

<details><summary>Ответ</summary>

**B.** `apply` не ждёт готовности.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где задать 3 реплики только в production?

- A) В Service
- B) В Dockerfile
- C) В overlay
- D) В base

<details><summary>Ответ</summary>

**C.** Отличия живут в overlays.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `rollout undo`?

- A) Откатывает git
- B) Удаляет Deployment
- C) Откатывает базу
- D) Возвращает прошлый шаблон pod'а

<details><summary>Ответ</summary>

**D.** Только объект в кластере.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Образ не скачивается, `maxUnavailable: 0`:

- A) Старая версия продолжает работать
- B) Все pod'ы удаляются
- C) Автооткат
- D) Кластер падает

<details><summary>Ответ</summary>

**A.** Новые pod'ы не готовы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `kubectl diff` в `set -e`:

- A) Требует root
- B) Оборвёт скрипт при наличии различий
- C) Всегда 0
- D) Меняет кластер

<details><summary>Ответ</summary>

**B.** Код 1 — не ошибка по смыслу.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что проверяет `--dry-run=server`?

- A) Что образ существует
- B) Синтаксис Dockerfile
- C) Валидацию и admission на сервере
- D) Что приложение стартует

<details><summary>Ответ</summary>

**C.** Объект не сохраняется и не запускается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем `cancel-in-progress: false`?

- A) Ускорить очередь
- B) Разрешить параллельность
- C) Отменять старые
- D) Не обрывать идущую выкатку

<details><summary>Ответ</summary>

**D.** Прерванная выкатка опаснее задержки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Кто может прочитать секрет namespace?

- A) И тот, кто может менять Deployment
- B) Только с `get secrets`
- C) Никто
- D) Только администратор кластера

<details><summary>Ответ</summary>

**A.** Секрет можно смонтировать в свой pod.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Тег `main` перезаписан новым образом, манифест не менялся:

- A) Pod'ы удалятся
- B) Выкатки не будет
- C) Выкатка начнётся сама
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Шаблон pod'а тот же.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем GitOps отличается по доступу?

- A) Доступ не нужен никому
- B) Ничем
- C) Агент в кластере тянет изменения
- D) Конвейер получает больше прав

<details><summary>Ответ</summary>

**C.** Учётные данные кластера не уходят наружу.
→ [Экспертная теория](expert.ru.md)

</details>
