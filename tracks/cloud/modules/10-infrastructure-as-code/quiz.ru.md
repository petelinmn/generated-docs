---
title: "Квиз: 10 · Инфраструктура как код"
lang: ru
track: cloud
kind: module
doc: quiz
slug: 10-infrastructure-as-code
part: 2
tags: [infrastructure-as-code, bicep, arm-templates, terraform, idempotency]
versions: "Bicep; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Квиз: 10 · Инфраструктура как код

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что объявляет `param`?

- A) Модуль
- B) Входное значение
- C) Ресурс
- D) Выход

<details><summary>Ответ</summary>

**B.** Ресурсы объявляет `resource`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `@allowed` нужен, чтобы:

- A) Открыть порт
- B) Разрешить удаление
- C) Ограничить допустимые значения
- D) Выдать права

<details><summary>Ответ</summary>

**C.** Это проверка параметра.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Убрали ресурс из файла и сделали обычное incremental-развёртывание:

- A) Удалится
- B) Остановится
- C) Развёртывание упадёт
- D) Он останется

<details><summary>Ответ</summary>

**D.** Для удаления есть stacks.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Два независимых ресурса развёртываются:

- A) Параллельно
- B) Строго по порядку в файле
- C) Случайно один из двух
- D) Только с `dependsOn`

<details><summary>Ответ</summary>

**A.** Порядок в файле не важен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Чего what-if не вычисляет?

- A) Тип ресурса
- B) `utcNow()`
- C) Имя ресурса из строки
- D) Литеральный SKU

<details><summary>Ответ</summary>

**B.** Недетерминированные функции.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Секрет передан через `@secure()` и выведен в `output`:

- A) Развёртывание зашифрует
- B) Bicep запретит всегда
- C) Окажется в истории развёртывания
- D) Останется скрытым

<details><summary>Ответ</summary>

**C.** Защита только для самого параметра.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Циклы в Bicep задаются:

- A) `foreach`
- B) `while`
- C) `repeat`
- D) `for`

<details><summary>Ответ</summary>

**D.** `[for i in range(…): {…}]`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Значение `actionOnUnmanage` по умолчанию:

- A) Отсоединять без удаления
- B) Удалять всё
- C) Спрашивать
- D) Блокировать

<details><summary>Ответ</summary>

**A.** Безопасное поведение.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Потерян state-файл Terraform. Инфраструктура:

- A) Остановлена
- B) Существует, но Terraform о ней не знает
- C) Удалена
- D) Восстановится сама

<details><summary>Ответ</summary>

**B.** Понадобится импорт.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `denyWriteAndDelete` запрещает:

- A) Запись блобов
- B) Вход пользователей
- C) Изменение и удаление через плоскость управления
- D) Чтение данных

<details><summary>Ответ</summary>

**C.** Плоскость данных не затрагивается.
→ [Экспертная теория](expert.ru.md)

</details>
