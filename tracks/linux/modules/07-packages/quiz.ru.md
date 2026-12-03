---
title: "Квиз: Пакеты"
lang: ru
track: linux
kind: module
doc: quiz
slug: 07-packages
part: 1
tags: [linux,packages,apt,dpkg,dnf,rpm,repositories,package-manager]
versions: "Ubuntu 26.04 LTS (apt 3.2.1), Fedora 45 (dnf5 5.4.6.0)"
status: draft
updated: 2026-12-03
---

# Квиз: Пакеты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Зачем `apt-get update`?

- A) Перезагружает систему
- B) Обновляет индекс пакетов
- C) Обновляет все программы
- D) Удаляет кэш

<details><summary>Ответ</summary>

**B.** Обновление программ — `upgrade`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как узнать, какому пакету принадлежит `/usr/bin/tree` в Ubuntu?

- A) `apt-cache show tree`
- B) `rpm -qf …`
- C) `dpkg -S /usr/bin/tree`
- D) `dpkg -L tree`

<details><summary>Ответ</summary>

**C.** `dpkg -L` показывает файлы пакета, а не владельца.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какой код выхода у `apt-get install nosuchpkg`?

- A) 0
- B) 1
- C) 127
- D) 100

<details><summary>Ответ</summary>

**D.** Сообщение: `E: Unable to locate package`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что означает `ii` в `dpkg -l`?

- A) Пакет установлен
- B) Пакет удалён
- C) Идёт установка
- D) Пакет повреждён

<details><summary>Ответ</summary>

**A.** `rc` — удалён, конфигурация осталась.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что остаётся после `apt-get remove nano`?

- A) Исходный код
- B) Конфигурация `/etc/nanorc`
- C) Ничего
- D) Бинарный файл

<details><summary>Ответ</summary>

**B.** Состояние `rc`; `purge` удалит и её.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что делает `apt-get -s install jq`?

- A) Скачивает исходники
- B) Обновляет индекс
- C) Моделирует установку, ничего не меняя
- D) Устанавливает без вопросов

<details><summary>Ответ</summary>

**C.** Печатаются строки `Inst`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Для чего `apt-mark hold`?

- A) Удалить пакет
- B) Скачать пакет
- C) Пометить как ручной
- D) Запретить обновление пакета

<details><summary>Ответ</summary>

**D.** Снять — `unhold`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как найти пакет по файлу, если он не установлен?

- A) `apt-file search`
- B) `dpkg -S`
- C) `apt-cache policy`
- D) `ls /var/lib/dpkg`

<details><summary>Ответ</summary>

**A.** `dpkg -S` ищет только среди установленных.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что делает `--no-install-recommends`?

- A) Пропускает подпись
- B) Не ставит рекомендуемые пакеты
- C) Не ставит зависимости
- D) Не использует сеть

<details><summary>Ответ</summary>

**B.** Зависимости по-прежнему ставятся.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Почему в Dockerfile `update` и `install` пишут в одной `RUN`?

- A) Так быстрее сеть
- B) Так требует `docker build`
- C) Кэш слоя с `update` устаревает
- D) `install` не работает без `update` в той же оболочке

<details><summary>Ответ</summary>

**C.** Иначе `install` использует старый индекс.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Чем `dpkg -i` отличается от `apt-get install ./x.deb`?

- A) `dpkg` быстрее скачивает
- B) Они одинаковы
- C) `dpkg` проверяет подпись репозитория
- D) apt разрешает зависимости

<details><summary>Ответ</summary>

**D.** `dpkg` ставит файл как есть.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Что значит предупреждение `apt does not have a stable CLI interface`?

- A) В скриптах нужен `apt-get`
- B) apt сломан
- C) Нужен root
- D) Репозиторий недоступен

<details><summary>Ответ</summary>

**A.** Формат вывода `apt` может меняться.
→ [Экспертная теория](expert.ru.md)

</details>
