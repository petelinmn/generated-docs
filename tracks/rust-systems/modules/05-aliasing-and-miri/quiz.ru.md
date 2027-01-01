---
title: "Квиз: 05 · Алиасинг и Miri"
lang: ru
track: rust-systems
kind: module
doc: quiz
slug: 05-aliasing-and-miri
part: 2
tags: [rust, unsafe, aliasing, unsafecell, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# Квиз: 05 · Алиасинг и Miri

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что обещает `&mut T`?

- A) значение изменится
- B) доступ к месту — только через эту ссылку
- C) значение в куче
- D) поток один

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Зачем компилятору это обещание?

- A) для сообщений об ошибках
- B) чтобы держать значение в регистре и не перечитывать память
- C) для отладчика
- D) ни за чем

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Как законно изменить значение за `&T`?

<details>
<summary>Ответ</summary>


Через `UnsafeCell` или типы на его основе: `Cell`, `RefCell`, `Mutex`, атомики. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 `let r = &mut *p; *p = 1; *r = 2;` Что не так?

- A) ничего
- B) запись через `p` прекратила действие `r`
- C) `p` нулевой
- D) утечка

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Как исправить пример из вопроса 4?

<details>
<summary>Ответ</summary>


Закончить работу с `r` до записи через `p`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Почему хранилище имён держит `Box<str>`, а ссылки не виснут при росте `Vec`?

<details>
<summary>Ответ</summary>


Переезжают ячейки `Vec` с адресами, а сами тексты стоят на месте. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Какой метод сломает это хранилище?

- A) `len(&self)`
- B) `clear(&self)`
- C) `clear(&mut self)`
- D) `contains(&self)`

<details>
<summary>Ответ</summary>


**B.** Ссылки повиснут, а компилятор не заметит. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Чем получить указатель для обхода всего `Vec`?

- A) `&mut v[0] as *mut T`
- B) `v.as_mut_ptr()`
- C) `&raw mut v`
- D) `v.as_ptr() as *mut T`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Указатель внутрь `Box`, который затем переместили. Можно ли читать?

<details>
<summary>Ответ</summary>


Нет: `Box` единственный, перемещение прекращает чужие права. Храните `NonNull`. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Что означает «tag does not exist in the borrow stack»?

<details>
<summary>Ответ</summary>


Разрешение ссылки снято чужим обращением, а ею пользуются. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Код проходит в Tree Borrows, но не в Stacked Borrows. Вывод?

- A) код точно верен
- B) модели не утверждены: лучше исправить
- C) ошибка в Miri
- D) код всегда неверен

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Чего Miri не проверит?

- A) выход за границы
- B) код на C
- C) чтение неинициализированного
- D) висячие ссылки

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>
