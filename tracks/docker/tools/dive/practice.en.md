---
title: "Practicum: dive"
lang: en
track: docker
kind: library
doc: practice
slug: dive
part: 2
tags: [docker, dive, image-layers, image-size, optimization]
versions: "dive 0.13.1 (docs only), Docker 29.6.1"
status: draft
updated: 2027-01-02
---

# Practicum: dive

🌐 [Русский](practice.ru.md) · **English**

An image with 40 MB of hidden files is taken apart layer by layer, first with Docker itself, then in dive. After the fix the same check goes into CI.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

dive runs from its image and reads an archive made by `docker save`. That way it needs no access to the Docker socket, which is equal to administrator rights.

```bash
docker pull -q wagoodman/dive:latest
docker run --rm wagoodman/dive:latest --version
mkdir -p /tmp/dt-dive && cd /tmp/dt-dive
HERE=$(cygpath -m "$PWD" 2>/dev/null || pwd)                 # a path Docker understands, on Windows too
```

```text
docker.io/wagoodman/dive:latest
dive 0.13.1
```

## Part 1. A wasteful image

```bash
cat > Dockerfile <<'EOT'
FROM alpine:3.22
RUN dd if=/dev/urandom of=/tmp/build.bin bs=1M count=20 status=none
RUN cp /tmp/build.bin /usr/local/bin/app.bin
RUN rm /tmp/build.bin
RUN chmod 755 /usr/local/bin/app.bin
EOT
docker build -q -t learn/dive:bad .
docker run --rm learn/dive:bad du -sh /usr/local/bin /tmp    # what the container sees
docker history --format 'table {{.Size}}\t{{.CreatedBy}}' learn/dive:bad | cut -c1-70
```

```text
sha256:<id>
20.0M	/usr/local/bin
4.0K	/tmp
SIZE      CREATED BY
21MB      RUN /bin/sh -c chmod 755 /usr/local/bin/app.…
8.19kB    RUN /bin/sh -c rm /tmp/build.bin # buildkit
21MB      RUN /bin/sh -c cp /tmp/build.bin /usr/local/…
21MB      RUN /bin/sh -c dd if=/dev/urandom of=/tmp/bu…
0B        CMD ["/bin/sh"]
8.97MB    ADD alpine-minirootfs-3.22.8-x86_64.tar.gz /…
```

**Check:** the container sees one 20 MB file, while the layers take over 60 MB together.

## Part 2. The dive report

With `CI=true` the interface does not open, and the score is printed to the terminal.

```bash
docker save learn/dive:bad -o bad.tar
docker run --rm -e CI=true -v "$HERE/bad.tar:/image.tar" wagoodman/dive:latest docker-archive:///image.tar; echo "exit=$?"
```

```text
  Using default CI config
Image Source: docker-archive:///image.tar
Extracting image from docker-archive... (this can take a while for large images)
Analyzing image...
  efficiency: 41.1010 %
  wastedBytes: 62914560 bytes (63 MB)
  userWastedPercent: 100.0000 %
Inefficient Files:
Count  Wasted Space  File Path
    2         42 MB  /usr/local/bin/app.bin
    2         21 MB  /tmp/build.bin
Results:
  FAIL: highestUserWastedPercent: too many bytes wasted, relative to the user bytes added (%-user-wasted-bytes=1 > threshold=0.1)
  SKIP: highestWastedBytes: rule disabled
  FAIL: lowestEfficiency: image efficiency is too low (efficiency=0.4110102873626152 < threshold=0.9)
Result:FAIL [Total:3] [Passed:0] [Failed:2] [Warn:0] [Skipped:1]

exit=1
```

**Check:** the report names the files that waste space and the rules the image failed.

## Part 3. The interface

The full-screen mode needs a real terminal; in Git Bash on Windows put `winpty` before the command.

```bash
docker run --rm -it -v "$HERE/bad.tar:/image.tar" wagoodman/dive:latest docker-archive:///image.tar
```

1. Use the arrows to select the `RUN rm /tmp/build.bin` layer. 2. Press `Tab` to move to the file tree. 3. Find `/tmp/build.bin`: it is marked as removed. 4. Press `Ctrl+C` to exit.

## Part 4. The fix

The temporary file stays in the build stage, and the mode is set while copying.

```bash
cat > Dockerfile.good <<'EOT'
FROM alpine:3.22 AS build
RUN dd if=/dev/urandom of=/tmp/build.bin bs=1M count=20 status=none

FROM alpine:3.22
COPY --from=build --chmod=755 /tmp/build.bin /usr/local/bin/app.bin
EOT
docker build -q -f Dockerfile.good -t learn/dive:good .
docker save learn/dive:good -o good.tar
docker run --rm -e CI=true -v "$HERE/good.tar:/image.tar" wagoodman/dive:latest docker-archive:///image.tar; echo "exit=$?"
```

```text
sha256:<id>
  Using default CI config
Image Source: docker-archive:///image.tar
Extracting image from docker-archive... (this can take a while for large images)
Analyzing image...
  efficiency: 100.0000 %
  wastedBytes: 0 bytes (0 B)
  userWastedPercent: 0.0000 %
Inefficient Files:
Count  Wasted Space  File Path
None
Results:
  PASS: highestUserWastedPercent
  SKIP: highestWastedBytes: rule disabled
  PASS: lowestEfficiency
Result:PASS [Total:3] [Passed:2] [Failed:0] [Warn:0] [Skipped:1]

exit=0
```

**Check:** efficiency is close to 100 %, and the exit code is 0.

## Part 5. Own rules for CI

```bash
cat > .dive-ci <<'EOT'
rules:
  lowestEfficiency: 0.95
  highestWastedBytes: 20MB
  highestUserWastedPercent: 0.20
EOT
for i in bad good; do
  docker run --rm -e CI=true -v "$HERE/$i.tar:/image.tar" -v "$HERE/.dive-ci:/.dive-ci" wagoodman/dive:latest docker-archive:///image.tar --ci-config /.dive-ci | grep -E 'PASS|FAIL|Result'
done
```

```text
Results:
  FAIL: highestUserWastedPercent: too many bytes wasted, relative to the user bytes added (%-user-wasted-bytes=1 > threshold=0.2)
  FAIL: highestWastedBytes: too many bytes wasted (wasted-bytes=62914560 > threshold=20000000)
  FAIL: lowestEfficiency: image efficiency is too low (efficiency=0.4110102873626152 < threshold=0.95)
Result:FAIL [Total:3] [Passed:0] [Failed:3] [Warn:0] [Skipped:0]
Results:
  PASS: highestUserWastedPercent
  PASS: highestWastedBytes
  PASS: lowestEfficiency
Result:PASS [Total:3] [Passed:3] [Failed:0] [Warn:0] [Skipped:0]
```

**Check:** the bad image fails and the fixed one passes. In CI the non-zero exit code stops the release.

## Cleaning up

```bash
docker image rm learn/dive:bad learn/dive:good wagoodman/dive:latest >/dev/null && echo "images removed"
cd ~ && rm -rf /tmp/dt-dive
```

```text
images removed
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
