---
title: "Квиз: 07 · Маршрутизация"
lang: ru
track: vue
kind: module
doc: quiz
slug: 07-routing
part: 2
tags: [vue, vue-router, routing, navigation-guard, lazy-loading]
versions: "Vue 3.5; Vue Router 5.7"
status: draft
updated: 2027-01-01
---

# Квиз: 07 · Маршрутизация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `RouterView`?

- A) создаёт ссылку
- B) показывает компонент текущего маршрута
- C) хранит таблицу маршрутов
- D) загружает данные

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Адрес `/products/7?sort=price`. Где `7` и где `price`?

- A) оба в `params`
- B) `7` — в `params`, `price` — в `query`
- C) `7` — в `query`, `price` — в `params`
- D) оба в `hash`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему `route.params.id === 7` ложно для `/products/7`?

- A) параметры приходят строками
- B) нужен `.value`
- C) параметр ещё не загружен
- D) нужен `props: true`

<details>
<summary>Ответ</summary>


**A.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чем плох `<a href="/cart">` внутри приложения?

- A) не работает
- B) страница загружается заново, состояние теряется
- C) не виден поисковым системам
- D) ничем

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Открыт `/products/99`, товара нет. Сработает ли маршрут «не найдено»?

<details>
<summary>Ответ</summary>


Нет: адрес подходит к `/products/:id`. Отсутствие товара показывает сама страница. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Данные грузятся в `onMounted`. Переход с товара 1 на товар 2 показывает старый товар. Почему?

- A) кеш браузера
- B) компонент переиспользован
- C) забыт `await`
- D) ошибка маршрута

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Где хранить номер страницы списка?

- A) в `ref`
- B) в `localStorage`
- C) в `query`
- D) в `meta`

<details>
<summary>Ответ</summary>


**C.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 `/products/2` открывается по ссылке, но после обновления страницы — 404. Что исправить?

- A) таблицу маршрутов
- B) сервер: отдавать `index.html` на неизвестные пути
- C) добавить `key`
- D) включить ленивую загрузку

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Чем опасно `router.push(route.query.next)` и похожие переходы после входа?

<details>
<summary>Ответ</summary>


Значение пришло из чужой ссылки: без проверки им можно увести на посторонний сайт или страницу. Принимается только внутренний путь. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Маршрут `/products/:id` записан раньше `/products/new`. Что откроется для `/products/new`?

- A) первый по порядку
- B) `new`: он точнее
- C) ошибка
- D) оба

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 После `await router.push('/list')` показывают «Сохранено». Почему сообщение может быть неверным?

<details>
<summary>Ответ</summary>


Охранник мог отменить переход: `push` не бросает исключение, а возвращает сбой. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Сменился только `?tab=2`. Вызовется ли `beforeEnter`?

<details>
<summary>Ответ</summary>


Нет, но `beforeEach`, `beforeResolve` и `afterEach` — да. → [Экспертная теория](expert.ru.md)


</details>
