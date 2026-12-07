---
title: "Квиз: Веб-приложение с БД"
lang: ru
track: kubernetes
kind: recipe
doc: quiz
slug: deploy-web-app-with-db
part: 2
tags: [statefulset,secret,postgresql,readiness-probe,deployment,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2026-12-07
---

# Квиз: Веб-приложение с БД

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Каким объектом запускают базу в этом рецепте?

- A) Job
- B) StatefulSet
- C) Deployment
- D) DaemonSet

<details><summary>Ответ</summary>

**B.** Нужны стабильное имя и том.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как приложение находит базу?

- A) По `localhost`
- B) Через ConfigMap с IP
- C) По DNS-имени Service `db`
- D) По IP пода

<details><summary>Ответ</summary>

**C.** IP подов меняются.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где лежит пароль?

- A) В образе приложения
- B) В Deployment открытым текстом
- C) В Service
- D) В Secret

<details><summary>Ответ</summary>

**D.** Secret передаётся через `envFrom`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что переживает удаление пода `db-0`?

- A) Данные в PVC
- B) Память процесса
- C) IP пода
- D) Ничего

<details><summary>Ответ</summary>

**A.** Новый под получает тот же PVC.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает readiness probe приложения при недоступной БД?

- A) Ничего
- B) Убирает под из Service
- C) Перезапускает под
- D) Удаляет Deployment

<details><summary>Ответ</summary>

**B.** Перезапуск — дело liveness.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему liveness приложения не обращается к базе?

- A) Так быстрее сборка
- B) База не отвечает по HTTP
- C) Чтобы сбой БД не перезапускал все поды
- D) Это запрещено Kubernetes

<details><summary>Ответ</summary>

**C.** Иначе будут каскадные перезапуски.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем задан `PGDATA` подкаталогом?

- A) Чтобы ускорить запросы
- B) Требует Kubernetes
- C) Для репликации
- D) Корень тома может быть непустым

<details><summary>Ответ</summary>

**D.** PostgreSQL инициализирует только пустой каталог.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что вернёт `base64 -d` для значения из Secret?

- A) Исходный текст
- B) Хэш
- C) Зашифрованные байты
- D) Ошибку

<details><summary>Ответ</summary>

**A.** base64 — не шифрование.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что даст `replicas: 3` в этом StatefulSet?

- A) Одну базу с тремя копиями данных
- B) Три независимые базы
- C) Репликацию master-replica
- D) Шардинг

<details><summary>Ответ</summary>

**B.** Репликацию настраивает оператор или вы сами.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Изменили `POSTGRES_PASSWORD` в Secret и перезапустили под. Какой пароль в базе?

- A) Пустой
- B) База не запустится
- C) Старый: переменная учитывается только при первой инициализации
- D) Новый

<details><summary>Ответ</summary>

**C.** Пароль меняют командой SQL.
→ [Экспертная теория](expert.ru.md)

</details>
