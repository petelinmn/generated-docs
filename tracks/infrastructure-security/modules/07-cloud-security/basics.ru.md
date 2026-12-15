---
title: "Безопасность облака: базовая теория"
lang: ru
track: infrastructure-security
kind: module
doc: basics
slug: 07-cloud-security
part: 2
tags: [cloud-security, iam, least-privilege, shared-responsibility, cspm, encryption-at-rest, audit-logging, public-exposure]
versions: "Python 3.14 (модель / model); облачные провайдеры в общем виде / cloud providers in general"
status: draft
updated: 2026-12-15
---

# Безопасность облака: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы безопасности инфраструктуры](../01-fundamentals/basics.ru.md), [облако](../../../cloud/overview.ru.md) · **Время:** ~2 ч

Реального облака в тестовой среде нет: механизмы показаны Python-моделью (3.14), вывод скопирован из запуска.

## Общая ответственность

| Слой | Ответственность |
|---|---|
| физические центры, сеть, гипервизор | провайдер |
| управляемые сервисы (их платформа) | провайдер |
| учётные записи, права, конфигурация сервисов | **вы** |
| данные и их шифрование, приложения | **вы** |

Большинство облачных инцидентов — ошибки конфигурации и прав, а не взлом инфраструктуры провайдера.

## IAM: как вычисляется доступ

Типичное правило: **явный запрет сильнее разрешения; если нет ни того, ни другого — запрет по умолчанию**. Модель с шаблонами (`*`):

```python
from fnmatch import fnmatchcase

POLICIES = [
    {"effect": "allow", "actions": ["storage:Get*", "storage:List*"], "resources": ["bucket/reports/*"]},
    {"effect": "allow", "actions": ["storage:Put*"], "resources": ["bucket/uploads/*"]},
    {"effect": "deny", "actions": ["storage:*"], "resources": ["bucket/reports/secret/*"]},
]

def evaluate(action, resource, policies=POLICIES):
    allowed = False
    for p in policies:
        if any(fnmatchcase(action, a) for a in p["actions"]) and any(fnmatchcase(resource, r) for r in p["resources"]):
            if p["effect"] == "deny":
                return "deny (explicit)"
            allowed = True
    return "allow" if allowed else "deny (implicit)"
```

```text
storage:GetObject      bucket/reports/q1.pdf              -> allow
storage:GetObject      bucket/reports/secret/keys.txt     -> deny (explicit)
storage:PutObject      bucket/reports/q1.pdf              -> deny (implicit)
storage:PutObject      bucket/uploads/a.png               -> allow
storage:DeleteObject   bucket/uploads/a.png               -> deny (implicit)
```

- чтение `reports/` разрешено; чтение `reports/secret/` — явный запрет, хотя шаблон `reports/*` его бы разрешил;
- запись в `reports/` не разрешена никем — неявный запрет;
- удаление не описано — неявный запрет.

Проверка политик на лишнее:

```python
def audit(policy):
    out = []
    if policy["effect"] == "allow":
        if any(a in ("*", "*:*") for a in policy["actions"]):
            out.append("all actions")
        if "*" in policy["resources"]:
            out.append("all resources")
        if any(a.endswith(":*") for a in policy["actions"]):
            out.append("service-wide action " + ",".join(a for a in policy["actions"] if a.endswith(":*")))
    return out
```

```text
['*'] ['*'] -> ['all actions', 'all resources']
['storage:*'] ['bucket/app/*'] -> ['service-wide action storage:*']
['storage:Get*', 'storage:List*'] ['bucket/reports/*'] -> ok
```

Политика `*` на `*` — «администратор»; `storage:*` на ресурс приложения шире нужного (дайте только `Get`/`Put`).

## Хранилища и данные

Типичные ошибки: публичный доступ, нет шифрования, нет версий и журнала доступа. Проверка:

```python
def check_bucket(b):
    f = []
    if b.get("public_access"): f.append("public access")
    if not b.get("encryption"): f.append("no encryption at rest")
    if not b.get("versioning"): f.append("no versioning")
    if not b.get("access_logging"): f.append("no access logging")
    return f
```

```text
open: ['public access', 'no encryption at rest', 'no versioning', 'no access logging']
closed: ok
```

## Сети и ключи

Сервисы — в частных подсетях; публичные адреса — только у балансировщиков. Группы безопасности закрыты по умолчанию ([сетевая безопасность](../03-network-security/basics.ru.md)). Для людей — SSO и MFA ([идентичность](../../../identity/overview.ru.md)); для сервисов — управляемые идентичности вместо долгоживущих ключей ([секреты](../04-secrets-management/basics.ru.md)).

> ⚠️ Проверить: реальные облачные сервисы (IAM, группы безопасности, KMS, журналы аудита, CSPM-инструменты) не запускались: у тестовой среды нет учётной записи в облаке. Синтаксис политик конкретных провайдеров отличается от модели; порядок вычисления «явный запрет сильнее разрешения, иначе запрет по умолчанию» сверьте с документацией вашего провайдера (для Azure — [cloud](../../../cloud/overview.ru.md)).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [NIST SP 800-144: Guidelines on Security and Privacy in Public Cloud Computing](https://csrc.nist.gov/pubs/sp/800/144/final)
- [AWS: Policy evaluation logic](https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_policies_evaluation-logic.html)
- [Azure: Security best practices](https://learn.microsoft.com/en-us/azure/security/fundamentals/best-practices-and-patterns)
- [CIS Benchmarks (cloud)](https://www.cisecurity.org/cis-benchmarks)
- [Python: fnmatch](https://docs.python.org/3/library/fnmatch.html)
