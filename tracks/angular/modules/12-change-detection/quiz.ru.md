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

## 1. 🟢 `this.title = 'x'` внутри `setTimeout` в zoneless-приложении:

- A) Обновится через секунду
- B) Экран не обновится
- C) Обновится сразу
- D) Будет ошибка

<details><summary>Ответ</summary>

**B.** Нет уведомления.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что из этого уведомляет Angular?

- A) `list.push(x)`
- B) `addEventListener` вручную
- C) `count.set(1)` для сигнала из шаблона
- D) `this.n++` в промисе

<details><summary>Ответ</summary>

**C.** Сигнал отслеживается.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Стратегия компонента по умолчанию в Angular 22:

- A) Eager
- B) Manual
- C) Always
- D) OnPush

<details><summary>Ответ</summary>

**D.** Изменено в этой версии.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `user().name = 'B'`, где `user` — сигнал-вход дочернего. Результат:

- A) Дочерний не обновится
- B) Обновится
- C) Ошибка компиляции
- D) Пересоздастся

<details><summary>Ответ</summary>

**A.** Ссылка та же.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Сигнал читает только один из двух соседних компонентов. После `set` выполнится шаблон:

- A) Никакого
- B) Только читающего
- C) Обоих
- D) Всего дерева

<details><summary>Ответ</summary>

**B.** Обновляются читатели.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Сразу после `items.set(...)` количество `li` в DOM:

- A) Ноль
- B) Не определено
- C) Прежнее
- D) Новое

<details><summary>Ответ</summary>

**C.** DOM меняется при проверке.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем `markForCheck`?

- A) Немедленно перерисовать
- B) Сбросить кэш
- C) Включить zone.js
- D) Сообщить, что изменилось обычное поле

<details><summary>Ответ</summary>

**D.** Помечает, проверка позже.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Сигнал изменён у компонента после `cdr.detach()`:

- A) Экран не обновится до ручной проверки
- B) Обновится как обычно
- C) Ошибка
- D) Компонент уничтожится

<details><summary>Ответ</summary>

**A.** Представление вне дерева.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Геттер возвращает каждый раз новое число в `Eager`-компоненте. В режиме разработки:

- A) NG0950
- B) NG0100
- C) Бесконечную отрисовку без ошибки
- D) Ничего

<details><summary>Ответ</summary>

**B.** Повторная проверка нашла разницу.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что происходит с `NgZone.onStable` без zone.js?

- A) Бросает исключение
- B) Работает как раньше
- C) Не срабатывает
- D) Срабатывает после каждой проверки

<details><summary>Ответ</summary>

**C.** Используйте `afterNextRender`.
→ [Экспертная теория](expert.ru.md)

</details>
