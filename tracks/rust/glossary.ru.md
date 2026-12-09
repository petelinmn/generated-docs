---
title: "Словарь терминов: Rust"
lang: ru
track: rust
kind: track
doc: glossary
slug: rust
tags: [rust, glossary]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-09
---

# Словарь терминов: Rust

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Cargo

<!-- match: Cargo, cargo -->

Менеджер пакетов и система сборки Rust. [Подробнее](modules/01-basics-and-cargo/basics.ru.md)

## Крейт

<!-- match: крейт, крейта, крейты, крейтов, крейте, crate -->

Единица компиляции: библиотека или исполняемая программа. [Подробнее](modules/06-modules-and-crates/basics.ru.md)

## Edition

<!-- match: edition, редакция языка, редакции языка -->

Набор правил языка (2021, 2024), позволяющий меняться без поломки старого кода. [Подробнее](modules/01-basics-and-cargo/basics.ru.md)

## Владение

<!-- match: владение, владения, владением, владелец, владельца, ownership -->

У значения один владелец; когда он выходит из области видимости, значение освобождается. [Подробнее](modules/02-ownership-and-borrowing/basics.ru.md)

## Заимствование

<!-- match: заимствование, заимствования, заимствований, borrow, borrowing -->

Доступ по ссылке без передачи владения: много `&T` или одна `&mut T`. [Подробнее](modules/02-ownership-and-borrowing/basics.ru.md)

## Borrow checker

<!-- match: borrow checker, проверка заимствований, проверки заимствований -->

Часть компилятора, проверяющая правила владения и заимствования. [Подробнее](modules/02-ownership-and-borrowing/basics.ru.md)

## Перемещение

<!-- match: перемещение, перемещения, перемещается, перемещено, `move` -->

Передача владения: исходной переменной после этого пользоваться нельзя. [Подробнее](modules/02-ownership-and-borrowing/basics.ru.md)

## Copy и Clone

<!-- match: `Copy`, `Clone`, `.clone()`, `clone` -->

`Copy` копирует значение неявно побитово, `Clone` — явным вызовом, возможно дорогим. [Подробнее](modules/02-ownership-and-borrowing/basics.ru.md)

## Время жизни

<!-- match: время жизни, времени жизни, времена жизни, lifetime -->

Область, в течение которой ссылка действительна; записывается как `'a`. [Подробнее](modules/09-lifetimes/basics.ru.md)

## Option

<!-- match: `Option` -->

Значение может быть (`Some`) или отсутствовать (`None`); заменяет `null`. [Подробнее](modules/03-structs-enums-and-patterns/basics.ru.md)

## Result

<!-- match: `Result` -->

Успех (`Ok`) или ошибка (`Err`) в типе возврата. [Подробнее](modules/05-error-handling/basics.ru.md)

## Оператор ?

<!-- match: `?` -->

При `Err` или `None` сразу возвращает из функции, иначе извлекает значение. [Подробнее](modules/05-error-handling/basics.ru.md)

## panic

<!-- match: `panic!`, паника, паники, панику -->

Аварийное прекращение потока при ошибке, которую не собираются обрабатывать. [Подробнее](modules/05-error-handling/basics.ru.md)

## Enum

<!-- match: `enum`, перечисление, перечисления, enum -->

Тип из нескольких вариантов, каждый может нести свои данные. [Подробнее](modules/03-structs-enums-and-patterns/basics.ru.md)

## Сопоставление с образцом

<!-- match: `match`, сопоставление с образцом, pattern matching -->

`match` разбирает значение по шаблонам и требует покрыть все варианты. [Подробнее](modules/03-structs-enums-and-patterns/basics.ru.md)

## Трейт

<!-- match: трейт, трейта, трейты, трейтов, трейтом, `trait` -->

Набор методов, который тип может реализовать; аналог интерфейса. [Подробнее](modules/08-traits-and-generics/basics.ru.md)

## Обобщения (generics)

<!-- match: generics, дженерики, дженериков, обобщения -->

Код с параметрами-типами; компилятор создаёт копию под каждый тип. [Подробнее](modules/08-traits-and-generics/basics.ru.md)

## Мономорфизация

<!-- match: мономорфизация, мономорфизации, monomorphization -->

Генерация отдельной версии обобщённого кода для каждого конкретного типа. [Подробнее](modules/08-traits-and-generics/basics.ru.md)

## Trait object

<!-- match: trait object, trait objects, трейт-объект, трейт-объекты, `dyn` -->

