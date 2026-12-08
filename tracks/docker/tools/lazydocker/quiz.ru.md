---
title: "Квиз: lazydocker"
lang: ru
track: docker
kind: library
doc: quiz
slug: lazydocker
part: 2
tags: [docker, lazydocker, tui, docker-compose, troubleshooting]
versions: "lazydocker 0.25.2 (docs only), Docker 29.6.1"
status: draft
updated: 2026-12-08
---

# Квиз: lazydocker

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что такое lazydocker?

- A) Линтер
- B) Терминальный интерфейс над Docker
- C) Замена Docker Engine
- D) Registry

<details><summary>Ответ</summary>

**B.** Работает с тем же демоном.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какая панель по клавише `4`?

- A) Сети
- B) Сервисы
- C) Образы
- D) Тома

<details><summary>Ответ</summary>

**C.** Порядок: проект, сервисы, контейнеры, образы.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Клавиша `m` у контейнера:

- A) Память
- B) Перемещение
- C) Меню удаления
- D) Логи

<details><summary>Ответ</summary>

**D.** Просмотр логов.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как отфильтровать список?

- A) `/`
- B) `?`
- C) `f`
- D) `Tab`

<details><summary>Ответ</summary>

**A.** Как в поиске.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Где свои команды?

- A) В переменной `PATH`
- B) `customCommands` в `config.yml`
- C) В `compose.yaml`
- D) В `Dockerfile`

<details><summary>Ответ</summary>

**B.** Вызываются клавишей `c`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `docker compose down` без `-v`:

- A) Удаляет образы
- B) Только останавливает
- C) Оставляет тома
- D) Удаляет тома

<details><summary>Ответ</summary>

**C.** Данные сохраняются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Остановленный контейнер после `stop`:

- A) Удалён
- B) Продолжает работать
- C) Стал образом
- D) Существует, виден с `-a`

<details><summary>Ответ</summary>

**D.** Удаление — отдельное действие.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Чем опасен prune из интерфейса?

- A) Касается всех неиспользуемых объектов
- B) Удаляет Docker
- C) Ничем
- D) Только текущий проект

<details><summary>Ответ</summary>

**A.** Он не ограничен проектом.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что удаляет `volume prune` без `-a`?

- A) Тома работающих контейнеров
- B) Только анонимные неиспользуемые тома
- C) Все тома
- D) Только именованные

<details><summary>Ответ</summary>

**B.** Именованные требуют `-a`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Запуск lazydocker в контейнере требует:

- A) Ничего
- B) Отдельный демон
- C) Сокет Docker
- D) Режим `host` сети только

<details><summary>Ответ</summary>

**C.** Это даёт широкие права.
→ [Экспертная теория](expert.ru.md)

</details>
