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

## 1. 🟢 `RenderMode.Prerender` формирует HTML:

- A) При первом посещении
- B) Во время сборки
- C) На каждый запрос
- D) В браузере

<details><summary>Ответ</summary>

**B.** Это статическая генерация.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как включить гидратацию?

- A) `hydrate: true` в компоненте
- B) `ngSkipHydration`
- C) `provideClientHydration()`
- D) `provideRouter()`

<details><summary>Ответ</summary>

**C.** Провайдер приложения.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 `width = window.innerWidth` в поле компонента при SSR:

- A) Значение 0
- B) Значение клиента
- C) Поле пропустится
- D) Ошибка `window is not defined`

<details><summary>Ответ</summary>

**D.** На сервере нет `window`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Без `provideClientHydration` клиент:

- A) Строит DOM заново
- B) Переиспользует узлы
- C) Не запускается
- D) Показывает пустую страницу навсегда

<details><summary>Ответ</summary>

**A.** Серверные узлы заменяются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Клиентский шаблон отличается от серверного. Результат:

- A) Повторный запрос страницы
- B) Ошибка гидратации
- C) Тихое исправление
- D) Предупреждение компилятора

<details><summary>Ответ</summary>

**B.** Деревья должны совпадать.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Зачем передаётся кеш HTTP в HTML?

- A) Для поисковиков
- B) Чтобы скрыть API
- C) Чтобы клиент не повторял запрос
- D) Чтобы работать офлайн

<details><summary>Ответ</summary>

**C.** Ответ уже получен сервером.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Сервер отвечает `Header "host" ... is not allowed`. Что сделать?

- A) Отключить SSR
- B) Добавить `ngSkipHydration`
- C) Сменить режим на `Prerender`
- D) Разрешить имя хоста

<details><summary>Ответ</summary>

**D.** Защита от SSRF.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 `@defer (on idle; hydrate never)` означает:

- A) Серверный HTML остаётся статичным при первой загрузке
- B) Блок никогда не показывается
- C) Блок грузится сразу
- D) Блок рендерится только в браузере

<details><summary>Ответ</summary>

**A.** Интерактивность не подключается.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Почему опасна изменяемая переменная уровня модуля на сервере?

- A) Она попадает в бандл дважды
- B) Она общая для всех запросов
- C) Она не компилируется
- D) Она обнуляется на каждый рендер

<details><summary>Ответ</summary>

**B.** Один процесс обслуживает всех.
→ [Экспертная теория](expert.ru.md)

</details>
