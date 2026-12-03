---
title: "Квиз: systemd и журнал"
lang: ru
track: linux
kind: module
doc: quiz
slug: 11-systemd
part: 2
tags: [linux,systemd,systemctl,journalctl,unit-file,systemd-timer,service]
versions: "Ubuntu 26.04 LTS, systemd 259"
status: draft
updated: 2026-12-03
---

# Квиз: systemd и журнал

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `systemctl enable hello`?

- A) Показывает логи
- B) Включает запуск при загрузке (симлинк в `*.wants/`)
- C) Запускает службу сейчас
- D) Перечитывает файлы

<details><summary>Ответ</summary>

**B.** Сразу и то, и другое — `enable --now`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что нужно сделать после правки unit-файла?

- A) `journalctl --rotate`
- B) Ничего
- C) `systemctl daemon-reload`
- D) Перезагрузить машину

<details><summary>Ответ</summary>

**C.** systemd кэширует юниты.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как посмотреть логи только службы `hello`?

- A) `systemctl logs hello`
- B) `cat /var/log/hello`
- C) `dmesg hello`
- D) `journalctl -u hello`

<details><summary>Ответ</summary>

**D.** `-f` — следить, `--since` — период.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где лежат свои unit-файлы?

- A) `/etc/systemd/system/`
- B) `/usr/lib/systemd/system/`
- C) `/var/lib/systemd/`
- D) `~/.config/systemd/system`

<details><summary>Ответ</summary>

**A.** `/usr/lib` — для пакетов.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Перезапустится ли служба с `Restart=on-failure` после `kill -9`?

- A) Только после `daemon-reload`
- B) Да
- C) Нет
- D) Только с `always`

<details><summary>Ответ</summary>

**B.** Смерть от сигнала — сбой; `NRestarts=1`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как изменить переменную пакетной службы без правки её файла?

- A) `export` в `.bashrc`
- B) Нельзя
- C) Drop-in `имя.service.d/override.conf`
- D) Править `/usr/lib/systemd/system/`

<details><summary>Ответ</summary>

**C.** `systemctl edit` создаёт его интерактивно.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какую службу запускает `tick.timer`?

- A) Любую в каталоге
- B) `timers.target`
- C) Указанную в `WantedBy`
- D) `tick.service`

<details><summary>Ответ</summary>

**D.** Другую можно задать через `Unit=`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Почему в `ExecStart` пишут `date +%%s`?

- A) `%` — спецификатор systemd
- B) Так требует `date`
- C) Опечатка
- D) Для экранирования оболочки

<details><summary>Ответ</summary>

**A.** Литерал `%` — это `%%`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Чем проверить выражение `OnCalendar`?

- A) `systemctl verify`
- B) `systemd-analyze calendar`
- C) `crontab -l`
- D) `date -d`

<details><summary>Ответ</summary>

**B.** Покажет нормализованную форму и ближайший запуск.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Почему `systemctl mask broken` не сработал?

- A) Служба запущена
- B) Нужен `daemon-reload`
- C) Файл юнита уже лежит в `/etc/systemd/system`
- D) Нет прав

<details><summary>Ответ</summary>

**C.** Маска — симлинк на `/dev/null` в том же месте.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Сколько по умолчанию ждёт `stop`, прежде чем послать `SIGKILL`?

- A) 10 секунд
- B) Бесконечно
- C) Не ждёт
- D) 90 секунд

<details><summary>Ответ</summary>

**D.** `TimeoutStopUSec=1min 30s`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Какой код вернул `systemd-analyze verify` для `Restart=sometimes`?

- A) 0, с предупреждением
- B) 1
- C) 3
- D) 255

<details><summary>Ответ</summary>

**A.** Неверная настройка игнорируется.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему systemd останавливает и дочерние процессы службы?

- A) Не останавливает
- B) Служба живёт в своей cgroup
- C) Через `ps`
- D) Через PID-файл

<details><summary>Ответ</summary>

**B.** Поэтому `forking`-демоны не «теряются».
→ [Экспертная теория](expert.ru.md)

</details>
