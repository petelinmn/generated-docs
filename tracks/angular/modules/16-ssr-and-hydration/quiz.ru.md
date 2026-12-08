---
title: "Квиз: 16 · SSR и гидратация"
lang: ru
track: angular
kind: module
doc: quiz
slug: 16-ssr-and-hydration
part: 3
tags: [angular, ssr, hydration, prerendering]
versions: "Angular 22.3; Angular SSR 22.3"
status: draft
updated: 2026-12-08
---

# Квиз: 16 · SSR и гидратация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что даёт SSR пользователю?

- A) Автоматический кеш в браузере
- B) Готовый HTML до загрузки приложения
- C) Меньший объём JavaScript
- D) Работу без сервера

<details><summary>Ответ</summary>

**B.** Код всё равно загружается.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `RenderMode.Prerender` формирует HTML:

- A) В браузере
- B) При первом посещении
- C) Во время сборки
- D) На каждый запрос

<details><summary>Ответ</summary>

**C.** Это статическая генерация.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как включить гидратацию?

- A) `provideRouter()`
- B) `hydrate: true` в компоненте
- C) `ngSkipHydration`
- D) `provideClientHydration()`

<details><summary>Ответ</summary>

**D.** Провайдер приложения.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `width = window.innerWidth` в поле компонента при SSR:

- A) Ошибка `window is not defined`
- B) Значение 0
- C) Значение клиента
- D) Поле пропустится

<details><summary>Ответ</summary>

**A.** На сервере нет `window`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Без `provideClientHydration` клиент:

- A) Показывает пустую страницу навсегда
- B) Строит DOM заново
- C) Переиспользует узлы
- D) Не запускается

<details><summary>Ответ</summary>

**B.** Серверные узлы заменяются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Клиентский шаблон отличается от серверного. Результат:

- A) Предупреждение компилятора
- B) Повторный запрос страницы
- C) Ошибка гидратации
- D) Тихое исправление

<details><summary>Ответ</summary>

**C.** Деревья должны совпадать.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем передаётся кеш HTTP в HTML?

- A) Чтобы работать офлайн
- B) Для поисковиков
- C) Чтобы скрыть API
- D) Чтобы клиент не повторял запрос

<details><summary>Ответ</summary>

**D.** Ответ уже получен сервером.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Сервер отвечает `Header "host" ... is not allowed`. Что сделать?

- A) Разрешить имя хоста
- B) Отключить SSR
- C) Добавить `ngSkipHydration`
- D) Сменить режим на `Prerender`

<details><summary>Ответ</summary>

**A.** Защита от SSRF.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `@defer (on idle; hydrate never)` означает:

- A) Блок рендерится только в браузере
- B) Серверный HTML остаётся статичным при первой загрузке
- C) Блок никогда не показывается
- D) Блок грузится сразу

<details><summary>Ответ</summary>

**B.** Интерактивность не подключается.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему опасна изменяемая переменная уровня модуля на сервере?

- A) Она обнуляется на каждый рендер
- B) Она попадает в бандл дважды
- C) Она общая для всех запросов
- D) Она не компилируется

<details><summary>Ответ</summary>

**C.** Один процесс обслуживает всех.
→ [Экспертная теория](expert.ru.md)

</details>
