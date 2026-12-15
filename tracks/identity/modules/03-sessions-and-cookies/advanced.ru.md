---
title: "Сессии и cookie: продвинутая теория"
lang: ru
track: identity
kind: module
doc: advanced
slug: 03-sessions-and-cookies
part: 1
tags: [sessions, cookies, session-fixation, samesite, httponly, secure-cookie, logout, timeouts]
versions: ".NET 11, Python 3.14, RFC 6265bis (draft), OWASP Session Management Cheat Sheet"
status: draft
updated: 2026-12-15
---

# Сессии и cookie: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Фиксация сессии

Атакующий получает анонимный идентификатор, подсовывает его жертве (ссылка, соседний поддомен) и ждёт, пока жертва войдёт: если сервер оставил тот же идентификатор, атакующий уже владеет вошедшей сессией. Защита — **выдавать новый идентификатор после входа** (и после любого повышения привилегий); OWASP называет это обязательным.

Проверено на модели (хранилище в памяти):

```python
def login(self, old_sid, user, rotate=True):
    if not rotate:                                        # vulnerable: keeps the ID the client brought
        self.data[old_sid]["user"] = user
        return old_sid
    self.data.pop(old_sid, None)
    return self.create(user)                              # new ID after the privilege change
```

```text
fixation, no rotation: True ada        # the planted ID now belongs to a signed-in ada
with rotation:         False None ada  # the planted ID is dead, ada has a new one
```

Второе правило: сервер не принимает идентификатор, которого не выдавал (`get` возвращает `None` для неизвестного).

## Таймауты

У сессии два предела:

- **таймаут бездействия** — сколько можно не обращаться;
- **абсолютный таймаут** — предельный возраст независимо от активности.

Проверено на модели (900 с бездействия, 28800 с абсолюта): в момент 800 сессия жива; через 901 секунду бездействия — удалена; сессия, которую постоянно «поддерживает» активность, всё равно истекла, когда с момента создания прошло 28900 секунд.

Значения выбирают по ценности ресурса. OWASP приводит примеры бездействия: 2–5 минут для особо ценных приложений и 15–30 минут для малорисковых (это примеры, а не пределы). NIST SP 800-63B-4 задаёт для повторной аутентификации: AAL1 — 30 дней всего; AAL2 — 24 часа всего и 1 час бездействия; AAL3 — 12 часов всего и 15 минут бездействия.

## Выход

Выход должен как минимум **удалить сессию на сервере**; удаление cookie в браузере — дополнение. Проверено: после `logout` запись исчезает (`get` вернул `None`), и украденный идентификатор перестаёт работать. Если клиент только стёр cookie, украденная копия идентификатора продолжает действовать до таймаута.

## Где хранить идентификатор на клиенте

В cookie с `HttpOnly`. OWASP прямо советует не хранить токены аутентификации, идентификаторы сессий, JWT и refresh-токены в `localStorage` и `sessionStorage`: любой скрипт на странице (XSS) их прочитает. Ответы с идентификатором сессии отдают с `Cache-Control: no-store`.

## SameSite и CSRF

`SameSite=Lax` не отправляет cookie в большинстве межсайтовых подзапросов, `Strict` — ни в одном межсайтовом переходе; это снижает риск CSRF, но не заменяет токены: подробнее — в [модуле о межсайтовых запросах](../../../application-security/modules/04-cross-site-requests/advanced.ru.md). Задавайте `SameSite` явно, а не полагайтесь на значение по умолчанию.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [Redis как хранилище сессий](../../../redis/overview.ru.md).

## Источники

- [OWASP: Session Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
- [NIST SP 800-63B-4, раздел 2](https://pages.nist.gov/800-63-4/sp800-63b.html)
