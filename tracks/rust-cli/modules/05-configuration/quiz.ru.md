---
title: "Квиз: 05 · Конфигурация"
lang: ru
track: rust-cli
kind: module
doc: quiz
slug: 05-configuration
part: 2
tags: [rust, cli, configuration, toml, environment-variables, xdg]
versions: "Rust 1.101, serde 1, toml 1"
status: draft
updated: 2027-01-01
---

# Квиз: 05 · Конфигурация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 В файле `limit = 50`, в окружении 70, в команде `--limit 5`. Итог:

- A) 50
- B) 70
- C) 5
- D) 20

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Файла настроек нет. Правильное поведение:

- A) ошибка
- B) работа с умолчаниями
- C) создать пустой файл
- D) спросить пользователя

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Файл есть, но в нём синтаксическая ошибка:

- A) взять умолчания
- B) сообщить место ошибки и остановиться
- C) удалить файл
- D) прочитать до ошибки

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Зачем поле опции делают `Option<u32>`?

- A) экономия памяти
- B) отличить «не указано» от «указано»
- C) так требует clap
- D) ради `Debug`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Что делает `#[serde(default)]` на структуре?

<details>
<summary>Ответ</summary>


Недостающие поля берёт из `Default::default()` этой структуры. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Куда на Linux положить скачанные картинки, которые можно скачать снова?

- A) `~/.config`
- B) `~/.cache`
- C) `/etc`
- D) рядом с программой

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Опечатка `row-limt` прошла незамеченной. Что добавить?

- A) `#[serde(default)]`
- B) `#[serde(deny_unknown_fields)]`
- C) `unwrap`
- D) `rename_all`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 `catalog = "data/c.json"` в файле проекта. Относительно чего считать путь?

- A) текущей папки
- B) папки файла настроек
- C) домашней папки
- D) исполняемого файла

<details>
<summary>Ответ</summary>


**B.** Иначе результат зависит от места запуска. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Чем рискован файл настроек из чужого репозитория?

<details>
<summary>Ответ</summary>


Он действует без ведома пользователя; если настройка запускает команды, это выполнение чужого кода. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 `config set` стёр комментарии. Чем заменить `toml::to_string`?

- A) `serde_json`
- B) `toml_edit`
- C) `figment`
- D) ничем

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 В конец файла дописали `currency = "EUR"`, но программа его не видит. Почему?

<details>
<summary>Ответ</summary>


Строка попала в последнюю секцию, например `[report]`. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Почему не стоит вызывать `env::set_var` в тестах?

<details>
<summary>Ответ</summary>


Окружение общее для процесса, а тесты идут в нескольких потоках; в edition 2024 функция `unsafe`. → [Экспертная теория](expert.ru.md)


</details>
