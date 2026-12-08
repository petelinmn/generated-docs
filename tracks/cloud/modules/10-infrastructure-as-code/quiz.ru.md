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
updated: 2026-12-08
---

# Квиз: 10 · Инфраструктура как код

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 IaC описывает:

- A) Исходный код приложения
- B) Желаемое состояние
- C) Последовательность кликов
- D) Только сеть

<details><summary>Ответ</summary>

**B.** Инструмент сам вычисляет действия.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что объявляет `param`?

- A) Выход
- B) Модуль
- C) Входное значение
- D) Ресурс

<details><summary>Ответ</summary>

**C.** Ресурсы объявляет `resource`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `@allowed` нужен, чтобы:

- A) Выдать права
- B) Открыть порт
- C) Разрешить удаление
- D) Ограничить допустимые значения

<details><summary>Ответ</summary>

**D.** Это проверка параметра.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Убрали ресурс из файла и сделали обычное incremental-развёртывание:

- A) Он останется
- B) Удалится
- C) Остановится
- D) Развёртывание упадёт

<details><summary>Ответ</summary>

**A.** Для удаления есть stacks.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Два независимых ресурса развёртываются:

- A) Только с `dependsOn`
- B) Параллельно
- C) Строго по порядку в файле
- D) Случайно один из двух

<details><summary>Ответ</summary>

**B.** Порядок в файле не важен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Чего what-if не вычисляет?

- A) Литеральный SKU
- B) Тип ресурса
- C) `utcNow()`
- D) Имя ресурса из строки

<details><summary>Ответ</summary>

**C.** Недетерминированные функции.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Секрет передан через `@secure()` и выведен в `output`:

- A) Останется скрытым
- B) Развёртывание зашифрует
- C) Bicep запретит всегда
- D) Окажется в истории развёртывания

<details><summary>Ответ</summary>

**D.** Защита только для самого параметра.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Циклы в Bicep задаются:

- A) `for`
- B) `foreach`
- C) `while`
- D) `repeat`

<details><summary>Ответ</summary>

**A.** `[for i in range(…): {…}]`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Значение `actionOnUnmanage` по умолчанию:

- A) Блокировать
- B) Отсоединять без удаления
- C) Удалять всё
- D) Спрашивать

<details><summary>Ответ</summary>

**B.** Безопасное поведение.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Потерян state-файл Terraform. Инфраструктура:

- A) Восстановится сама
- B) Остановлена
- C) Существует, но Terraform о ней не знает
- D) Удалена

<details><summary>Ответ</summary>

**C.** Понадобится импорт.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 `denyWriteAndDelete` запрещает:

- A) Чтение данных
- B) Запись блобов
- C) Вход пользователей
- D) Изменение и удаление через плоскость управления

<details><summary>Ответ</summary>

**D.** Плоскость данных не затрагивается.
→ [Экспертная теория](expert.ru.md)

</details>
