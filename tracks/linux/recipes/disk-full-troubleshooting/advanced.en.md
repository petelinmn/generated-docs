---
title: "The disk is full: advanced"
lang: en
track: linux
kind: recipe
doc: advanced
slug: disk-full-troubleshooting
part: 2
tags: [disk-space, inodes, troubleshooting, logrotate]
versions: "Ubuntu 26.04, coreutils, lsof, logrotate"
status: draft
updated: 2026-12-07
---

# The disk is full: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The same tmpfs.

## Out of inodes

Many small files exhaust inodes:

```console
$ mkdir -p /mnt/data/sessions
$ for i in $(seq 1 2100); do : > /mnt/data/sessions/s$i || break; done 2>&1 | tail -1 | sed 's/^.*: //'
No space left on device
$ df -h /mnt/data | awk '{print $2, $3, $4, $5}'
Size Used Avail Use%
50M 13M 37M 26%
$ df -i /mnt/data | awk '{print $2, $3, $4, $5}'
Inodes IUsed IFree IUse%
2000 2000 0 100%
```

There is space, yet no new files can be created. Find the directory with the most files:

```console
$ for d in /mnt/data/*/; do echo "$(find "$d" -xdev | wc -l) $d"; done | sort -rn | head -3
1993 /mnt/data/sessions/
2 /mnt/data/logs/
2 /mnt/data/cache/
$ find /mnt/data/sessions -type f -delete
$ df -i /mnt/data | awk 'NR==2 {print $5, "inodes used"}'
1% inodes used
```

## logrotate

`/etc/logrotate.d/app`:

```text
/mnt/data/logs/*.log {
    su root root
    size 1M
    rotate 3
    compress
    missingok
    notifempty
    copytruncate
}
```

```console
$ chmod 755 /mnt/data/logs
$ for i in 1 2 3 4 5; do head -c 2M /dev/zero > /mnt/data/logs/app.log; logrotate -s /tmp/state /etc/logrotate.d/app; done
$ ls /mnt/data/logs
app.log
app.log.1.gz
app.log.2.gz
app.log.3.gz
$ du -sh /mnt/data/logs
12K	/mnt/data/logs
```

Five runs, at most three copies: older ones are removed. `copytruncate` suits programs that cannot reopen a log but loses lines written between copying and truncating; `create` with a `postrotate` signal is better. A dry run:

```console
$ logrotate -d -s /tmp/state /etc/logrotate.d/app 2>&1 | grep -E 'rotating pattern|does not need|needs rotating' | head -3
rotating pattern: /mnt/data/logs/*.log 1048576 bytes empty log files are not rotated, (3 rotations), old logs are removed
  log does not need rotating (log size is below the 'size' threshold)
```

## Where else to look

| Place | Check and cleanup |
|---|---|
| The systemd journal | `journalctl --disk-usage`, `--vacuum-size=`, `SystemMaxUse=` |
| Package cache | `du -sh /var/cache/apt`, `apt-get clean` |
| Old kernels in `/boot` | `apt-get autoremove --purge` |
| Docker | `docker system df`, `docker system prune` |
| Core dumps | `coredumpctl`, `/var/lib/systemd/coredump` |
| Temporary files | `/tmp`, `/var/tmp`, `systemd-tmpfiles` |

> ⚠️ Check: the commands in the table were not run here. `docker system prune` deletes data: read exactly what before confirming.

## Related materials

- [Expert theory](expert.en.md)
- [13 · Storage and disks](../../modules/13-storage-and-disks/overview.en.md)
- [15 · Performance and troubleshooting](../../modules/15-performance-troubleshooting/overview.en.md)
- [Log analysis](../../recipes/log-analysis/overview.en.md)

## Sources

- [df invocation](https://www.gnu.org/software/coreutils/manual/html_node/df-invocation.html)
- [du invocation](https://www.gnu.org/software/coreutils/manual/html_node/du-invocation.html)
- [lsof(8)](https://man7.org/linux/man-pages/man8/lsof.8.html)
- [logrotate(8)](https://man7.org/linux/man-pages/man8/logrotate.8.html)
- [journald.conf(5)](https://www.freedesktop.org/software/systemd/man/latest/journald.conf.html)
- [tune2fs(8)](https://man7.org/linux/man-pages/man8/tune2fs.8.html)
