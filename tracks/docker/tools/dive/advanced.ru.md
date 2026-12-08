---
title: "dive: продвинутая теория"
lang: ru
track: docker
kind: library
doc: advanced
slug: dive
part: 2
tags: [docker, dive, image-layers, image-size, optimization]
versions: "dive 0.13.1 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# dive: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Режим CI

С переменной `CI=true` интерфейс не открывается, а код возврата показывает, пройдены ли правила. Файл `.dive-ci` в корне репозитория:

```yaml
rules:
  lowestEfficiency: 0.95
  highestWastedBytes: 20MB
  highestUserWastedPercent: 0.20
```

- `lowestEfficiency` — минимальная эффективность, от 0 до 1.
- `highestWastedBytes` — предел потерь в B, KB, MB, GB.
- `highestUserWastedPercent` — доля потерь без учёта базового слоя в общем размере.

Другой путь к файлу — `--ci-config`. Значения в примере — из документации, а не обязательные умолчания.

## Свой анализ слоёв

`layers.py`:

```python
"""Report files that are stored in an image but no longer visible: input is a `docker save` archive."""
import json
import sys
import tarfile

archive = tarfile.open(sys.argv[1])


def blob(name):
    return archive.extractfile(name).read()


manifest = json.loads(blob("manifest.json"))[0]
visible, wasted = {}, []
for number, layer in enumerate(manifest["Layers"], 1):
    with tarfile.open(fileobj=archive.extractfile(layer)) as files:
        for item in files:
            folder, _, name = item.name.rpartition("/")
            if name.startswith(".wh."):
                path = f"{folder}/{name[4:]}".lstrip("/")
                if path in visible:
                    wasted.append((visible.pop(path), path, f"deleted in layer {number}"))
            elif item.isfile():
                if item.name in visible:
                    wasted.append((visible[item.name], item.name, f"overwritten in layer {number}"))
                visible[item.name] = item.size

for size, path, reason in sorted(wasted, reverse=True)[:5]:
    if size >= 100_000:
        print(f"{size / 1e6:6.1f} MB  {path}  ({reason})")
print(f"hidden bytes in total: {sum(size for size, _, _ in wasted) / 1e6:.1f} MB")
```

Удаление в слое записывается файлом-маркером `.wh.имя`; перезапись — тем же путём в более позднем слое.

```console
$ docker save learn/dive:bad -o image.tar && python layers.py image.tar
  21.0 MB  usr/local/bin/app.bin  (overwritten in layer 5)
  21.0 MB  tmp/build.bin  (deleted in layer 4)
hidden bytes in total: 41.9 MB
```

```console
$ docker save learn/dive:good -o image.tar && python layers.py image.tar
hidden bytes in total: 0.0 MB
```

Это упрощение: скрипт не разбирает каталоги-«непрозрачности» и не повторяет формулу оценки dive.

## Одна инструкция вместо четырёх

```dockerfile
FROM alpine:3.22
RUN dd if=/dev/urandom of=/tmp/build.bin bs=1M count=20 status=none && \
    install -m 755 /tmp/build.bin /usr/local/bin/app.bin && \
    rm /tmp/build.bin
```

```console
$ docker build -q -t learn/dive:one . >/dev/null && docker save learn/dive:one -o image.tar && python layers.py image.tar
hidden bytes in total: 0.0 MB
```

Временный файл, созданный и удалённый внутри одной инструкции, в слой не попадает.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [07 · Multi-stage и BuildKit](../../modules/07-multi-stage-and-buildkit/overview.ru.md)
- [08 · Оптимизация и безопасность образов](../../modules/08-image-optimization-and-security/overview.ru.md)
- [12 · Внутреннее устройство](../../modules/12-internals/overview.ru.md)
- [hadolint](../../tools/hadolint/overview.ru.md)
- [Образ в GHCR](../../../cicd/recipes/docker-image-to-ghcr/overview.ru.md)

## Источники

- [dive README](https://github.com/wagoodman/dive/blob/v0.13.1/README.md)
- [Image layers](https://docs.docker.com/get-started/docker-concepts/building-images/understanding-image-layers/)
- [OCI image layer changesets](https://github.com/opencontainers/image-spec/blob/main/layer.md)
