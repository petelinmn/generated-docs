---
title: "Квиз: Сеть"
lang: ru
track: linux
kind: module
doc: quiz
slug: 10-networking
part: 2
tags: [linux,networking,ip,ss,dns,curl,nftables,firewall,routing]
versions: "Ubuntu 26.04 LTS, iproute2 6.19, curl 8.18, nftables 1.1.6"
status: draft
updated: 2026-12-03
---

# Квиз: Сеть

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какая команда показывает адреса интерфейсов кратко?

- A) `dig`
- B) `ip -br addr`
- C) `ip route`
- D) `ss -ltn`

<details><summary>Ответ</summary>

**B.** `ip route` — маршруты, `ss` — сокеты.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Куда уходит пакет, для которого нет точного маршрута?

- A) На `lo`
- B) В DNS
- C) На маршрут по умолчанию (`default via`)
- D) Отбрасывается

<details><summary>Ответ</summary>

**C.** Посмотреть — `ip route get`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что спрашивают первым при строке `hosts: files dns`?

- A) DNS-сервер
- B) `/etc/resolv.conf`
- C) Шлюз
- D) `/etc/hosts`

<details><summary>Ответ</summary>

**D.** Затем DNS из `/etc/resolv.conf`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что означает код `curl` 7?

- A) Не удалось подключиться
- B) Таймаут
- C) HTTP 404
- D) Ошибка TLS

<details><summary>Ответ</summary>

**A.** Таймаут — 28.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как узнать, какой процесс слушает порт 18080?

- A) `dig`
- B) `ss -ltnp`
- C) `ip addr`
- D) `ping`

<details><summary>Ответ</summary>

**B.** `-p` показывает процесс.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Сервис слушает `127.0.0.1:8080`. Доступен ли он снаружи?

- A) Только по IPv6
- B) Только через DNS
- C) Нет, только локально
- D) Да

<details><summary>Ответ</summary>

**C.** Для всех адресов — `0.0.0.0`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что вернул `curl` при правиле `drop` на порт?

- A) Отказ (7)
- B) 200
- C) Ошибку DNS (6)
- D) Таймаут (28)

<details><summary>Ответ</summary>

**D.** `drop` молча отбрасывает пакеты.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что удаляет `nft flush ruleset`?

- A) Все правила nftables
- B) Маршруты
- C) Адреса
- D) DNS-кэш

<details><summary>Ответ</summary>

**A.** Постоянные правила остаются в `/etc/nftables.conf`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Переживёт ли `ip addr add` перезагрузку?

- A) Только для `lo`
- B) Нет
- C) Да
- D) Только на Ubuntu

<details><summary>Ответ</summary>

**B.** Постоянно — netplan, NetworkManager, systemd-networkd.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Почему `dig localhost @127.0.0.1` не работает, а `getent hosts localhost` работает?

- A) Нет `NET_ADMIN`
- B) `getent` — это DNS
- C) `dig` не читает `/etc/hosts` и спрашивает несуществующий DNS
- D) `localhost` запрещён

<details><summary>Ответ</summary>

**C.** `getent` идёт через системный резолвер.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Чем отличаются `drop` и `reject` для клиента?

- A) Ничем
- B) `reject` медленнее
- C) `drop` пишет в журнал
- D) `drop` → таймаут, `reject` → немедленный отказ

<details><summary>Ответ</summary>

**D.** Отказ быстрее сообщает об ошибке.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что нужно добавить до `policy drop` в `input` на удалённом сервере?

- A) Разрешение SSH и `ct state established,related accept`
- B) Правило для DNS
- C) Ничего
- D) Маршрут по умолчанию

<details><summary>Ответ</summary>

**A.** Иначе текущая сессия оборвётся.
→ [Экспертная теория](expert.ru.md)

</details>
