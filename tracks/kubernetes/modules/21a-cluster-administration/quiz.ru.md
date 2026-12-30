---
title: "Квиз: Администрирование кластера"
lang: ru
track: kubernetes
kind: module
doc: quiz
slug: 21a-cluster-administration
part: 3
tags: [kubeadm, etcd, backup, cluster-upgrade, certificates]
versions: "Kubernetes 1.34–1.37, kubeadm 1.34.0, etcd 3.6.4"
status: draft
updated: 2026-12-29
---

# Квиз: Администрирование кластера

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где лежат манифесты статических подов у `kubeadm`?

<details><summary>Ответ</summary>

`/etc/kubernetes/manifests`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Кто обращается к etcd напрямую?

- A) kubelet
- B) scheduler
- C) kube-apiserver
- D) kube-proxy

<details><summary>Ответ</summary>

**C.**

</details>

## 3. 🟢 Срок действия сертификата apiserver по умолчанию?

<details><summary>Ответ</summary>

Год.

</details>

## 4. 🟢 Почему после `init` нода `NotReady`?

<details><summary>Ответ</summary>

Нет сетевого плагина.

</details>

## 5. 🟡 Что сделать перед обновлением `kubelet` на ноде?

<details><summary>Ответ</summary>

`kubectl drain`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное

- [ ] A) Восстановление пишет в новый каталог.
- [ ] B) Можно обновиться с 1.35 сразу на 1.37.
- [ ] C) `drain` учитывает PodDisruptionBudget.
- [ ] D) kubelet может быть новее apiserver.

<details><summary>Ответ</summary>

**A, C.**

</details>

## 7. 🟡 Найдите ошибку: восстановить etcd, не останавливая API server.

<details><summary>Ответ</summary>

Сначала останавливают все API server, иначе они работают с устаревшими данными.

</details>

## 8. 🟡 Что нужно после `kubeadm certs renew all`?

<details><summary>Ключевые пункты ответа</summary>

- перезапустить статические поды;
- обновить копию `admin.conf`;
- повторить на всех control plane нодах.

</details>

## 9. 🔴 Сколько отказов переживут 4 члена etcd?

<details><summary>Ответ</summary>

Один.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 apiserver 1.37. Допустим ли kubelet 1.34?

<details><summary>Ответ</summary>

Да: не старше трёх минорных.

</details>
