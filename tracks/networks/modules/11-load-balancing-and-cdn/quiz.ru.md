---
title: "Балансировка, прокси и CDN: квиз"
lang: ru
track: networks
kind: module
doc: quiz
slug: 11-load-balancing-and-cdn
part: 4
tags: [networking, load-balancing, reverse-proxy, cdn, anycast, consistent-hashing, health-checks, l4-l7, caching]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Балансировка, прокси и CDN: квиз

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз**

## Подготовка

Для вопросов с кодом нужны эти классы:

```python
class HealthChecker:
    """A server leaves the pool after `fall` failed checks in a row and returns after `rise` good ones."""

    def __init__(self, fall=3, rise=2):
        self.fall, self.rise = fall, rise
        self.healthy, self.streak = True, 0

    def observe(self, ok):
        if ok == self.healthy:
            self.streak = 0                      # the result confirms the current state
            return self.healthy
        self.streak += 1
        if self.streak >= (self.rise if not self.healthy else self.fall):
            self.healthy, self.streak = ok, 0
        return self.healthy

```

```python
import bisect
import hashlib


def h(text):
    return int(hashlib.sha256(text.encode()).hexdigest()[:12], 16)


class Ring:
    """Consistent hash ring: each server owns many points (virtual nodes) on a circle."""

    def __init__(self, servers, vnodes=100):
        self.points = sorted((h(f"{s}#{i}"), s) for s in servers for i in range(vnodes))
        self.keys = [p for p, _ in self.points]

    def server_for(self, key):
        i = bisect.bisect(self.keys, h(key)) % len(self.points)    # the next point clockwise
        return self.points[i][1]

```

## 🟢 Базовые

**1.** Запросы разной длительности, часть — очень долгие. Какой алгоритм лучше подходит?

- A. Round robin
- B. Наименьшее число соединений
- C. IP hash
- D. Случайный выбор

<details>
<summary>Ответ</summary>

**B.** Наименьшее число соединений учитывает, что сервер с долгими запросами занят. Round robin (A) и случайный выбор (D) равномерны по числу запросов, но не по нагрузке; IP hash (C) нужен для прилипчивости. См. [основы](basics.ru.md).
</details>

**2.** Что видит балансировщик L4?

- A. Путь и заголовки HTTP
- B. Адреса и порты соединения
- C. Содержимое cookie
- D. Тело запроса

<details>
<summary>Ответ</summary>

**B.** L4 пересылает байты, не разбирая протокол; A, C, D доступны только L7. См. [основы](basics.ru.md).
</details>

**3.** Зачем нужны пороги `fall` и `rise` в проверке здоровья?

- A. Чтобы ускорить проверки
- B. Чтобы единичные сбои не выводили сервер из пула
- C. Чтобы шифровать трафик
- D. Чтобы определять географию клиента

<details>
<summary>Ответ</summary>

**B.** Пороги защищают от флаппинга. Остальные варианты к проверкам здоровья не относятся. См. [основы](basics.ru.md).
</details>

**4.** Что выведет код?

```python
c = HealthChecker(fall=2, rise=2)
print([c.observe(ok) for ok in [False, True, False, False, True, True]])
```

```text
[True, True, True, False, False, True]
```

<details>
<summary>Ответ</summary>

Первая неудача сбрасывается успехом; две неудачи подряд выводят сервер, и после одного успеха он ещё не вернулся: нужны два подряд. Типичная ошибка — считать неудачи не подряд, а всего. См. [основы](basics.ru.md).
</details>

**5.** Что такое обратный прокси?

- A. Прокси на стороне клиента, скрывающий его адрес
- B. Прокси перед серверами, действующий от их имени
- C. Прокси, работающий только с DNS
- D. Устройство, шифрующее диск

<details>
<summary>Ответ</summary>

**B.** Клиент обращается к прокси, а бэкенды скрыты (A описывает прямой прокси). См. [продвинутую теорию](advanced.ru.md).
</details>

## 🟡 Продвинутые

**6.** Что выведет код и что это значит?

```python
ring = Ring(["a", "b", "c"])
print(ring.server_for("user-1") == ring.server_for("user-1"), ring.server_for("user-1") in {"a", "b", "c"})
```

```text
True True
```

<details>
<summary>Ответ</summary>

Один ключ всегда попадает на один сервер из пула, пока пул не изменился. См. [продвинутую теорию](advanced.ru.md).
</details>

**7.** Чем консистентный хэш лучше `hash mod N` при добавлении сервера?

- A. Он быстрее считается
- B. Переезжает лишь порядка `1/N` ключей
- C. Он не требует хэш-функции
- D. Он шифрует ключи

<details>
<summary>Ответ</summary>

**B.** В примере из [продвинутой теории](advanced.ru.md) кольцо переместило 25% ключей, а `mod N` — 75%.
</details>

**8.** Какие записи `X-Forwarded-For` можно считать надёжными? (несколько верных)

- A. Самую левую
- B. Добавленные вашими прокси
- C. Любые, пришедшие в заголовке
- D. Первую справа, не принадлежащую доверенному прокси, — как адрес клиента

<details>
<summary>Ответ</summary>

**B и D.** Левые записи пишет клиент, он может подделать их (A, C). См. [продвинутую теорию](advanced.ru.md).
</details>

**9.** Что необходимо сделать перед остановкой сервера за балансировщиком?

<details>
<summary>Ответ</summary>

Слить соединения: перестать направлять новые запросы, дождаться завершения текущих и только потом остановить. Иначе у пользователей оборвутся запросы. См. [продвинутую теорию](advanced.ru.md).
</details>

**10.** Каков главный показатель эффективности CDN и от чего он зависит?

<details>
<summary>Ответ</summary>

Hit ratio. Зависит от сроков жизни, ключа кэша (лишние параметры снижают), `Vary` и объединения запросов. См. [продвинутую теорию](advanced.ru.md).
</details>

## 🔴 Экспертные

**11.** Почему проверка здоровья, которая обращается к базе данных, может отключить все серверы?

<details>
<summary>Ответ</summary>

При сбое базы все серверы одновременно не проходят проверку, и пул пустеет. Лучше деградировать частично. Разделяйте liveness и readiness. См. [экспертную теорию](expert.ru.md).
</details>

**12.** Всегда ли anycast направляет клиента в географически ближайший узел?

<details>
<summary>Ответ</summary>

Нет. BGP выбирает путь по политике и длине пути AS, а не по задержке. См. [экспертную теорию](expert.ru.md).
</details>

**13.** Как предотвратить лавину запросов к источнику при истечении популярной записи?

<details>
<summary>Ответ</summary>

Объединение запросов (один идёт к источнику, остальные ждут), `stale-while-revalidate`, разброс сроков жизни. В примере из [экспертной теории](expert.ru.md): 20 обращений без объединения и 1 с ним.
</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [экспертная теория](expert.ru.md), [упражнения](exercises.ru.md)

## Источники

- [NGINX: HTTP Load Balancing](https://docs.nginx.com/nginx/admin-guide/load-balancer/http-load-balancer/)
- [RFC 7239: Forwarded HTTP Extension](https://www.rfc-editor.org/rfc/rfc7239)
