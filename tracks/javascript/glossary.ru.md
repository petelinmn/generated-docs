---
title: "Словарь терминов: JavaScript"
lang: ru
track: javascript
kind: track
doc: glossary
slug: javascript
tags: [javascript, glossary]
versions: "ECMAScript 2025+, Node.js 24 LTS"
status: draft
updated: 2026-12-09
---

# Словарь терминов: JavaScript

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## ECMAScript

<!-- match: ECMAScript -->

Стандарт языка, реализацией которого является JavaScript. [Подробнее](modules/01-environment/basics.ru.md)

## Node.js

<!-- match: Node.js -->

Среда выполнения JavaScript вне браузера на движке V8. [Подробнее](modules/01-environment/basics.ru.md)

## V8

<!-- match: V8 -->

Движок JavaScript от Google, используемый в Chrome и Node.js. [Подробнее](modules/19-performance-and-memory/basics.ru.md)

## npm

<!-- match: npm -->

Менеджер пакетов и репозиторий библиотек JavaScript. [Подробнее](modules/01-environment/basics.ru.md)

## Примитив

<!-- match: примитив, примитива, примитивы, примитивов, primitive -->

Значение, не являющееся объектом: число, строка, boolean, `null`, `undefined`, symbol, bigint. [Подробнее](modules/02-types-and-values/basics.ru.md)

## Приведение типов

<!-- match: приведение типов, приведения типов, coercion -->

Автоматическое преобразование значения к другому типу, например в `1 + "2"`. [Подробнее](modules/02-types-and-values/basics.ru.md)

## Truthy и falsy

<!-- match: truthy, falsy -->

Как значение ведёт себя в условии: `0`, `""`, `null`, `undefined`, `NaN`, `false` ложны. [Подробнее](modules/02-types-and-values/basics.ru.md)

## Всплытие объявлений

<!-- match: hoisting, всплытие объявлений, всплытия объявлений, поднятие -->

Объявления обрабатываются до выполнения кода: `var` и функции доступны раньше строки объявления. [Подробнее](modules/03-scopes-and-hoisting/basics.ru.md)

## TDZ

<!-- match: TDZ, temporal dead zone, временная мёртвая зона, временной мёртвой зоне -->

Участок до объявления `let`/`const`, где обращение к переменной вызывает ошибку. [Подробнее](modules/03-scopes-and-hoisting/basics.ru.md)

## Область видимости

<!-- match: область видимости, области видимости, областей видимости -->

Часть кода, в которой видно имя переменной. [Подробнее](modules/03-scopes-and-hoisting/basics.ru.md)

## Замыкание

<!-- match: замыкание, замыкания, замыканий, замыканию, closure -->

Функция вместе с переменными окружения, где она создана. [Подробнее](modules/10-closures-and-functional/basics.ru.md)

## this

<!-- match: `this` -->

Объект, в контексте которого вызвана функция; зависит от способа вызова. Стрелочные функции берут его снаружи. [Подробнее](modules/04-functions/basics.ru.md)

## Стрелочная функция

<!-- match: стрелочная функция, стрелочные функции, стрелочных функций, arrow function -->

Краткая форма `x => x + 1` без собственных `this` и `arguments`. [Подробнее](modules/04-functions/basics.ru.md)

## Callback

<!-- match: callback, callbacks, колбэк, колбэка, колбэки, колбэков -->

Функция, переданная другой функции, чтобы та вызвала её позже. [Подробнее](modules/04-functions/basics.ru.md)

## Прототип

<!-- match: прототип, прототипа, прототипы, прототипов, прототипом, prototype -->

Объект, у которого ищут свойства, отсутствующие в самом объекте. [Подробнее](modules/05-objects-and-prototypes/basics.ru.md)

## Деструктуризация

<!-- match: деструктуризация, деструктуризации, деструктуризацию, destructuring -->

Извлечение частей объекта или массива в переменные: `const { a, b } = obj`. [Подробнее](modules/05-objects-and-prototypes/basics.ru.md)

## Поверхностная копия

<!-- match: поверхностная копия, поверхностной копии, поверхностную копию, shallow copy -->

Копируется только верхний уровень: вложенные объекты остаются общими. [Подробнее](modules/05-objects-and-prototypes/basics.ru.md)

## ES-модули

<!-- match: ESM, ES-модули, ES-модулей, ES-модуль -->

Стандартная система модулей языка с `import` и `export`. [Подробнее](modules/09-modules/basics.ru.md)

## CommonJS

<!-- match: CommonJS -->

Старая система модулей Node.js с `require` и `module.exports`. [Подробнее](modules/09-modules/basics.ru.md)

## Итератор

<!-- match: итератор, итератора, итераторы, итераторов, iterator -->

Объект с методом `next()`, выдающий значения по одному. [Подробнее](modules/11-iterators-and-generators/basics.ru.md)

## Генератор

<!-- match: генератор, генератора, генераторы, генераторов, generator, `function*` -->

Функция `function*`, приостанавливающаяся на `yield`. [Подробнее](modules/11-iterators-and-generators/basics.ru.md)

## Промис

