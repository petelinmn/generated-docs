---
title: "Квиз: HTTPS через cert-manager"
lang: ru
track: kubernetes
kind: recipe
doc: quiz
slug: tls-with-cert-manager
part: 2
tags: [tls,cert-manager,https,ingress,secret,certificates]
versions: "Kubernetes 1.37, cert-manager (docs)"
status: draft
updated: 2026-12-07
---

# Квиз: HTTPS через cert-manager

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какие ключи у TLS-секрета?

- A) `password`
- B) `tls.crt` и `tls.key`
- C) `cert` и `key`
- D) `ca.pem`

<details><summary>Ответ</summary>

**B.** Тип `kubernetes.io/tls`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что проверяет клиент TLS?

- A) IP сервера
- B) Размер ключа сервиса
- C) Доверие к CA и совпадение имени
- D) Только срок

<details><summary>Ответ</summary>

**C.** Оба условия обязательны.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где в сертификате должно быть имя?

- A) Только в CN
- B) В `Issuer`
- C) В `serialNumber`
- D) В SAN

<details><summary>Ответ</summary>

**D.** CN современные клиенты не используют.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает cert-manager?

- A) Выпускает и продлевает сертификаты
- B) Балансирует трафик
- C) Шифрует etcd
- D) Сканирует образы

<details><summary>Ответ</summary>

**A.** Результат пишется в Secret.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Чем `ClusterIssuer` отличается от `Issuer`?

- A) Ничем
- B) Доступен всем пространствам имён
- C) Работает только с ACME
- D) Не требует настроек

<details><summary>Ответ</summary>

**B.** `Issuer` — в своём namespace.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какая проверка нужна для wildcard-сертификата ACME?

- A) TCP-01
- B) Никакой
- C) DNS-01
- D) HTTP-01

<details><summary>Ответ</summary>

**C.** HTTP-01 не подходит для `*`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему эксперименты делают на staging Let's Encrypt?

- A) Staging выдаёт доверенные сертификаты
- B) Он быстрее в 10 раз
- C) Боевой требует оплаты
- D) Из-за лимитов боевого сервера

<details><summary>Ответ</summary>

**D.** Сертификаты staging не доверенные.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Какая цепочка ресурсов у выпуска через ACME?

- A) Certificate → CertificateRequest → Order → Challenge
- B) Secret → Pod → Service
- C) Issuer → Ingress → Node
- D) Order → Certificate

<details><summary>Ответ</summary>

**A.** По ней и ведут отладку.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Когда по умолчанию происходит продление?

- A) Никогда
- B) После 2/3 срока действия
- C) В день истечения
- D) Раз в сутки

<details><summary>Ответ</summary>

**B.** Меняется `renewBefore`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему сервер может отдавать старый сертификат после продления?

- A) Клиент кэширует CA
- B) Из-за DNS
- C) Не перечитал файлы
- D) Secret не меняется никогда

<details><summary>Ответ</summary>

**C.** Нужна перезагрузка конфигурации.
→ [Экспертная теория](expert.ru.md)

</details>
