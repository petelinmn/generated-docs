---
title: "Квиз: 03 · Безопасные обёртки"
lang: ru
track: rust-systems
kind: module
doc: quiz
slug: 03-safe-abstractions
part: 1
tags: [rust, unsafe, safe-abstraction, drop, maybeuninit]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# Квиз: 03 · Безопасные обёртки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Безопасный вызов вашей библиотеки привёл к UB. Кто виноват?

- A) вызвавший
- B) библиотека
- C) компилятор
- D) Miri

<details>
<summary>Ответ</summary>


**B.** Безопасный код не обязан соблюдать условия, о которых не говорит тип. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что такое инвариант?

<details>
<summary>Ответ</summary>


Условие, верное до и после каждого вызова; на нём держится `unsafe`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему поля типа с `unsafe` закрыты?

- A) так короче
- B) иначе любой нарушит инвариант безопасным кодом
- C) требует компилятор
- D) ради скорости

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 В каком порядке работает `Drop` у списка?

- A) память, элементы
- B) элементы, память
- C) только память
- D) неважно

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Зачем `push` пользуется `write`, а не присваиванием?

<details>
<summary>Ответ</summary>


В ячейке нет живого значения: присваивание уничтожило бы мусор. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Замыкание запаниковало между `ptr::read` и `ptr::write`. Что будет?

- A) ничего
- B) двойное освобождение
- C) утечка
- D) ошибка компиляции

<details>
<summary>Ответ</summary>


**B.** Значение уничтожит и замыкание, и владелец. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Чем помогает `set_len(0)` на время работы?

<details>
<summary>Ответ</summary>


При панике `Vec` считает себя пустым: утечка вместо UB. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 `unsafe impl<T> Send for Owner<T> {}`. Что не так?

- A) всё верно
- B) нет условия `T: Send`
- C) нужен `Sync`
- D) нужен `Copy`

<details>
<summary>Ответ</summary>


**B.** Иначе `Rc` уедет в другой поток. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Сколько байт занимает `PhantomData<&'a T>`?

- A) 8
- B) 16
- C) 0
- D) зависит от `T`

<details>
<summary>Ответ</summary>


**C.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Можно ли строить безопасность на том, что `Drop` сработает?

<details>
<summary>Ответ</summary>


Нет: `mem::forget` безопасна. Пропущенный `Drop` должен давать утечку. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Чем грозит `debug_assert!` вместо `assert!` в безопасной функции?

- A) ничем
- B) в выпуске проверки нет, возможно UB
- C) медленнее
- D) не скомпилируется

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Почему `NonNull<T>`, а не `*mut T` в своей `Vec`?

<details>
<summary>Ответ</summary>


Ковариантен, как и положено владельцу, и даёт нишу для `Option`. → [Экспертная теория](expert.ru.md)


</details>
