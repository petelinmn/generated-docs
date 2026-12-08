---
title: "Квиз: act"
lang: ru
track: cicd
kind: library
doc: quiz
slug: act
part: 2
tags: [cicd, act, github-actions, local-testing, docker]
versions: "act 0.2.99"
status: draft
updated: 2026-12-08
---

# Квиз: act

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что нужно для работы act?

- A) Kubernetes
- B) Docker
- C) Только git
- D) Аккаунт GitHub

<details><summary>Ответ</summary>

**B.** Job выполняются в контейнерах.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как запустить обработку pull request?

- A) `act push --pr`
- B) Никак
- C) `act pull_request`
- D) `act -pr`

<details><summary>Ответ</summary>

**C.** Аргумент — имя события.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `-n`?

- A) Номер job
- B) Без сети
- C) Новый образ
- D) Пробный прогон

<details><summary>Ответ</summary>

**D.** Шаги не выполняются.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что такое `Stage` в `act -l`?

- A) Порядковая волна по `needs`
- B) Окружение staging
- C) Номер runner
- D) Ветка

<details><summary>Ответ</summary>

**A.** Волны следуют друг за другом.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как `act` показывает секрет в журнале?

- A) Удаляет строку
- B) `***`
- C) Открытым текстом
- D) В base64

<details><summary>Ответ</summary>

**B.** Маскирование.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какое значение имеет `env.ACT` под act?

- A) Имя образа
- B) Версия
- C) Истинное
- D) Всегда пустое

<details><summary>Ответ</summary>

**C.** Это признак локального запуска.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой файл по умолчанию читается для секретов?

- A) `.env`
- B) `secrets.yml`
- C) `.actrc`
- D) `.secrets`

<details><summary>Ответ</summary>

**D.** `.env` — для переменных окружения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что происходит после упавшего шага?

- A) Идут только `failure()`/`always()`
- B) Всё выполняется дальше
- C) Job перезапускается
- D) Контейнер уничтожается мгновенно

<details><summary>Ответ</summary>

**A.** Как на GitHub.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Зелёный act означает:

- A) OIDC работает
- B) Скрипты прошли в локальном образе
- C) GitHub точно пройдёт
- D) Права настроены

<details><summary>Ответ</summary>

**B.** Среда отличается.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему чужой workflow опасно запускать?

- A) Он пушит в git
- B) Не опасно
- C) Это произвольный код в Docker
- D) act платный

<details><summary>Ответ</summary>

**C.** Особенно с сокетом демона.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Чем рискует `-b`?

- A) Замедляет Docker
- B) Отключает секреты
- C) Удаляет образ
- D) Шаги изменяют вашу папку

<details><summary>Ответ</summary>

**D.** Это bind mount.
→ [Экспертная теория](expert.ru.md)

</details>
