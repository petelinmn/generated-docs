---
title: "Квиз: YARP"
lang: ru
track: system-design
kind: library
doc: quiz
slug: yarp
part: 2
tags: [yarp, reverse-proxy, api-gateway, load-balancing, aspnet-core]
versions: "YARP 2.3.0, .NET 11"
status: draft
updated: 2026-12-08
---

# Квиз: YARP

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Чем является YARP?

- A) Брокером сообщений
- B) Библиотекой для ASP.NET Core
- C) Отдельным демоном на C
- D) Базой данных

<details><summary>Ответ</summary>

**B.** Прокси строится в вашем приложении.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Куда указывает route?

- A) На контроллер
- B) На базу
- C) На cluster
- D) Прямо на destination

<details><summary>Ответ</summary>

**C.** Destinations живут в кластере.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `PathRemovePrefix: /shop` для `/shop/items` даст backend'у:

- A) `/shop/items`
- B) `/`
- C) `/shop`
- D) `/items`

<details><summary>Ответ</summary>

**D.** Префикс удаляется.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Нужен ли перезапуск для изменения конфигурации из `IConfiguration`?

- A) Нет, она перечитывается
- B) Да
- C) Только для destinations
- D) Только в Linux

<details><summary>Ответ</summary>

**A.** Изменения применяются на ходу.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Клиент прислал `X-Forwarded-For`. По умолчанию backend получит:

- A) Ничего
- B) Адрес соединения с прокси
- C) Значение клиента
- D) Оба всегда

<details><summary>Ответ</summary>

**B.** Значение заменяется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Все destinations помечены больными: код ответа?

- A) 200
- B) 301
- C) 503
- D) 404

<details><summary>Ответ</summary>

**C.** Некуда отправить.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `ActivityTimeout` ограничивает:

- A) Всю длительность запроса
- B) Время DNS
- C) Жизнь cookie
- D) Время без активности

<details><summary>Ответ</summary>

**D.** Долгий поток с данными не прерывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Session affinity гарантирует, что:

- A) Ничего жёстко: это предпочтение
- B) Состояние не потеряется
- C) Запрос всегда на тот же узел
- D) Узел не упадёт

<details><summary>Ответ</summary>

**A.** Узел может стать недоступен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 `MapReverseProxy(p => p.Use(…))` без `UseLoadBalancing`:

- A) Прокси не запустится
- B) Балансировка не выполняется
- C) Добавится автоматически
- D) Не скомпилируется

<details><summary>Ответ</summary>

**B.** Делегат заменяет конвейер.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему повторы не встроены?

- A) Они встроены
- B) Из-за TLS
- C) Тело передаётся потоком, а операции бывают неидемпотентными
- D) Это запрещено HTTP

<details><summary>Ответ</summary>

**C.** Повтор небезопасен по умолчанию.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Ограничение 100 запросов в окне, три реплики прокси:

- A) Ровно 100
- B) Около 33
- C) Ограничение отключается
- D) До 300 в сумме

<details><summary>Ответ</summary>

**D.** Счётчик в памяти каждой реплики.
→ [Экспертная теория](expert.ru.md)

</details>
