---
title: "Упражнения: жизненный цикл идентичности"
lang: ru
track: identity
kind: module
doc: exercises
slug: 15-identity-lifecycle
part: 3
tags: [identity-lifecycle, joiner-mover-leaver, provisioning, access-review, privileged-access, just-in-time, audit-log, least-privilege, scim]
status: draft
updated: 2026-12-15
---

# Упражнения: жизненный цикл идентичности

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Перевод без отзыва

Что покажет `review(users)`, если `ada` переведена с `dev` на `finance` без отзыва?

<details><summary>Подсказка</summary>

Лишние права относительно новой роли.

</details>

<details><summary>Решение</summary>

`[('ada', ['ci', 'git'])]` — права разработки, не положенные финансам.

</details>

## 2. Полный leaver

Составьте перечень шагов отключения сотрудника, кроме отключения в каталоге.

<details><summary>Подсказка</summary>

Сессии, токены, ключи, облако, партнёры.

</details>

<details><summary>Решение</summary>

Завершить сессии, отозвать refresh-токены и ключи API, отключить облачные и партнёрские доступы, передать владение ресурсами и сервисными учётными записями, проверить журнал.

</details>

## 3. JIT

Как изменить `elevate`, чтобы требовать ещё и одобрение второго человека?

<details><summary>Подсказка</summary>

Новый параметр.

</details>

<details><summary>Решение</summary>

Добавить параметр `approver`, отвергать пустой или совпадающий с `user`, сохранить в записи выдачи и журнале.

</details>

## 4. Журнал

Что нужно, кроме цепочки хэшей, чтобы злоумышленник с правами администратора не переписал историю?

<details><summary>Подсказка</summary>

Где хранится журнал и кто пишет.

</details>

<details><summary>Решение</summary>

Отправлять записи в отдельное хранилище только для добавления с ограниченным доступом и периодически фиксировать хэш цепочки вне системы.

</details>
