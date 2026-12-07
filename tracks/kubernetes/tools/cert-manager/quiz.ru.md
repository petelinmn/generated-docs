---
title: "Квиз: cert-manager"
lang: ru
track: kubernetes
kind: library
doc: quiz
slug: cert-manager
part: 2
tags: [cert-manager,tls,certificates,acme,crd]
versions: "cert-manager (documentation)"
status: draft
updated: 2026-12-07
---

# Квиз: cert-manager

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой ресурс описывает желаемый сертификат?

- A) `ConfigMap`
- B) `Certificate`
- C) `Secret`
- D) `Ingress`

<details><summary>Ответ</summary>

**B.** Secret — результат.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чем `ClusterIssuer` отличается от `Issuer`?

- A) Нужен только для ACME
- B) Не имеет статуса
- C) Действует на весь кластер
- D) Работает без CA

<details><summary>Ответ</summary>

**C.** `Issuer` ограничен namespace.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Куда попадает выпущенный сертификат?

- A) В ConfigMap
- B) В образ пода
- C) В etcd напрямую без объекта
- D) В Secret из `secretName`

<details><summary>Ответ</summary>

**D.** Secret типа `kubernetes.io/tls`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что значит условие `Ready=True` у `Certificate`?

- A) Сертификат выпущен и Secret заполнен
- B) Ingress настроен
- C) Поды готовы
- D) CA доверена клиентам

<details><summary>Ответ</summary>

**A.** Доверие клиентов — отдельный вопрос.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какая проверка нужна для `*.example.com`?

- A) TLS-ALPN-02
- B) DNS-01
- C) HTTP-01
- D) Никакая

<details><summary>Ответ</summary>

**B.** Wildcard требует DNS-01.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как выпустить сертификат вне очереди?

- A) `openssl renew`
- B) Нельзя
- C) `cmctl renew`
- D) `kubectl renew`

<details><summary>Ответ</summary>

**C.** `cmctl` — клиент cert-manager.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что создаёт аннотация `cert-manager.io/cluster-issuer` на Ingress?

- A) Новый Ingress
- B) DNS-запись
- C) Service
- D) `Certificate` для хостов из `tls`

<details><summary>Ответ</summary>

**D.** Имя Secret берётся из `tls.secretName`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что делает cainjector?

- A) Вставляет CA в конфигурации webhook и CRD
- B) Выпускает ACME-сертификаты
- C) Монтирует Secret в поды
- D) Шифрует etcd

<details><summary>Ответ</summary>

**A.** Выпуском занимается controller.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Кто обрабатывает `CertificateRequest`?

- A) API-сервер сам подписывает
- B) Контроллер issuer
- C) kubelet
- D) Scheduler

<details><summary>Ответ</summary>

**B.** Тип issuer определяет контроллер.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем опасно удаление CRD cert-manager?

- A) Остановится API-сервер
- B) Удалятся все Secret кластера
- C) Удалятся все `Certificate` и issuer
- D) Ничем

<details><summary>Ответ</summary>

**C.** Объекты типа удаляются вместе с CRD.
→ [Экспертная теория](expert.ru.md)

</details>
