---
title: "Квиз: Секреты и окружения"
lang: ru
track: cicd
kind: module
doc: quiz
slug: 06-secrets-and-environments
part: 1
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Квиз: Секреты и окружения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что выведет `echo "token: $API_TOKEN"`, если `API_TOKEN` — секрет?

- A) Шаг упадёт
- B) `token: ***`
- C) Значение секрета
- D) Пустую строку

<details><summary>Ответ</summary>

**B.** Точное значение маскируется.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что вернёт `${{ secrets.NOT_SET }}` для несуществующего секрета?

- A) `null` с предупреждением
- B) `***`
- C) Пустую строку
- D) Ошибку запуска

<details><summary>Ответ</summary>

**C.** `missing secret is ''`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где хранить регион развёртывания `eu-west`?

- A) В секрете
- B) Прямо в коде приложения
- C) В `GITHUB_TOKEN`
- D) В переменной `vars`

<details><summary>Ответ</summary>

**D.** Это не секрет, и он может понадобиться в `if`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как правильно передать секрет в шаг?

- A) Через `env` шага и `"$TOKEN"` в скрипте
- B) `${{ secrets.TOKEN }}` прямо в `run`
- C) Записать в файл в репозитории
- D) Через `vars`

<details><summary>Ответ</summary>

**A.** Подстановка в `run` вставляет значение в текст скрипта.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Какое имя секрета недопустимо?

- A) `API_TOKEN`
- B) `GITHUB_DEPLOY_KEY`
- C) `DEPLOY_KEY`
- D) `deploy_key_2`

<details><summary>Ответ</summary>

**B.** Префикс `GITHUB_` запрещён.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Шаг печатает `printf %s "$API_TOKEN" | base64`. Что окажется в логе?

- A) Пустая строка
- B) Шаг будет заблокирован
- C) base64 секрета открытым текстом
- D) `***`

<details><summary>Ответ</summary>

**C.** Маскируется только точная строка; поможет `::add-mask::`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как выполнить шаг только при заданном секрете?

- A) `if: secrets.TOKEN != ''`
- B) `if: vars.TOKEN`
- C) Никак
- D) Флаг в `env` job и `if: env.HAS_TOKEN == 'true'`

<details><summary>Ответ</summary>

**D.** `secrets` недоступен в `if`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 В workflow задано `permissions: contents: read`. Какое право у токена на `pull-requests`?

- A) `none`
- B) `write`
- C) `read`
- D) Из настроек репозитория

<details><summary>Ответ</summary>

**A.** Заданное право обнуляет остальные.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Окружение с required reviewers. Когда job получит секреты окружения?

- A) Никогда
- B) После одобрения одним из ревьюеров
- C) Сразу при старте
- D) После одобрения всеми ревьюерами

<details><summary>Ответ</summary>

**B.** Хватает одного одобрения; до него job не уходит на раннер.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Получит ли PR из форка секрет `API_TOKEN` в событии `pull_request`?

- A) Да, если автор — collaborator форка
- B) Только в act
- C) Нет
- D) Да

<details><summary>Ответ</summary>

**C.** Секреты не передаются, токен только для чтения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Workflow поднимает версию и пушит коммит с `GITHUB_TOKEN`. Запустится ли CI на этом коммите?

- A) Да, всегда
- B) Да, если есть `permissions: contents: write`
- C) Только на тегах
- D) Нет, кроме событий `workflow_dispatch` и `repository_dispatch`

<details><summary>Ответ</summary>

**D.** Защита от рекурсии.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 `environment: prodution` (опечатка). Что произойдёт?

- A) Создастся новое окружение без правил защиты
- B) Workflow не пройдёт валидацию
- C) Используется `production`
- D) Job будет ждать одобрения

<details><summary>Ответ</summary>

**A.** Несуществующее окружение создаётся автоматически.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Секрет больше 48 КБ. Что делать?

- A) Увеличить лимит в настройках
- B) Зашифровать файл (`gpg`) в репозитории, ключ хранить в секрете
- C) Разбить на два секрета и склеить
- D) Положить в `vars`

<details><summary>Ответ</summary>

**B.** Так советует документация; расшифрованное значение само не маскируется.
→ [Экспертная теория](expert.ru.md)

</details>
