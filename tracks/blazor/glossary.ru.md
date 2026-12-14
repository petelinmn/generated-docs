---
title: "Словарь терминов: Blazor"
lang: ru
track: blazor
kind: track
doc: glossary
slug: blazor
tags: [blazor, glossary]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Словарь терминов: Blazor

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Компонент

<!-- match: ~компонент, ~компонента, ~компоненты, ~компонентов, ~компоненту, ~компонентом, ~компоненте, =Component -->

Кусок интерфейса со своей разметкой и поведением: файл `.razor`, из которого компилятор делает класс. [Подробнее](modules/02-components-and-razor/basics.ru.md)

## Razor

<!-- match: =Razor -->

Синтаксис, в котором C# вставляется в HTML через символ `@`. [Подробнее](modules/02-components-and-razor/basics.ru.md)

## Режим отрисовки

<!-- match: режим отрисовки, режима отрисовки, режиме отрисовки, режимы отрисовки, режимов отрисовки, render mode, `@rendermode` -->

Где и как выполняется компонент: статически на сервере, интерактивно на сервере, в WebAssembly или Auto. [Подробнее](modules/01-first-app/advanced.ru.md)

## Пререндеринг

<!-- match: пререндеринг, пререндеринга, пререндеринге, prerendering, prerender -->

Первая отрисовка компонента в HTML на сервере до того, как он станет интерактивным. [Подробнее](modules/01-first-app/advanced.ru.md)

## Circuit

<!-- match: circuit, circuit-а -->

Состояние одного пользователя в Interactive Server: компоненты в памяти сервера и соединение с браузером. [Подробнее](modules/01-first-app/advanced.ru.md)

## WebAssembly

<!-- match: webassembly, wasm -->

Формат байт-кода, который выполняется в браузере; в нём работает .NET на стороне клиента. [Подробнее](modules/01-first-app/basics.ru.md)

## SignalR

<!-- match: =SignalR -->

Библиотека ASP.NET Core для двусторонней связи в реальном времени; по ней работает Interactive Server. [Подробнее](modules/01-first-app/advanced.ru.md)

## RenderFragment

<!-- match: =RenderFragment, `ChildContent` -->

Делегат с куском разметки; так родитель передаёт компоненту вложенное содержимое. [Подробнее](modules/02-components-and-razor/basics.ru.md)

## Splatting атрибутов

<!-- match: splatting, `CaptureUnmatchedValues`, `@attributes` -->

Сбор необъявленных атрибутов в словарь и перенос их на HTML-элемент. [Подробнее](modules/02-components-and-razor/advanced.ru.md)

## CSS isolation

<!-- match: css isolation, `::deep` -->

Стили из `Name.razor.css`, которые действуют только на свой компонент. [Подробнее](modules/02-components-and-razor/advanced.ru.md)

## Привязка данных

<!-- match: привязка данных, привязки данных, привязку данных, двусторонняя привязка, `@bind` -->

Связь поля компонента с элементом ввода в обе стороны. [Подробнее](modules/03-data-binding-and-events/basics.ru.md)

## EventCallback

<!-- match: =EventCallback -->

Тип параметра-события, который после вызова перерисовывает получателя. [Подробнее](modules/03-data-binding-and-events/advanced.ru.md)

## Диспетчер рендерера

<!-- match: диспетчер, диспетчера, диспетчере, dispatcher, `InvokeAsync` -->

Контекст синхронизации Blazor: весь код компонента выполняется в нём по очереди. [Подробнее](modules/03-data-binding-and-events/expert.ru.md)

## Каскадное значение

<!-- match: каскадное значение, каскадного значения, каскадные значения, каскадных значений, `CascadingValue`, `CascadingParameter` -->

Значение, которое предок передаёт всему поддереву без параметров на каждом уровне. [Подробнее](modules/04-component-composition/basics.ru.md)

## Обобщённый компонент

<!-- match: обобщённый компонент, обобщённые компоненты, `@typeparam` -->

Компонент с параметром типа, например таблица для любых записей. [Подробнее](modules/04-component-composition/basics.ru.md)

## Жизненный цикл

<!-- match: жизненный цикл, жизненного цикла, `OnInitialized`, `OnInitializedAsync`, `OnParametersSet`, `OnAfterRender` -->

Последовательность методов от получения параметров до освобождения компонента. [Подробнее](modules/05-lifecycle/basics.ru.md)

## Маршрутизация

<!-- match: маршрутизация, маршрутизации, маршрутизатор, `Router`, `@page` -->

Выбор страницы по адресу и заполнение её параметров. [Подробнее](modules/06-routing-and-navigation/basics.ru.md)

## Макет

<!-- match: макет, макета, макете, макеты, `LayoutComponentBase`, `@layout` -->

Компонент с общей частью страниц; страница отрисовывается на месте `@Body`. [Подробнее](modules/06-routing-and-navigation/basics.ru.md)

## Улучшенная навигация

<!-- match: улучшенная навигация, улучшенной навигации, enhanced navigation -->

Переход без полной перезагрузки: новый HTML запрашивается и накладывается на текущий DOM. [Подробнее](modules/06-routing-and-navigation/expert.ru.md)

## EditContext

<!-- match: =EditContext -->

Объект формы: модель, изменённые поля и сообщения проверки. [Подробнее](modules/07-forms-and-validation/advanced.ru.md)

## CSRF

