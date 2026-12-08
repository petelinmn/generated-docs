---
title: "Квиз: 15 · Производительность"
lang: ru
track: angular
kind: module
doc: quiz
slug: 15-performance
part: 3
tags: [angular, performance, defer, lazy-loading]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# Квиз: 15 · Производительность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `maximumError` в бюджетах:

- A) Включает ленивую загрузку
- B) Останавливает сборку
- C) Только пишет в лог
- D) Сжимает бандл

<details><summary>Ответ</summary>

**B.** Предупреждение — другое поле.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Триггер `@defer` без указания:

- A) `on immediate`
- B) `on interaction`
- C) `on idle`
- D) `on viewport`

<details><summary>Ответ</summary>

**C.** Когда браузер свободен.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `when ready()` стал `false` после показа. Что будет?

- A) Вернётся заглушка
- B) Блок пропадёт
- C) Ошибка
- D) Содержимое останется

<details><summary>Ответ</summary>

**D.** Триггер односторонний.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Список перезагружают новыми объектами с теми же `id`. Какой `track` сохранит DOM?

- A) `track u.id`
- B) `track u`
- C) `track Math.random()`
- D) Никакой

<details><summary>Ответ</summary>

**A.** Ключ не изменился.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Метод с тяжёлым расчётом в шаблоне:

- A) Не компилируется
- B) Выполняется при каждой проверке
- C) Выполняется один раз
- D) Кэшируется Angular

<details><summary>Ответ</summary>

**B.** Нужен `computed`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему компонент не вынесся из бандла, хотя он в `@defer`?

- A) У блока есть заглушка
- B) Включён OnPush
- C) Он используется и вне `@defer` в том же файле
- D) Он standalone

<details><summary>Ответ</summary>

**C.** Прямая ссылка делает импорт статическим.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `priority` у `NgOptimizedImage` ставят:

- A) Всем изображениям
- B) Изображениям в самом низу
- C) Только иконкам
- D) Главному крупному изображению экрана

<details><summary>Ответ</summary>

**D.** Это элемент LCP.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `ng.enableProfiling()` нужен, чтобы:

- A) Видеть дорожку Angular в панели Performance
- B) Ускорить приложение
- C) Уменьшить бандл
- D) Отключить проверку изменений

<details><summary>Ответ</summary>

**A.** Инструмент измерения.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Цена `PreloadAllModules`:

- A) Ничего
- B) Трафик на код, который может не понадобиться
- C) Больший начальный бандл
- D) Медленнее первая отрисовка из-за синхронной загрузки

<details><summary>Ответ</summary>

**B.** Загрузка идёт после навигации.
→ [Экспертная теория](expert.ru.md)

</details>
