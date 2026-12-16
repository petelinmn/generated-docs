---
title: "Квиз: первый сервис"
lang: ru
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 03-first-service
part: 1
tags: [grpc, unary, csharp, python, code-generation]
status: draft
updated: 2026-12-16
---

# Квиз: первый сервис

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что включает генерацию в проекте .NET?

- A) Ручной запуск `dotnet new`
- B) Файл `appsettings.json`
- C) Элемент `Protobuf`
- D) Атрибут на классе

<details><summary>Ответ</summary>

**C.** Генерация идёт при сборке.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 От какого класса наследуется сервис?

- A) `Greeter.GreeterClient`
- B) `ControllerBase`
- C) `HelloRequest`
- D) `Greeter.GreeterBase`

<details><summary>Ответ</summary>

**D.** Базовый класс генерируется.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что напечатал Python-клиент?

- A) `python client: Hello, Python`
- B) `C# client: Hello, C#`
- C) Ошибку языка
- D) Ничего

<details><summary>Ответ</summary>

**A.** Контракт общий.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как подключить сервис к конвейеру?

- A) `AddMvc()`
- B) `MapGrpcService<T>()`
- C) `MapControllers()`
- D) `UseStaticFiles()`

<details><summary>Ответ</summary>

**B.** Маршрут по имени сервиса.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что делать с каналом?

- A) Закрывать после каждого сообщения
- B) Передавать по сети
- C) Переиспользовать
- D) Создавать на каждый вызов

<details><summary>Ответ</summary>

**C.** Соединение дорогое.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что ответит непереопределённый метод?

- A) `OK` с пустым телом
- B) `NotFound`
- C) Процесс упадёт
- D) `Unimplemented`

<details><summary>Ответ</summary>

**D.** Так делает базовый класс.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Какие файлы создаёт protoc для Python?

- A) `greet_pb2.py` и `greet_pb2_grpc.py`
- B) `greet.py`
- C) `greet.cs`
- D) `greet.json`

<details><summary>Ответ</summary>

**A.** Сообщения и сервис раздельно.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Когда допустим HTTP/2 без TLS?

- A) Только для стримов
- B) Локально или за доверенным прокси
- C) Всегда в интернете
- D) Никогда не работает

<details><summary>Ответ</summary>

**B.** Данные не защищены.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему блокирующий `SayHello` плох в веб-приложении?

- A) Не отправляет deadline
- B) Отключает TLS
- C) Занимает поток пула
- D) Не поддерживает строки

<details><summary>Ответ</summary>

**C.** Используйте `Async`.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что ограничивает синхронный Python-сервер?

- A) Число полей
- B) Длина имени сервиса
- C) Версия JSON
- D) Размер пула потоков

<details><summary>Ответ</summary>

**D.** Обработчик занимает поток.
→ [Экспертная](expert.ru.md)

</details>
