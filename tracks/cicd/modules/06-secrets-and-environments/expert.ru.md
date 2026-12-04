---
title: "Секреты и окружения: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 06-secrets-and-environments
part: 1
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Секреты и окружения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Справочник

### Лимиты

| Что | Секреты | Переменные |
|---|---|---|
| Размер значения | 48 КБ | 48 КБ |
| Организация | 1000 | 1000 |
| Репозиторий | 100 | 500 |
| Окружение | 100 | 100 |
| Особенности | из организации workflow видит первые 100 по алфавиту | общий объём переменных организации и репозитория — 256 КБ на запуск |
| Больше 48 КБ | зашифровать файл `gpg`, ключ — в секрет | — |

### Приоритет и имена

| Правило | Значение |
|---|---|
| Совпадение имён | окружение > репозиторий > организация |
| Символы | `[a-zA-Z0-9_]`, без пробелов |
| Запрещено | префикс `GITHUB_`, цифра в начале |
| Регистр | не важен при обращении; имена секретов хранятся в верхнем регистре |
| Несуществующий секрет | пустая строка |

### Где доступен `secrets`

| Место | `secrets` |
|---|---|
| `env` (workflow, job, шаг), `with`, `run` | да |
| `jobs.<id>.if`, `steps.if` | нет |
| `concurrency`, `run-name`, `runs-on` | нет |

### `GITHUB_TOKEN`

| Что | Значение |
|---|---|
| Тип | токен установки GitHub App |
| Срок | до конца job; максимум 6 часов на раннерах GitHub, до 24 часов обновлений на self-hosted |
| По умолчанию | permissive — чтение и запись во всех областях; restricted — чтение `contents` и `packages`; новые организации — restricted |
| `permissions` | уровни workflow и job; любое заданное право обнуляет остальные |
| События от токена | не создают новых запусков, кроме `workflow_dispatch` и `repository_dispatch` |
| Форки | только чтение |

## Внутреннее устройство

1. **Шифрование на клиенте:** интерфейс и REST API шифруют секрет запечатанным ящиком libsodium (sealed box) публичным ключом репозитория **до** отправки в GitHub.
2. При запуске job, ссылающегося на секреты, GitHub расшифровывает только нужные секреты и передаёт их раннеру вместе с заданием; секреты окружения — только после прохождения правил защиты.
3. **Маскирование** выполняет runner: он знает значения секретов этого job и заменяет их совпадения в выводе на `***`. Он не знает ни преобразований, ни секретов других jobs.
4. `::add-mask::` добавляет значение в тот же список во время выполнения.
5. **`GITHUB_TOKEN`** выдаётся GitHub App, установленным в репозиторий, на время job с правами из `permissions`, урезанными настройками репозитория и типом события (форк — только чтение).
6. Ссылка на несуществующее окружение создаёт его — без правил и секретов.

## Подвохи

### Преобразованный секрет не маскируется

