---
title: "Квиз: 08 · Интерфейсы ОС"
lang: ru
track: rust-systems
kind: module
doc: quiz
slug: 08-os-interfaces
part: 2
tags: [rust, system-calls, mmap, file-io, sockets]
versions: "Rust 1.101, libc 0.2, Linux"
status: draft
updated: 2027-01-01
---

# Квиз: 08 · Интерфейсы ОС

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что такое дескриптор?

- A) указатель на файл
- B) номер открытого файла в процессе
- C) имя файла
- D) размер

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Где данные сразу после успешного `write`?

- A) на диске
- B) в памяти ядра
- C) в буфере `File`
- D) нигде

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Когда читать `errno`?

<details>
<summary>Ответ</summary>


Сразу после неудачного вызова, до любого другого. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Зачем журнал при открытии отбрасывает конец?

- A) экономит место
- B) последняя запись могла оборваться
- C) там заголовок
- D) ради сортировки

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Какой тип закроет дескриптор сам?

- A) `RawFd`
- B) `BorrowedFd`
- C) `OwnedFd`
- D) `i32`

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 `write` вернул 100 из 300. Что делать?

- A) вернуть ошибку
- B) дописать остальные 200
- C) повторить все 300
- D) ничего

<details>
<summary>Ответ</summary>


**B.** Это делает `write_all`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Порядок надёжной замены файла?

<details>
<summary>Ответ</summary>


Записать временный, `sync_all`, `rename`, `sync_all` папки. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Файл под `mmap` укоротил другой процесс. Что будет при чтении?

- A) `Err`
- B) нули
- C) сигнал `SIGBUS`
- D) паника

<details>
<summary>Ответ</summary>


**C.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Два потока читают один `File` через `seek` и `read`. Что не так?

<details>
<summary>Ответ</summary>


Позиция общая, они собьют друг друга. Нужен `read_exact_at`. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Что вернёт `epoll_wait`?

- A) все дескрипторы
- B) только готовые
- C) данные
- D) первый по номеру

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `write` в сокет вернул `Ok`. Получил ли собеседник данные?

<details>
<summary>Ответ</summary>


Неизвестно: их приняло своё ядро. Нужен ответ протокола. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Почему нельзя повторить неудачный `fsync`?

- A) можно
- B) ядро могло отбросить незаписанные страницы, и повтор «успешен»
- C) диск занят
- D) файл закрыт

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>
