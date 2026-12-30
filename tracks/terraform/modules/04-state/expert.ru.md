---
title: "State: экспертная теория"
lang: ru
track: terraform
kind: module
doc: expert
slug: 04-state
part: 1
tags: [terraform, state, remote-backend, state-locking, secrets]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# State: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Формат

Поля `version`, `terraform_version`, `serial`, `lineage`, `resources`. `serial` растёт с каждым изменением, `lineage` отличает разные истории.

## remote_state

`terraform_remote_state` читает outputs другой конфигурации, но требует доступа ко всему её state.

## Шифрование

OpenTofu поддерживает шифрование state на стороне клиента; Terraform полагается на backend.

> ⚠️ Проверить: возможности OpenTofu здесь не запускались.

## Подвохи

- Старая версия Terraform может не прочитать новый state.
- `backend` не принимает переменные.
- Локальный `.backup` тоже содержит секреты.
- План-файл содержит значения, в том числе секретные.

## Компромиссы

Один большой state прост, но медленен и опасен.

## Code review

Плохо:

```text
git add terraform.tfstate
git commit -m "save state"
```

Замечания: секреты навсегда в истории; нет блокировки.

Лучше: удалённый backend, `*.tfstate*` в `.gitignore`, попавшие в историю секреты сменить.

## Чек-лист code review

- Где state и кто его читает?
- Есть ли блокировка и версии?
- Не попал ли план-файл в артефакты с широким доступом?

## Вопросы с собеседований

**1. Зачем state?**

<details><summary>Ответ</summary>

Соответствие кода и объектов.

</details>

**2. Что при потере?**

<details><summary>Ответ</summary>

Ресурсы придётся импортировать.

</details>

**3. Зашифрован ли секрет?**

<details><summary>Ответ</summary>

Нет.

</details>

**4. Что такое backend?**

<details><summary>Ответ</summary>

Место хранения.

</details>

**5. Зачем блокировка?**

<details><summary>Ответ</summary>

Против одновременной записи.

</details>

**6. `state rm`?**

<details><summary>Ответ</summary>

Забыть без удаления.

</details>

**7. Что такое `serial`?**

<details><summary>Ответ</summary>

Номер изменения.

</details>

**8. Как перенести state?**

<details><summary>Ответ</summary>

`init -migrate-state`.

</details>

**9. Риск `remote_state`?**

<details><summary>Ответ</summary>

Широкий доступ.

</details>

**10. Переменные в backend?**

<details><summary>Ответ</summary>

Нельзя.

</details>

## Шпаргалка

- Удалённо, с блокировкой, не в git, доступ узкий.

## Связанные материалы

- [Облака](../../../cloud/overview.ru.md)

## Источники

- [State commands](https://developer.hashicorp.com/terraform/cli/state)
- [State locking](https://developer.hashicorp.com/terraform/language/state/locking)
