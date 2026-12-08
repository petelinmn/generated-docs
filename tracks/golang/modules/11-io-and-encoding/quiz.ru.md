---
title: "Квиз: 11 · Ввод-вывод и кодирование"
lang: ru
track: golang
kind: module
doc: quiz
slug: 11-io-and-encoding
part: 2
tags: [golang, io, files, json, time]
versions: "Go 1.27; encoding/json, encoding/json/v2"
status: draft
updated: 2026-12-08
---

# Квиз: 11 · Ввод-вывод и кодирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `Read` вернул `n=3, err=io.EOF`. Правильно:

- A) Паниковать
- B) Обработать 3 байта, затем остановиться
- C) Отбросить данные
- D) Повторить чтение

<details><summary>Ответ</summary>

**B.** Сначала данные.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Поле `name string` без заглавной буквы в `json.Marshal`:

- A) Вызовет ошибку
- B) Попадёт как `Name`
- C) Не попадёт в вывод
- D) Попадёт как `name`

<details><summary>Ответ</summary>

**C.** Видны только экспортируемые.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `omitempty` у пустой строки:

- A) Пишется `""`
- B) Пишется `null`
- C) Ошибка
- D) Поле пропускается

<details><summary>Ответ</summary>

**D.** Пустые значения опускаются.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Формат даты `YYYY-MM-DD` в Go:

- A) `2006-01-02`
- B) `yyyy-MM-dd`
- C) `%Y-%m-%d`
- D) `YYYY-MM-DD`

<details><summary>Ответ</summary>

**A.** Это эталонная дата.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Неизвестное поле в JSON по умолчанию в `encoding/json`:

- A) Добавляется в структуру
- B) Игнорируется
- C) Ошибка
- D) Паника

<details><summary>Ответ</summary>

**B.** Строгость включают `DisallowUnknownFields`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `nil`-срез в `encoding/json` и в `json/v2`:

- A) Оба `[]`
- B) Оба ошибка
- C) `null` и `[]`
- D) Оба `null`

<details><summary>Ответ</summary>

**C.** Это одно из различий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Для `{"NAME":"x"}` и тега `json:"name"` `json/v2`:

- A) Заполнит
- B) Паникует
- C) Переименует тег
- D) Не заполнит поле

<details><summary>Ответ</summary>

**D.** Регистр учитывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `t == u` для одного момента в разных зонах:

- A) Может быть `false`
- B) Всегда `true`
- C) Не компилируется
- D) Паникует

<details><summary>Ответ</summary>

**A.** Используйте `Equal`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Читать файл по имени от пользователя безопаснее через:

- A) `os.ReadFile`
- B) `os.Root`
- C) `filepath.Join`
- D) `strings.ReplaceAll(name, "..", "")`

<details><summary>Ответ</summary>

**B.** Ручная чистка пропускает случаи.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `io.ReadAll` для тела запроса из интернета без ограничений:

- A) Читает только 64 КиБ
- B) Возвращает ошибку сразу
- C) Позволяет исчерпать память
- D) Безопасен

<details><summary>Ответ</summary>

**C.** Ограничивайте размер.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Функция принимает `fs.FS`. Это даёт:

- A) Только запись
- B) Сетевой доступ
- C) Блокировки файлов
- D) Работу с диском, embed и тестовой ФС

<details><summary>Ответ</summary>

**D.** Это абстракция чтения.
→ [Экспертная теория](expert.ru.md)

</details>
