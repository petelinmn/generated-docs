---
title: "A backup script: basics"
lang: en
track: linux
kind: recipe
doc: basics
slug: backup-script
part: 2
tags: [backup, bash, rotation, systemd-timers, restore]
versions: "Ubuntu 26.04, tar, systemd"
status: draft
updated: 2026-12-07
---

# A backup script: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified in an Ubuntu 26.04 container with systemd; the data is a small `/srv/data` directory.

## One command

```console
$ mkdir -p /var/backups/app
$ tar -C /srv -czf /var/backups/app/data-manual.tar.gz data
$ tar -tzf /var/backups/app/data-manual.tar.gz | sort
data/
data/a.txt
data/sub/
data/sub/b.txt
$ rm /var/backups/app/data-manual.tar.gz
```

`-C /srv` changes directory before packing, so the paths in the archive are relative.

## The script

`/usr/local/bin/backup.sh`:

```bash
#!/usr/bin/env bash
# Usage: backup.sh SOURCE_DIR DEST_DIR [KEEP]
set -euo pipefail

src=${1:?source directory required}
dest=${2:?destination directory required}
keep=${3:-7}

log() { printf '%s %s\n' "$(date +%F_%T)" "$*"; }

[ -d "$src" ] || { log "ERROR no such directory: $src"; exit 1; }
mkdir -p "$dest"
chmod 700 "$dest"

exec 9>"$dest/.lock"
flock -n 9 || { log "ERROR another backup is running"; exit 2; }

name="$(basename "$src")-$(date +%Y%m%d-%H%M%S-%N).tar.gz"
tmp="$dest/.$name.part"
trap 'rm -f "$tmp"' EXIT

tar -C "$(dirname "$src")" -czf "$tmp" "$(basename "$src")"
gzip -t "$tmp"
mv "$tmp" "$dest/$name"
(cd "$dest" && sha256sum "$name" > "$name.sha256")
log "created $name ($(stat -c %s "$dest/$name") bytes)"

# keep only the newest $keep archives
find "$dest" -maxdepth 1 -name "$(basename "$src")-*.tar.gz" -printf '%f\n' \
  | sort -r | tail -n +$((keep + 1)) \
  | while IFS= read -r old; do
      rm -- "$dest/$old" "$dest/$old.sha256"
      log "removed $old"
    done
```

```console
$ backup.sh /srv/data /var/backups/app 3
2026-12-07_07:14:48 created data-20261207-071447-987992882.tar.gz (185 bytes)
$ ls /var/backups/app | sed -E 's/[0-9]{8}-[0-9]{6}-[0-9]+/<time>/'
data-<time>.tar.gz
data-<time>.tar.gz.sha256
```

## Rotation

However many runs, three archives remain:

```console
$ for i in 1 2 3 4; do backup.sh /srv/data /var/backups/app 3 > /dev/null; done
$ ls /var/backups/app/*.tar.gz | wc -l
3
```

## Restoring

Check the sum, unpack into a separate directory and compare:

```console
$ latest=$(ls /var/backups/app/data-*.tar.gz | tail -1)
$ (cd /var/backups/app && sha256sum -c --quiet "$(basename "$latest").sha256") && echo checksum-ok
checksum-ok
$ rm -rf /tmp/restore && mkdir -p /tmp/restore
$ tar -C /tmp/restore -xzf "$latest"
$ diff -r /srv/data /tmp/restore/data && echo identical
identical
```

## Related materials

- [Advanced theory](advanced.en.md)
- [09 · Bash scripting](../../modules/09-bash-scripting/overview.en.md)
- [14 · Scheduling tasks](../../modules/14-scheduling-tasks/overview.en.md)
- [13 · Storage and disks](../../modules/13-storage-and-disks/overview.en.md)
- [Kubernetes: backups with a CronJob](../../../kubernetes/recipes/cronjob-backup/overview.en.md)

## Sources

- [GNU tar manual](https://www.gnu.org/software/tar/manual/tar.html)
- [flock(1)](https://man7.org/linux/man-pages/man1/flock.1.html)
- [rsync(1)](https://download.samba.org/pub/rsync/rsync.1)
- [systemd.timer(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.timer.html)
- [restic documentation](https://restic.readthedocs.io/en/stable/)