В [основах](basics.ru.md#секреты-и-переменные) `base64` секрета вывелся открыто. Похожие утечки: `echo "$TOKEN" | rev`, `set -x` со склейкой строк, сообщения об ошибках утилит с URL `https://user:token@…` в URL-кодировании. Решение — `::add-mask::` для производных значений ([продвинутая теория](advanced.ru.md#пределы-маскирования)) и не выводить секреты вовсе.

### Push с GITHUB_TOKEN не запускает CI

Workflow, который коммитит форматирование или поднимает версию через `GITHUB_TOKEN`, не запустит CI на новом коммите — так GitHub защищается от бесконечной рекурсии. Если запуск нужен — `workflow_dispatch`/`repository_dispatch`, токен GitHub App или deploy key (с осторожностью).

### Опечатка в имени окружения

`environment: prodution` не упадёт: GitHub создаст новое окружение без правил защиты и секретов. Job выполнится без одобрения — и упадёт, только если ему нужны секреты production. Имена окружений проверяют на ревью; actionlint такую опечатку не видит.

### Аргументы командной строки

`curl -u "user:$TOKEN"` или `tool --password "$TOKEN"` кладут секрет в аргументы процесса, видимые через `ps` и в событиях аудита. Используйте переменные окружения, stdin или файл конфигурации с правами `600`.

### Структурированные секреты

JSON-секрет `{"user":"a","password":"p"}` маскируется только целиком. `jq -r .password` выведет пароль открыто, если не замаскировать его через `::add-mask::`. Лучше хранить каждое значение отдельным секретом.

### `permissions` на уровне workflow сужает все jobs

Добавили `permissions: contents: read` в workflow — job, публикующий релиз или комментирующий PR, внезапно получает `403`. Права для записи выдают на уровне этого job.

## Компромиссы и альтернативы

- **Секреты репозитория или окружения:** окружения дают разные значения и защиту, но требуют плана с поддержкой окружений для приватных репозиториев.
- **Долгоживущие ключи или OIDC:** ключ в секрете проще, но его надо ротировать, и он утекает навсегда; OIDC выдаёт короткоживущие учётные данные облака на запуск (модуль 14).
- **`GITHUB_TOKEN` или токен GitHub App / PAT:** `GITHUB_TOKEN` ограничен репозиторием и job и не запускает другие workflow; токен App шире и запускает, но это долгоживущая учётная запись, требующая контроля.
- **Секреты GitHub или внешнее хранилище (Vault, облачные secret managers):** встроенные проще; внешнее хранилище даёт аудит, ротацию и единый источник для CI и приложений.

## Вопросы с собеседований

<details><summary>1. Чем секрет отличается от переменной `vars`?</summary>

Секрет шифруется, маскируется в логах и недоступен в `if`; переменная — обычная конфигурация в открытом виде (регион, URL), видна в логах и доступна в условиях.

→ [basics](basics.ru.md#секреты-и-переменные)

</details>

<details><summary>2. Что вернёт `${{ secrets.NOT_SET }}`?</summary>

Пустую строку, без ошибки. Поэтому наличие обязательного секрета проверяют явно.

→ [basics](basics.ru.md#секреты-и-переменные)

</details>

<details><summary>3. Почему нельзя писать `if: secrets.X != ''` и как обойти?</summary>

Контекст `secrets` недоступен в `if`. Значение сравнения кладут в `env` job (`HAS_TOKEN: ${{ secrets.X != '' }}`) и проверяют `env.HAS_TOKEN == 'true'`.

→ [advanced](advanced.ru.md#секреты-в-условиях)

</details>

<details><summary>4. Гарантирует ли маскирование, что секрет не утечёт в лог?</summary>

Нет. Маскируется точная строка; преобразованное значение (base64, URL-кодирование, часть строки) печатается как есть. Производные значения маскируют `::add-mask::`, структурированные данные (JSON) в секретах не хранят.

→ [advanced](advanced.ru.md#пределы-маскирования)

</details>

<details><summary>5. Какой уровень побеждает, если секрет с одним именем есть в организации, репозитории и окружении?</summary>

Самый нижний: окружение, затем репозиторий, затем организация.

→ [expert](expert.ru.md#справочник)

</details>

<details><summary>6. Что делает `permissions` и что будет с незаданными правами?</summary>

Задаёт права `GITHUB_TOKEN` на уровне workflow или job. Если указано хотя бы одно право, все незаданные становятся `none`.

→ [advanced](advanced.ru.md#права-github_token)

</details>

<details><summary>7. Какие права у `GITHUB_TOKEN` по умолчанию?</summary>

Зависит от настройки: permissive — чтение и запись во всех областях, restricted — только чтение `contents` и `packages`. Новые организации по умолчанию получают restricted. Надёжнее явно задавать `permissions` в workflow.

→ [expert](expert.ru.md#справочник)

</details>

<details><summary>8. Когда истекает `GITHUB_TOKEN`?</summary>

Когда job завершается, или по истечении максимального срока: до 6 часов на раннерах GitHub, до 24 часов обновлений на self-hosted. Это токен установки GitHub App.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>9. Запустит ли push, сделанный с `GITHUB_TOKEN`, другой workflow?</summary>

Нет — события от `GITHUB_TOKEN` не создают новых запусков (защита от рекурсии). Исключения — `workflow_dispatch` и `repository_dispatch`.

→ [expert](expert.ru.md#push-с-github_token-не-запускает-ci)

</details>

<details><summary>10. Как работают required reviewers у окружения?</summary>

Job, ссылающийся на окружение, ждёт одобрения; можно указать до 6 пользователей или команд, достаточно одного одобрения. До одобрения секреты окружения недоступны.

→ [advanced](advanced.ru.md#защита-окружений)

</details>

<details><summary>11. Получают ли секреты PR из форков?</summary>

Нет: в событии `pull_request` из форка секреты не передаются (кроме `GITHUB_TOKEN`), а токен только для чтения. То же для событий Dependabot.

→ [advanced](advanced.ru.md#форки-dependabot-и-reusable-workflows)

</details>

<details><summary>12. Что будет, если workflow ссылается на несуществующее окружение?</summary>

GitHub создаст окружение с этим именем без правил защиты и секретов. Опечатка в имени тихо обходит защиту.

→ [expert](expert.ru.md#опечатка-в-имени-окружения)

</details>

<details><summary>13. Почему не передавать секрет аргументом командной строки?</summary>

Аргументы процессов видны другим пользователям (`ps`) и в событиях аудита. Лучше переменная окружения или stdin.

→ [expert](expert.ru.md#аргументы-командной-строки)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Секреты в Kubernetes: [ConfigMap и Secret](../../../kubernetes/modules/07-config-and-secrets/overview.ru.md)
- Права токена в fork PR: [03 · Основы GitHub Actions](../03-github-actions-basics/expert.ru.md#внутреннее-устройство)

## Источники

- [GitHub Docs: Secrets reference](https://docs.github.com/en/actions/reference/security/secrets)
- [GitHub Docs: Secrets concepts](https://docs.github.com/en/actions/concepts/security/secrets)
- [GitHub Docs: Variables reference — limits](https://docs.github.com/en/actions/reference/workflows-and-actions/variables)
- [GitHub Docs: GITHUB_TOKEN](https://docs.github.com/en/actions/concepts/security/github_token)
- [GitHub Docs: Managing environments for deployment](https://docs.github.com/en/actions/how-tos/deploy/configure-and-manage-deployments/manage-environments)
- [GitHub Docs: Disabling or limiting GitHub Actions for your organization — GITHUB_TOKEN permissions](https://docs.github.com/en/organizations/managing-organization-settings/disabling-or-limiting-github-actions-for-your-organization)
