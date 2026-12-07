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
updated: 2026-12-07
---

# Квиз: 08 · Трейты и дженерики

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Метод с телом в трейте:

- A) Недопустим
- B) Можно переопределить
- C) Нельзя переопределить
- D) Требует `dyn`

<details><summary>Ответ</summary>

**B.** Это реализация по умолчанию.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `derive(Ord)` для структуры сравнивает:

- A) Адреса
- B) Только первое поле
- C) Поля в порядке объявления
- D) Поля по алфавиту

<details><summary>Ответ</summary>

**C.** Лексикографически.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Разные типы в одном `Vec`:

- A) `Vec<impl Trait>`
- B) `Vec<T>` с `T: Trait`
- C) `Vec<Trait>`
- D) `Vec<Box<dyn Trait>>`

<details><summary>Ответ</summary>

**D.** `T` — всегда один тип.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 `impl<T: Display> Shout for T` даёт `shout`:

- A) Всем типам с `Display`
- B) Только своим типам
- C) Только `String`
- D) Никому

<details><summary>Ответ</summary>

**A.** Это blanket-реализация.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `Display` реализован. `to_string`:

- A) Использует `Debug`
- B) Доступен автоматически
- C) Нужно писать отдельно
- D) Требует `derive`

<details><summary>Ответ</summary>

**B.** Через blanket-реализацию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Функция `-> impl Iterator` может вернуть в разных ветвях разные типы итераторов?

- A) Только в release
- B) Только для `Vec`
- C) Нет
- D) Да

<details><summary>Ответ</summary>

**C.** Тип должен быть один; иначе `Box<dyn …>`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 `impl Display for Vec<u8>` в своём крейте:

- A) Разрешено
- B) Разрешено в тестах
- C) Заменяет стандартную
- D) Запрещено

<details><summary>Ответ</summary>

**D.** И трейт, и тип чужие.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Мономорфизация даёт:

- A) Прямые вызовы ценой размера кода
- B) Меньший бинарный файл
- C) Вызовы через vtable
- D) Проверку типов при запуске

<details><summary>Ответ</summary>

**A.** Копия на каждый тип.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `f64` реализует:

- A) `Hash`
- B) `PartialOrd`, но не `Ord`
- C) `Ord`
- D) `Eq`

<details><summary>Ответ</summary>

**B.** Из-за `NaN`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Метод с собственным параметром типа в трейте для `dyn`:

- A) Мономорфизируется во время выполнения
- B) Игнорируется
- C) Делает трейт несовместимым с `dyn`
- D) Работает как обычно

<details><summary>Ответ</summary>

**C.** Таблицу методов построить нельзя.
→ [Экспертная теория](expert.ru.md)

</details>
