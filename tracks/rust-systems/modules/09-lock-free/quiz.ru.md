---
title: "Квиз: 09 · Lock-free структуры"
lang: ru
track: rust-systems
kind: module
doc: quiz
slug: 09-lock-free
part: 3
tags: [rust, lock-free, atomics, aba-problem, epoch-reclamation]
versions: "Rust 1.101, crossbeam-epoch 0.9"
status: draft
updated: 2027-01-01
---

# Квиз: 09 · Lock-free структуры

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько потоков пишет в очередь SPSC?

- A) сколько угодно
- B) один
- C) два
- D) ни одного

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как SPSC узнаёт, что очередь полна?

<details>
<summary>Ответ</summary>


`written − read` равно числу ячеек. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что неверно в наивном стеке?

- A) медленный
- B) узел освобождают, пока другой поток его читает
- C) нет `SeqCst`
- D) мало ячеек

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Самый быстрый счётчик для восьми потоков?

- A) `Mutex<u64>`
- B) один `AtomicU64`
- C) свой у каждого потока, сложить в конце
- D) `RwLock`

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Зачем `CachePadded`?

- A) для выравнивания `u128`
- B) чтобы счётчики не делили строку кэша
- C) экономит память
- D) для `Send`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что делает `defer_destroy`?

- A) освобождает сразу
- B) освободит, когда выйдут все, кто мог видеть
- C) никогда не освободит
- D) отдаёт другому потоку

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Чем плох долгоживущий `Guard`?

<details>
<summary>Ответ</summary>


Пока он жив, мусор всех потоков не освобождается. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Настройки читают постоянно, меняют раз в час. Что проще и верно?

- A) свой стек на эпохах
- B) `arc-swap`
- C) `static mut`
- D) канал

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Является ли `dashmap` lock-free?

<details>
<summary>Ответ</summary>


Нет: таблица разделена на части, у каждой свой замок. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Что такое ABA?

- A) два замка в разном порядке
- B) значение сменилось и вернулось, сравнение этого не видит
- C) тип дерева
- D) гонка данных

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Lock-free обещает, что…

- A) будет быстрее
- B) кто-то всегда продвигается
- C) каждый закончит за N шагов
- D) не будет `unsafe`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Нагрузочный тест шёл час без ошибок. Структура верна?

<details>
<summary>Ответ</summary>


Не доказано: редкий порядок мог не случиться. Нужны loom и Miri. → [Экспертная теория](expert.ru.md)


</details>
