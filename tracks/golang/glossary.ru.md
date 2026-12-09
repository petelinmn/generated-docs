---
title: "Словарь терминов: Go"
lang: ru
track: golang
kind: track
doc: glossary
slug: golang
tags: [golang, glossary]
versions: "Go 1.27"
status: draft
updated: 2026-12-09
---

# Словарь терминов: Go

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Toolchain

<!-- match: toolchain, тулчейн, тулчейна -->

Компилятор и утилиты команды `go`: сборка, тесты, форматирование, модули. [Подробнее](modules/01-basics-and-toolchain/basics.ru.md)

## gofmt

<!-- match: gofmt, `go fmt` -->

Стандартный форматировщик кода Go. [Подробнее](modules/01-basics-and-toolchain/basics.ru.md)

## Нулевое значение

<!-- match: нулевое значение, нулевого значения, нулевым значением, нулевые значения, zero value -->

Значение по умолчанию объявленной переменной: `0`, `""`, `false`, `nil`. [Подробнее](modules/01-basics-and-toolchain/basics.ru.md)

## Срез

<!-- match: слайс, слайса, слайсы, слайсов, срез, среза, срезы, срезов, срезу, slice -->

Окно в массив: указатель, длина и ёмкость. Копия среза смотрит на те же данные. [Подробнее](modules/02-slices-maps-strings/basics.ru.md)

## Руна

<!-- match: руна, руны, рун, `rune` -->

Кодовая точка Unicode, тип `int32`. Строка хранит байты UTF-8, а не руны. [Подробнее](modules/02-slices-maps-strings/basics.ru.md)

## Получатель метода

<!-- match: получатель, получателя, receiver -->
<!-- in: modules/03-functions-structs-methods, modules/04-interfaces -->

Значение, на котором вызывают метод; по значению передаётся копия, по указателю — сам объект. [Подробнее](modules/03-functions-structs-methods/basics.ru.md)

## Встраивание

<!-- match: встраивание, встраивания, embedding -->

Поле без имени: методы встроенного типа становятся доступны у внешнего. [Подробнее](modules/03-functions-structs-methods/basics.ru.md)

## defer

<!-- match: `defer` -->

Откладывает вызов до выхода из функции; отложенные выполняются в обратном порядке. [Подробнее](modules/05-errors/basics.ru.md)

## panic и recover

<!-- match: `panic`, `recover`, паника, паники, панику -->

`panic` аварийно разворачивает стек, `recover` внутри `defer` может это остановить. [Подробнее](modules/05-errors/basics.ru.md)

## Интерфейс

<!-- match: интерфейс, интерфейса, интерфейсы, интерфейсов, интерфейсом -->

Набор методов; тип реализует его неявно, просто имея эти методы. [Подробнее](modules/04-interfaces/basics.ru.md)

## Оборачивание ошибки

<!-- match: wrapping, оборачивание ошибок, оборачивание ошибки, `%w`, errors.Is, errors.As -->

Ошибка с причиной внутри (`%w`); причину находят через `errors.Is` и `errors.As`. [Подробнее](modules/05-errors/basics.ru.md)

## Модуль и пакет

<!-- match: go.mod, `go.sum`, go.sum -->

Пакет — каталог с кодом, модуль — набор пакетов с версией, описанный в `go.mod`. [Подробнее](modules/06-packages-and-modules/basics.ru.md)

## Табличные тесты

<!-- match: табличные тесты, табличных тестов, table-driven -->

Один тест, перебирающий список случаев «вход — ожидаемый результат». [Подробнее](modules/07-testing/basics.ru.md)

## Обобщения (generics)

<!-- match: generics, дженерики, дженериков, обобщения -->

Функции и типы с параметрами-типами и ограничениями на них. [Подробнее](modules/08-generics-and-iterators/basics.ru.md)

## Итератор

<!-- match: итератор, итератора, итераторы, итераторов, iterator, iter.Seq -->

