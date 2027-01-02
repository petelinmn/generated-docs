---
title: "Квиз: 05 · Прерывания"
lang: ru
track: rust-embedded
kind: module
doc: quiz
slug: 05-interrupts
part: 2
tags: [rust, embedded, interrupts, critical-section, atomics, nvic]
versions: "Rust 1.101, cortex-m 0.7, critical-section 1, heapless 0.9, portable-atomic 1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Квиз: 05 · Прерывания

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что вызывает обработчик прерывания?

- A) `main`
- B) процессор, по таблице векторов
- C) Cargo
- D) отладчик

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Зачем `wfi` стоит в цикле `while`?

<details>
<summary>Ответ</summary>


Процессор будит любое прерывание; условие надо проверить заново. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Прерывание разрешено у таймера, но не в NVIC. Что будет?

- A) обработчик вызовется один раз
- B) обработчик не вызовется
- C) паника
- D) ошибка сборки

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что делает `critical_section::with`?

- A) ускоряет код
- B) откладывает прерывания на время замыкания
- C) теряет прерывания
- D) создаёт поток

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему общий счётчик показал меньше, чем должен?

- A) переполнение
- B) обработчик вклинился между чтением и записью
- C) ошибка таймера
- D) `Relaxed` теряет записи

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что защищает `critical_section::Mutex`?

- A) данные от чужих потоков ОС
- B) данные: доступ только с пропуском из критической секции
- C) Flash от записи
- D) стек

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Почему очередь SPSC работает без критических секций?

<details>
<summary>Ответ</summary>


Писатель меняет только свой указатель, читатель — только свой; запись одного слова атомарна. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Очередь полна. Что делать обработчику?

- A) ждать места
- B) отказаться от значения и вернуться
- C) вызвать `main`
- D) увеличить очередь

<details>
<summary>Ответ</summary>


**B.** Ждать нельзя: читатель не работает, пока обработчик не закончит. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Когда вызывать `NVIC::unmask`?

- A) первой строкой
- B) когда готово всё, чем пользуется обработчик
- C) в обработчике
- D) никогда

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 SWI0 имеет приоритет 128, SWI1 — 0. Кто кого прервёт?

- A) SWI0 прервёт SWI1
- B) SWI1 прервёт SWI0
- C) никто
- D) оба

<details>
<summary>Ответ</summary>


**B.** Меньшее число важнее. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `main` не делает ни шага, устройство «висит», паники нет. Что проверить первым?

<details>
<summary>Ответ</summary>


Снимает ли обработчик своё событие: иначе он вызывается без конца. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Как получить `fetch_add` на Cortex-M0?

- A) `opt-level = 3`
- B) `portable-atomic` с критической секцией внутри
- C) `static mut`
- D) нельзя никак

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>
