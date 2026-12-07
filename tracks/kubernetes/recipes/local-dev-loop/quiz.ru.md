---
title: "Квиз: Быстрый цикл разработки"
lang: ru
track: kubernetes
kind: recipe
doc: quiz
slug: local-dev-loop
part: 2
tags: [kind,local-development,image-pull-policy,port-forward,skaffold,tilt]
versions: "Kubernetes 1.37, kind"
status: draft
updated: 2026-12-07
---

# Квиз: Быстрый цикл разработки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `kind load docker-image`?

- A) Собирает образ
- B) Копирует образ на узлы кластера kind
- C) Публикует образ в Docker Hub
- D) Запускает под

<details><summary>Ответ</summary>

**B.** Реестр не нужен.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Почему после пересборки с тем же тегом поды старые?

- A) Service не обновился
- B) Нужен новый Service
- C) Шаблон Deployment не изменился
- D) Docker кэширует ответ

<details><summary>Ответ</summary>

**C.** `apply` сообщает `unchanged`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как заставить поды взять новый образ с тем же тегом?

- A) `kubectl refresh`
- B) `docker restart`
- C) Удалить Service
- D) `kubectl rollout restart`

<details><summary>Ответ</summary>

**D.** Новые поды берут загруженный образ.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какая политика нужна локальному образу?

- A) `IfNotPresent`
- B) `Always`
- C) Любая
- D) `Latest`

<details><summary>Ответ</summary>

**A.** `Always` ведёт в реестр.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что меняется после `kubectl cp` кода?

- A) Образ обновляется
- B) Только файл: процесс работает со старым кодом
- C) Ответ сразу новый
- D) Под перезапускается

<details><summary>Ответ</summary>

**B.** Нужна перезагрузка кода.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что даст тег `latest` для локального образа?

- A) Автообновление
- B) Ничего особенного
- C) Попытку скачать из реестра
- D) Быстрее старт

<details><summary>Ответ</summary>

**C.** Политика по умолчанию `Always`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Куда идёт `port-forward svc/web`?

- A) Во все поды по очереди
- B) В API-сервер
- C) В узел
- D) В один под сервиса

<details><summary>Ответ</summary>

**D.** Балансировки нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что вызывает создание новых подов в Deployment?

- A) Изменение шаблона подов
- B) Изменение содержимого образа
- C) Новый `kind load`
- D) Перезапуск Docker

<details><summary>Ответ</summary>

**A.** Сравнивается спецификация.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Зачем фиксировать `--context` в скрипте цикла?

- A) Для port-forward
- B) Чтобы не задеть другой кластер
- C) Это ускоряет сборку
- D) Требует kind

<details><summary>Ответ</summary>

**B.** Текущий контекст — общее состояние.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что не покажет разработка вне кластера?

- A) Логику функций
- B) Результаты тестов
- C) Probes, ресурсы и сетевые правила кластера
- D) Синтаксические ошибки

<details><summary>Ответ</summary>

**C.** Это особенности Kubernetes.
→ [Экспертная теория](expert.ru.md)

</details>
