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
updated: 2026-12-07
---

# Квиз: YARP

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Куда указывает route?

- A) На базу
- B) На cluster
- C) Прямо на destination
- D) На контроллер

<details><summary>Ответ</summary>

**B.** Destinations живут в кластере.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `PathRemovePrefix: /shop` для `/shop/items` даст backend'у:

- A) `/`
- B) `/shop`
- C) `/items`
- D) `/shop/items`

<details><summary>Ответ</summary>

**C.** Префикс удаляется.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Нужен ли перезапуск для изменения конфигурации из `IConfiguration`?

- A) Да
- B) Только для destinations
- C) Только в Linux
- D) Нет, она перечитывается

<details><summary>Ответ</summary>

**D.** Изменения применяются на ходу.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Клиент прислал `X-Forwarded-For`. По умолчанию backend получит:

- A) Адрес соединения с прокси
- B) Значение клиента
- C) Оба всегда
- D) Ничего

<details><summary>Ответ</summary>

**A.** Значение заменяется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Все destinations помечены больными: код ответа?

- A) 301
- B) 503
- C) 404
- D) 200

<details><summary>Ответ</summary>

**B.** Некуда отправить.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `ActivityTimeout` ограничивает:

- A) Время DNS
- B) Жизнь cookie
- C) Время без активности
- D) Всю длительность запроса

<details><summary>Ответ</summary>

**C.** Долгий поток с данными не прерывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Session affinity гарантирует, что:

- A) Состояние не потеряется
- B) Запрос всегда на тот же узел
- C) Узел не упадёт
- D) Ничего жёстко: это предпочтение

<details><summary>Ответ</summary>

**D.** Узел может стать недоступен.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 `MapReverseProxy(p => p.Use(…))` без `UseLoadBalancing`:

- A) Балансировка не выполняется
- B) Добавится автоматически
- C) Не скомпилируется
- D) Прокси не запустится

<details><summary>Ответ</summary>

**A.** Делегат заменяет конвейер.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Почему повторы не встроены?

- A) Из-за TLS
- B) Тело передаётся потоком, а операции бывают неидемпотентными
- C) Это запрещено HTTP
- D) Они встроены

<details><summary>Ответ</summary>

**B.** Повтор небезопасен по умолчанию.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Ограничение 100 запросов в окне, три реплики прокси:

- A) Около 33
- B) Ограничение отключается
- C) До 300 в сумме
- D) Ровно 100

<details><summary>Ответ</summary>

**C.** Счётчик в памяти каждой реплики.
→ [Экспертная теория](expert.ru.md)

</details>
