---
title: "Квиз: Тестирование: vitest"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 14-testing-vitest
part: 2
tags: [typescript,vitest,testing,mocking,coverage,type-testing,expect-type-of]
versions: "TypeScript 7.0.2, Node.js 24.15, vitest 5.1.2"
status: draft
updated: 2026-12-04
---

# Квиз: Тестирование: vitest

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая команда выполняет тесты один раз и завершается?

- A) `vitest init`
- B) `vitest run`
- C) `vitest`
- D) `vitest watch`

<details><summary>Ответ</summary>

**B.** `vitest` без `run` держит режим наблюдения.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какое расширение пишут в импорте тестируемого файла `calc.ts` при `nodenext`?

- A) `./calc`
- B) `calc`
- C) `./calc.js`
- D) `./calc.ts`

<details><summary>Ответ</summary>

**C.** Расширение выходного файла.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как правильно проверить исключение?

- A) `expect(f()).toThrow()`
- B) `expect(f).toBe(Error)`
- C) `expect(f()).toBe(Error)`
- D) `expect(() => f()).toThrow()`

<details><summary>Ответ</summary>

**D.** `f()` нужно вызывать внутри `expect`-обёртки.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает флаг `-t adds`?

- A) Запускает тесты, имя которых подходит под шаблон
- B) Включает типизацию
- C) Замеряет время
- D) Запускает тесты по очереди

<details><summary>Ответ</summary>

**A.** Остальные пропускаются.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что выведет `expect({ a: 1, b: undefined }).toEqual({ a: 1 })`?

- A) Предупреждение, тест пропущен
- B) Проходит
- C) Падает
- D) Бросает синтаксическую ошибку

<details><summary>Ответ</summary>

**B.** `toStrictEqual` упадёт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему `vi.mock` работает на импорты, записанные выше?

- A) Это ошибка
- B) vitest перезапускает файл
- C) Вызов поднимается наверх файла
- D) Импорты выполняются лениво

<details><summary>Ответ</summary>

**C.** Hoisting на этапе преобразования.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что нужно, чтобы использовать `test` и `expect` без импорта и без ошибок `tsc`?

- A) Только `globals: true`
- B) Только `types`
- C) Ничего
- D) `globals: true` и `types: ["vitest/globals"]`

<details><summary>Ответ</summary>

**D.** Нужны и среда, и объявления для компилятора.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что произойдёт, если не вызвать `vi.useRealTimers()` после `vi.useFakeTimers()`?

- A) Другие тесты могут получить фальшивые таймеры
- B) Тест упадёт
- C) Таймеры вернутся сами
- D) Ничего

<details><summary>Ответ</summary>

**A.** Состояние не сбрасывается автоматически.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Проверяет ли vitest типы в обычном режиме?

- A) Только для `*.test.ts`
- B) Нет, только стирает
- C) Да, `strict`
- D) Только в `watch`

<details><summary>Ответ</summary>

**B.** Для типов — `tsc` или `--typecheck`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Какой результат даёт `it.fails("bug", () => { expect(1).toBe(2); })`?

- A) Тест пропускается
- B) Синтаксическая ошибка
- C) Тест считается пройденным (ожидаемое падение)
- D) Тест падает

<details><summary>Ответ</summary>

**C.** Падение ожидаемо.
→ [Экспертная теория](expert.ru.md)

</details>
