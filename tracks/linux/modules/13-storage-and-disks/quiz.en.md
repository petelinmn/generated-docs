---
title: "Quiz: Storage and disks"
lang: en
track: linux
kind: module
doc: quiz
slug: 13-storage-and-disks
part: 2
tags: [linux,filesystem,mount,fstab,lvm,inode,ext4,disk-usage]
versions: "Ubuntu 26.04 LTS, e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31"
status: draft
updated: 2026-12-03
---

# Quiz: Storage and disks

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which command shows which directories take the most space?

- A) `mount`
- B) `du -ah | sort -h`
- C) `df -h`
- D) `lsblk`

<details><summary>Answer</summary>

**B.** `df` is per filesystem, not per directory.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does `mkfs.ext4` do with data on the device?

- A) Moves it to `lost+found`
- B) Compresses it
- C) Destroys it: creates a new FS
- D) Keeps it

<details><summary>Answer</summary>

**C.** That is why the device is checked with `lsblk`/`blkid` first.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `umount` says `target is busy`. A likely cause?

- A) The FS is corrupted
- B) No read permission
- C) The disk is full
- D) A shell or process inside the mount point

<details><summary>Answer</summary>

**D.** On the lab `cd /mnt/data` was enough.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 What is a loop device?

- A) A file presented as a block device
- B) A network disk
- C) A swap partition
- D) A partition copy

<details><summary>Answer</summary>

**A.** `losetup -f --show file`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 Why does `df` show Size 90M on a 100 MB ext4?

- A) The `lost+found` file
- B) FS metadata takes part of the space
- C) A `df` bug
- D) Compression

<details><summary>Answer</summary>

**B.** Inode tables, the journal and so on.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 Why use `UUID=` in `fstab` instead of `/dev/sdb1`?

- A) Otherwise `nofail` is impossible
- B) For encryption
- C) Device names can change between boots
- D) It is faster

<details><summary>Answer</summary>

**C.** The UUID is stored in the FS itself.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 How to check `fstab` before a reboot? (several answers)

- A) `e2fsck /etc/fstab`
- B) `df -i`
- C) There is no way
- D) `findmnt --verify` and `mount -a`

<details><summary>Answer</summary>

**D.** Both succeeded on the lab.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does `lvextend -r` do?

- A) Extends the LV and the filesystem
- B) Only the LV
- C) Only the FS
- D) Removes snapshots

<details><summary>Answer</summary>

**A.** Without `-r` the FS would stay at 100 MiB.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why is `Avail` less than `Size − Used` on ext4?

- A) Deleted files
- B) The 5% root reserve
- C) The journal is full
- D) A rounding error

<details><summary>Answer</summary>

**B.** `Reserved block count: 1280` of 25600.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 When to run `e2fsck`?

- A) Every minute from cron
- B) Only on tmpfs
- C) On an unmounted FS
- D) On one mounted rw

<details><summary>Answer</summary>

**C.** Checking a mounted FS can damage it.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 Space is at 1%, but `touch` fails with `No space left on device`. The cause?

- A) The root reserve
- B) The FS is read-only
- C) No permission
- D) Out of inodes

<details><summary>Answer</summary>

**D.** `df -i` showed 52 free of 64, failure at file 53.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 A 40 MB file was deleted but `df` did not change. Why?

- A) A process holds the file open
- B) A `df` cache
- C) The file is in the trash
- D) The ext4 journal

<details><summary>Answer</summary>

**A.** The space was freed only after `kill`.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 Why does `du` show 0 for a 200M file after `truncate -s 200M`?

- A) A `truncate` bug
- B) The file is sparse: no blocks allocated
- C) `du` does not see large files
- D) The file is on tmpfs

<details><summary>Answer</summary>

**B.** Blocks are allocated on write.
→ [Expert theory](expert.en.md)

</details>