`dyn Trait`: тип известен только во время выполнения, вызовы идут через таблицу методов. [Подробнее](modules/08-traits-and-generics/basics.ru.md)

## Замыкание

<!-- match: замыкание, замыкания, замыканий, замыканию, closure -->

Анонимная функция, захватывающая переменные по ссылке или по значению. [Подробнее](modules/10-closures-and-iterators/basics.ru.md)

## Итератор

<!-- match: итератор, итератора, итераторы, итераторов, `Iterator` -->

Тип, выдающий элементы через `next()`; адаптеры ленивы, пока результат не потребуют. [Подробнее](modules/10-closures-and-iterators/basics.ru.md)

## Умный указатель

<!-- match: умный указатель, умные указатели, умных указателей, smart pointer -->

Тип, ведущий себя как указатель и управляющий ресурсом. [Подробнее](modules/11-smart-pointers/basics.ru.md)

## Box

<!-- match: `Box` -->

Значение в куче с единственным владельцем. [Подробнее](modules/11-smart-pointers/basics.ru.md)

## Rc и Arc

<!-- match: `Rc`, `Arc` -->

Разделяемое владение со счётчиком ссылок; `Arc` потокобезопасен. [Подробнее](modules/11-smart-pointers/basics.ru.md)

## RefCell

<!-- match: `RefCell`, `Cell`, interior mutability, внутренняя изменяемость, внутренней изменяемости -->

Изменение через неизменяемую ссылку; правила заимствования проверяются во время выполнения. [Подробнее](modules/11-smart-pointers/basics.ru.md)

## Deref и Drop

<!-- match: `Deref`, `Drop` -->

`Deref` позволяет разыменовывать тип, `Drop` задаёт действия при освобождении. [Подробнее](modules/11-smart-pointers/basics.ru.md)

## Mutex

<!-- match: `Mutex`, мьютекс, мьютекса, `RwLock` -->

Блокировка, которая защищает данные: доступ к ним возможен только через захват. [Подробнее](modules/12-concurrency/basics.ru.md)

## Send и Sync

<!-- match: `=Send`, `Sync` -->

Маркеры: тип можно передать в другой поток (`Send`) или разделять по ссылке (`Sync`). [Подробнее](modules/12-concurrency/basics.ru.md)

## Future

<!-- match: `Future`, future, futures -->

Значение асинхронного вычисления; ничего не делает, пока его не опрашивают. [Подробнее](modules/13-async-and-tokio/basics.ru.md)

## Tokio

<!-- match: Tokio, tokio -->

Самый распространённый асинхронный рантайм Rust. [Подробнее](modules/13-async-and-tokio/basics.ru.md)

## Pin

<!-- match: =Pin, `Pin` -->

Гарантирует, что значение не переместят в памяти — нужно для future со ссылками на себя. [Подробнее](modules/13-async-and-tokio/basics.ru.md)

## Serde

<!-- match: serde, Serde -->

Библиотека сериализации и десериализации. [Подробнее](modules/14-io-and-serde/basics.ru.md)

## Макрос

<!-- match: макрос, макроса, макросы, макросов, макросом, `macro_rules!` -->

Код, порождающий код на этапе компиляции. [Подробнее](modules/17-macros/basics.ru.md)

## unsafe

<!-- match: `unsafe` -->

Блок, где разрешены операции, корректность которых компилятор не проверяет; за неё отвечаете вы. [Подробнее](modules/18-unsafe-and-ffi/basics.ru.md)

## FFI

<!-- match: FFI -->

Вызов функций других языков и из других языков. [Подробнее](modules/18-unsafe-and-ffi/basics.ru.md)

## Неопределённое поведение

<!-- match: неопределённое поведение, неопределённого поведения, undefined behavior, UB -->

Нарушение правил языка, после которого программа может делать что угодно. [Подробнее](modules/18-unsafe-and-ffi/basics.ru.md)

## Zero-cost abstraction

<!-- match: zero-cost, абстракции без накладных расходов -->

Абстракция, которая после компиляции не медленнее написанного вручную кода. [Подробнее](modules/19-performance-and-memory/basics.ru.md)

## PhantomData

<!-- match: PhantomData -->

Поле без данных, сообщающее компилятору о «владении» типом-параметром. [Подробнее](modules/16-advanced-types/basics.ru.md)

## Newtype

<!-- match: newtype -->

Структура с одним полем, дающая значению отдельный тип. [Подробнее](modules/20-design-and-idioms/basics.ru.md)
