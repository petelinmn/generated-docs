---
title: "Квиз: nginx"
lang: ru
track: linux
kind: library
doc: quiz
slug: nginx
part: 2
tags: [nginx, web-server, reverse-proxy, load-balancing, caching, tls]
versions: "nginx 1.28.3 (Ubuntu 26.04), 1.30"
status: draft
updated: 2026-12-14
---

# Квиз: nginx

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой процесс обслуживает запросы клиентов?

- A) master
- B) worker
- C) отдельный процесс на каждый запрос
- D) systemd

<details><summary>Ответ</summary>

**B.** Master только управляет; процесс на запрос nginx не создаёт.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что произойдёт при `reload` с ошибкой в конфигурации?

- A) nginx остановится
- B) Применится всё, кроме ошибочного файла
- C) Продолжит работать прежняя конфигурация
- D) Будут отдаваться 500

<details><summary>Ответ</summary>

**C.** Конфигурация применяется только целиком и только если проходит проверку.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `try_files $uri $uri/ =404;`?

<details><summary>Ответ</summary>

Ищет файл по пути запроса, затем каталог; если нет ни того ни другого, отвечает 404.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где искать причину 502?

- A) `access.log`
- B) `error.log`
- C) `mime.types`
- D) `nginx.pid`

<details><summary>Ответ</summary>

**B.** В `access.log` есть только код, причина — в `error.log`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что ответит nginx на `/docs/logo.png`?

```nginx
server {
    listen 8081;
    location = /             { return 200 "exact /\n"; }
    location /               { return 200 "prefix /\n"; }
    location /docs/          { return 200 "prefix /docs/\n"; }
    location ^~ /static/     { return 200 "^~ /static/\n"; }
    location ~ \.php$        { return 200 "regex php\n"; }
    location ~* \.(png|jpg)$ { return 200 "regex img\n"; }
}
```

<details><summary>Ответ</summary>

`regex img`. Самый длинный префикс `/docs/` не помечен `^~`, поэтому проверяются регулярные выражения, и картинка совпадает.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какой файл ищется для `/img/a.png` при `location /img/ { root /srv/img; }`?

- A) `/srv/img/a.png`
- B) `/srv/img/img/a.png`
- C) `/img/a.png`
- D) `/srv/a.png`

<details><summary>Ответ</summary>

**B.** `root` дописывает весь URI. Для варианта A нужен `alias /srv/img/;`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Выберите верные утверждения о балансировке

- [ ] A) `backup` получает запросы только при недоступности остальных
- [ ] B) `ip_hash` распределяет по адресу клиента
- [ ] C) Открытая версия сама опрашивает серверы по расписанию
- [ ] D) `least_conn` учитывает число активных соединений

<details><summary>Ответ</summary>

**A, B, D.** C неверно: проверки пассивные, по настоящим запросам.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 `rate=1r/s`, `burst=3 nodelay`. Сколько из 6 мгновенных запросов пройдёт?

<details><summary>Ответ</summary>

Четыре: один по расписанию и три из всплеска; остальные получат 503.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Найдите ошибку

```nginx
location /admin/ {
    deny all;
    return 200 "admin\n";
}
```

<details><summary>Ответ</summary>

`return` выполняется в фазе rewrite, до `deny`: страницу увидит любой. Уберите `return` или отдавайте содержимое другим способом.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему на `/b` пропал `X-Frame-Options`?

```nginx
server {
    listen 8086;
    add_header X-Frame-Options DENY;
    location /a { return 200 "a\n"; }
    location /b { add_header X-Extra 1; return 200 "b\n"; }
}
```

<details><summary>Ответ</summary>

В `/b` объявлен свой `add_header`, поэтому унаследованный список заменён целиком.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Чем опасен `proxy_cache` перед API с авторизацией?

<details><summary>Ключевые пункты ответа</summary>

- ключ по умолчанию не содержит `Authorization`;
- ответ одного пользователя может уйти другому;
- нужны `proxy_cache_bypass` и `proxy_no_cache` или `Cache-Control: private`.

</details>
