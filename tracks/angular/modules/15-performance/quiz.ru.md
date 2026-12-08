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

## 1. 🟢 Как вынести страницу из начального бандла?

- A) `track $index`
- B) `loadComponent` в маршруте
- C) `component` в маршруте
- D) `ChangeDetectionStrategy.Eager`

<details><summary>Ответ</summary>

**B.** Динамический импорт даёт чанк.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `maximumError` в бюджетах:

- A) Сжимает бандл
- B) Включает ленивую загрузку
- C) Останавливает сборку
- D) Только пишет в лог

<details><summary>Ответ</summary>

**C.** Предупреждение — другое поле.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Триггер `@defer` без указания:

- A) `on viewport`
- B) `on immediate`
- C) `on interaction`
- D) `on idle`

<details><summary>Ответ</summary>

**D.** Когда браузер свободен.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `when ready()` стал `false` после показа. Что будет?

- A) Содержимое останется
- B) Вернётся заглушка
- C) Блок пропадёт
- D) Ошибка

<details><summary>Ответ</summary>

**A.** Триггер односторонний.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Список перезагружают новыми объектами с теми же `id`. Какой `track` сохранит DOM?

- A) Никакой
- B) `track u.id`
- C) `track u`
- D) `track Math.random()`

<details><summary>Ответ</summary>

**B.** Ключ не изменился.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Метод с тяжёлым расчётом в шаблоне:

- A) Кэшируется Angular
- B) Не компилируется
- C) Выполняется при каждой проверке
- D) Выполняется один раз

<details><summary>Ответ</summary>

**C.** Нужен `computed`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему компонент не вынесся из бандла, хотя он в `@defer`?

- A) Он standalone
- B) У блока есть заглушка
- C) Включён OnPush
- D) Он используется и вне `@defer` в том же файле

<details><summary>Ответ</summary>

**D.** Прямая ссылка делает импорт статическим.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `priority` у `NgOptimizedImage` ставят:

- A) Главному крупному изображению экрана
- B) Всем изображениям
- C) Изображениям в самом низу
- D) Только иконкам

<details><summary>Ответ</summary>

**A.** Это элемент LCP.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `ng.enableProfiling()` нужен, чтобы:

- A) Отключить проверку изменений
- B) Видеть дорожку Angular в панели Performance
- C) Ускорить приложение
- D) Уменьшить бандл

<details><summary>Ответ</summary>

**B.** Инструмент измерения.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Цена `PreloadAllModules`:

- A) Медленнее первая отрисовка из-за синхронной загрузки
- B) Ничего
- C) Трафик на код, который может не понадобиться
- D) Больший начальный бандл

<details><summary>Ответ</summary>

**C.** Загрузка идёт после навигации.
→ [Экспертная теория](expert.ru.md)

</details>
