---
title: "Квиз: Pino"
lang: ru
track: javascript
kind: library
doc: quiz
slug: pino
part: 2
tags: [pino,logging,structured-logging,nodejs]
versions: "pino 10.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Квиз: Pino

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 В каком формате pino пишет запись?

- A) Многострочный YAML
- B) Одна JSON-строка
- C) Текст с пробелами
- D) XML

<details><summary>Ответ</summary>

**B.** Так журнал читают программы.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет `log.debug("x")` при `level: "info"`?

- A) Предупреждение
- B) Ошибку
- C) Ничего
- D) Запись `x`

<details><summary>Ответ</summary>

**C.** Запись ниже порога не выводится.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Для чего `child({ reqId })`?

- A) Новый уровень
- B) Новый файл
- C) Копия без полей
- D) Поле во всех записях дочернего логгера

<details><summary>Ответ</summary>

**D.** Так передают контекст запроса.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какое число у уровня `error`?

- A) 50
- B) 30
- C) 40
- D) 60

<details><summary>Ответ</summary>

**A.** `warn` 40, `fatal` 60.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как скрыть поле `password`?

- A) Нельзя
- B) `redact: ["password"]`
- C) `hide: true`
- D) `level: "silent"`

<details><summary>Ответ</summary>

**B.** `remove: true` удалит ключ целиком.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Под каким ключом логируют ошибку, чтобы получить `stack`?

- A) `e`
- B) Любой
- C) `err`
- D) `error`

<details><summary>Ответ</summary>

**C.** Стандартный сериализатор привязан к `err`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что делает `mixin`?

- A) Смешивает уровни
- B) Включает транспорт
- C) Скрывает секреты
- D) Добавляет поля в каждую запись

<details><summary>Ответ</summary>

**D.** Вызывается на каждую запись.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Где работает транспорт?

- A) В отдельном потоке (`worker_threads`)
- B) В основном потоке
- C) В браузере
- D) В другом контейнере

<details><summary>Ответ</summary>

**A.** Основной поток не тратит время на форматирование.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `log.debug(expensive())` может быть дорогим при выключенном `debug`?

- A) Из-за `redact`
- B) Аргумент вычисляется до вызова
- C) Pino всё равно пишет
- D) Из-за транспорта

<details><summary>Ответ</summary>

**B.** Проверьте `isLevelEnabled`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему `pino-pretty` не для продакшена?

- A) Он не поддерживает Node.js
- B) Он скрывает ошибки
- C) Замедляет и ломает машинную обработку
- D) Он платный

<details><summary>Ответ</summary>

**C.** В продакшене пишут сырой JSON.
→ [Экспертная теория](expert.ru.md)

</details>