Функция, отдающая элементы в `for range` по одному. [Подробнее](modules/08-generics-and-iterators/basics.ru.md)

## Горутина

<!-- match: горутина, горутины, горутин, горутину, горутиной, goroutine -->

Лёгкий поток под управлением рантайма Go, запускается словом `go`. [Подробнее](modules/09-goroutines-and-channels/basics.ru.md)

## Канал

<!-- match: канал, канала, каналы, каналов, каналу, каналом, канале -->

Типизированный путь передачи значений между горутинами. [Подробнее](modules/09-goroutines-and-channels/basics.ru.md)

## select

<!-- match: `select` -->

Ждёт готовности одной из нескольких операций с каналами. [Подробнее](modules/09-goroutines-and-channels/basics.ru.md)

## Утечка горутин

<!-- match: утечка горутин, утечки горутин, утечку горутин, goroutine leak -->

Горутина навсегда заблокирована и не освобождает память. [Подробнее](modules/09-goroutines-and-channels/basics.ru.md)

## Context

<!-- match: context.Context, `context`, `ctx` -->

Передаёт по цепочке вызовов отмену, дедлайн и значения запроса. [Подробнее](modules/10-synchronization-and-context/basics.ru.md)

## Mutex

<!-- match: mutex, мьютекс, мьютекса, мьютексы, sync.Mutex -->

Блокировка: защищённый участок одновременно выполняет одна горутина. [Подробнее](modules/10-synchronization-and-context/basics.ru.md)

## WaitGroup

<!-- match: WaitGroup, sync.WaitGroup -->

Счётчик, позволяющий дождаться завершения группы горутин. [Подробнее](modules/10-synchronization-and-context/basics.ru.md)

## Data race

<!-- match: data race, race detector, гонка данных, гонки данных, `-race` -->

Одновременный доступ к памяти без синхронизации, где хоть один пишет; ловится флагом `-race`. [Подробнее](modules/10-synchronization-and-context/basics.ru.md)

## Middleware

<!-- match: middleware -->

Обёртка обработчика HTTP, выполняющая общую логику. [Подробнее](modules/12-http-services/basics.ru.md)

## Escape analysis

<!-- match: escape analysis, анализ побега, убегает в кучу, escapes to heap -->

Компилятор решает, останется ли значение на стеке или должно жить в куче. [Подробнее](modules/15-memory-and-gc/basics.ru.md)

## Сборщик мусора

<!-- match: сборщик мусора, сборщика мусора, сборка мусора, сборки мусора, GC, GOGC -->

Освобождает недостижимые объекты параллельно с работой программы. [Подробнее](modules/15-memory-and-gc/basics.ru.md)

## Планировщик

<!-- match: планировщик, планировщика, scheduler, GOMAXPROCS -->

Часть рантайма, распределяющая горутины по потокам ОС. [Подробнее](modules/16-scheduler-and-memory-model/basics.ru.md)

## Модель памяти

<!-- match: модель памяти, модели памяти, happens-before, memory model -->

Правила, когда запись одной горутины гарантированно видна другой. [Подробнее](modules/16-scheduler-and-memory-model/basics.ru.md)

## pprof

<!-- match: pprof -->

Профилировщик Go для CPU, памяти, блокировок. [Подробнее](modules/17-performance-and-profiling/basics.ru.md)

## Бенчмарк

<!-- match: бенчмарк, бенчмарка, бенчмарки, бенчмарков, benchmark -->

Измерение скорости функции средствами пакета `testing`. [Подробнее](modules/17-performance-and-profiling/basics.ru.md)

## Рефлексия

<!-- match: рефлексия, рефлексии, рефлексию, reflect -->

Изучение и изменение значений по их типу во время выполнения. [Подробнее](modules/18-reflection-unsafe-and-codegen/basics.ru.md)

## cgo

<!-- match: cgo -->

Механизм вызова кода на C из Go. [Подробнее](modules/18-reflection-unsafe-and-codegen/basics.ru.md)
