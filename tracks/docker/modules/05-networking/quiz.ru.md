---
title: "Квиз: Сети Docker"
lang: ru
track: docker
kind: module
doc: quiz
slug: 05-networking
part: 1
tags: [docker,networking,bridge,dns,port-publishing,network-none]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Квиз: Сети Docker

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где работает DNS по именам контейнеров?

- A) Нигде
- B) В пользовательской bridge-сети
- C) В сети `bridge` по умолчанию
- D) В `none`

<details><summary>Ответ</summary>

**B.** В нашем запуске в сети по умолчанию получили `bad address`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что остаётся в сети `none`?

- A) Всё как обычно
- B) Только IPv6
- C) Только loopback
- D) Только внутренняя сеть

<details><summary>Ответ</summary>

**C.** `ip addr` показал `lo`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Нужно ли `-p`, чтобы контейнер A обратился к контейнеру B в одной сети?

- A) Да
- B) Только для TCP
- C) Только для UDP
- D) Нет

<details><summary>Ответ</summary>

**D.** `-p` нужен для доступа с хоста.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что значит `localhost` внутри контейнера?

- A) Сам контейнер
- B) Хост
- C) Соседний контейнер
- D) Интернет

<details><summary>Ответ</summary>

**A.** У контейнера свой сетевой стек.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Как создать сеть?

- A) Сеть создаётся сама
- B) `docker network create имя`
- C) `docker run --net-new`
- D) `docker create network`

<details><summary>Ответ</summary>

**B.** Затем `--network имя`.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что делает `--network-alias site`?

- A) Публикует порт
- B) Создаёт сеть
- C) Даёт контейнеру второе имя в сети
- D) Переименовывает контейнер

<details><summary>Ответ</summary>

**C.** К `http://site` обратились успешно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чем `-p 127.0.0.1:8080:80` отличается от `-p 8080:80`?

- A) Нет разницы
- B) Использует UDP
- C) Использует порт 127
- D) Доступен только с самого хоста

<details><summary>Ответ</summary>

**D.** Без адреса порт слушает все интерфейсы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Приложение слушает `127.0.0.1` в контейнере. Что с опубликованным портом?

- A) Недоступен: нужен `0.0.0.0`
- B) Работает
- C) Работает только по UDP
- D) Работает после перезапуска

<details><summary>Ответ</summary>

**A.** Трафик приходит на интерфейс контейнера, а не на его loopback.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Как скрыть базу данных от внешнего мира?

- A) Отключить DNS
- B) Не публиковать порты, держать во внутренней сети
- C) Опубликовать на порту 0
- D) Использовать `latest`

<details><summary>Ответ</summary>

**B.** Доступ есть только у контейнеров в той же сети.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Почему не стоит обращаться к контейнерам по IP?

- A) IP медленнее
- B) IP не работает в bridge
- C) IP выдаётся динамически и меняется
- D) IP запрещён

<details><summary>Ответ</summary>

**C.** Используйте имена.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Как bridge соединяет контейнер с мостом?

- A) Кабелем
- B) Через `/dev/net`
- C) Через тома
- D) Парой виртуальных интерфейсов veth

<details><summary>Ответ</summary>

**D.** Один конец внутри контейнера, другой в мосту.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Какой драйвер связывает контейнеры на разных хостах Swarm?

- A) `overlay`
- B) `bridge`
- C) `none`
- D) `host`

<details><summary>Ответ</summary>

**A.** `bridge` — только один хост.
→ [Экспертная теория](expert.ru.md)

</details>
