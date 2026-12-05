---
title: "Квиз: Производительность компилятора"
lang: ru
track: typescript
kind: module
doc: quiz
slug: 20-compiler-performance
part: 3
tags: [typescript,performance,extended-diagnostics,incremental,isolated-declarations,project-references,skip-lib-check]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Квиз: Производительность компилятора

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой флаг печатает число файлов, строк, типов и инстанцирований?

- A) `--init`
- B) `--extendedDiagnostics`
- C) `--listFiles`
- D) `--showConfig`

<details><summary>Ответ</summary>

**B.** Также выводит время и память.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Почему в проекте из одной строки десятки тысяч строк деклараций?

- A) Из-за `strict`
- B) Из-за `target`
- C) Подключаются встроенные `lib` (включая DOM)
- D) Это ошибка компилятора

<details><summary>Ответ</summary>

**C.** `lib: ["es2023"]` сокращает их.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что хранится в файле `.tsbuildinfo`?

- A) Скомпилированный JavaScript
- B) Логи
- C) Ключи
- D) Сведения для инкрементальной проверки

<details><summary>Ответ</summary>

**D.** Следующий запуск проверит только изменившееся.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `skipLibCheck: true`?

- A) Пропускает проверку `.d.ts`
- B) Отключает `strict`
- C) Удаляет `lib`
- D) Пропускает `.ts`

<details><summary>Ответ</summary>

**A.** Ошибки в декларациях становятся невидимыми.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что показывает рост счётчика Instantiations?

- A) Больше тестов
- B) Больше подстановок параметров в обобщённые типы
- C) Больше файлов
- D) Больше памяти диска

<details><summary>Ответ</summary>

**B.** Типичный признак тяжёлых рекурсивных типов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Сколько членов в `` `${L}${L}${L}${L}` `` при 10 вариантах `L`?

- A) 100
- B) 1 000
- C) 10 000
- D) 40

<details><summary>Ответ</summary>

**C.** 10⁴ — декартово произведение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что требует `isolatedDeclarations`?

- A) Отсутствие экспорта
- B) Только `any`
- C) Единственный файл
- D) Явные типы у экспортируемого

<details><summary>Ответ</summary>

**D.** Тогда `.d.ts` строится по одному файлу.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какую задачу решают project references для скорости?

- A) Пересобираются только затронутые проекты
- B) Ускоряют `npm install`
- C) Включают кэш браузера
- D) Отключают проверку

<details><summary>Ответ</summary>

**A.** `tsc -b` пропускает актуальные проекты.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему сложные типы в публичном API особенно дороги?

- A) Из-за `skipLibCheck`
- B) Их проверку повторяет каждый пользователь библиотеки
- C) Они запрещены в `.d.ts`
- D) Они нарушают `strict`

<details><summary>Ответ</summary>

**B.** Цена умножается.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему при сравнении скорости лучше смотреть на счётчики, а не на время?

- A) Время не измеряется
- B) Счётчики точнее по секундам
- C) Время меняется от запуска к запуску
- D) Счётчики быстрее печатаются

<details><summary>Ответ</summary>

**C.** Types и Instantiations воспроизводимы.
→ [Экспертная теория](expert.ru.md)

</details>
