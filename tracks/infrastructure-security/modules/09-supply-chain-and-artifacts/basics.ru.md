---
title: "Цепочка поставок и артефакты: базовая теория"
lang: ru
track: infrastructure-security
kind: module
doc: basics
slug: 09-supply-chain-and-artifacts
part: 2
tags: [supply-chain-security, sbom, cyclonedx, cosign, slsa, provenance, digest-pinning, dependency-confusion, artifact-signing, ed25519]
versions: "Python 3.14, cryptography 51; CycloneDX 1.5, SLSA (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Цепочка поставок и артефакты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [безопасность контейнеров](../05-container-security/basics.ru.md), [криптография: цифровые подписи](../../../cryptography/modules/06-digital-signatures/overview.ru.md) · **Время:** ~2 ч

Модели проверены запуском (Python 3.14, `cryptography` 51); вывод скопирован из запуска.

## Digest вместо тега

Тег (`1.4.2`, `latest`) можно переназначить на другой образ; digest — хэш содержимого, изменить его без изменения содержимого нельзя. Развёртывайте по digest.

```python
artifact = b"app-binary-v1.4.2"
digest = "sha256:" + hashlib.sha256(artifact).hexdigest()
print(digest[:23] + "...", "| len", len(digest))
tampered = b"app-binary-v1.4.2 "
print("tampered differs:", "sha256:" + hashlib.sha256(tampered).hexdigest() != digest)
```

```text
sha256:ada6f914b4389463... | len 71
tampered differs: True
```

Хэш из 64 шестнадцатеричных символов с префиксом `sha256:` (71 символ). Любое изменение, даже пробел, даёт другой digest.

## SBOM

Перечень компонентов в машинном виде. Упрощённая модель документа в стиле CycloneDX (поле `purl` — универсальный адрес пакета) и сопоставление с (учебным) списком уязвимостей:

```python
sbom = {
    "bomFormat": "CycloneDX", "specVersion": "1.5", "version": 1,
    "components": [
        {"type": "library", "name": "requests", "version": "2.31.0", "purl": "pkg:pypi/requests@2.31.0"},
        {"type": "library", "name": "urllib3", "version": "1.26.5", "purl": "pkg:pypi/urllib3@1.26.5"},
        {"type": "library", "name": "certifi", "version": "2024.2.2", "purl": "pkg:pypi/certifi@2024.2.2"},
    ],
}
print("components:", len(sbom["components"]), "| first purl:", sbom["components"][0]["purl"])

# --- match SBOM against a toy advisory list ---
ADVISORIES = {("urllib3", "1.26.5"): "EXAMPLE-0001 (toy advisory for the demo)"}
for c in sbom["components"]:
    hit = ADVISORIES.get((c["name"], c["version"]))
    print(f"{c['name']}@{c['version']}:", hit or "no advisory")
```

```text
components: 3 | first purl: pkg:pypi/requests@2.31.0
requests@2.31.0: no advisory
urllib3@1.26.5: EXAMPLE-0001 (toy advisory for the demo)
certifi@2024.2.2: no advisory
```

Когда выходит новая уязвимость, по SBOM за минуты видно, какие системы затронуты.

## Подпись артефакта

Издатель подписывает digest закрытым ключом, потребитель проверяет открытым. Ed25519:

```python
key = Ed25519PrivateKey.generate()
sig = key.sign(digest.encode())
pub = key.public_key()
pub.verify(sig, digest.encode())
print("signature length:", len(sig), "| verify ok")
try:
    pub.verify(sig, ("sha256:" + hashlib.sha256(tampered).hexdigest()).encode())
except InvalidSignature:
    print("tampered digest: InvalidSignature")
other = Ed25519PrivateKey.generate().public_key()
try:
    other.verify(sig, digest.encode())
except InvalidSignature:
    print("wrong key: InvalidSignature")
```

```text
signature length: 64 | verify ok
tampered digest: InvalidSignature
wrong key: InvalidSignature
```

Подпись валидна только для исходного digest и только для ключа издателя: подделанный артефакт или чужой ключ отвергаются.

> ⚠️ Проверить: реальные инструменты (cosign, Syft, Trivy, Grype, in-toto, SLSA-проверки реестров) не запускались: их нет в тестовой среде. Формат SBOM упрощён (поля CycloneDX 1.5 — по документации), «советы по безопасности» в примере учебные, а не из реальной базы. Команды и форматы реальных инструментов сверьте с их документацией.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [SLSA specification](https://slsa.dev/spec/v1.0/)
- [CycloneDX specification](https://cyclonedx.org/specification/overview/)
- [Sigstore: Cosign documentation](https://docs.sigstore.dev/cosign/signing/overview/)
- [Package URL (purl) specification](https://github.com/package-url/purl-spec)
- [RFC 8032: Ed25519](https://www.rfc-editor.org/rfc/rfc8032)
- [Alex Birsan: Dependency Confusion](https://medium.com/@alex.birsan/dependency-confusion-4a5d60fec610)
