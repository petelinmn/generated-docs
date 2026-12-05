---
title: "Квиз: Контейнеризация Python-приложения"
lang: ru
track: docker
kind: recipe
doc: quiz
slug: containerize-python-app
part: 2
tags: [docker,dockerfile,python,flask,gunicorn,non-root,healthcheck,layer-cache]
versions: "Docker 29.6, python:3.12-slim, Flask 3, gunicorn 23"
status: draft
updated: 2026-12-05
---

# Квиз: Контейнеризация Python-приложения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Почему `COPY requirements.txt` ставят перед `COPY app.py`?

- A) Без разницы
- B) Чтобы кэшировать слой зависимостей
- C) Так требует pip
- D) Для скорости запуска

<details><summary>Ответ</summary>

**B.** Слой пересобирается, только если изменился файл.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой `uid` у процесса в контейнере по умолчанию?

- A) 10001
- B) 65534
- C) 0 (root)
- D) 1000

<details><summary>Ответ</summary>

**C.** Пока не указан `USER`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что показывает `docker inspect --format '{{.State.Health.Status}}'`?

- A) Размер образа
- B) Порт
- C) Версию Docker
- D) Состояние `healthcheck`

<details><summary>Ответ</summary>

**D.** `starting`, `healthy` или `unhealthy`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что исключает `.dockerignore`?

- A) Файлы из контекста сборки
- B) Слои из образа
- C) Тома
- D) Порты

<details><summary>Ответ</summary>

**A.** Меньше контекст и без секретов.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Почему `CMD ["gunicorn", ...]` лучше `CMD gunicorn ...`?

- A) Работает только оно
- B) Процесс получает сигналы напрямую
- C) Так быстрее
- D) Так короче

<details><summary>Ответ</summary>

**B.** Shell-форма запускает `/bin/sh -c`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что произойдёт при `USER app` перед `pip install`?

- A) Образ уменьшится
- B) Кэш сбросится
- C) Установка в системные каталоги упадёт
- D) Всё сработает

<details><summary>Ответ</summary>

**C.** Нужны права записи.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что даёт `--start-period` в `HEALTHCHECK`?

- A) Интервал проверок
- B) Таймаут команды
- C) Число воркеров
- D) Время на запуск, в течение которого сбои не считаются

<details><summary>Ответ</summary>

**D.** Иначе приложение «нездорово» при старте.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что сделает Docker с `unhealthy` контейнером без оркестратора?

- A) Ничего, статус информационный
- B) Перезапустит
- C) Удалит
- D) Остановит всё

<details><summary>Ответ</summary>

**A.** Решение о перезапуске принимает оркестратор.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Когда слой `COPY` считается кэшированным?

- A) Если не изменилось время
- B) Если не изменились инструкция и содержимое файлов
- C) Если не изменилось имя файла
- D) Всегда

<details><summary>Ответ</summary>

**B.** Сравнивается содержимое.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему `latest` вредит воспроизводимости?

- A) Он запрещён
- B) Он больше
- C) Тег может указывать на разные образы в разное время
- D) Он медленнее

<details><summary>Ответ</summary>

**C.** Закрепляйте версию или digest.
→ [Экспертная теория](expert.ru.md)

</details>
