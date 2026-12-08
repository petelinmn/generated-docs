---
title: "Квиз: 12 · Обнаружение изменений"
lang: ru
track: angular
kind: module
doc: quiz
slug: 12-change-detection
part: 2
tags: [angular, change-detection, zoneless, signals]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Квиз: 12 · Обнаружение изменений

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что из этого уведомляет Angular?

- A) `addEventListener` вручную
- B) `count.set(1)` для сигнала из шаблона
- C) `this.n++` в промисе
- D) `list.push(x)`

<details><summary>Ответ</summary>

**B.** Сигнал отслеживается.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Стратегия компонента по умолчанию в Angular 22:

- A) Manual
- B) Always
- C) OnPush
- D) Eager

<details><summary>Ответ</summary>

**C.** Изменено в этой версии.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `user().name = 'B'`, где `user` — сигнал-вход дочернего. Результат:

- A) Обновится
- B) Ошибка компиляции
- C) Пересоздастся
- D) Дочерний не обновится

<details><summary>Ответ</summary>

**D.** Ссылка та же.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Сигнал читает только один из двух соседних компонентов. После `set` выполнится шаблон:

- A) Только читающего
- B) Обоих
- C) Всего дерева
- D) Никакого

<details><summary>Ответ</summary>

**A.** Обновляются читатели.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Сразу после `items.set(...)` количество `li` в DOM:

- A) Не определено
- B) Прежнее
- C) Новое
- D) Ноль

<details><summary>Ответ</summary>

**B.** DOM меняется при проверке.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Зачем `markForCheck`?

- A) Сбросить кэш
- B) Включить zone.js
- C) Сообщить, что изменилось обычное поле
- D) Немедленно перерисовать

<details><summary>Ответ</summary>

**C.** Помечает, проверка позже.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Сигнал изменён у компонента после `cdr.detach()`:

- A) Обновится как обычно
- B) Ошибка
- C) Компонент уничтожится
- D) Экран не обновится до ручной проверки

<details><summary>Ответ</summary>

**D.** Представление вне дерева.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Геттер возвращает каждый раз новое число в `Eager`-компоненте. В режиме разработки:

- A) NG0100
- B) Бесконечную отрисовку без ошибки
- C) Ничего
- D) NG0950

<details><summary>Ответ</summary>

**A.** Повторная проверка нашла разницу.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что происходит с `NgZone.onStable` без zone.js?

- A) Работает как раньше
- B) Не срабатывает
- C) Срабатывает после каждой проверки
- D) Бросает исключение

<details><summary>Ответ</summary>

**B.** Используйте `afterNextRender`.
→ [Экспертная теория](expert.ru.md)

</details>
