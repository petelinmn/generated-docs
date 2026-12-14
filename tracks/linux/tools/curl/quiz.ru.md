---
title: "Квиз: curl"
lang: ru
track: linux
kind: library
doc: quiz
slug: curl
part: 1
tags: [curl, http, api, debugging, tls]
versions: "curl 8.18.0 (Ubuntu 26.04)"
status: draft
updated: 2026-12-14
---

# Квиз: curl

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Куда по умолчанию выводится тело ответа?

- A) В файл с именем из URL
- B) В stdout
- C) В stderr
- D) Никуда

<details><summary>Ответ</summary>

**B.** В файл — с `-o` или `-O`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `-d`?

- A) Включает отладку
- B) Отправляет тело и делает POST
- C) Удаляет ресурс
- D) Задаёт задержку

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как увидеть отправленные заголовки?

<details><summary>Ответ</summary>

`-v`: строки с `>` — отправленное, с `<` — полученное.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Почему URL с `&` берут в кавычки?

<details><summary>Ответ</summary>

Иначе `&` прочитает оболочка: команда уйдёт в фон, а часть параметров потеряется.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что выведет код?

`curl -s $B/missing; echo "exit $?"`

<details><summary>Ответ</summary>

Тело ошибки и `exit 0`: без `-f` статус 404 не влияет на код возврата.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какой ключ ограничивает всё время операции?

- A) `--connect-timeout`
- B) `-m`
- C) `--retry-delay`
- D) `-w`

<details><summary>Ответ</summary>

**B.** A ограничивает только соединение.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Выберите верные утверждения о перенаправлениях

- [ ] A) Без `-L` curl их не выполняет
- [ ] B) После 302 POST становится GET
- [ ] C) После 307 метод и тело сохраняются
- [ ] D) `-X POST` помогает сохранить тело

<details><summary>Ответ</summary>

**A, B, C.** D неверно: меняется только название метода.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Найдите ошибку

`curl -d @users.csv https://api.example.com/import`

<details><summary>Ответ</summary>

`-d` удалит переводы строк, и строки CSV склеятся. Нужно `--data-binary @users.csv`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Запрос `curl "http://api/items?ids[0]=1"` падает с ошибкой разбора. Почему?

<details><summary>Ответ</summary>

curl считает `[...]` диапазоном. Нужен `-g`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как проверить по HTTPS конкретный сервер за балансировщиком?

<details><summary>Ключевые пункты ответа</summary>

- `--resolve имя:443:адрес`;
- имя и SNI остаются настоящими, сертификат проверяется;
- подмена только заголовка `Host` для HTTPS недостаточна.

</details>
