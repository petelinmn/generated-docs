---
title: "Цепочка поставок и артефакты: продвинутая теория"
lang: ru
track: infrastructure-security
kind: module
doc: advanced
slug: 09-supply-chain-and-artifacts
part: 2
tags: [supply-chain-security, sbom, cyclonedx, cosign, slsa, provenance, digest-pinning, dependency-confusion, artifact-signing, ed25519]
versions: "Python 3.14, cryptography 51; CycloneDX 1.5, SLSA (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Цепочка поставок и артефакты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Provenance и SLSA

SLSA (Supply-chain Levels for Software Artifacts) — набор уровней зрелости сборки. Основа — **provenance**: подписанное описание «какой билдер, из какого репозитория и коммита собрал артефакт с таким digest». Политика допуска проверяет эти поля:

```python
def check_provenance(p):
    prob = []
    if p.get("builder") not in ("trusted-ci",): prob.append("untrusted builder")
    if not p.get("source", "").startswith("git+https://git.example.com/"): prob.append("unexpected source repo")
    if p.get("subject") != digest: prob.append("subject digest mismatch")
    return prob or ["ok"]
print(check_provenance({"builder": "trusted-ci", "source": "git+https://git.example.com/app@refs/tags/v1.4.2", "subject": digest}))
print(check_provenance({"builder": "laptop", "source": "git+https://evil.example.net/app", "subject": digest}))
```

```text
['ok']
['untrusted builder', 'unexpected source repo']
```

Артефакт из доверенного CI и ожидаемого репозитория проходит; собранный «на ноутбуке» из постороннего источника — нет.

## Подмена зависимости

Если резолвер берёт наибольшую версию из всех реестров, злоумышленник публикует во внешнем реестре пакет с внутренним именем и версией `99.0`. Безопасное правило: внутренние имена разрешаются только из внутреннего реестра.

```python
INTERNAL = {"acme-billing"}
def resolve(name, indexes):
    # naive resolver: highest version wins across all indexes
    best = max(indexes, key=lambda i: i["version"])
    return best["source"]
print("naive:", resolve("acme-billing", [{"source": "internal", "version": (1, 2)}, {"source": "public", "version": (99, 0)}]))
def resolve_safe(name, indexes):
    pool = [i for i in indexes if i["source"] == "internal"] if name in INTERNAL else indexes
    return max(pool, key=lambda i: i["version"])["source"]
print("safe:", resolve_safe("acme-billing", [{"source": "internal", "version": (1, 2)}, {"source": "public", "version": (99, 0)}]))
```

```text
naive: public
safe: internal
```

## Практики

- Lock-файлы с хэшами, регулярное осознанное обновление ([управление уязвимостями](../10-vulnerability-management/overview.ru.md)).
- Свой реестр-прокси с проверкой; запрет прямого доступа сборки в интернет.
- Подпись образов и проверка при допуске ([Kubernetes](../06-kubernetes-security/overview.ru.md)).
- Сборка в эфемерной изолированной среде, краткоживущие учётные данные.
- SBOM как артефакт каждой сборки, хранится рядом с образом.
- Защита конвейера и репозитория: ревью, защита веток, подписанные коммиты ([CI/CD](../../../cicd/overview.ru.md)).

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [SLSA specification](https://slsa.dev/spec/v1.0/)
- [CycloneDX specification](https://cyclonedx.org/specification/overview/)
- [Sigstore: Cosign documentation](https://docs.sigstore.dev/cosign/signing/overview/)
- [Package URL (purl) specification](https://github.com/package-url/purl-spec)
- [RFC 8032: Ed25519](https://www.rfc-editor.org/rfc/rfc8032)
- [Alex Birsan: Dependency Confusion](https://medium.com/@alex.birsan/dependency-confusion-4a5d60fec610)
