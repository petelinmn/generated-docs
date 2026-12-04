---
title: "Квиз: Конфигурация из окружения"
lang: ru
track: javascript
kind: recipe
doc: quiz
slug: config-from-env
part: 2
tags: [configuration,environment-variables,env-file,zod,twelve-factor]
versions: "Node.js 24, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Квиз: Конфигурация из окружения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой тип у `process.env.PORT`?

- A) Объект
- B) Строка (или `undefined`)
- C) Число
- D) Булево

<details><summary>Ответ</summary>

**B.** Приводить тип нужно явно.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чему равно `Boolean("false")`?

- A) `undefined`
- B) Ошибка
- C) `true`
- D) `false`

<details><summary>Ответ</summary>

**C.** Любая непустая строка истинна.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что даёт `Number("abc")`?

- A) `0`
- B) Ошибку
- C) `undefined`
- D) `NaN`

<details><summary>Ответ</summary>

**D.** Поэтому нужна проверка схемой.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что лучше для значения по умолчанию: `??` или `||`?

- A) `??`
- B) `||`
- C) Одинаково
- D) `&&`

<details><summary>Ответ</summary>

**A.** `??` подставляет только вместо `undefined`/`null`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что значит fail fast для конфигурации?

- A) Читать лениво
- B) Проверить всё при старте и сразу сообщить ошибки
- C) Игнорировать ошибки
- D) Перезапускать до успеха

<details><summary>Ответ</summary>

**B.** Лучше упасть на старте, чем в середине работы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какое значение выиграет: `PORT=9000` в окружении или `PORT=8080` в `.env` (`--env-file`)?

- A) Ошибка
- B) Первое объявленное в коде
- C) `9000`
- D) `8080`

<details><summary>Ответ</summary>

**C.** Файл не перезаписывает существующие переменные.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чем `--env-file-if-exists` отличается от `--env-file`?

- A) Перезаписывает переменные
- B) Шифрует файл
- C) Ничем
- D) Не падает, если файла нет

<details><summary>Ответ</summary>

**D.** Подходит для необязательных файлов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как тестировать `loadConfig`?

- A) Передавать окружение параметром
- B) Менять глобальный `process.env`
- C) Запускать в продакшене
- D) Не тестировать

<details><summary>Ответ</summary>

**A.** Так тесты изолированы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что хранит `process.env.X = undefined`?

- A) `null`
- B) Строку `"undefined"`
- C) `undefined`
- D) Ничего: ключ удаляется

<details><summary>Ответ</summary>

**B.** Удалять нужно через `delete`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему секреты в аргументах командной строки хуже, чем в окружении?

- A) Node.js не читает аргументы
- B) Они всегда в логах
- C) Аргументы видны в списке процессов всем пользователям
- D) Они короче

<details><summary>Ответ</summary>

**C.** Окружение процесса доступнее только владельцу (но тоже не секретно).
→ [Экспертная теория](expert.ru.md)

</details>
