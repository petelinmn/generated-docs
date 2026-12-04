---
title: "Проект: сервис на Claude API"
lang: ru
track: claude
kind: project
doc: overview
slug: api-service
part: 2
tags: [claude-api, streaming, structured-output, service]
status: draft
updated: 2026-12-04
---

# Проект: сервис на Claude API

🌐 **Русский** · [English](overview.en.md)

> Строим небольшой HTTP-сервис, который отвечает на запросы через Claude: потоковый ответ и структурированный JSON. Закрепляет Messages API, streaming, structured output и prompt caching.

**Закрепляет модули:** [02 · Messages API](../../modules/02-messages-api/overview.ru.md), [04 · Структурированный вывод](../../modules/04-structured-output/overview.ru.md), [05 · Кэширование промптов](../../modules/05-prompt-caching/overview.ru.md), [17 · Продакшен](../../modules/17-production/overview.ru.md)  
**Помогут материалы:** [Anthropic SDK](../../libraries/anthropic-sdk/overview.ru.md)  
**Время:** ~5–7 ч

## Требования

### Обязательные

- Эндпоинт `POST /summarize`: принимает текст, возвращает ответ потоком (server-sent events).
- Эндпоинт `POST /extract`: возвращает данные строго по JSON-схеме и проверяет их на своей стороне.
- Ключ API — только из переменной окружения; модель и лимит токенов — в настройках.
- Обработка ошибок API: превышение лимита, перегрузка, обрыв потока — понятный ответ клиенту и повтор с задержкой там, где это уместно.
- Тесты без сети: клиент API подменяется заглушкой.

### Дополнительные

- Prompt caching для длинной системной инструкции.
- Учёт токенов и стоимости в логах каждого запроса.
- Лимит запросов на клиента.

## Архитектура

```mermaid
flowchart LR
    C[Client] --> S[HTTP service]
    S --> V[Validation]
    V --> A[Claude Messages API]
    A -->|stream| S
    A -->|JSON by schema| V2[Schema check]
    V2 --> S
```

Клиент Claude создаётся в одном месте и передаётся в обработчики — так его легко подменить в тестах.

## Этапы

1. К
2. а
3. р
4. к
5. а
6. с
7.  
8. с
9. е
10. р
11. в
12. и
13. с
14. а
15.  
16. и
17.  
18. н
19. а
20. с
21. т
22. р
23. о
24. й
25. к
26. и
27.  
28. и
29. з
30.  
31. о
32. к
33. р
34. у
35. ж
36. е
37. н
38. и
39. я
40. .

## Критерии готовности

- Т
- е
- с
- т
- ы
-  
- п
- р
- о
- х
- о
- д
- я
- т
-  
- б
- е
- з
-  
- к
- л
- ю
- ч
- а
-  
- и
-  
- б
- е
- з
-  
- с
- е
- т
- и
- .

## Подсказки

<details><summary>Застрял на потоке</summary>

Сначала добейтесь работы без потока, затем замените вызов на потоковый и отдавайте клиенту фрагменты по мере поступления ([02 · Messages API](../../modules/02-messages-api/overview.ru.md)).

</details>

## Решение

Ваш код — в [src/](src/).