<!-- match: =CSRF, `UseAntiforgery` -->

Атака, при которой чужой сайт отправляет запрос от имени вошедшего пользователя. [Подробнее](modules/07-forms-and-validation/expert.ru.md)

## Контейнер состояния

<!-- match: контейнер состояния, контейнеры состояния, state container -->

Сервис с данными и событием об изменении, на которое подписываются компоненты. [Подробнее](modules/09-dependency-injection-and-state/basics.ru.md)

## Потоковая отрисовка

<!-- match: потоковая отрисовка, потоковой отрисовки, потоковую отрисовку, `StreamRendering` -->

Статический ответ по частям: сначала заглушка, потом готовая разметка. [Подробнее](modules/10-data-and-http/advanced.ru.md)

## JavaScript interop

<!-- match: js interop, javascript interop, `IJSRuntime`, `JSInvokable` -->

Вызовы JavaScript из C# и обратно. [Подробнее](modules/11-js-interop/basics.ru.md)

## ClaimsPrincipal

<!-- match: =ClaimsPrincipal, `ClaimsIdentity` -->

Пользователь в .NET: набор утверждений (claims) о нём. [Подробнее](modules/12-authentication/expert.ru.md)

## Граница ошибок (error boundary)

<!-- match: ErrorBoundary, error boundary, граница ошибок, границы ошибок, границу ошибок, границей ошибок -->

Компонент, который показывает запасную разметку вместо потомка, бросившего исключение. [Подробнее](modules/13-error-handling-and-logging/basics.ru.md)

## bUnit

<!-- match: bUnit -->

Библиотека, которая рендерит компоненты Blazor в тестах без браузера. [Подробнее](modules/14-testing-bunit/basics.ru.md)

## Виртуализация списка

<!-- match: `Virtualize`, виртуализация, виртуализацию, виртуализации -->

Рендеринг только видимой части длинного списка. [Подробнее](modules/15-rendering-performance/advanced.ru.md)

## Trimming

<!-- match: trimming, Trimming -->

Удаление неиспользуемого кода при публикации, чтобы уменьшить приложение. [Подробнее](modules/16-webassembly-in-depth/expert.ru.md)

## AOT-компиляция

<!-- match: AOT -->

Компиляция кода в машинный (для браузера — в WebAssembly) до запуска, а не во время работы. [Подробнее](modules/16-webassembly-in-depth/expert.ru.md)

## Sticky sessions

<!-- match: sticky sessions, Sticky sessions, привязка сессии, привязки сессии, привязку сессии -->

Балансировщик направляет запросы одного клиента на один и тот же сервер. [Подробнее](modules/17-interactive-server-in-depth/advanced.ru.md)

## XSS (межсайтовый скриптинг)

<!-- match: XSS -->

Выполнение чужого скрипта на вашей странице из-за вывода недоверенных данных как разметки. [Подробнее](modules/18-security/basics.ru.md)

## Content Security Policy

<!-- match: CSP, Content Security Policy -->

Заголовок, перечисляющий, откуда странице разрешено загружать и выполнять ресурсы. [Подробнее](modules/18-security/expert.ru.md)

## Data Protection

<!-- match: Data Protection -->

Подсистема ASP.NET Core, которая шифрует cookie, antiforgery-токены и другое состояние; копиям приложения нужны общие ключи. [Подробнее](modules/19-deployment/advanced.ru.md)

## View model

<!-- match: view model, модель представления, модели представления, модель представления (view model) -->

Класс, который держит состояние и логику экрана отдельно от разметки. [Подробнее](modules/20-architecture/advanced.ru.md)

## QuickGrid

<!-- match: QuickGrid -->

Компонент таблицы данных для Blazor от команды ASP.NET Core. [Подробнее](libraries/quickgrid/basics.ru.md)

## MudBlazor

<!-- match: MudBlazor -->

Сторонняя библиотека компонентов Blazor в стиле Material Design. [Подробнее](libraries/mudblazor/basics.ru.md)

## Debounce

<!-- match: debounce -->

Откладывание действия до паузы во вводе: повторное событие отменяет предыдущее ожидание. [Подробнее](recipes/data-grid-virtualization/advanced.ru.md)

## Seek-пагинация

<!-- match: Seek-пагинация, Seek-пагинацией, Seek-пагинацию, keyset -->

Выборка следующей порции после последнего увиденного ключа вместо пропуска `OFFSET` строк. [Подробнее](recipes/data-grid-virtualization/expert.ru.md)

## SignInManager

<!-- match: SignInManager -->

Сервис ASP.NET Core Identity, выполняющий вход и выход: проверяет пароль и выдаёт cookie. [Подробнее](recipes/identity-auth/basics.ru.md)

## Метка безопасности (security stamp)

<!-- match: метка безопасности, метку безопасности, метки безопасности, security stamp, SecurityStamp -->

Значение пользователя, копия которого лежит в cookie; после его смены старые входы перестают действовать при очередной проверке. [Подробнее](recipes/identity-auth/advanced.ru.md)

## BackgroundService

<!-- match: BackgroundService -->

Базовый класс фоновой задачи, которая живёт вместе с приложением. [Подробнее](recipes/realtime-dashboard/basics.ru.md)

## `Channel<T>`

<!-- match: =Channel -->

Очередь для передачи значений между производителем и потребителем; может быть ограниченной по размеру. [Подробнее](recipes/realtime-dashboard/advanced.ru.md)
