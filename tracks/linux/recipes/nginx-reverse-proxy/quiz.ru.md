---
title: "Квиз: Nginx как reverse proxy"
lang: ru
track: linux
kind: recipe
doc: quiz
slug: nginx-reverse-proxy
part: 2
tags: [nginx, reverse-proxy, tls, load-balancing]
versions: "Ubuntu 26.04, nginx"
status: draft
updated: 2026-12-07
---

# Квиз: Nginx как reverse proxy

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что проверить перед `reload`?

- A) `curl`
- B) `nginx -t`
- C) `nginx -v`
- D) `systemctl status`

<details><summary>Ответ</summary>

**B.** Проверяет синтаксис и файлы.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где должно слушать приложение за прокси?

- A) На порту 443
- B) Неважно
- C) На 127.0.0.1 или сокете
- D) На 0.0.0.0

<details><summary>Ответ</summary>

**C.** Иначе прокси можно обойти.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `return 301 https://$host$request_uri`?

- A) Проксирует
- B) Отклоняет
- C) Шифрует тело
- D) Перенаправляет на HTTPS

<details><summary>Ответ</summary>

**D.** Путь сохраняется.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Блок `upstream` нужен для:

- A) Группы серверов приложения
- B) Настройки TLS
- C) Логов
- D) Статических файлов

<details><summary>Ответ</summary>

**A.** И алгоритма балансировки.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `location /api/ { proxy_pass http://b/; }`, запрос `/api/users`. Что получит backend?

- A) `/`
- B) `/users`
- C) `/api/users`
- D) `//api/users`

<details><summary>Ответ</summary>

**B.** Префикс заменён на `/`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Клиент получил 413. Что изменить?

- A) `worker_processes`
- B) `keepalive`
- C) `client_max_body_size`
- D) `proxy_read_timeout`

<details><summary>Ответ</summary>

**C.** По умолчанию 1m.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем `proxy_set_header Connection ""` с `keepalive`?

- A) Чтобы отключить TLS
- B) Для WebSocket
- C) Чтобы скрыть сервер
- D) Чтобы соединения с upstream переиспользовались

<details><summary>Ответ</summary>

**D.** Иначе передаётся `close`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Все upstream остановлены. Какой код?

- A) 502
- B) 404
- C) 500
- D) 200

<details><summary>Ответ</summary>

**A.** Bad Gateway.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Запрос с неизвестным `Host` попадёт:

- A) В последний блок
- B) В `default_server` или первый блок на этом порту
- C) Никуда
- D) Во все блоки

<details><summary>Ответ</summary>

**B.** Задайте явный default.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Имя upstream в `proxy_pass` сменило IP. Что произойдёт?

- A) Упадёт
- B) Переключится через 60 с всегда
- C) Nginx продолжит ходить на старый до reload
- D) Сразу переключится

<details><summary>Ответ</summary>

**C.** Нужны `resolver` и переменная.
→ [Экспертная теория](expert.ru.md)

</details>
