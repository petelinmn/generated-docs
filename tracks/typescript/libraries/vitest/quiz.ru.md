---
title: "Квиз: vitest"
lang: ru
track: typescript
kind: library
doc: quiz
slug: vitest
part: 2
tags: [vitest,testing,test-runner,mocks,typescript]
versions: "vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: vitest

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `vitest run`?

- A) Покрытие
- B) Один прогон и выход
- C) Режим наблюдения
- D) Только типы

<details><summary>Ответ</summary>

**B.** Подходит для CI.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как запустить тесты, имя которых содержит `adds`?

- A) `adds.ts`
- B) `--grep-file`
- C) `-t adds`
- D) `--only adds`

<details><summary>Ответ</summary>

**C.** Остальные пропускаются.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает слово после `run` (`vitest run calc`)?

- A) Выбирает репортёр
- B) Задаёт проект
- C) Включает покрытие
- D) Фильтрует файлы по подстроке пути

<details><summary>Ответ</summary>

**D.** Проверено в основах.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что произойдёт с файлом теста вне `include`?

- A) Не запустится
- B) Запустится с предупреждением
- C) Будет ошибка
- D) Запустится последним

<details><summary>Ответ</summary>

**A.** Молча игнорируется.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как объявить тип собственного матчера?

- A) `as any`
- B) Дополнить `Matchers` через `declare module "vitest"`
- C) Ничего не нужно
- D) Импортировать из jest

<details><summary>Ответ</summary>

**B.** Иначе `tsc` сообщит об ошибке.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Чем нужен `vi.unstubAllEnvs` в `afterEach`?

- A) Включает глобалы
- B) Создаёт моки
- C) Возвращает окружение между тестами
- D) Ускоряет тесты

<details><summary>Ответ</summary>

**C.** Иначе значение утечёт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Для чего `projects`?

- A) Менеджер пакетов
- B) Параллельные потоки
- C) Покрытие
- D) Именованные наборы тестов с отдельной конфигурацией

<details><summary>Ответ</summary>

**D.** Один запускают через `--project`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Проверяет ли vitest типы при запуске?

- A) Нет, типы стираются
- B) Да
- C) Только `strict`
- D) Только в CI

<details><summary>Ответ</summary>

**A.** Используйте `tsc --noEmit`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Когда выполняются `setupFiles`?

- A) Никогда
- B) Перед каждым файлом тестов
- C) Один раз на запуск
- D) После всех тестов

<details><summary>Ответ</summary>

**B.** Для разовой подготовки — `globalSetup`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему `vitest` без `run` в CI опасен?

- A) Не читает конфиг
- B) Падает всегда
- C) Остаётся в режиме наблюдения и не завершается
- D) Пропускает тесты

<details><summary>Ответ</summary>

**C.** Задача зависнет.
→ [Экспертная теория](expert.ru.md)

</details>
