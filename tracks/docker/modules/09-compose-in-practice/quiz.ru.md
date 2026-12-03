---
title: "Квиз: Compose на практике"
lang: ru
track: docker
kind: module
doc: quiz
slug: 09-compose-in-practice
part: 2
tags: [docker,docker-compose,healthcheck,profiles,env-file,override]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Квиз: Compose на практике

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как заставить `client` ждать здоровья `api`?

- A) `restart: always`
- B) `depends_on` с `condition: service_healthy` и `healthcheck` у `api`
- C) `sleep` в `client`
- D) `ports` у `api`

<details><summary>Ответ</summary>

**B.** Короткий `depends_on` задаёт только порядок.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Зачем `$$GREETING` в `command`?

- A) Для двойной подстановки
- B) Чтобы скрыть переменную
- C) Чтобы подстановка выполнилась внутри контейнера, а не Compose
- D) Опечатка

<details><summary>Ответ</summary>

**C.** `$$` превращается в одиночный `$`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Запустится ли сервис `debug` при `docker compose up`?

- A) Да
- B) Только в Linux
- C) Только с `-d`
- D) Нет, нужен `--profile debug`

<details><summary>Ответ</summary>

**D.** Сервисы с профилем включаются явно.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что победит: `GREETING` в оболочке или в `.env`?

- A) Оболочка
- B) `.env`
- C) Значение по умолчанию
- D) Случайное

<details><summary>Ответ</summary>

**A.** В нашем запуске получили `GREETING=shell`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что показывает `docker compose config`?

- A) Образы
- B) Итог после слияния файлов и подстановки
- C) Логи
- D) Статус контейнеров

<details><summary>Ответ</summary>

**B.** Полезно для проверки в CI.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Как передать секрет в сервис безопаснее, чем через `environment`?

- A) `command`
- B) `labels`
- C) `secrets`: файл в `/run/secrets`
- D) `ARG`

<details><summary>Ответ</summary>

**C.** Не виден в переменных окружения.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как объединить два файла Compose?

- A) `cat a b`
- B) Нельзя
- C) `docker compose merge`
- D) `-f a.yaml -f b.yaml`

<details><summary>Ответ</summary>

**D.** Поздние перекрывают ранние.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `include:`?

- A) Подключает другой compose-файл как часть проекта
- B) Включает профиль
- C) Импортирует образ
- D) Включает логи

<details><summary>Ответ</summary>

**A.** Удобно для общих сервисов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что будет, если `depends_on` ссылается на `service_healthy`, а `healthcheck` нет?

- A) Сервис запустится без ожидания
- B) Условие невыполнимо, проект не поднимется
- C) Ничего
- D) Проверка создастся сама

<details><summary>Ответ</summary>

**B.** Нужна явная проверка здоровья.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Почему `client` в статусе `exited` — не ошибка?

- A) Нет памяти
- B) Сеть недоступна
- C) Это команда-однократка, она завершилась
- D) Compose упал

<details><summary>Ответ</summary>

**C.** Код выхода видно в `ps -a`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Кто выполняет команду `healthcheck`?

- A) Compose на хосте
- B) Реестр
- C) Браузер
- D) Docker Engine внутри контейнера

<details><summary>Ответ</summary>

**D.** Поэтому нужны утилиты в образе.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Как объединяются списки и скаляры при слиянии файлов?

- A) Списки объединяются, скаляры заменяются
- B) Всё заменяется
- C) Всё объединяется
- D) Берётся первый файл

<details><summary>Ответ</summary>

**A.** Поэтому порядок `-f` важен.
→ [Экспертная теория](expert.ru.md)

</details>
