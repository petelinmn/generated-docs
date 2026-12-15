---
title: "Zero Trust и авторизация в масштабе: продвинутая теория"
lang: ru
track: identity
kind: module
doc: advanced
slug: 14-zero-trust-and-authz-at-scale
part: 3
tags: [zero-trust, policy-engine, opa, cedar, zanzibar, rebac, pdp-pep, continuous-verification, authorization-at-scale]
versions: "NIST SP 800-207, Python 3.14 (model), OPA and Cedar (concepts)"
status: draft
updated: 2026-12-15
---

# Zero Trust и авторизация в масштабе: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Где принимать решения

| Вариант | Плюсы | Минусы |
|---|---|---|
| библиотека в процессе | нет сетевого вызова | обновление политик по сервисам |
| sidecar рядом с сервисом | низкая задержка, единая политика | ещё один компонент |
| центральный сервис | один источник | задержка и точка отказа |

Выбор зависит от требований к задержке и отказоустойчивости. Политики распространяют как версионируемые артефакты и доставляют в PDP автоматически.

## Данные для решений

Движку нужны данные: атрибуты пользователя, ресурса, отношения. Откуда их брать: из токена (быстро, но устаревают до конца срока), из каталога (свежо, но задержка), из локальной реплики (быстро, но согласованность). Для критичных решений — свежие данные или короткий срок кеша.

## Согласованность

Проблема «нового врага»: право отозвано, но решение закешировано, или реплика отстаёт. Подходы: короткие сроки кеша, инвалидация по событиям, токены согласованности (в Zanzibar — zookies) для чтения не старше определённой точки. Проверено на модели: `cached answer: True | fresh answer: False`.

## Поэтапное внедрение

1. Инвентаризация ресурсов и субъектов; идентичность для каждого сервиса.
2. Журналирование решений без блокировки (режим наблюдения).
3. Политики по умолчанию «отказ» для критичных ресурсов.
4. Сегментация и шифрование между сервисами ([аутентификация сервисов](../10-service-authentication/advanced.ru.md)).
5. Непрерывная проверка контекста и повторная аутентификация при риске.

## Отказоустойчивость

Решите заранее, что происходит при недоступности PDP: для защиты данных — закрыть доступ (fail closed); для критичной доступности — ограниченный кеш и деградация с оповещением. Тестируйте сбои.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [Модели авторизации](../05-authorization-models/advanced.ru.md).

## Источники

- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
- [Open Policy Agent: documentation](https://www.openpolicyagent.org/docs)
- [Cedar policy language: documentation](https://docs.cedarpolicy.com/)
- [Zanzibar: Google's Consistent, Global Authorization System (USENIX ATC 2019)](https://research.google/pubs/zanzibar-googles-consistent-global-authorization-system/)
- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
