---
title: "Квиз: Образы и реестры"
lang: ru
track: docker
kind: module
doc: quiz
slug: 02-images-and-registries
part: 1
tags: [docker,images,layers,tags,digest,registry,docker-pull,docker-push]
versions: "Docker Engine 29.6 (containerd image store), Docker Registry 2"
status: draft
updated: 2026-12-03
---

# Квиз: Образы и реестры

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `docker tag alpine:3.20 learn/alpine:custom`?

- A) Удаляет `alpine:3.20`
- B) Добавляет второе имя тому же образу
- C) Копирует образ
- D) Скачивает новый образ

<details><summary>Ответ</summary>

**B.** Данные не копируются, идентификатор тот же.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой тег подставляется, если тег не указан?

- A) `stable`
- B) Ошибка
- C) `latest`
- D) Самый новый

<details><summary>Ответ</summary>

**C.** `latest` — обычный тег по умолчанию.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Сколько слоёв у `alpine:3.20` по `docker image inspect`?

- A) 0
- B) 5
- C) 8
- D) 1

<details><summary>Ответ</summary>

**D.** В нашем запуске `layers=1`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как отправить образ в реестр на `localhost:15000`?

- A) Переименовать с `localhost:15000/…` и сделать `push`
- B) `docker push alpine:3.20`
- C) Скопировать tar в папку реестра
- D) `docker run --push`

<details><summary>Ответ</summary>

**A.** Адрес реестра входит в имя образа.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что покажет `docker diff` после записи файла в контейнере?

- A) Ничего
- B) `A /путь` — добавленный файл
- C) Размер образа
- D) Список слоёв

<details><summary>Ответ</summary>

**B.** `A` — added, `C` — changed, `D` — deleted.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Зачем нужен дайджест?

- A) Лимит скачивания
- B) Пароль реестра
- C) Неизменная ссылка на конкретное содержимое
- D) Короткое имя образа

<details><summary>Ответ</summary>

**C.** Тег может быть перенаправлен, дайджест — нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чем `docker save` отличается от `docker export`?

- A) Они одинаковы
- B) `export` сохраняет теги
- C) `save` работает только с контейнерами
- D) `save` хранит образ целиком со слоями; `export` — плоскую ФС контейнера

<details><summary>Ответ</summary>

**D.** `export` теряет историю и конфигурацию.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает `docker rmi` для образа с двумя тегами по одному из них?

- A) Снимает только этот тег
- B) Удаляет образ целиком
- C) Ошибка
- D) Удаляет контейнеры

<details><summary>Ответ</summary>

**A.** Образ удаляется, когда не остаётся тегов и контейнеров.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Почему нельзя запушить `alpine:3.20` в свой реестр без `docker tag`?

- A) Реестры принимают только `latest`
- B) В имени нет адреса вашего реестра, это Docker Hub
- C) Образ слишком мал
- D) Нужен флаг `--force`

<details><summary>Ответ</summary>

**B.** Без адреса Docker адресует `docker.io/library/alpine`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Что произойдёт, если записать секрет в слой и удалить его следующей командой?

- A) Образ не соберётся
- B) Секрет зашифруется
- C) Он останется в предыдущем слое и читается
- D) Он исчезнет из образа

<details><summary>Ответ</summary>

**C.** Слои неизменяемы; удаление добавляет whiteout поверх.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что такое whiteout в слое?

- A) Пустой слой
- B) Сжатый слой
- C) Зашифрованный файл
- D) Маркер удаления файла из нижних слоёв

<details><summary>Ответ</summary>

**D.** Union-файловая система скрывает файлы по такой метке.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Как Docker выбирает образ из многоархитектурного тега?

- A) Берёт манифест из индекса под платформу хоста
- B) Всегда `amd64`
- C) Случайный
- D) Скачивает все

<details><summary>Ответ</summary>

**A.** Тег указывает на индекс манифестов по платформам.
→ [Экспертная теория](expert.ru.md)

</details>
