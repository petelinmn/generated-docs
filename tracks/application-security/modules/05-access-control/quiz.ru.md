---
title: "Квиз: контроль доступа"
lang: ru
track: application-security
kind: module
doc: quiz
slug: 05-access-control
part: 1
tags: [security, application-security, authorization, idor, mass-assignment]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Квиз: контроль доступа

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Пользователь меняет `id` в адресе и видит чужой счёт. Это

- A) XSS
- B) IDOR
- C) CSRF
- D) инъекция

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Откуда брать идентификатор текущего пользователя?

- A) из параметра запроса
- B) из скрытого поля формы
- C) из проверенной сессии или токена
- D) из `localStorage`

<details><summary>Ответ</summary>

**C.** Остальное клиент меняет как угодно. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Найди ошибку

```csharp
app.MapDelete("/posts/{id}", (int id, Db db) => db.Delete(id)).RequireAuthorization();
```

<details><summary>Ответ</summary>

Проверяется только вход: любой пользователь удалит любой пост. Нужна проверка автора. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Что произойдёт с конечной точкой без атрибутов при fallback policy «нужен вход»?

<details><summary>Ответ</summary>

Анонимный запрос получит `401`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Что выведет обработчик на тело `{"name":"eve","isAdmin":true}`?

```csharp
app.MapPost("/users", (User u) => $"name={u.Name} admin={u.IsAdmin}");
```

<details><summary>Ответ</summary>

```text
name=eve admin=True
```

Это массовое присваивание. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какая защита от массового присваивания основная?

- A) отдельный DTO с разрешёнными полями
- B) проверка на клиенте
- C) HTTPS
- D) CORS

<details><summary>Ответ</summary>

**A.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какие модели учитывают конкретный объект? Выбери все

- [ ] A) ABAC
- [ ] B) ReBAC
- [ ] C) чистый RBAC

<details><summary>Ответ</summary>

**A, B.** RBAC смотрит только на роль. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Где фильтровать список объектов пользователя?

<details><summary>Ответ</summary>

В самом запросе к базе, чтобы чужие данные не покидали хранилище и не ломалась постраничная выдача. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Защищает ли глобальный фильтр EF Core от всех обходов?

<details><summary>Ответ</summary>

Нет: его можно отключить `IgnoreQueryFilters`, а код мимо ORM его не видит. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем опасен кэш по URL для личных данных?

<details><summary>Ответ</summary>

Ответ одного пользователя достанется другому; нужен `Cache-Control: private` или `no-store`. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что раскрывает UUIDv7 помимо самого идентификатора?

<details><summary>Ответ</summary>

Время создания объекта. → [Экспертная теория](expert.ru.md)

</details>
