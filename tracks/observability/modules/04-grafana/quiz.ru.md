---
title: "Квиз: Grafana"
lang: ru
track: observability
kind: module
doc: quiz
slug: 04-grafana
part: 1
tags: [observability, grafana, dashboard, data-source, provisioning, variables, panels]
versions: "Grafana 13.4"
status: draft
updated: 2026-12-15
---

# Квиз: Grafana

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что хранит Grafana?

- A) Метрики
- B) Дашборды, пользователей, настройки; данные остаются в источниках
- C) Логи
- D) Трассы

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Для чего нужен источник данных?

<details><summary>Ответ</summary>

Подключение Grafana к хранилищу (Prometheus, Loki и др.), из которого панели берут данные.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что значит `access: proxy`?

- A) Запросы идут из браузера
- B) Запросы выполняет сервер Grafana
- C) Источник выключен
- D) Доступ только на чтение

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какая панель показывает одно число?

<details><summary>Ответ</summary>

`stat`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Для чего переменные дашборда?

- A) Для паролей
- B) Чтобы один дашборд работал для разных значений (сервис, окружение)
- C) Для шифрования
- D) Для экспорта

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как переменная `service` попадает в запрос?

<details><summary>Ответ</summary>

Подстановкой `$service` в выражение панели.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что такое provisioning?

- A) Резервное копирование
- B) Описание источников и дашбордов файлами, которые читает Grafana
- C) Шифрование
- D) Обновление

<details><summary>Ответ</summary>

**B.**
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как безопасно подключить CI к API?

<details><summary>Ответ</summary>

Сервисный аккаунт с минимальной ролью и токен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что вернёт API без учётных данных?

<details><summary>Ответ</summary>

`401`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Какую единицу задаёт `percentunit`?

<details><summary>Ответ</summary>

Доли: 0,1 показывается как 10%.
→ [Базовая теория](basics.ru.md)

</details>

## 11. 🔴 Почему provisioned-дашборд нельзя удалить через API?

- A) Это ошибка
- B) Источник истины — файл
- C) Нужна другая роль
- D) Он зашифрован

<details><summary>Ответ</summary>

**B.**
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему дашборд лучше связывать с `uid` источника, а не с именем?

<details><summary>Ответ</summary>

Имя можно изменить, `uid` стабилен; переименование не ломает дашборды.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Чем опасен дашборд с 30 панелями и обновлением раз в 5 секунд?

<details><summary>Ответ</summary>

Каждое обновление — запросы к Prometheus; нагрузка умножается на число зрителей. Помогают записывающие правила и разумный `refresh`.
→ [Экспертная теория](expert.ru.md)

</details>
