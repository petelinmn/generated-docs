---
title: "Словарь терминов: Angular"
lang: ru
track: angular
kind: track
doc: glossary
slug: angular
tags: [angular, glossary]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-09
---

# Словарь терминов: Angular

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Компонент

<!-- match: =Component, ~компонент, ~компонента, ~компоненты, ~компонентов, ~компоненту, ~компонентом, ~компоненте -->

Класс с шаблоном и стилями, описывающий часть интерфейса; задаётся декоратором `@Component`. [Подробнее](modules/01-basics-and-cli/basics.ru.md)

## Angular CLI

<!-- match: angular cli, `ng`, `ng serve`, `ng build`, `ng generate` -->

Командная строка для создания проекта, сборки, запуска и генерации кода. [Подробнее](modules/01-basics-and-cli/basics.ru.md)

## Standalone-компонент

<!-- match: standalone, standalone-компонент, standalone-компонента, standalone-компоненты, standalone component, standalone components -->

Компонент, который сам перечисляет свои зависимости в `imports`, без `NgModule`. [Подробнее](modules/01-basics-and-cli/basics.ru.md)

## Шаблон

<!-- match: ~шаблон, ~шаблона, ~шаблоны, ~шаблонов, ~шаблону, ~шаблоном, ~шаблоне, ~template, ~templates -->

HTML компонента с привязками данных, управляющими блоками (`@if`, `@for`) и директивами. [Подробнее](modules/02-templates/basics.ru.md)

## Привязка данных

<!-- match: привязка данных, привязки данных, привязку данных, привязкой данных, data binding, property binding, event binding -->

Связь шаблона с классом: интерполяция `{{ }}`, свойства `[x]`, события `(x)`, двусторонняя `[(x)]`. [Подробнее](modules/02-templates/basics.ru.md)

## Блок управления потоком

<!-- match: control flow, `@if`, `@for`, `@switch`, `@defer`, управляющие блоки -->

Встроенный синтаксис шаблона для условий, циклов и отложенной загрузки; заменил `*ngIf` и `*ngFor`. [Подробнее](modules/02-templates/basics.ru.md)

## Сигнал

<!-- match: сигнал, сигнала, сигналы, сигналов, сигналу, сигналом, сигнале, signal, signals -->

Реактивное значение, которое уведомляет зависимых потребителей при изменении. [Подробнее](modules/03-signals/basics.ru.md)

## computed и effect

<!-- match: `computed`, `effect`, `linkedSignal`, computed-сигнал -->

`computed` вычисляет значение из других сигналов и кеширует его; `effect` запускает побочное действие при их изменении. [Подробнее](modules/03-signals/basics.ru.md)

## Input и Output

<!-- match: `input`, `output`, `@Input`, `@Output`, `model`, input-сигнал -->

Способ передать данные в компонент и получить события из него. [Подробнее](modules/04-component-interaction/basics.ru.md)

## Внедрение зависимостей

<!-- match: внедрение зависимостей, внедрения зависимостей, внедрению зависимостей, dependency injection, `inject` -->

Angular создаёт объекты-зависимости и передаёт их через конструктор или функцию `inject()`. [Подробнее](modules/05-dependency-injection/basics.ru.md)

## Провайдер

<!-- match: провайдер, провайдера, провайдеры, провайдеров, провайдеру, провайдером, provider, providers -->

Правило, по которому инжектор создаёт значение для токена. [Подробнее](modules/05-dependency-injection/basics.ru.md)

## Инжектор

<!-- match: инжектор, инжектора, инжекторы, инжекторов, инжектору, инжектором, injector, injectors -->

Контейнер зависимостей; инжекторы образуют иерархию (элемент → модуль → корень). [Подробнее](modules/05-dependency-injection/basics.ru.md)

## InjectionToken

<!-- match: injectiontoken -->

Ключ для зависимости, у которой нет класса (конфигурация, интерфейс). [Подробнее](modules/05-dependency-injection/basics.ru.md)

## Директива

<!-- match: директива, директивы, директив, директиве, директиву, директивой, directive, directives -->

Класс, который добавляет поведение элементу в шаблоне: атрибутные и структурные директивы. [Подробнее](modules/06-directives-and-pipes/basics.ru.md)

## Pipe

<!-- match: pipe, pipes, пайп, пайпа, пайпы, пайпов -->

Преобразует значение прямо в шаблоне: `{{ date | date }}`. [Подробнее](modules/06-directives-and-pipes/basics.ru.md)

## Маршрутизатор

<!-- match: маршрутизатор, маршрутизатора, маршрутизатору, router, роутер, роутера, маршрутизация -->

Сопоставляет URL с компонентами и управляет навигацией в одностраничном приложении. [Подробнее](modules/07-routing/basics.ru.md)

