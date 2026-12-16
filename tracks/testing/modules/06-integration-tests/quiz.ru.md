---
title: "Квиз: интеграционные тесты"
lang: ru
track: testing
kind: module
doc: quiz
slug: 06-integration-tests
part: 2
tags: [integration-testing, testcontainers, webapplicationfactory, test-database]
status: draft
updated: 2026-12-16
---

# Квиз: интеграционные тесты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Открывает ли `TestClient` сетевой порт?

- A) Да, всегда 80
- B) Да, случайный
- C) Только на Linux
- D) Нет, вызывает приложение в процессе

<details><summary>Ответ</summary>

**D.** Запрос передаётся напрямую.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что проверяет тест дубликата email?

- A) Ограничение базы
- B) Мок
- C) Сеть
- D) UI

<details><summary>Ответ</summary>

**A.** Уникальность обеспечивает СУБД.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что делает Testcontainers?

- A) Деплоит в production
- B) Запускает одноразовые контейнеры для тестов
- C) Заменяет Docker
- D) Мокает SQL

<details><summary>Ответ</summary>

**B.** И удаляет их после.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Код 201 означает?

- A) Ошибка сервера
- B) Перенаправление
- C) Ресурс создан
- D) Не найден

<details><summary>Ответ</summary>

**C.** Так отвечает `POST /users`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему `scope="module"` для контейнера?

- A) Иначе не работает
- B) Для параллельности
- C) Ради покрытия
- D) Старт контейнера дорог

<details><summary>Ответ</summary>

**D.** Изоляцию даёт откат.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Когда откат транзакции не годится?

- A) Код сам делает commit
- B) Таблица пустая
- C) Используется psycopg
- D) Тестов больше двух

<details><summary>Ответ</summary>

**A.** Изменения уже зафиксированы.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как заменить зависимость в ASP.NET Core тестах?

- A) Переменной `PATH`
- B) `ConfigureTestServices`
- C) `Assert.Replace`
- D) Правкой `Program.cs`

<details><summary>Ответ</summary>

**B.** Регистрация в тесте имеет приоритет.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Чем плох SQLite вместо PostgreSQL?

- A) Платный
- B) Не работает в CI
- C) Отличается поведение и диалект
- D) Не умеет SELECT

<details><summary>Ответ</summary>

**C.** Часть ошибок не проявится.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что не проверяет `TestServer`?

- A) Маршрутизацию
- B) Middleware
- C) Сериализацию
- D) TLS и Kestrel

<details><summary>Ответ</summary>

**D.** Сокетов нет.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Зачем служебный контейнер Ryuk?

- A) Убирать контейнеры после аварии
- B) Ускорять сборку
- C) Хранить данные
- D) Проксировать HTTP

<details><summary>Ответ</summary>

**A.** Даже если процесс тестов убит.
→ [Экспертная](expert.ru.md)

</details>
