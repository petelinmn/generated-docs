---
title: "Цепочка поставок: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 15-supply-chain
part: 3
tags: [ci,supply-chain,slsa,sbom,provenance,attestation,sigstore,cosign]
versions: "GitHub Actions, actions/attest@v4, cosign 3.1, Syft (anchore/sbom-action@v0), Docker BuildKit 0.31, SLSA 1.x"
status: draft
updated: 2026-12-28
---

# Цепочка поставок: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [10 · Релизы и версии](../10-releases-and-versioning/basics.ru.md) и [14 · Безопасность конвейера](../14-pipeline-security/basics.ru.md). Контрольные суммы считались на wheel пакета `learn-calc` из модуля 10; SBOM и provenance создавал BuildKit 0.31 (Docker 29.6), их разбор — скриптом на Python.

## О чём этот модуль

Код доходит до пользователя через цепочку звеньев: зависимости, базовые образы, сборка, реестр. Подмена любого звена ломает доверие ко всему результату, даже если собственный код чист. Модуль объясняет контрольные суммы, SBOM (перечень компонентов), provenance (происхождение сборки) и уровни SLSA; сквозной сценарий на Python показывает, почему одной контрольной суммы мало, как подпись происхождения закрывает пробел и как SBOM отвечает на вопрос «затронуты ли мы уязвимостью». Опирается на [модуль 14](../14-pipeline-security/basics.ru.md) (закрепление действий по SHA — частный случай этой темы) и [модуль 08](../08-containers-in-ci/basics.ru.md) (образы и реестр); основы хэшей и подписей — в треке [«Криптография»](../../../cryptography/overview.ru.md).

К концу модуля читатель умеет:

- назвать звенья цепочки поставок и типичные атаки на них;
- проверить файл по контрольной сумме и объяснить предел этой проверки;
- объяснить, что такое provenance и зачем его подписывать;
- использовать SBOM для поиска затронутых компонентов.

## Что такое цепочка поставок

Код проходит много звеньев, и подменить можно любое:

```mermaid
flowchart LR
  A[Исходники] --> B[Зависимости]
  B --> C[Сборка на раннере]
  C --> D[Артефакт]
  D --> E[Реестр]
  E --> F[Выкладка]
```