## Guard

<!-- match: guard, guards, `canactivate`, `canmatch`, гард, гарда, гарды -->

Функция, которая разрешает или запрещает переход по маршруту. [Подробнее](modules/07-routing/basics.ru.md)

## Resolver

<!-- match: resolver, resolvers, резолвер, резолвера -->

Загружает данные до активации маршрута. [Подробнее](modules/07-routing/basics.ru.md)

## Lazy loading

<!-- match: lazy loading, `loadcomponent`, `loadchildren`, ленивая загрузка, ленивой загрузки -->

Код маршрута загружается отдельным куском только при первом переходе. [Подробнее](modules/07-routing/basics.ru.md)

## HttpClient

<!-- match: httpclient -->

Сервис для HTTP-запросов, возвращающий Observable. [Подробнее](modules/08-http/basics.ru.md)

## Interceptor

<!-- match: interceptor, interceptors, интерсептор, интерсептора, интерсепторы -->

Функция, которая перехватывает каждый HTTP-запрос и ответ: токены, ошибки, кеш. [Подробнее](modules/08-http/basics.ru.md)

## Реактивные формы

<!-- match: реактивные формы, реактивных форм, реактивной формы, reactive forms, reactive form, `formgroup`, `formcontrol` -->

Формы, модель которых описана в коде (`FormGroup`, `FormControl`), а не в шаблоне. [Подробнее](modules/09-forms/basics.ru.md)

## Валидатор

<!-- match: валидатор, валидатора, валидаторы, валидаторов, валидатору, валидатором, validator, validators -->

Функция, проверяющая значение контрола и возвращающая ошибки или `null`. [Подробнее](modules/09-forms/basics.ru.md)

## Observable

<!-- match: observable, observables -->

Поток значений во времени; подписка запускает его, отписка останавливает. [Подробнее](modules/10-rxjs-in-angular/basics.ru.md)

## async pipe

<!-- match: `async`, async pipe -->

Подписывается на Observable в шаблоне и отписывается при уничтожении компонента. [Подробнее](modules/10-rxjs-in-angular/basics.ru.md)

## Zone.js

<!-- match: zone.js, ngzone -->

Библиотека, патчащая асинхронные API, чтобы Angular знал, когда запускать проверку изменений. [Подробнее](modules/12-change-detection/basics.ru.md)

## Обнаружение изменений

<!-- match: обнаружение изменений, обнаружения изменений, проверка изменений, change detection -->

Механизм, который обновляет DOM, когда изменились данные. [Подробнее](modules/12-change-detection/basics.ru.md)

## OnPush

<!-- match: onpush, `changedetectionstrategy` -->

Стратегия, при которой компонент проверяется только при смене входов, событии или сигнале. [Подробнее](modules/12-change-detection/basics.ru.md)

## Zoneless

<!-- match: zoneless -->

Режим без Zone.js: проверку изменений запускают сигналы и события. [Подробнее](modules/12-change-detection/basics.ru.md)

## NgRx

<!-- match: ngrx, signalstore -->

Библиотека управления состоянием на основе потока действий и редьюсеров; есть вариант SignalStore. [Подробнее](modules/11-state-management/basics.ru.md)

## TestBed

<!-- match: testbed, `componentfixture` -->

Инструмент настройки тестового модуля Angular и создания компонентов в тестах. [Подробнее](modules/13-testing/basics.ru.md)

## ViewEncapsulation

<!-- match: viewencapsulation, shadow dom, инкапсуляция стилей -->

Определяет, как стили компонента изолируются от остальной страницы. [Подробнее](modules/14-styling-and-animations/basics.ru.md)

## SSR и гидратация

<!-- match: =SSR, гидратация, гидратации, hydration, серверный рендеринг -->

Сервер отдаёт готовый HTML, а браузер «оживляет» его, не перерисовывая DOM. [Подробнее](modules/16-ssr-and-hydration/basics.ru.md)

## Динамический компонент

<!-- match: динамический компонент, динамического компонента, динамические компоненты, `ngcomponentoutlet`, `viewcontainerref`, dynamic component -->

Компонент, создаваемый во время выполнения, а не прописанный в шаблоне. [Подробнее](modules/17-dynamic-components-and-advanced-di/basics.ru.md)

## XSS

<!-- match: =XSS, `domsanitizer` -->

Внедрение скрипта на страницу; Angular по умолчанию очищает значения в шаблоне. [Подробнее](modules/18-security/basics.ru.md)

## AOT

<!-- match: =AOT, ivy -->

Компиляция шаблонов на этапе сборки, а не в браузере; Ivy — текущий компилятор и рантайм. [Подробнее](modules/20-internals-and-migration/basics.ru.md)
