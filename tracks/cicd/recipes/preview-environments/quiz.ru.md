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
updated: 2026-12-08
---

# Квиз: Preview-окружение для pull request

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что удалит всё окружение одной командой?

- A) Удаление образа
- B) Удаление namespace
- C) Удаление pod'а
- D) `rollout undo`

<details><summary>Ответ</summary>

**B.** Все объекты внутри удаляются.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 На каком событии удалять окружение?

- A) `release`
- B) `fork`
- C) `pull_request` типа `closed`
- D) `push`

<details><summary>Ответ</summary>

**C.** Закрытие или слияние.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Зачем `--ignore-not-found`?

- A) Удаляет быстрее
- B) Пропускает права
- C) Ищет похожие
- D) Повторный запуск не падает

<details><summary>Ответ</summary>

**D.** Идемпотентность.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что ограничивает `ResourceQuota`?

- A) Суммарные ресурсы и объекты namespace
- B) Один контейнер
- C) Весь кластер
- D) Число pull request

<details><summary>Ответ</summary>

**A.** Действует на namespace.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `scale` сверх квоты:

- A) Namespace удаляется
- B) Команда проходит, лишние pod'ы не создаются
- C) Команда падает
- D) Квота увеличивается

<details><summary>Ответ</summary>

**B.** Отказ виден в событиях.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Квота на `requests`, pod без них:

- A) Получит всю квоту
- B) Перейдёт в другой namespace
- C) Не будет создан
- D) Создастся без ограничений

<details><summary>Ответ</summary>

**C.** Значения обязательны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему тег `pr-7` без SHA плох для обновлений?

- A) Слишком короткий
- B) Запрещён в GHCR
- C) Удаляется сразу
- D) Манифест не меняется, выкатки нет

<details><summary>Ответ</summary>

**D.** Шаблон pod'а тот же.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает sweep?

- A) Удаляет окружения без открытого PR
- B) Перезапускает pod'ы
- C) Закрывает pull request
- D) Чистит логи

<details><summary>Ответ</summary>

**A.** Страховка от пропущенных событий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Чем опасен `pull_request_target` с checkout кода PR?

- A) Не опасен
- B) Чужой код получает секреты базового репозитория
- C) Он медленнее
- D) Не видит PR

<details><summary>Ответ</summary>

**B.** Выполняется в доверенном контексте.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Конфликт слияния в PR. Workflow `pull_request`:

- A) Разрешает конфликт
- B) Удаляет ветку
- C) Не запускается
- D) Запускается дважды

<details><summary>Ответ</summary>

**C.** Нет коммита слияния для проверки.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Как не дать конвейеру preview навредить production?

- A) Другое имя namespace
- B) Метка на pod'ах
- C) Таймаут
- D) Отдельный кластер и отдельные учётные данные

<details><summary>Ответ</summary>

**D.** Изоляция должна быть настоящей.
→ [Экспертная теория](expert.ru.md)

</details>
