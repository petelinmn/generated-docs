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
updated: 2026-12-07
---

# Квиз: act

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как запустить обработку pull request?

- A) Никак
- B) `act pull_request`
- C) `act -pr`
- D) `act push --pr`

<details><summary>Ответ</summary>

**B.** Аргумент — имя события.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `-n`?

- A) Без сети
- B) Новый образ
- C) Пробный прогон
- D) Номер job

<details><summary>Ответ</summary>

**C.** Шаги не выполняются.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что такое `Stage` в `act -l`?

- A) Окружение staging
- B) Номер runner
- C) Ветка
- D) Порядковая волна по `needs`

<details><summary>Ответ</summary>

**D.** Волны следуют друг за другом.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Как `act` показывает секрет в журнале?

- A) `***`
- B) Открытым текстом
- C) В base64
- D) Удаляет строку

<details><summary>Ответ</summary>

**A.** Маскирование.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Какое значение имеет `env.ACT` под act?

- A) Версия
- B) Истинное
- C) Всегда пустое
- D) Имя образа

<details><summary>Ответ</summary>

**B.** Это признак локального запуска.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какой файл по умолчанию читается для секретов?

- A) `secrets.yml`
- B) `.actrc`
- C) `.secrets`
- D) `.env`

<details><summary>Ответ</summary>

**C.** `.env` — для переменных окружения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что происходит после упавшего шага?

- A) Всё выполняется дальше
- B) Job перезапускается
- C) Контейнер уничтожается мгновенно
- D) Идут только `failure()`/`always()`

<details><summary>Ответ</summary>

**D.** Как на GitHub.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Зелёный act означает:

- A) Скрипты прошли в локальном образе
- B) GitHub точно пройдёт
- C) Права настроены
- D) OIDC работает

<details><summary>Ответ</summary>

**A.** Среда отличается.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Почему чужой workflow опасно запускать?

- A) Не опасно
- B) Это произвольный код в Docker
- C) act платный
- D) Он пушит в git

<details><summary>Ответ</summary>

**B.** Особенно с сокетом демона.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем рискует `-b`?

- A) Отключает секреты
- B) Удаляет образ
- C) Шаги изменяют вашу папку
- D) Замедляет Docker

<details><summary>Ответ</summary>

**C.** Это bind mount.
→ [Экспертная теория](expert.ru.md)

</details>
