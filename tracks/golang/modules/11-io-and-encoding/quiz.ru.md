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
updated: 2026-12-07
---

# Квиз: 11 · Ввод-вывод и кодирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Поле `name string` без заглавной буквы в `json.Marshal`:

- A) Попадёт как `Name`
- B) Не попадёт в вывод
- C) Попадёт как `name`
- D) Вызовет ошибку

<details><summary>Ответ</summary>

**B.** Видны только экспортируемые.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `omitempty` у пустой строки:

- A) Пишется `null`
- B) Ошибка
- C) Поле пропускается
- D) Пишется `""`

<details><summary>Ответ</summary>

**C.** Пустые значения опускаются.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Формат даты `YYYY-MM-DD` в Go:

- A) `yyyy-MM-dd`
- B) `%Y-%m-%d`
- C) `YYYY-MM-DD`
- D) `2006-01-02`

<details><summary>Ответ</summary>

**D.** Это эталонная дата.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Неизвестное поле в JSON по умолчанию в `encoding/json`:

- A) Игнорируется
- B) Ошибка
- C) Паника
- D) Добавляется в структуру

<details><summary>Ответ</summary>

**A.** Строгость включают `DisallowUnknownFields`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 `nil`-срез в `encoding/json` и в `json/v2`:

- A) Оба ошибка
- B) `null` и `[]`
- C) Оба `null`
- D) Оба `[]`

<details><summary>Ответ</summary>

**B.** Это одно из различий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Для `{"NAME":"x"}` и тега `json:"name"` `json/v2`:

- A) Паникует
- B) Переименует тег
- C) Не заполнит поле
- D) Заполнит

<details><summary>Ответ</summary>

**C.** Регистр учитывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `t == u` для одного момента в разных зонах:

- A) Всегда `true`
- B) Не компилируется
- C) Паникует
- D) Может быть `false`

<details><summary>Ответ</summary>

**D.** Используйте `Equal`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Читать файл по имени от пользователя безопаснее через:

- A) `os.Root`
- B) `filepath.Join`
- C) `strings.ReplaceAll(name, "..", "")`
- D) `os.ReadFile`

<details><summary>Ответ</summary>

**A.** Ручная чистка пропускает случаи.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 `io.ReadAll` для тела запроса из интернета без ограничений:

- A) Возвращает ошибку сразу
- B) Позволяет исчерпать память
- C) Безопасен
- D) Читает только 64 КиБ

<details><summary>Ответ</summary>

**B.** Ограничивайте размер.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Функция принимает `fs.FS`. Это даёт:

- A) Сетевой доступ
- B) Блокировки файлов
- C) Работу с диском, embed и тестовой ФС
- D) Только запись

<details><summary>Ответ</summary>

**C.** Это абстракция чтения.
→ [Экспертная теория](expert.ru.md)

</details>
