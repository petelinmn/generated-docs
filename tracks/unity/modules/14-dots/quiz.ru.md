---
title: "Квиз: DOTS"
lang: ru
track: unity
kind: module
doc: quiz
slug: 14-dots
part: 3
tags: [unity, dots, ecs, job-system, burst]
status: draft
updated: 2026-12-16
---

# Квиз: DOTS

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что хранит компонент в ECS?

- A) Только методы
- B) Сцену
- C) Шейдер
- D) Данные

<details><summary>Ответ</summary>

**D.** Логика в системах.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Почему плотные массивы быстрее?

- A) Локальность кэша
- B) Меньше типов
- C) Они на диске
- D) Без GC всегда

<details><summary>Ответ</summary>

**A.** Кэш-линии.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что делает Burst?

- A) Шлёт пакеты
- B) Компилирует в быстрый код
- C) Рисует
- D) Хранит сцены

<details><summary>Ответ</summary>

**B.** Компилятор.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что с результатом в модели?

- A) Ошибка
- B) Случайный
- C) Одинаковый
- D) Разный

<details><summary>Ответ</summary>

**C.** Отличается лишь скорость.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Когда вызывать `Complete`?

- A) Сразу
- B) Никогда
- C) В `Awake`
- D) Как можно позже

<details><summary>Ответ</summary>

**D.** Дать потокам работать.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что нельзя в Burst job?

- A) Управляемые объекты
- B) Числа
- C) `NativeArray`
- D) Структуры

<details><summary>Ответ</summary>

**A.** Ограничение.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Кто освобождает `NativeArray`?

- A) Никто не нужен
- B) Код через `Dispose`
- C) GC
- D) Редактор

<details><summary>Ответ</summary>

**B.** Нативная память.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что объединяет сущности архетипа?

- A) Один слой
- B) Одна сцена
- C) Один набор компонентов
- D) Одно имя

<details><summary>Ответ</summary>

**C.** Чанки.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Чем дорого добавление компонента?

- A) Компиляция
- B) Диск
- C) Сеть
- D) Перенос в другой архетип

<details><summary>Ответ</summary>

**D.** Структурное изменение.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Зачем `[ReadOnly]`?

- A) Позволить параллельное чтение
- B) Ускорить диск
- C) Защитить от Git
- D) Для UI

<details><summary>Ответ</summary>

**A.** Система безопасности.
→ [Экспертная](expert.ru.md)

</details>
