---
title: "Квиз: 14 · SSR и Nuxt"
lang: ru
track: vue
kind: module
doc: quiz
slug: 14-ssr-and-nuxt
part: 3
tags: [vue, ssr, hydration, nuxt, ssg]
versions: "Vue 3.5; Nuxt 4.7"
status: draft
updated: 2027-01-01
---

# Квиз: 14 · SSR и Nuxt

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает гидратация?

- A) загружает данные
- B) подключает обработчики к готовым элементам
- C) создаёт HTML на сервере
- D) сжимает страницу

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Где выполнится `onMounted` при SSR?

- A) на сервере
- B) в браузере
- C) в обоих местах
- D) нигде

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Какой способ лучше для документации, которая меняется раз в неделю?

- A) SSR
- B) готовые файлы
- C) приложение в браузере
- D) любой одинаково

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему в Nuxt данные страницы берут через `useFetch`, а не `$fetch`?

- A) короче
- B) результат сервера передаётся браузеру, второго запроса нет
- C) `$fetch` устарел
- D) ради типов

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Страница видна, но кнопка не отвечает пару секунд. Почему?

<details>
<summary>Ответ</summary>


HTML уже пришёл, а JavaScript ещё загружается и оживляет страницу. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 В шаблоне `{{ new Date().toLocaleTimeString() }}`. Что будет?

- A) ничего
- B) расхождение при гидратации
- C) ошибка сервера
- D) время не покажется

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 `const user = ref(null)` на уровне модуля в SSR. Чем грозит?

- A) медленно
- B) один посетитель увидит данные другого
- C) не компилируется
- D) ничем

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему в JSON внутри `<script>` заменяют `<`?

- A) для сжатия
- B) строка `</script>` в данных закрыла бы тег
- C) так требует JSON
- D) для старых браузеров

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Как сделать кабинет без SSR, а страницу «О нас» — готовым файлом?

<details>
<summary>Ответ</summary>


`routeRules`: `'/account/**': { ssr: false }`, `'/about': { prerender: true }`. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Таймер запущен в `setup` и остановлен в `onUnmounted`. Что на сервере?

- A) всё верно
- B) утечка: `onUnmounted` там не вызывается
- C) таймер не запустится
- D) ошибка

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Чем платят за потоковую отправку?

<details>
<summary>Ответ</summary>


Код ответа и заголовки ушли до завершения страницы: сбой в середине уже не превратить в 500. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Как уменьшить работу при загрузке страницы с тяжёлыми отзывами внизу?

<details>
<summary>Ответ</summary>


Отложенная гидратация: `hydrateOnVisible` или `hydrate-on-visible` в Nuxt. → [Экспертная теория](expert.ru.md)


</details>
