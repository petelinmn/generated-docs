---
title: "Квиз: 08 · Трейты и дженерики"
lang: ru
track: rust
kind: module
doc: quiz
slug: 08-traits-and-generics
part: 2
tags: [rust, traits, generics, polymorphism, monomorphization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-08
---

# Квиз: 08 · Трейты и дженерики

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `fn f<T>(a: T, b: T) -> bool { a == b }`:

- A) Сравнивает адреса
- B) Не компилируется без `T: PartialEq`
- C) Компилируется всегда
- D) Падает при вызове

<details><summary>Ответ</summary>

**B.** Операция требует трейта.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Метод с телом в трейте:

- A) Требует `dyn`
- B) Недопустим
- C) Можно переопределить
- D) Нельзя переопределить

<details><summary>Ответ</summary>

**C.** Это реализация по умолчанию.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `derive(Ord)` для структуры сравнивает:

- A) Поля по алфавиту
- B) Адреса
- C) Только первое поле
- D) Поля в порядке объявления

<details><summary>Ответ</summary>

**D.** Лексикографически.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Разные типы в одном `Vec`:

- A) `Vec<Box<dyn Trait>>`
- B) `Vec<impl Trait>`
- C) `Vec<T>` с `T: Trait`
- D) `Vec<Trait>`

<details><summary>Ответ</summary>

**A.** `T` — всегда один тип.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `impl<T: Display> Shout for T` даёт `shout`:

- A) Никому
- B) Всем типам с `Display`
- C) Только своим типам
- D) Только `String`

<details><summary>Ответ</summary>

**B.** Это blanket-реализация.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `Display` реализован. `to_string`:

- A) Требует `derive`
- B) Использует `Debug`
- C) Доступен автоматически
- D) Нужно писать отдельно

<details><summary>Ответ</summary>

**C.** Через blanket-реализацию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Функция `-> impl Iterator` может вернуть в разных ветвях разные типы итераторов?

- A) Да
- B) Только в release
- C) Только для `Vec`
- D) Нет

<details><summary>Ответ</summary>

**D.** Тип должен быть один; иначе `Box<dyn …>`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `impl Display for Vec<u8>` в своём крейте:

- A) Запрещено
- B) Разрешено
- C) Разрешено в тестах
- D) Заменяет стандартную

<details><summary>Ответ</summary>

**A.** И трейт, и тип чужие.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Мономорфизация даёт:

- A) Проверку типов при запуске
- B) Прямые вызовы ценой размера кода
- C) Меньший бинарный файл
- D) Вызовы через vtable

<details><summary>Ответ</summary>

**B.** Копия на каждый тип.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `f64` реализует:

- A) `Eq`
- B) `Hash`
- C) `PartialOrd`, но не `Ord`
- D) `Ord`

<details><summary>Ответ</summary>

**C.** Из-за `NaN`.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Метод с собственным параметром типа в трейте для `dyn`:

- A) Работает как обычно
- B) Мономорфизируется во время выполнения
- C) Игнорируется
- D) Делает трейт несовместимым с `dyn`

<details><summary>Ответ</summary>

**D.** Таблицу методов построить нельзя.
→ [Экспертная теория](expert.ru.md)

</details>
