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
updated: 2026-12-08
---

# Квиз: Развёртывание в Kubernetes

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `kubectl apply -k`?

- A) Только проверяет
- B) Применяет сборку Kustomize
- C) Удаляет namespace
- D) Строит образ

<details><summary>Ответ</summary>

**B.** `-k` — каталог с kustomization.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как конвейер узнаёт об успехе?

- A) `kubectl version`
- B) Никак
- C) `rollout status`
- D) Код `apply` достаточно

<details><summary>Ответ</summary>

**C.** `apply` не ждёт готовности.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где задать 3 реплики только в production?

- A) В base
- B) В Service
- C) В Dockerfile
- D) В overlay

<details><summary>Ответ</summary>

**D.** Отличия живут в overlays.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `rollout undo`?

- A) Возвращает прошлый шаблон pod'а
- B) Откатывает git
- C) Удаляет Deployment
- D) Откатывает базу

<details><summary>Ответ</summary>

**A.** Только объект в кластере.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Образ не скачивается, `maxUnavailable: 0`:

- A) Кластер падает
- B) Старая версия продолжает работать
- C) Все pod'ы удаляются
- D) Автооткат

<details><summary>Ответ</summary>

**B.** Новые pod'ы не готовы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `kubectl diff` в `set -e`:

- A) Меняет кластер
- B) Требует root
- C) Оборвёт скрипт при наличии различий
- D) Всегда 0

<details><summary>Ответ</summary>

**C.** Код 1 — не ошибка по смыслу.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что проверяет `--dry-run=server`?

- A) Что приложение стартует
- B) Что образ существует
- C) Синтаксис Dockerfile
- D) Валидацию и admission на сервере

<details><summary>Ответ</summary>

**D.** Объект не сохраняется и не запускается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем `cancel-in-progress: false`?

- A) Не обрывать идущую выкатку
- B) Ускорить очередь
- C) Разрешить параллельность
- D) Отменять старые

<details><summary>Ответ</summary>

**A.** Прерванная выкатка опаснее задержки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Кто может прочитать секрет namespace?

- A) Только администратор кластера
- B) И тот, кто может менять Deployment
- C) Только с `get secrets`
- D) Никто

<details><summary>Ответ</summary>

**B.** Секрет можно смонтировать в свой pod.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Тег `main` перезаписан новым образом, манифест не менялся:

- A) Ошибка
- B) Pod'ы удалятся
- C) Выкатки не будет
- D) Выкатка начнётся сама

<details><summary>Ответ</summary>

**C.** Шаблон pod'а тот же.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Чем GitOps отличается по доступу?

- A) Конвейер получает больше прав
- B) Доступ не нужен никому
- C) Ничем
- D) Агент в кластере тянет изменения

<details><summary>Ответ</summary>

**D.** Учётные данные кластера не уходят наружу.
→ [Экспертная теория](expert.ru.md)

</details>
