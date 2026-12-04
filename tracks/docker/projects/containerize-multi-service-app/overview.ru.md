---
title: "Проект: контейнеризация многосервисного приложения"
lang: ru
track: docker
kind: project
doc: overview
slug: containerize-multi-service-app
part: 2
tags: [docker, compose, healthcheck, volumes, networking]
status: draft
updated: 2026-12-04
---

# Проект: контейнеризация многосервисного приложения

🌐 **Русский** · [English](overview.en.md)

> Упаковываем приложение из трёх сервисов — веб, API и база данных — в образы и запускаем через Compose с healthcheck, томами и сетями. Закрепляет Dockerfile, тома, сети и Compose.

**Закрепляет модули:** [03 · Dockerfile](../../modules/03-dockerfile/overview.ru.md), [04 · Тома и данные](../../modules/04-volumes-and-data/overview.ru.md), [05 · Сети](../../modules/05-networking/overview.ru.md), [06 · Compose](../../modules/06-compose/overview.ru.md), [09 · Compose на практике](../../modules/09-compose-in-practice/overview.ru.md)  
**Время:** ~5–7 ч

## Требования

### Обязательные

- Три сервиса: статический веб-сервер, API (любой язык) и база данных; образы и контейнеры с префиксом `learn-`.
- `compose.yaml`: порядок запуска по `depends_on` с `condition: service_healthy`, healthcheck у API и базы.
- Данные базы — в именованном томе; после пересоздания контейнера данные сохраняются.
- Сети: база доступна только API, веб — снаружи; наружу опубликован один порт.
- Конфигурация — через переменные окружения и `.env` (он в `.gitignore`); пароли не в образе.

### Дополнительные

- Файл `compose.override.yaml` для разработки с монтированием исходников.
- Запуск процессов не от root.
- Ограничения ресурсов контейнеров.

## Архитектура

```mermaid
flowchart LR
    U[Browser] -->|published port| W[web]
    W --> A[api]
    A --> D[(db)]
    D --- V[(named volume)]
```

Сеть `backend` содержит API и базу, сеть `frontend` — веб и API: база не видна вебу.

## Этапы

1. D
2. o
3. c
4. k
5. e
6. r
7. f
8. i
9. l
10. e
11.  
12. д
13. л
14. я
15.  
16. A
17. P
18. I
19.  
20. и
21.  
22. к
23. о
24. н
25. ф
26. и
27. г
28. у
29. р
30. а
31. ц
32. и
33. я
34.  
35. в
36. е
37. б
38. -
39. с
40. е
41. р
42. в
43. е
44. р
45. а
46. .

## Критерии готовности

- `
- d
- o
- c
- k
- e
- r
-  
- c
- o
- m
- p
- o
- s
- e
-  
- u
- p
- `
-  
- п
- о
- д
- н
- и
- м
- а
- е
- т
-  
- в
- с
- ё
-  
- о
- д
- н
- о
- й
-  
- к
- о
- м
- а
- н
- д
- о
- й
-  
- н
- а
-  
- ч
- и
- с
- т
- о
- й
-  
- м
- а
- ш
- и
- н
- е
- .

## Подсказки

<details><summary>Застрял на порядке запуска</summary>

`depends_on` без условия ждёт только запуск контейнера, а не готовность: добавьте healthcheck и `condition: service_healthy` ([09 · Compose на практике](../../modules/09-compose-in-practice/overview.ru.md)).

</details>

## Решение

Ваш код — в [src/](src/).