<!-- match: промис, промиса, промисы, промисов, промисом, `Promise` -->

Объект будущего результата: ожидает, выполнен или отклонён. [Подробнее](modules/12-promises-and-async-await/basics.ru.md)

## async и await

<!-- match: `async`, `await`, async/await -->

Позволяют писать работу с промисами как последовательный код. [Подробнее](modules/12-promises-and-async-await/basics.ru.md)

## Event loop

<!-- match: event loop, цикл событий, цикла событий, цикле событий -->

Механизм, который берёт задачи из очередей и выполняет их по одной в одном потоке. [Подробнее](modules/13-event-loop-and-concurrency/basics.ru.md)

## Микрозадача

<!-- match: микрозадача, микрозадачи, микрозадач, микрозадачу, microtask -->

Задача с повышенным приоритетом (продолжения промисов): вся очередь выполняется до следующей макрозадачи. [Подробнее](modules/13-event-loop-and-concurrency/basics.ru.md)

## Worker

<!-- match: Web Worker, worker thread, worker threads, Worker -->

Отдельный поток выполнения JavaScript, обменивающийся сообщениями с основным. [Подробнее](modules/13-event-loop-and-concurrency/basics.ru.md)

## Stack trace

<!-- match: stack trace, stack traces, стек вызовов, стека вызовов -->

Список вызовов функций, приведших к текущему месту или ошибке. [Подробнее](modules/14-errors-and-debugging/basics.ru.md)

## Поток данных (stream)

<!-- match: stream, streams, поток данных, потоки данных, потоков данных -->

Обработка данных порциями по мере поступления, без загрузки всего в память. [Подробнее](modules/16-nodejs-files-streams-processes/basics.ru.md)

## Backpressure

<!-- match: backpressure, обратное давление, обратного давления -->

Сигнал «притормози»: получатель не успевает, и источник перестаёт подавать данные. [Подробнее](modules/16-nodejs-files-streams-processes/basics.ru.md)

## DOM

<!-- match: DOM -->

Дерево объектов страницы, через которое JavaScript читает и меняет документ. [Подробнее](modules/17-browser-dom-and-events/basics.ru.md)

## Всплытие события

<!-- match: всплытие, всплытия, всплывает, bubbling -->
<!-- in: modules/17-browser-dom-and-events -->

Событие передаётся от целевого элемента вверх по родителям. [Подробнее](modules/17-browser-dom-and-events/basics.ru.md)

## Делегирование событий

<!-- match: делегирование событий, делегирования событий, event delegation -->

Один обработчик на родителе вместо множества на потомках. [Подробнее](modules/17-browser-dom-and-events/basics.ru.md)

## Proxy

<!-- match: =Proxy -->

Обёртка, перехватывающая операции с объектом: чтение, запись, вызов. [Подробнее](modules/18-metaprogramming/basics.ru.md)

## Reflect

<!-- match: =Reflect -->

Встроенный объект с функциями стандартных операций над объектами. [Подробнее](modules/18-metaprogramming/basics.ru.md)

## Symbol

<!-- match: =Symbol, `Symbol` -->

Уникальный примитив, часто служащий ключом свойства без конфликтов имён. [Подробнее](modules/18-metaprogramming/basics.ru.md)

## Сборка мусора

<!-- match: сборка мусора, сборки мусора, сборщик мусора, сборщика мусора, garbage collection, GC -->

Автоматическое освобождение объектов, до которых больше нельзя добраться. [Подробнее](modules/19-performance-and-memory/basics.ru.md)

## Утечка памяти

<!-- match: утечка памяти, утечки памяти, утечек памяти, memory leak -->

Ненужные объекты остаются достижимыми, и память растёт. [Подробнее](modules/19-performance-and-memory/basics.ru.md)

## JIT

<!-- match: JIT -->

Компиляция часто выполняемого кода в машинный прямо во время работы. [Подробнее](modules/19-performance-and-memory/basics.ru.md)

## Debounce и throttle

<!-- match: debounce, throttle, throttling -->

Debounce вызывает функцию после паузы в событиях, throttle — не чаще заданного интервала. [Подробнее](modules/19-performance-and-memory/basics.ru.md)

## XSS

<!-- match: XSS -->

Внедрение чужого скрипта на страницу через непроверенные данные. [Подробнее](modules/20-security/basics.ru.md)

## CSRF

<!-- match: CSRF -->

Чужой сайт заставляет браузер пользователя выполнить запрос с его cookie. [Подробнее](modules/20-security/basics.ru.md)

## CORS

<!-- match: CORS -->

Правила, по которым сервер разрешает запросы из браузера с других источников. [Подробнее](modules/20-security/basics.ru.md)

## Prototype pollution

<!-- match: prototype pollution -->

Атака: через входные данные изменяют общий прототип всех объектов. [Подробнее](modules/20-security/basics.ru.md)

## Middleware

<!-- match: middleware -->

Функция в цепочке обработки HTTP-запроса. [Подробнее](modules/21-http-service/basics.ru.md)

## Zod

<!-- match: Zod -->

Библиотека описания схем и проверки данных во время выполнения. [Подробнее](libraries/zod/basics.ru.md)
