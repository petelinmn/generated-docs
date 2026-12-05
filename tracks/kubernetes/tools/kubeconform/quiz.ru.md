---
title: "Квиз: kubeconform"
lang: ru
track: kubernetes
kind: library
doc: quiz
slug: kubeconform
part: 2
tags: [kubeconform,validation,json-schema,manifests,ci]
versions: "kubeconform 0.8.0, Kubernetes 1.37"
status: draft
updated: 2026-12-05
---

# Квиз: kubeconform

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что проверяет kubeconform?

- A) Права доступа RBAC
- B) Соответствие манифеста JSON-схеме ресурса
- C) Что приложение запустится в кластере
- D) Уязвимости образов

<details><summary>Ответ</summary>

**B.** Это офлайн-проверка по схеме, без кластера.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой код возврата при невалидном манифесте?

- A) `2`
- B) Зависит от числа ошибок
- C) `1`
- D) `0`

<details><summary>Ответ</summary>

**C.** Любая невалидность — код `1`; CI останавливается.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как проверить вывод `kubectl kustomize .`?

- A) `kubeconform kustomize`
- B) Нельзя
- C) `kubeconform --helm`
- D) `kubectl kustomize . | kubeconform -`

<details><summary>Ответ</summary>

**D.** Дефис читает stdin.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `-summary`?

- A) Печатает итоговую строку со счётчиками
- B) Ничего не печатает
- C) Сжимает вывод
- D) Исправляет ошибки

<details><summary>Ответ</summary>

**A.** Строка вида `Valid: 1, Invalid: 0, Errors: 0, Skipped: 0`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Опечатка `imagePullPolcy` проходит проверку с кодом 0. Что включить?

- A) `-n 1`
- B) `-strict`
- C) `-verbose`
- D) `-summary`

<details><summary>Ответ</summary>

**B.** Только `-strict` запрещает неизвестные поля.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что случится с ресурсом `Certificate` без дополнительных настроек?

- A) Пропущен без сообщения
- B) Удалён из вывода
- C) Ошибка: нет схемы для Certificate
- D) Он будет проверен

<details><summary>Ответ</summary>

**C.** Схемы по умолчанию — только встроенные ресурсы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как пропустить ресурсы CRD, для которых нет схемы?

- A) `-strict`
- B) `-n 100`
- C) `-verbose`
- D) `-ignore-missing-schemas`

<details><summary>Ответ</summary>

**D.** Ресурсы без схемы попадают в `Skipped`; `-strict`, `-n` и `-verbose` схему не добавляют.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 В чём разница между `-skip` и `-reject`?

- A) `-skip` пропускает kind, `-reject` считает его ошибкой
- B) Это синонимы
- C) `-reject` пропускает, `-skip` запрещает
- D) `-skip` работает только для CRD

<details><summary>Ответ</summary>

**A.** Счётчики `Skipped` и `Errors` показывают разницу.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что происходит с `-cache ./cache`, если каталога нет?

- A) Схемы берутся из памяти
- B) Ошибка `failed opening cache folder`
- C) Каталог создаётся
- D) Кэш молча отключается

<details><summary>Ответ</summary>

**B.** Каталог нужно создать заранее.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Манифест Deployment, у которого `selector` не совпадает с метками шаблона. Что скажет kubeconform?

- A) Error: нет схемы
- B) Skipped
- C) Valid: схема этого не проверяет
- D) Invalid: селектор не совпадает

<details><summary>Ответ</summary>

**C.** Это правило проверяет API-сервер (`--dry-run=server`).
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Чем опасен `-ignore-missing-schemas` в CI?

- A) Замедляет проверку
- B) Отключает `-strict`
- C) Меняет код возврата на 0 для всех ошибок
- D) Скрывает и опечатки в `kind`, такие ресурсы просто пропускаются

<details><summary>Ответ</summary>

**D.** Ресурс с неверным kind попадает в `Skipped`, а не в ошибки.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему результат проверки с версией по умолчанию может отличаться через год?

- A) Берётся ветка `master` схем, она меняется
- B) Меняется сам бинарник
- C) Истекает кэш
- D) Меняется системное время

<details><summary>Ответ</summary>

**A.** Фиксируйте `-kubernetes-version`.
→ [Экспертная теория](expert.ru.md)

</details>
