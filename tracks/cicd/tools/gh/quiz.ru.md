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
updated: 2026-12-08
---

# Квиз: GitHub CLI (gh)

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какую переменную задать в CI для входа?

- A) `GH_USER`
- B) `GH_TOKEN`
- C) `GH_PASSWORD`
- D) `GITHUB_ACTOR`

<details><summary>Ответ</summary>

**B.** Токен берётся из окружения.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `gh pr create --fill`?

- A) Создаёт черновик
- B) Сливает PR
- C) Берёт заголовок и описание из коммитов
- D) Заполняет рецензентов

<details><summary>Ответ</summary>

**C.** Без вопросов.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как запустить workflow вручную?

- A) `gh run create`
- B) `gh action start`
- C) Любой workflow без триггера
- D) `gh workflow run` при триггере `workflow_dispatch`

<details><summary>Ответ</summary>

**D.** Нужен этот триггер.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Откуда берутся `{owner}/{repo}`?

- A) Текущий репозиторий или `GH_REPO`
- B) Имя пользователя ОС
- C) `.env`
- D) Их нужно писать всегда

<details><summary>Ответ</summary>

**A.** Подстановка.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `-f count=5` отправит:

- A) Ничего
- B) Строку `"5"`
- C) Число 5
- D) Булево

<details><summary>Ответ</summary>

**B.** Типы преобразует `-F`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какой метод при полях без `-X`?

- A) PUT
- B) PATCH
- C) POST
- D) GET

<details><summary>Ответ</summary>

**C.** Нужен `-X GET` для параметров запроса.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `--paginate --jq 'length'` на трёх страницах:

- A) Одну сумму
- B) Ошибку
- C) Длину первой
- D) Три числа

<details><summary>Ответ</summary>

**D.** Фильтр применяется к каждой странице.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем `--jq`?

- A) Получить стабильное поле из JSON
- B) Ускорить запрос
- C) Войти в аккаунт
- D) Сжать ответ

<details><summary>Ответ</summary>

**A.** Не разбирайте таблицы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Права `GITHUB_TOKEN` при указанном `contents: read`:

- A) Не меняются
- B) Остальные — `none`
- C) Остальные — write
- D) Все read

<details><summary>Ответ</summary>

**B.** Явный список.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 404 на существующий приватный репозиторий часто значит:

- A) Сбой DNS
- B) Старая версия gh
- C) Не хватает прав
- D) Репозиторий удалён

<details><summary>Ответ</summary>

**C.** Существование не раскрывается.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что проверяет `gh attestation verify`?

- A) Отсутствие уязвимостей
- B) Прохождение тестов
- C) Лицензию
- D) Происхождение артефакта

<details><summary>Ответ</summary>

**D.** Это подпись о сборке, а не аудит кода.
→ [Экспертная теория](expert.ru.md)

</details>
