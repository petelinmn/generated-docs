---
title: "Квиз: stern"
lang: ru
track: kubernetes
kind: library
doc: quiz
slug: stern
part: 2
tags: [stern,logs,kubernetes,observability]
versions: "stern 1.35.0, Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Квиз: stern

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что принимает `stern` первым аргументом?

- A) Путь к kubeconfig
- B) Регулярное выражение для имени пода
- C) Точное имя Deployment
- D) Имя узла

<details><summary>Ответ</summary>

**B.** Совпадут все поды, имя которых подходит под выражение.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как прочитать логи подов по метке `app=api`?

- A) `stern label api`
- B) `stern -c app=api`
- C) `stern -l app=api`
- D) `stern --app api`

<details><summary>Ответ</summary>

**C.** `-c` относится к контейнерам.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что делает `--no-follow`?

- A) Отключает цвета
- B) Скрывает префиксы
- C) Читает только новые строки
- D) Печатает и завершается

<details><summary>Ответ</summary>

**D.** Без него stern ждёт новые строки.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Куда stern пишет строки `+`/`-` о подключении?

- A) В stderr
- B) В stdout
- C) В файл лога
- D) Никуда

<details><summary>Ответ</summary>

**A.** Поэтому `2>/dev/null` оставляет только логи.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что фильтрует `-i`?

- A) Пространства имён
- B) Строки лога по регулярному выражению
- C) Контейнеры
- D) Поды

<details><summary>Ответ</summary>

**B.** Для контейнеров — `-c` и `-E`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как получить сообщение без префиксов?

- A) `--no-color`
- B) `-q`
- C) `--only-log-lines` или `-o raw`
- D) `--quiet`

<details><summary>Ответ</summary>

**C.** Флагов `--quiet` и `-q` у stern нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой код возврата у `stern x --no-follow`, если подходящих подов нет?

- A) `1`
- B) `2`
- C) `124`
- D) `0`

<details><summary>Ответ</summary>

**D.** Пустой результат не считается ошибкой.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что произойдёт с `stern api`, если в пространстве имён есть `my-api-2`?

- A) Он тоже совпадёт: выражение — подстрока
- B) Не совпадёт
- C) Будет ошибка
- D) Совпадёт только первый под

<details><summary>Ответ</summary>

**A.** Ограничивайте выражение: `^api-`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Как stern подхватывает новые поды?

- A) Не подхватывает
- B) Через watch на поды
- C) Опрашивает раз в минуту
- D) Через webhook

<details><summary>Ответ</summary>

**B.** Для каждого контейнера отдельный запрос логов.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему порядок строк разных подов не гарантирован?

- A) Логи записываются с задержкой
- B) Ограничение терминала
- C) Потоки читаются параллельно и независимо
- D) Так задано в настройках по умолчанию

<details><summary>Ответ</summary>

**C.** Для порядка — метки времени и сортировка.
→ [Экспертная теория](expert.ru.md)

</details>
