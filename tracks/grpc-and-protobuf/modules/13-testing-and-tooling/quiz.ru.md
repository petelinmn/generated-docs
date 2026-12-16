---
title: "Квиз: тестирование и инструменты"
lang: ru
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 13-testing-and-tooling
part: 3
tags: [grpc, testing, grpcurl, reflection, buf, lint]
status: draft
updated: 2026-12-16
---

# Квиз: тестирование и инструменты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что нужно `grpcurl`, чтобы обойтись без `.proto`?

- A) Reflection на сервере
- B) TLS
- C) HTTP/1.1
- D) Health check

<details><summary>Ответ</summary>

**A.** Описания берутся у сервера.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что вернул `list`?

- A) Порты
- B) Имена сервисов
- C) Все сообщения
- D) Логи

<details><summary>Ответ</summary>

**B.** Включая сам reflection.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что проверяет `buf breaking`?

- A) Скорость
- B) Пароли
- C) Совместимость с прежней схемой
- D) Покрытие тестами

<details><summary>Ответ</summary>

**C.** Сравнение двух версий.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Сколько тестов прошло?

- A) 1
- B) 0
- C) 4
- D) 2

<details><summary>Ответ</summary>

**D.** Успех и ошибка аргумента.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что нашёл `buf` после правки?

- A) Изменён тип поля
- B) Нет пакета
- C) Длинное имя
- D) Ничего

<details><summary>Ответ</summary>

**A.** `string` → `int64`.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Зачем порт 0 в фикстуре?

- A) Так требует pytest
- B) ОС выдаст свободный
- C) Отключить сеть
- D) Ускорить TLS

<details><summary>Ответ</summary>

**B.** Нет конфликтов.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Чем плох открытый reflection?

- A) Отключает deadline
- B) Замедляет каждый вызов вдвое
- C) Раскрывает API
- D) Ломает клиентов

<details><summary>Ответ</summary>

**C.** Лишняя информация наружу.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что проверяет тест через канал сверх юнит-теста?

- A) Диск
- B) Стиль кода
- C) Лицензии
- D) Статусы и сериализацию

<details><summary>Ответ</summary>

**D.** Настоящий путь вызова.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Как остановить CI при поломке?

- A) По ненулевому коду возврата
- B) Читая лог вручную
- C) Перезапуском
- D) Никак

<details><summary>Ответ</summary>

**A.** `buf` вернул 100.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Как .NET-тесту обойтись без сети?

- A) Запустить в браузере
- B) Обработчик тестового сервера в канале
- C) Убрать `.proto`
- D) Мокать HTTP/2 руками

<details><summary>Ответ</summary>

**B.** `CreateHandler()`.
→ [Экспертная](expert.ru.md)

</details>
