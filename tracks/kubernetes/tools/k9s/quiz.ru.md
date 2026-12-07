---
title: "Квиз: k9s"
lang: ru
track: kubernetes
kind: library
doc: quiz
slug: k9s
part: 1
tags: [k9s,tui,kubernetes,kubectl]
versions: "k9s 0.51.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Квиз: k9s

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как открыть список Deployment?

- A) `ctrl-d`
- B) `:deploy` ⏎
- C) `/deploy` ⏎
- D) `d`

<details><summary>Ответ</summary>

**B.** `/` — фильтр, `d` — describe, `ctrl-d` — удаление.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какая клавиша открывает логи пода?

- A) `y`
- B) `s`
- C) `l`
- D) `d`

<details><summary>Ответ</summary>

**C.** `d` — describe, `y` — YAML, `s` — shell.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `/` в таблице?

- A) Запускает команду
- B) Открывает справку
- C) Выходит из k9s
- D) Фильтрует строки

<details><summary>Ответ</summary>

**D.** Поддерживаются регулярные выражения.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как выйти из k9s?

- A) `:q` или `ctrl-c`
- B) Только `esc`
- C) `ctrl-d`
- D) `/quit`

<details><summary>Ответ</summary>

**A.** `esc` возвращает назад.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `--readonly`?

- A) Делает кластер неизменяемым
- B) Отключает изменяющие команды в k9s
- C) Меняет права RBAC
- D) Запрещает логи

<details><summary>Ответ</summary>

**B.** Это настройка клиента.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Чем `ctrl-k` отличается от `ctrl-d`?

- A) Открывает редактор
- B) Это синонимы
- C) Удаляет без подтверждения
- D) Только копирует имя

<details><summary>Ответ</summary>

**C.** Эквивалент `kubectl delete --now`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Где задать свой алиас для ресурса?

- A) В `kubeconfig`
- B) В `Deployment`
- C) Нельзя
- D) В `aliases.yaml`

<details><summary>Ответ</summary>

**D.** Путь показывает `k9s info`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Для чего нужно `dangerous: true` в плагине?

- A) Отключает плагин в режиме только для чтения
- B) Запускает от root
- C) Пропускает подтверждение
- D) Ничего не делает

<details><summary>Ответ</summary>

**A.** Подтверждение задаёт `confirm`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему в k9s может не быть прав на `s` (shell)?

- A) Shell работает всегда
- B) RBAC пользователя не разрешает `pods/exec`
- C) k9s не поддерживает shell
- D) Это делает только kubelet

<details><summary>Ответ</summary>

**B.** k9s действует от имени пользователя kubeconfig.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что происходит с правкой `e` в кластере с GitOps?

- A) Правка запрещена k9s
- B) Кластер удалит ресурс
- C) Контроллер вернёт состояние из Git
- D) Изменение попадёт в Git

<details><summary>Ответ</summary>

**C.** Меняйте манифест в репозитории.
→ [Экспертная теория](expert.ru.md)

</details>
