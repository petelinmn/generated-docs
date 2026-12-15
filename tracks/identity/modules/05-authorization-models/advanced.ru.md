---
title: "Модели авторизации: продвинутая теория"
lang: ru
track: identity
kind: module
doc: advanced
slug: 05-authorization-models
part: 1
tags: [authorization, acl, rbac, abac, rebac, policy, least-privilege, deny-by-default, idor]
versions: ".NET 11, Python 3.14, NIST SP 800-162, ANSI INCITS 359 (RBAC)"
status: draft
updated: 2026-12-15
---

# Модели авторизации: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Комбинирование правил: запрет сильнее разрешения

Когда правил много, нужен алгоритм объединения. Самый безопасный — **deny-overrides**: любое сработавшее запрещающее правило побеждает все разрешающие; если ничего не сработало — отказ. Проверено запуском (.NET 11):

```csharp
var rules = new List<Rule>
{
    new("allow-read-own-dept", Effect.Allow, r => r.Action == "read" && r.UserDept == r.ResDept),
    new("allow-editors-write", Effect.Allow, r => r.Action == "write" && r.Roles.Contains("editor")),
    new("deny-legal-hold",     Effect.Deny,  r => r.ResTags.Contains("legal-hold") && r.Action != "read"),
};

static string Decide(List<Rule> rules, Req r)
{
    var hit = rules.Where(x => x.When(r)).ToList();
    if (hit.Any(x => x.Effect == Effect.Deny)) return $"Deny  ({hit.First(x => x.Effect == Effect.Deny).Name})";
    if (hit.Any(x => x.Effect == Effect.Allow)) return $"Allow ({hit.First(x => x.Effect == Effect.Allow).Name})";
    return "Deny  (default)";
}
```

```text
Allow (allow-read-own-dept)
Deny  (default)
Allow (allow-editors-write)
Deny  (deny-legal-hold)
```

Четыре запроса: чтение в своём отделе разрешено; чужой отдел — отказ по умолчанию; редактор пишет — разрешено; тот же редактор в документе с юридическим удержанием — запрет побеждает.

## Выбор модели

| Модель | Сильные стороны | Слабые |
|---|---|---|
| ACL | точность, простота | не масштабируется, трудно ответить «что доступно пользователю» |
| RBAC | понятна бизнесу, аудит по ролям | «взрыв ролей», нет контекста |
| ABAC | гибкость, контекст | сложность правил, труднее аудит |
| ReBAC | общий доступ, иерархии, вложенность | нужна хранилище графа и политика обхода |

На практике комбинируют: роли для грубых прав, атрибуты для условий, отношения для общего доступа.

## Вертикальный и горизонтальный доступ

- **Вертикальный** — права по роли (обычный пользователь не делает админских действий).
- **Горизонтальный** — доступ к чужим объектам того же уровня; ошибка — проверка только роли без «этот объект принадлежит субъекту». Классический дефект — IDOR: по идентификатору в запросе читают чужую запись ([контроль доступа](../../../application-security/modules/05-access-control/advanced.ru.md)).

## Где принимать решение

- **Рядом с данными** — на уровне запроса к хранилищу (фильтр по владельцу): объект чужого не вернётся вообще.
- **В политике** — отдельный компонент принимает решение (PDP), а сервис применяет (PEP). Это даёт единый аудит правил; подробнее — в модуле о Zero Trust и масштабной авторизации.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).
- [ASP.NET Core · авторизация](../../../aspnet-core/modules/10-authorization/basics.ru.md).

## Источники

- [OWASP: Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html)
- [NIST SP 800-162](https://csrc.nist.gov/pubs/sp/800/162/upd2/final)
