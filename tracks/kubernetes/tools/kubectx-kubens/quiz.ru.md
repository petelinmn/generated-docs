---
title: "Квиз: kubectx и kubens"
lang: ru
track: kubernetes
kind: library
doc: quiz
slug: kubectx-kubens
part: 1
tags: [kubectx,kubens,kubeconfig,context,namespace]
versions: "kubectx 0.11.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Квиз: kubectx и kubens

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `kubectx` без аргументов (без fzf)?

- A) Печатает версию
- B) Выводит список контекстов
- C) Удаляет текущий
- D) Переключает на первый

<details><summary>Ответ</summary>

**B.** `-c` печатает только текущий.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как вернуться к предыдущему пространству имён?

- A) `kubens -u`
- B) `kubens --back`
- C) `kubens -`
- D) `kubens -c`

<details><summary>Ответ</summary>

**C.** `-u` ставит `default`, `-c` показывает текущее.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что меняет `kubens dev`?

- A) Контекст
- B) Кластер
- C) Только переменную shell
- D) Пространство имён в текущем контексте

<details><summary>Ответ</summary>

**D.** Изменение записывается в kubeconfig.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где хранится выбранный контекст?

- A) В файле kubeconfig
- B) В кластере
- C) В памяти терминала
- D) В переменной `PATH`

<details><summary>Ответ</summary>

**A.** Поэтому он общий для всех терминалов с этим файлом.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `kubectx new=old`?

- A) Переключает на `old`
- B) Переименовывает контекст
- C) Копирует кластер
- D) Создаёт алиас shell

<details><summary>Ответ</summary>

**B.** `new=.` переименует текущий.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что остаётся после `kubectx -d dev`?

- A) Только сам контекст
- B) Резервная копия контекста
- C) Записи кластера и пользователя
- D) Ничего

<details><summary>Ответ</summary>

**C.** Удаляется только запись контекста.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как выполнить команду в другом контексте, не переключаясь?

- A) `kubectx other get pods`
- B) `kubens other`
- C) Нельзя
- D) `kubectl --context other get pods`

<details><summary>Ответ</summary>

**D.** Флаг действует на один вызов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Когда нужен `kubens name --force`?

- A) Чтобы записать имя без проверки существования
- B) Чтобы создать пространство имён
- C) Чтобы удалить его
- D) Чтобы получить права администратора

<details><summary>Ответ</summary>

**A.** Пространство имён при этом не создаётся.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему переключение в одном окне опасно для другого?

- A) Это не опасно
- B) Оба читают один файл kubeconfig
- C) Они делят память процесса
- D) API-сервер хранит выбор пользователя

<details><summary>Ответ</summary>

**B.** Изолируйте через `KUBECONFIG`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что гарантирует имя контекста `dev`?

- A) Права только на чтение
- B) Отдельное пространство имён
- C) Ничего: это просто метка
- D) Что кластер тестовый

<details><summary>Ответ</summary>

**C.** Проверяйте кластер и пользователя контекста.
→ [Экспертная теория](expert.ru.md)

</details>
