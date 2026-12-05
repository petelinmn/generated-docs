---
title: "Квиз: Проверенная конфигурация"
lang: ru
track: typescript
kind: recipe
doc: quiz
slug: validated-config
part: 2
tags: [configuration,environment-variables,zod,validation,twelve-factor,typescript]
versions: "zod 4.6.7, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Проверенная конфигурация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какого типа значения в `process.env`?

- A) Булевы
- B) Строки или `undefined`
- C) Числа
- D) Любой тип

<details><summary>Ответ</summary>

**B.** Поэтому нужны приведение и проверка.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как получить тип из схемы zod?

- A) `Schema.type`
- B) `keyof Schema`
- C) `z.infer<typeof Schema>`
- D) `typeof Schema`

<details><summary>Ответ</summary>

**C.** Схема — единственный источник правды.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `.default(3000)`?

- A) Запрещает поле
- B) Делает поле обязательным
- C) Проверяет порт
- D) Подставляет значение, если поле не задано

<details><summary>Ответ</summary>

**D.** Не срабатывает на пустой строке с `coerce`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой флаг Node.js читает `.env`?

- A) `--env-file`
- B) `--dotenv`
- C) `--load-env`
- D) Такого нет

<details><summary>Ответ</summary>

**A.** Значения попадают в `process.env`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Почему функция `loadConfig` принимает объект окружения?

- A) Для безопасности типов `any`
- B) Её легко тестировать
- C) Так быстрее
- D) Так требует zod

<details><summary>Ответ</summary>

**B.** Не нужно менять `process.env`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что даст `z.coerce.number()` для пустой строки?

- A) Значение по умолчанию
- B) Ошибку обязательно
- C) `0`
- D) `NaN`

<details><summary>Ответ</summary>

**C.** Поэтому добавляют проверку границ.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как показать все проблемы конфигурации сразу?

- A) Только `parse`
- B) `console.log(env)`
- C) Нельзя
- D) `safeParse` и обход `issues`

<details><summary>Ответ</summary>

**D.** `issues` содержит все ошибки.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что нельзя выводить в лог?

- A) Секреты (ключи, пароли)
- B) Номер порта
- C) Имя окружения
- D) Версию

<details><summary>Ответ</summary>

**A.** Маскируйте их.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `z.coerce.boolean()` опасен?

- A) Он удаляет поле
- B) Непустая строка `"false"` даёт `true`
- C) Он медленный
- D) Он не существует

<details><summary>Ответ</summary>

**B.** Для флагов пишут явный разбор.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему проверка — один раз при запуске?

- A) Требует Node.js
- B) Переменные нельзя менять
- C) Ошибка видна сразу, остальной код получает проверенный объект
- D) Так быстрее `tsc`

<details><summary>Ответ</summary>

**C.** Динамические изменения — отдельная задача.
→ [Экспертная теория](expert.ru.md)

</details>
