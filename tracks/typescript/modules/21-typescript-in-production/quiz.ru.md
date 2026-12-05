---
title: "Квиз: TypeScript в продакшене"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 21-typescript-in-production
part: 3
tags: [typescript,migration,allowjs,checkjs,jsdoc,strict,api-design,branded-types,ts-expect-error]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: TypeScript в продакшене

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `allowJs: true` при `checkJs: false`?

- A) Переименовывает файлы
- B) Включает `.js` в проект без проверки
- C) Проверяет все `.js`
- D) Запрещает `.js`

<details><summary>Ответ</summary>

**B.** Проверку включают `checkJs` или `@ts-check`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как включить проверку только одного `.js` файла?

- A) `allowJs`
- B) `noEmit`
- C) `// @ts-check` в начале файла
- D) `// @ts-nocheck`

<details><summary>Ответ</summary>

**C.** Работает при `checkJs: false`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как задать тип параметра в `.js`?

- A) Двоеточие после имени
- B) `as`
- C) Нельзя
- D) JSDoc `@param`

<details><summary>Ответ</summary>

**D.** Синтаксис `.ts` в `.js` недопустим.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какой флаг запрещает параметры без типа?

- A) `noImplicitAny`
- B) `strictNullChecks`
- C) `skipLibCheck`
- D) `allowJs`

<details><summary>Ответ</summary>

**A.** Даёт TS7006.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что произойдёт с `@ts-expect-error`, если ошибки на следующей строке нет?

- A) Строка будет пропущена
- B) Само станет ошибкой
- C) Ничего
- D) Предупреждение в консоли

<details><summary>Ответ</summary>

**B.** `Unused '@ts-expect-error' directive`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Чем безопаснее `unknown`, чем `any`?

- A) Отключает `strict`
- B) Это то же самое
- C) Требует проверки до использования
- D) Быстрее

<details><summary>Ответ</summary>

**C.** `any` отключает проверку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает брендированный тип?

- A) Шифрует значение
- B) Проверяет значение в выполнении
- C) Добавляет свойство в объект
- D) Делает структурно одинаковые типы несовместимыми

<details><summary>Ответ</summary>

**D.** Бренд — только на уровне типов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `satisfies`?

- A) Проверяет тип, не расширяя выведенный
- B) Приводит значение к типу
- C) Отключает проверки
- D) Создаёт интерфейс

<details><summary>Ответ</summary>

**A.** В отличие от аннотации сохраняет точный тип.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что не меняет включение `checkJs` в эмите?

- A) Удаляются комментарии
- B) Файлы остаются JavaScript
- C) Типы добавляются в вывод
- D) Создаются `.ts`

<details><summary>Ответ</summary>

**B.** Опция влияет на проверку.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему `as UserId` не заменяет проверку?

- A) Он медленный
- B) Он меняет значение
- C) Это утверждение для компилятора, данные не проверяются
- D) Он запрещён

<details><summary>Ответ</summary>

**C.** Проверку делают при создании значения.
→ [Экспертная теория](expert.ru.md)

</details>
