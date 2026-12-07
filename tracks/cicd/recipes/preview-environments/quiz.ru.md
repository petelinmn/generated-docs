---
title: "Квиз: Preview-окружение для pull request"
lang: ru
track: cicd
kind: recipe
doc: quiz
slug: preview-environments
part: 3
tags: [cicd, preview-environments, kubernetes, github-actions, ephemeral-environments, cleanup]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Квиз: Preview-окружение для pull request

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 На каком событии удалять окружение?

- A) `fork`
- B) `pull_request` типа `closed`
- C) `push`
- D) `release`

<details><summary>Ответ</summary>

**B.** Закрытие или слияние.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Зачем `--ignore-not-found`?

- A) Пропускает права
- B) Ищет похожие
- C) Повторный запуск не падает
- D) Удаляет быстрее

<details><summary>Ответ</summary>

**C.** Идемпотентность.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что ограничивает `ResourceQuota`?

- A) Один контейнер
- B) Весь кластер
- C) Число pull request
- D) Суммарные ресурсы и объекты namespace

<details><summary>Ответ</summary>

**D.** Действует на namespace.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `scale` сверх квоты:

- A) Команда проходит, лишние pod'ы не создаются
- B) Команда падает
- C) Квота увеличивается
- D) Namespace удаляется

<details><summary>Ответ</summary>

**A.** Отказ виден в событиях.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Квота на `requests`, pod без них:

- A) Перейдёт в другой namespace
- B) Не будет создан
- C) Создастся без ограничений
- D) Получит всю квоту

<details><summary>Ответ</summary>

**B.** Значения обязательны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему тег `pr-7` без SHA плох для обновлений?

- A) Запрещён в GHCR
- B) Удаляется сразу
- C) Манифест не меняется, выкатки нет
- D) Слишком короткий

<details><summary>Ответ</summary>

**C.** Шаблон pod'а тот же.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает sweep?

- A) Перезапускает pod'ы
- B) Закрывает pull request
- C) Чистит логи
- D) Удаляет окружения без открытого PR

<details><summary>Ответ</summary>

**D.** Страховка от пропущенных событий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Чем опасен `pull_request_target` с checkout кода PR?

- A) Чужой код получает секреты базового репозитория
- B) Он медленнее
- C) Не видит PR
- D) Не опасен

<details><summary>Ответ</summary>

**A.** Выполняется в доверенном контексте.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Конфликт слияния в PR. Workflow `pull_request`:

- A) Удаляет ветку
- B) Не запускается
- C) Запускается дважды
- D) Разрешает конфликт

<details><summary>Ответ</summary>

**B.** Нет коммита слияния для проверки.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как не дать конвейеру preview навредить production?

- A) Метка на pod'ах
- B) Таймаут
- C) Отдельный кластер и отдельные учётные данные
- D) Другое имя namespace

<details><summary>Ответ</summary>

**C.** Изоляция должна быть настоящей.
→ [Экспертная теория](expert.ru.md)

</details>
