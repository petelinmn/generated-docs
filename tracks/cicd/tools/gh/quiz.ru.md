---
title: "Квиз: GitHub CLI (gh)"
lang: ru
track: cicd
kind: library
doc: quiz
slug: gh
part: 2
tags: [cicd, github-cli, github-actions, automation, rest-api]
versions: "GitHub CLI 2.106.1"
status: draft
updated: 2026-12-07
---

# Квиз: GitHub CLI (gh)

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `gh pr create --fill`?

- A) Сливает PR
- B) Берёт заголовок и описание из коммитов
- C) Заполняет рецензентов
- D) Создаёт черновик

<details><summary>Ответ</summary>

**B.** Без вопросов.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как запустить workflow вручную?

- A) `gh action start`
- B) Любой workflow без триггера
- C) `gh workflow run` при триггере `workflow_dispatch`
- D) `gh run create`

<details><summary>Ответ</summary>

**C.** Нужен этот триггер.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Откуда берутся `{owner}/{repo}`?

- A) Имя пользователя ОС
- B) `.env`
- C) Их нужно писать всегда
- D) Текущий репозиторий или `GH_REPO`

<details><summary>Ответ</summary>

**D.** Подстановка.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `-f count=5` отправит:

- A) Строку `"5"`
- B) Число 5
- C) Булево
- D) Ничего

<details><summary>Ответ</summary>

**A.** Типы преобразует `-F`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Какой метод при полях без `-X`?

- A) PATCH
- B) POST
- C) GET
- D) PUT

<details><summary>Ответ</summary>

**B.** Нужен `-X GET` для параметров запроса.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `--paginate --jq 'length'` на трёх страницах:

- A) Ошибку
- B) Длину первой
- C) Три числа
- D) Одну сумму

<details><summary>Ответ</summary>

**C.** Фильтр применяется к каждой странице.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем `--jq`?

- A) Ускорить запрос
- B) Войти в аккаунт
- C) Сжать ответ
- D) Получить стабильное поле из JSON

<details><summary>Ответ</summary>

**D.** Не разбирайте таблицы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Права `GITHUB_TOKEN` при указанном `contents: read`:

- A) Остальные — `none`
- B) Остальные — write
- C) Все read
- D) Не меняются

<details><summary>Ответ</summary>

**A.** Явный список.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 404 на существующий приватный репозиторий часто значит:

- A) Старая версия gh
- B) Не хватает прав
- C) Репозиторий удалён
- D) Сбой DNS

<details><summary>Ответ</summary>

**B.** Существование не раскрывается.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что проверяет `gh attestation verify`?

- A) Прохождение тестов
- B) Лицензию
- C) Происхождение артефакта
- D) Отсутствие уязвимостей

<details><summary>Ответ</summary>

**C.** Это подпись о сборке, а не аудит кода.
→ [Экспертная теория](expert.ru.md)

</details>
