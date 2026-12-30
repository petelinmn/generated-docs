---
title: "Доступ и безопасность: экспертная теория"
lang: ru
track: graphql
kind: module
doc: expert
slug: 07-auth-and-security
part: 2
tags: [graphql, authorization, security, depth-limit, rate-limiting]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Доступ и безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Атаки

Глубокая рекурсия, широкие алиасы, пакеты операций (если сервер принимает массив), перебор паролей алиасами мутации, инъекции через аргументы в SQL.

## Доверенные документы

Сервер выполняет только зарегистрированные при сборке запросы — сильнейшая защита для своих клиентов, неприменимая к открытому API.

## Подвохи

- Интроспекция сама рекурсивна; в graphql-js есть правило, ограничивающее её глубину.
- Кеш DataLoader не должен переживать смену пользователя.
- Ошибка «не найдено» против «запрещено» раскрывает существование объекта.

## Компромиссы

Гибкость клиента против предсказуемости.

## Code review

Плохо:

```js
user: ({ id }, context) => {
  if (context.viewer.id !== id) throw new Error('forbidden');
  return db.user(id);
}
```

Замечания: другие пути (`review.author`) вернут того же пользователя без проверки.

Лучше: проверку поместить в загрузку пользователя или на поля типа `User`.

## Чек-лист code review

- Проверены ли все пути к данным?
- Есть ли пределы глубины, стоимости, `first`?
- Что видно в ошибках?
- Ограничены ли алиасы и пакеты?

## Вопросы с собеседований

**1. Где авторизация?**

<details><summary>Ответ</summary>

В слое данных или на типах.

</details>

**2. Чем опасен один адрес?**

<details><summary>Ответ</summary>

Нельзя ограничить по пути.

</details>

**3. Что такое предел глубины?**

<details><summary>Ответ</summary>

Ограничение вложенности.

</details>

**4. Достаточен ли он?**

<details><summary>Ответ</summary>

Нет: алиасы и списки.

</details>

**5. Как считать стоимость?**

<details><summary>Ответ</summary>

Веса и множители списков.

</details>

**6. Интроспекция и безопасность?**

<details><summary>Ответ</summary>

Отключение не защищает.

</details>

**7. Что такое trusted documents?**

<details><summary>Ответ</summary>

Только заранее известные запросы.

</details>

**8. CSRF в GraphQL?**

<details><summary>Ответ</summary>

Возможен при cookie и `GET`.

</details>

**9. Перебор паролей алиасами?**

<details><summary>Ответ</summary>

Много мутаций в одном запросе.

</details>

**10. Когда отклонять дорогой запрос?**

<details><summary>Ответ</summary>

До выполнения.

</details>

## Шпаргалка

- Права у данных; глубина, стоимость, тайм-аут.

## Связанные материалы

- [Безопасность инфраструктуры](../../../infrastructure-security/overview.ru.md)

## Источники

- [OWASP API Security Top 10](https://owasp.org/API-Security/)
- [graphql-js: MaxIntrospectionDepthRule](https://www.graphql-js.org/api-v16/validation/)