| Звено | Пример атаки |
|---|---|
| Зависимость | вредная версия пакета, тайпсквоттинг (`reqeusts` вместо `requests`) |
| Базовый образ | подменённый тег `python:3.12` |
| Action | тег `v3` перенесли на вредный коммит ([14 · Безопасность конвейера](../14-pipeline-security/basics.ru.md#закрепление-actions-по-sha)) |
| Сборка | вредный код на раннере правит артефакт |
| Реестр, зеркало | файл подменён после публикации |

## Контрольные суммы

Самое простое — опубликовать SHA-256 рядом с файлами:

```console
$ cd dist && sha256sum *.whl > SHA256SUMS && cat SHA256SUMS
d03aeba4d54b1efe45618858a93a887feac1ae351d69d0b389c68d89a329a057 *learn_calc-1.5.0-py3-none-any.whl
$ sha256sum -c SHA256SUMS
learn_calc-1.5.0-py3-none-any.whl: OK
$ printf 'x' >> learn_calc-1.5.0-py3-none-any.whl      # tamper with the file
$ sha256sum -c SHA256SUMS; echo "exit=$?"
learn_calc-1.5.0-py3-none-any.whl: FAILED
sha256sum: WARNING: 1 computed checksum did NOT match
exit=1
```

Сумма ловит любое изменение файла. Но если атакующий может заменить файл, он заменит и `SHA256SUMS`. Нужно доказательство, **кто** создал файл, — подпись или attestation.

## SBOM

SBOM (Software Bill of Materials) — список компонентов артефакта. Форматы: SPDX (стандарт ISO/IEC 5962:2021) и CycloneDX (последняя версия спецификации — 1.7). BuildKit создаёт SBOM при сборке образа:

```dockerfile
FROM python:3.12-alpine
WORKDIR /app
COPY price.py .
CMD ["python", "-c", "import price; print(price.total([(10.0, 2)]))"]
```

```console
$ docker buildx build --sbom=true --provenance=mode=max --output type=tar,dest=../out.tar .
$ tar -tf ../out.tar | grep -v /
provenance.json
sbom.spdx.json
```

Каждый компонент описан **purl** (package URL): `pkg:тип/пространство/имя@версия`. По purl сканеры уязвимостей сопоставляют SBOM с базами CVE.

## Provenance

Provenance — сведения о сборке: кто собирал, из каких исходников и базовых образов (с дайджестами), с какими параметрами. Разбор обоих файлов:

```python
# inspect_att.py
"""Summarize the SBOM and provenance that BuildKit attached to a build."""
import collections
import json
import sys

sbom = json.load(open(sys.argv[1], encoding="utf-8"))
print("SBOM predicateType:", sbom["predicateType"])
spdx = sbom["predicate"]
print("SPDX version:", spdx["spdxVersion"], "| packages:", len(spdx["packages"]))
kinds = collections.Counter()
for pkg in spdx["packages"]:
    for ref in pkg.get("externalRefs", []):
        if ref["referenceType"] == "purl":
            kinds[ref["referenceLocator"].split("/")[0]] += 1
print("by purl type:", dict(kinds.most_common()))
for pkg in spdx["packages"]:
    if pkg["name"] in ("pip", "busybox", "openssl"):
        purl = next(r["referenceLocator"] for r in pkg.get("externalRefs", []) if r["referenceType"] == "purl")
        print("  ", purl)

prov = json.load(open(sys.argv[2], encoding="utf-8"))
print("provenance predicateType:", prov["predicateType"])
p = prov["predicate"]
bd = p.get("buildDefinition", {})
print("buildType:", bd.get("buildType", p.get("buildType")))
for dep in bd.get("resolvedDependencies", p.get("materials", []))[:3]:
    print("  material:", dep["uri"][:80], dep["digest"])
```

```console
$ python inspect_att.py att/sbom.spdx.json att/provenance.json
SBOM predicateType: https://spdx.dev/Document
SPDX version: SPDX-2.3 | packages: 47
by purl type: {'pkg:apk': 38, 'pkg:pypi': 1, 'pkg:generic': 1}
   pkg:apk/alpine/busybox@1.37.0-r31?arch=x86_64&distro=alpine-3.24.4
   pkg:pypi/pip@25.0.1
provenance predicateType: https://slsa.dev/provenance/v1
buildType: https://github.com/moby/buildkit/blob/master/docs/attestations/slsa-definitions.md
  material: pkg:docker/docker/buildkit-syft-scanner@stable-1 {'sha256': 'a190379321cf51fba8c284a1834555b55e7bf58d577d574db23370461defc430'}
  material: pkg:docker/python@3.12-alpine?platform=linux%2Famd64 {'sha256': 'c5ba3deef00c7758561a0f03c26f44f10589263d40e732b8748e0d1f38f6dd89'}
```

- В SBOM 47 пакетов: 38 пакетов Alpine (`pkg:apk`) и pip из базового образа. Наш `price.py` — не пакет, его в SBOM нет.
- Provenance — по схеме SLSA v1; в материалах — базовый образ `python:3.12-alpine` с точным дайджестом и сканер, создавший SBOM.

## SLSA

SLSA (Supply-chain Levels for Software Artifacts) — спецификация уровней. Build track (определён в SLSA 1.0; актуальная версия спецификации — 1.2):

| Уровень | Требование |
|---|---|
| Build L0 | ничего |
| Build L1 | у пакета есть provenance о том, как он собран |
| Build L2 | сборка на хостинговой платформе, которая сама создаёт и подписывает provenance |
| Build L3 | укреплённая платформа с сильной защитой от вмешательства в сборку |

GitHub-hosted раннеры с `actions/attest` дают provenance, подписанное платформой; для L3 нужна ещё изоляция сборки от пользовательских шагов, например через reusable workflow, который собирает и подписывает.

## Частые ошибки

- Контрольные суммы как «подпись».
- SBOM создают, но никто не смотрит его при новой уязвимости.
- Подписывают тег, а не дайджест.
- Attestations есть, а проверки при выкладке нет.
- Секреты в build-args при `provenance: mode=max`.

## Аналогия: цепочка поставок продуктов

Яйцо проходит ферму, склад, магазин. Штамп на яйце (контрольная сумма) показывает, что оно не подменено по дороге, но не говорит, кто его поставил — если штамп подделали вместе с яйцом, обман не виден. Подписанный сертификат фермы (provenance) связывает яйцо с производителем. Список ингредиентов на упаковке (SBOM) позволяет мгновенно проверить, есть ли в продукте то, что отозвали.

```mermaid
flowchart LR
  S[source commit] --> B[build on runner]
  B --> A[artifact]
  B --> P[signed provenance: sha256 + commit + builder]
  A --> V{verify}
  P --> V
  V -->|hash and signature and commit match| OK[trust]
```

## Сценарий: контрольная сумма, подпись и SBOM

Сначала `verify_checksum` проверяет файл по `SHA256SUMS`: замена файла обнаруживается, но если подменены и файл, и сумма, проверка проходит. Затем `attest` создаёт запись о происхождении (хэш артефакта, коммит, сборщик) и подписывает её ключом сборщика, а `verify_attestation` проверяет подпись, хэш и ожидаемый коммит. Подпись смоделирована через `hmac` из стандартной библиотеки — это упрощение: настоящие системы (Sigstore, cosign) используют асимметричные ключи. Наконец, SBOM — список компонентов, в котором ищется уязвимый. Скрипт `chain.py` использует только стандартную библиотеку (Python 3.13); уязвимость вымышленная:

```python
import hashlib
import hmac
import json

def sha256(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()

artifact = b"wheel contents v1.5.0"
published = {"learn_calc-1.5.0.whl": artifact, "SHA256SUMS": sha256(artifact).encode()}

def verify_checksum(files):
    return sha256(files["learn_calc-1.5.0.whl"]) == files["SHA256SUMS"].decode()

print("untouched:", verify_checksum(published))
tampered = dict(published, **{"learn_calc-1.5.0.whl": artifact + b"x"})
print("file changed:", verify_checksum(tampered))
evil = b"malicious wheel"
both = dict(published, **{"learn_calc-1.5.0.whl": evil, "SHA256SUMS": sha256(evil).encode()})
print("file AND checksum replaced:", verify_checksum(both), "<- a checksum alone proves nothing about who made it")

# Provenance signed with a key only the builder holds.
# HMAC stands in for a signature here: real systems use asymmetric keys (for example Sigstore).
BUILDER_KEY = b"builder-secret"
def attest(artifact_bytes, source_commit):
    body = json.dumps({"sha256": sha256(artifact_bytes), "commit": source_commit, "builder": "ci"}, sort_keys=True)
    return body, hmac.new(BUILDER_KEY, body.encode(), "sha256").hexdigest()
def verify_attestation(artifact_bytes, body, signature, expected_commit):
    good_sig = hmac.compare_digest(signature, hmac.new(BUILDER_KEY, body.encode(), "sha256").hexdigest())
    data = json.loads(body)
    return good_sig and data["sha256"] == sha256(artifact_bytes) and data["commit"] == expected_commit

body, sig = attest(artifact, "3f2a9c1")
print("genuine:", verify_attestation(artifact, body, sig, "3f2a9c1"))
forged = json.dumps({"sha256": sha256(evil), "commit": "3f2a9c1", "builder": "ci"}, sort_keys=True)
print("forged provenance for evil file:", verify_attestation(evil, forged, sig, "3f2a9c1"))
print("built from an unexpected commit:", verify_attestation(artifact, body, sig, "deadbee"))

# SBOM: a list of components makes "are we affected?" a lookup.
sbom = [("requests", "2.31.0"), ("urllib3", "1.26.5"), ("pytest", "8.3.0")]
advisories = {("urllib3", "1.26.5"): "CVE-XXXX-0001 (fictional)"}
print("affected:", [(n, v, advisories[(n, v)]) for n, v in sbom if (n, v) in advisories])
```

```text
untouched: True
file changed: False
file AND checksum replaced: True <- a checksum alone proves nothing about who made it
genuine: True
forged provenance for evil file: False
built from an unexpected commit: False
affected: [('urllib3', '1.26.5', 'CVE-XXXX-0001 (fictional)')]
```

### Разбор

- Контрольная сумма: изменение файла обнаружено (`file changed: False`), но когда злоумышленник заменил и файл, и `SHA256SUMS`, проверка вернула `True`. Сумма отвечает на вопрос «тот ли это файл», а не «кто его создал».
- Provenance: подлинная запись проходит; поддельная запись для вредоносного файла не проходит, потому что подпись принадлежит другой записи, а без ключа сборщика новую не создать (`forged provenance…: False`). Проверка ожидаемого коммита ловит и сборку из другого исходного состояния (`unexpected commit: False`).
- SBOM: вместо поиска по всем репозиториям достаточно просмотреть списки компонентов. Объявленная уязвимость в `urllib3 1.26.5` сразу находит затронутый проект. Список полезен только пока он актуален, поэтому его создают в каждой сборке.

## Когда что использовать

| Мера | Подходит | Не подходит, лучше |
|---|---|---|
| контрольная сумма | защита от случайной порчи, проверка загрузки | защита от злоумышленника, который может заменить и сумму |
| подпись и provenance | публикуемые библиотеки и образы | внутренние временные сборки |
| SBOM | реакция на новые уязвимости | единственная мера защиты: нужны сканеры |
| закрепление версий и хэшей (lock-файл) | воспроизводимые сборки | быстрое прототипирование |

Сравнение: SLSA — шкала зрелости защиты сборки (уровни требований к происхождению и изоляции сборки); Sigstore/cosign подписывают без управления долгоживущими ключами; форматы SBOM — SPDX и CycloneDX. Подробнее об ограничении прав и закреплении — [безопасность конвейера](../14-pipeline-security/basics.ru.md).

## Попробуйте сами

1. Подмените в `body` хэш артефакта на другой, оставив прежнюю подпись. Пройдёт ли проверка?
2. Добавьте в `sbom` ещё один компонент с уязвимой версией. Что вернёт поиск?
3. Почему ключ сборщика нельзя хранить в репозитории?

<details>
<summary>Ответы</summary>

1. Нет: подпись вычислена для исходной записи, и после замены тела проверка подписи не совпадёт.
2. Список из двух записей: поиск возвращает все совпадения с известными уязвимостями.
3. Кто получил ключ, может подписать любое происхождение, и проверка теряет смысл. Поэтому ключи хранят в защищённом хранилище, а лучше используют короткоживущие подписи без постоянного ключа.

</details>

## Итоги

- Цепочка поставок состоит из звеньев: зависимости, образы, сборка, реестр; подмена любого ломает доверие.
- Контрольная сумма ловит порчу, но не подмену вместе с суммой.
- Подписанный provenance связывает артефакт, коммит и сборщика.
- SBOM превращает вопрос «затронуты ли мы» в поиск по списку.

**Дальше:** безопасность требует и инфраструктуры сборки: где запускать задания, если облачных раннеров недостаточно, — в модуле [«Собственные раннеры»](../16-self-hosted-runners/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): attestations, cosign, проверка
- [Docker: мультиплатформенность и цепочка поставок](../../../docker/modules/15-multi-platform-and-supply-chain/advanced.ru.md) — SBOM и provenance в buildx
- [09 · Quality gates](../09-quality-gates/advanced.ru.md) — проверка зависимостей

## Источники

- [SLSA: Security levels (v1.0)](https://slsa.dev/spec/v1.0/levels)
- [Docker Docs: Provenance attestations](https://docs.docker.com/build/metadata/attestations/slsa-provenance/)
- [Docker Docs: SBOM attestations](https://docs.docker.com/build/metadata/attestations/sbom/)
- [SPDX](https://spdx.dev/)
- [CycloneDX specification](https://cyclonedx.org/specification/overview/)
