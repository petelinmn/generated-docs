---
title: "Квиз: непрерывное профилирование"
lang: ru
track: observability
kind: module
doc: quiz
slug: 14-profiling
part: 3
tags: [observability, profiling, cpu, memory, flame-graph]
status: draft
updated: 2026-12-16
---

# Квиз: непрерывное профилирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько раз вызвана нормализация в медленной версии?

- A) 1000
- B) 900
- C) 100
- D) 500 500

<details><summary>Ответ</summary>

**D.** Список на каждом шаге.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что показал `tracemalloc`?

- A) Строку с ростом памяти
- B) Загрузку CPU
- C) Сеть
- D) Диск

<details><summary>Ответ</summary>

**A.** Разница снимков.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что выделило больше в .NET?

- A) Ничего
- B) Конкатенация
- C) `StringBuilder`
- D) Одинаково

<details><summary>Ответ</summary>

**B.** 24 540 против 26 КиБ.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Зачем профилировать?

- A) Хранить логи
- B) Настроить алерты
- C) Найти дорогой код
- D) Заменить тесты

<details><summary>Ответ</summary>

**C.** Где расход.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что значит ширина на flame graph?

- A) Время начала
- B) Число строк
- C) Версию
- D) Долю сэмплов

<details><summary>Ответ</summary>

**D.** Не хронология.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Плюс сэмплирующего профилировщика?

- A) Малые накладные расходы
- B) Точное число вызовов
- C) Видит всё
- D) Не нужен доступ

<details><summary>Ответ</summary>

**A.** Подходит продакшену.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Запрос медленный, CPU свободен. Что смотреть?

- A) Число метрик
- B) Трассы и wall-clock профиль
- C) Только CPU-профиль
- D) Размер бинарника

<details><summary>Ответ</summary>

**B.** Ожидание.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как исправить медленную функцию примера?

- A) Увеличить память
- B) Убрать `strip`
- C) Хранить ключи в `set`
- D) Добавить поток

<details><summary>Ответ</summary>

**C.** Как в быстрой.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему `cProfile` искажает время?

- A) Выключает GC
- B) Работает только в Linux
- C) Меняет алгоритм
- D) Перехватывает каждый вызов

<details><summary>Ответ</summary>

**D.** Накладные расходы.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что нельзя увидеть в heap-снимке?

- A) Историю уже освобождённого
- B) Крупные объекты
- C) Типы
- D) Количество

<details><summary>Ответ</summary>

**A.** Нужен профиль выделений.
→ [Экспертная](expert.ru.md)

</details>
