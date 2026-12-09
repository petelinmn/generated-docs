---
title: "Квиз: DNS"
lang: ru
track: networks
kind: module
doc: quiz
slug: 04-dns
part: 1
tags: [networking, dns, resolver, ttl, caching, recursion, record-types]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Квиз: DNS

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 В каком порядке читается имя `www.example.test.` при разрешении?

- A) слева направо: `www`, затем `example`, затем `test`
- B) справа налево: корень, `test`, `example`, `www`
- C) в произвольном порядке
- D) только последняя метка

<details><summary>Ответ</summary>

**B.** Иерархия идёт от корня вниз: корневые серверы знают TLD, серверы TLD знают домен, авторитетные серверы владельца хранят записи.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какая запись нужна, чтобы имя указывало на IPv6-адрес?

- A) `A`
- B) `AAAA`
- C) `MX`
- D) `CNAME`

<details><summary>Ответ</summary>

**B.** `A` хранит IPv4, `MX` — почтовый сервер, `CNAME` — псевдоним на другое имя.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет код?

```python
import socket

try:
    socket.getaddrinfo("name.invalid", 80)
except socket.gaierror as e:
    print(type(e).__name__)
```

<details><summary>Ответ</summary>

```text
gaierror
```

Домен верхнего уровня `.invalid` зарезервирован и никогда не существует; ошибка разрешения имени в Python — `socket.gaierror`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что означает TTL в записи DNS?

- A) число переходов пакета
- B) сколько секунд ответ можно хранить в кеше
- C) задержку ответа сервера
- D) приоритет записи

<details><summary>Ответ</summary>

**B.** По истечении TTL кеш обязан запросить запись заново. (Число переходов пакета — это TTL в заголовке IP, другая сущность.)
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что вернёт мини-сервер из продвинутой теории на запрос имени, которого нет в зоне?

- A) код 0 и адрес `0.0.0.0`
- B) код 3 (NXDOMAIN) и пустой ответ
- C) код 2 (SERVFAIL)
- D) ничего, сервер промолчит

<details><summary>Ответ</summary>

**B.** Сервер ставит код ответа 3 и нулевое число записей в секции ответа.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что выведет код?

```python
def reverse_name(ip):
    return ".".join(reversed(ip.split("."))) + ".in-addr.arpa"

print(reverse_name("203.0.113.7"))
```

<details><summary>Ответ</summary>

```text
7.113.0.203.in-addr.arpa
```

Для запроса PTR адрес записывают в обратном порядке: от узла к сети, как иерархия имён.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Выбери верные утверждения

- [ ] A) Ответ NXDOMAIN тоже кешируется
- [ ] B) CNAME можно ставить на корень зоны вместе с SOA и NS
- [ ] C) Если UDP-ответ не помещается, сервер ставит бит TC и клиент повторяет запрос по TCP
- [ ] D) Перед плановой сменой адреса TTL стоит уменьшить заранее

<details><summary>Ответ</summary>

**A, C, D.** B неверно: имя с CNAME не может иметь других записей, а в корне зоны обязательны SOA и NS.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что такое DNS round robin?

- A) шифрование ответов
- B) несколько A-записей для одного имени, порядок которых меняется
- C) алгоритм кеширования
- D) метод подписи зоны

<details><summary>Ответ</summary>

**B.** Это грубая балансировка: DNS не знает, жив ли сервер, и не учитывает нагрузку.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что выведет код (с учётом `class Resolver` из базовой теории)?

```python
class Resolver:
    def __init__(self, upstream):
        self.upstream, self.cache, self.now, self.upstream_calls = upstream, {}, 0, 0

    def resolve(self, name):
        hit = self.cache.get(name)
        if hit and hit[1] > self.now:
            return hit[0]
        ip, ttl = self.upstream[name]
        self.upstream_calls += 1
        self.cache[name] = (ip, self.now + ttl)
        return ip

r = Resolver({"api.example.test": ("203.0.113.8", 60)})
for t in (0, 30, 59, 60, 61, 150):
    r.now = t
    r.resolve("api.example.test")
print(r.upstream_calls)
```

<details><summary>Ответ</summary>

```text
3
```

Запрос на 0-й секунде идёт к серверу; 30 и 59 — из кеша; на 60-й TTL истёк, второй запрос; 61 — из кеша; на 150-й снова. Всего три.
→ [Базовая теория](basics.ru.md)

</details>

## 10. 🔴 Найди ошибку в рассуждении

«В ответе DNS пришёл код 0 и пустая секция ответа. Значит, такого домена не существует».

<details><summary>Ответ</summary>

Код 0 (NOERROR) с пустым ответом — это NODATA: имя существует, но записи запрошенного типа (например, `AAAA`) у него нет. Несуществующее имя даёт код 3 (NXDOMAIN).
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос

После переноса сайта на новый сервер часть пользователей спустя сутки всё ещё попадает на старый. Какие причины ты проверишь?

<details><summary>Ключевые пункты ответа</summary>

- Реальный TTL записей (и у цепочки CNAME), не уменьшили ли его заранее.
- Кеши резолверов и приложений, которые держат адрес дольше TTL; долгоживущие соединения.
- Записи AAAA, оставшиеся на старом адресе; несколько авторитетных серверов с разным содержимым (не синхронизирована зона).
- Проверка разными резолверами и напрямую у авторитетных серверов.

</details>
