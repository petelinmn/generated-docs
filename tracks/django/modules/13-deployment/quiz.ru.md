---
title: "Квиз: 13 · Развёртывание"
lang: ru
track: django
kind: module
doc: quiz
slug: 13-deployment
part: 3
tags: [django, deployment, wsgi, asgi, static-files, docker, zero-downtime]
versions: "Django 6.1, Gunicorn 27, WhiteNoise 6.12; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 13 · Развёртывание

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `collectstatic`?

- A) сжимает базу
- B) собирает статику приложений в одну папку
- C) загружает файлы покупателей
- D) запускает nginx

<details>
<summary>Ответ</summary>


**B.** С хранилищем WhiteNoise ещё добавляет хеш и сжатие. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему `SECRET_KEY` читают без значения по умолчанию?

<details>
<summary>Ответ</summary>


Чтобы проект без секрета не запустился вовсе. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Зачем адрес `/health/`?

<details>
<summary>Ответ</summary>


Платформа узнаёт, можно ли посылать сюда запросы. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему статику разрешено хранить в браузере годами?

<details>
<summary>Ответ</summary>


При изменении содержимого меняется имя файла. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что даёт соглашение WSGI?

<details>
<summary>Ответ</summary>


Сервер приложений можно заменить, не меняя проект. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что сделает Gunicorn с начатым запросом при `SIGTERM`?

<details>
<summary>Ответ</summary>


Дождётся его в пределах `--graceful-timeout`. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Чем опасен новый столбец с `default` во время выпуска?

<details>
<summary>Ответ</summary>


Значения по умолчанию в базе нет, и старый код не сможет вставить строку. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему миграции не запускают при старте каждого контейнера?

<details>
<summary>Ответ</summary>


Несколько контейнеров выполнят их одновременно, а сбой остановит весь запуск. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 База недоступна минуту, и все процессы перезапустились. В чём ошибка?

<details>
<summary>Ответ</summary>


Liveness проверяет базу; эта проверка принадлежит readiness. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Восемь процессов по четыре потока. Сколько соединений с базой возможно?

<details>
<summary>Ответ</summary>


До 32 с одного экземпляра. → [Экспертная теория](expert.ru.md)


</details>
