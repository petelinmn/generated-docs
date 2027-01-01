---
title: "Квиз: 02 · Сырые указатели"
lang: ru
track: rust-systems
kind: module
doc: quiz
slug: 02-raw-pointers
part: 1
tags: [rust, unsafe, raw-pointers, undefined-behavior, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# Квиз: 02 · Сырые указатели

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что из этого требует `unsafe`?

- A) создать `*const T`
- B) скопировать указатель
- C) прочитать по нему
- D) сравнить с нулём

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 `p: *const u32`, адрес 1000. Какой адрес у `p.add(2)`?

- A) 1002
- B) 1008
- C) 1004
- D) 1032

<details>
<summary>Ответ</summary>


**B.** Два элемента по 4 байта. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Программа с UB печатает верный ответ. Верна ли она?

<details>
<summary>Ответ</summary>


Нет: компилятор ничего не обещает, и ответ может измениться от версии, настроек или соседнего кода. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Чем проверить `unsafe`-код на UB?

- A) `cargo check`
- B) Miri
- C) `cargo fmt`
- D) `cargo doc`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Хранили указатель на `v[0]` и вызвали `v.push(1)`. Чем грозит?

<details>
<summary>Ответ</summary>


`Vec` мог вырасти и переехать: указатель висячий. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 После `ptr::read(&s)` с `String` оба значения уничтожены. Что это?

- A) утечка
- B) двойное освобождение
- C) гонка
- D) норма

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Память выделена, но пуста. Как положить туда `String`?

- A) `*p = s`
- B) `p.write(s)`
- C) `p.read()`
- D) `p.drop_in_place()`

<details>
<summary>Ответ</summary>


**B.** Присваивание уничтожило бы «старое» значение, которого нет. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что проверяет `assume_init`?

- A) что все байты записаны
- B) выравнивание
- C) ничего
- D) тип

<details>
<summary>Ответ</summary>


**C.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Забыли `Box::from_raw` после `into_raw`. Это UB?

<details>
<summary>Ответ</summary>


Нет, утечка. Плохо, но программа определена. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Зачем `map_addr` вместо `as usize` и обратно?

<details>
<summary>Ответ</summary>


Сохраняет происхождение: право указателя на свой кусок памяти. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Что **не** является UB?

- A) `bool` со значением 3
- B) гонка данных
- C) утечка памяти
- D) нулевая ссылка

<details>
<summary>Ответ</summary>


**C.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Проверка `is_null` стоит после чтения. Почему её может не быть в программе?

<details>
<summary>Ответ</summary>


Чтение обещало, что указатель не нулевой, и компилятор удалил проверку. → [Экспертная теория](expert.ru.md)


</details>
