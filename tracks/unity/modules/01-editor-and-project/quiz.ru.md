---
title: "Квиз: редактор и проект"
lang: ru
track: unity
kind: module
doc: quiz
slug: 01-editor-and-project
part: 1
tags: [unity, editor, project-structure, meta-files, git]
status: draft
updated: 2026-12-16
---

# Квиз: редактор и проект

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 На чём держатся ссылки между ассетами?

- A) На GUID из `.meta`
- B) На пути
- C) На имени файла
- D) На порядке импорта

<details><summary>Ответ</summary>

**A.** Путь может меняться.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что не коммитят?

- A) `ProjectSettings/`
- B) `Library/`
- C) `Assets/`
- D) `Packages/`

<details><summary>Ответ</summary>

**B.** Это кэш.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что показала модель при перемещении без `.meta`?

- A) Файл удалён
- B) Ошибка компиляции
- C) Ссылка сломана
- D) Ничего не изменилось

<details><summary>Ответ</summary>

**C.** Новый GUID.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что будет с правками объектов в Play?

- A) Сохранятся
- B) Уйдут в префаб
- C) Запишутся в Git
- D) Пропадут

<details><summary>Ответ</summary>

**D.** Режим проверки.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Зачем Git LFS?

- A) Для крупных бинарных файлов
- B) Для `.cs`
- C) Для `.meta`
- D) Вместо `.gitignore`

<details><summary>Ответ</summary>

**A.** История не раздувается.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что даёт Force Text?

- A) Шифрование
- B) Читаемые сцены и слияние
- C) Быстрее сборку
- D) Меньше памяти

<details><summary>Ответ</summary>

**B.** YAML.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что в `manifest.json`?

- A) Настройки качества
- B) GUID ассетов
- C) Зависимости-пакеты
- D) Список сцен

<details><summary>Ответ</summary>

**C.** Пакеты.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что в `Library/`?

- A) Исходники
- B) Сборки для игроков
- C) Лицензии
- D) Результат импорта

<details><summary>Ответ</summary>

**D.** Пересоздаётся.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что изменилось по умолчанию в новых проектах 6.7?

- A) Вход в Play без перезагрузки домена
- B) Убраны `.meta`
- C) Сцены стали бинарными
- D) Отменён C#

<details><summary>Ответ</summary>

**A.** Fast Enter Play Mode.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Зачем `.asmdef`?

- A) Заменить пакеты
- B) Меньше перекомпиляции и явные зависимости
- C) Шифровать код
- D) Хранить сцены

<details><summary>Ответ</summary>

**B.** Сборки.
→ [Экспертная](expert.ru.md)

</details>
