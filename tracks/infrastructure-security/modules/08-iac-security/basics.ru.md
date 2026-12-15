---
title: "Безопасность инфраструктуры как кода: базовая теория"
lang: ru
track: infrastructure-security
kind: module
doc: basics
slug: 08-iac-security
part: 2
tags: [iac-security, policy-as-code, drift-detection, terraform, static-analysis, shift-left, state-file, opa]
versions: "Python 3.14 (модель / model); Terraform, Checkov, tfsec/Trivy, OPA (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Безопасность инфраструктуры как кода: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [безопасность облака](../07-cloud-security/basics.ru.md), [CI/CD](../../../cicd/overview.ru.md) · **Время:** ~2 ч

Реальные сканеры в тестовой среде недоступны. Идея показана моделью на Python 3.14: описание ресурсов в JSON, набор правил, сканер и сравнение с реальным состоянием. Вывод скопирован из запуска.

## Что сканируют

Файл с описанием ресурсов (упрощённый вид; в реальности это Terraform, Bicep и др.):

```json
{
  "resources": [
    {"type": "storage_bucket", "name": "logs", "public_access": true, "encryption": null},
    {"type": "storage_bucket", "name": "data", "public_access": false, "encryption": "kms"},
    {"type": "firewall_rule", "name": "ssh", "source": "0.0.0.0/0", "port": 22},
    {"type": "firewall_rule", "name": "web", "source": "0.0.0.0/0", "port": 443},
    {"type": "database", "name": "main", "password": "P@ssw0rd!", "publicly_accessible": true}
  ]
}
```

## Правила и сканер

Правило — функция над ресурсом: возвращает сообщение, если ресурс нарушает требование. Сканер применяет все правила и сортирует находки по серьёзности.

```python
import json, re

RULES = []
def rule(rid, sev):
    def deco(fn):
        RULES.append((rid, sev, fn))
        return fn
    return deco

@rule("IAC001", "high")
def public_bucket(r):
    if r["type"] == "storage_bucket" and r.get("public_access"):
        return "bucket is public"

@rule("IAC002", "medium")
def unencrypted(r):
    if r["type"] == "storage_bucket" and not r.get("encryption"):
        return "no encryption at rest"

@rule("IAC003", "high")
def open_admin_port(r):
    if r["type"] == "firewall_rule" and r["source"] == "0.0.0.0/0" and r["port"] in (22, 3389):
        return f"port {r['port']} open to the world"

@rule("IAC004", "critical")
def hardcoded_secret(r):
    for k, v in r.items():
        if re.search(r"(?i)pass|secret|token", k) and isinstance(v, str):
            return f"hard-coded value in '{k}'"

@rule("IAC005", "high")
def public_db(r):
    if r["type"] == "database" and r.get("publicly_accessible"):
        return "database is publicly accessible"
```

```python
def scan(doc, suppress=()):
    found = []
    for r in doc["resources"]:
        for rid, sev, fn in RULES:
            msg = fn(r)
            if msg and f"{rid}:{r['name']}" not in suppress:
                found.append((sev, rid, r["name"], msg))
    order = {"critical": 0, "high": 1, "medium": 2}
    return sorted(found, key=lambda x: (order[x[0]], x[1]))

doc = json.load(open("main.tf.json"))
for f in scan(doc):
    print(*f, sep=" | ")
print("exit code:", 1 if any(s in ("critical", "high") for s, *_ in scan(doc)) else 0)
print("with suppression:", len(scan(doc, {"IAC003:ssh"})), "findings (was", len(scan(doc)), ")")
```

```text
critical | IAC004 | main | hard-coded value in 'password'
high | IAC001 | logs | bucket is public
high | IAC003 | ssh | port 22 open to the world
high | IAC005 | main | database is publicly accessible
medium | IAC002 | logs | no encryption at rest
exit code: 1
```

Сканер нашёл 5 проблем: зашитый пароль (critical), публичное хранилище, открытый SSH, публично доступная база (high) и отсутствие шифрования (medium). В CI код выхода `1` останавливает слияние. Порт 443 открыт всем, но это ожидаемо для веб-сервиса, и правило его не трогает.

## Исключения

Иногда нарушение оправдано (например, публичный сайт). Исключение записывают рядом с кодом, с причиной и сроком:

```text
with suppression: 4 findings (was 5 )
```

Исключение для `IAC003:ssh` убрало одну находку из пяти.

## Дрейф

Реальное состояние расходится с кодом из-за ручных правок. Сравнение:

```python
# drift: desired (code) vs actual (cloud)
desired = {"firewall.ssh": {"source": "10.0.0.0/8", "port": 22}, "bucket.data": {"public_access": False}}
actual = {"firewall.ssh": {"source": "0.0.0.0/0", "port": 22}, "bucket.data": {"public_access": False}, "bucket.tmp": {"public_access": True}}
def drift(d, a):
    out = []
    for k in sorted(set(d) | set(a)):
        if k not in a: out.append(f"missing: {k}")
        elif k not in d: out.append(f"unmanaged: {k}")
        elif d[k] != a[k]:
            out += [f"changed: {k}.{f} {d[k].get(f)!r} -> {a[k].get(f)!r}" for f in d[k] if d[k][f] != a[k].get(f)]
    return out
for line in drift(desired, actual):
    print(line)
```

```text
unmanaged: bucket.tmp
changed: firewall.ssh.source '10.0.0.0/8' -> '0.0.0.0/0'
```

Найдены «ручное» изменение правила (`0.0.0.0/0` вместо `10.0.0.0/8`) и неуправляемое хранилище. Устранять — через код, а не ещё одной ручной правкой.

> ⚠️ Проверить: реальные сканеры (Checkov, Trivy/tfsec, `terraform plan`, OPA/Conftest) и состояние Terraform не запускались: этих инструментов в тестовой среде нет. Формат ресурсов в модели упрощён (JSON с полями `type`, `name`) и не совпадает с HCL. Идентификаторы правил, ключи и команды реальных инструментов сверьте с их документацией.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [Terraform: Sensitive data in state](https://developer.hashicorp.com/terraform/language/state/sensitive-data)
- [Checkov documentation](https://www.checkov.io/1.Welcome/What%20is%20Checkov.html)
- [Trivy: Misconfiguration scanning](https://trivy.dev/latest/docs/scanner/misconfiguration/)
- [Open Policy Agent: Policy Language](https://www.openpolicyagent.org/docs/latest/policy-language/)
- [OWASP: Infrastructure as Code Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Infrastructure_as_Code_Security_Cheat_Sheet.html)
