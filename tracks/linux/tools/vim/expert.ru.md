---
title: "Vim: экспертная теория"
lang: ru
track: linux
kind: library
doc: expert
slug: vim
part: 1
tags: [vim, editor, modal-editing]
versions: "Vim 9 (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Vim: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник

| Группа | Команды |
|---|---|
| Операторы | `d`, `c`, `y`, `>`, `<`, `=`, `g~`, `gu`, `gU` |
| Объекты | `iw`, `aw`, `i"`, `i'`, `i(`, `i{`, `i[`, `it`, `ip`, `is` |
| Регистры | `"ayy` в регистр a, `"+y` в системный буфер, `"0p` последнее скопированное |
| Метки | `ma`, `'a`, `''` |
| Окна и буферы | `:sp`, `:vsp`, `Ctrl+w w`, `:e`, `:bn`, `:ls`, `:tabnew` |
| Диапазоны | `%`, `1,10`, `.`, `$`, `'<,'>` |
| Поиск | `*`, `#`, `:noh`, `\v` — «very magic» |
| Визуальный режим | `v`, `V`, `Ctrl+v` (блок) |
| Запуск | `vim +42 f`, `vim +/слово f`, `vim -R`, `vim -d a b`, `vimdiff` |
| Помощь | `:help тема`, `vimtutor` |

> ⚠️ Проверить: список — по документации Vim; проверены только команды из примеров. `"+y` требует сборки с поддержкой буфера обмена.

## Внутреннее устройство

Vim держит файл в **буфере** в памяти; окно — это вид на буфер, вкладка — набор окон. Пока файл открыт, изменения пишутся во временный **swap-файл** для восстановления после сбоя (`vim -r файл`). Имя swap-файла сообщает `:swapname`:

```console
$ echo base > s.txt
$ vim -Nu NONE -es -c 'redir! > name.txt | swapname | redir END | q!' s.txt < /dev/null
$ grep . name.txt
/lab/.s.txt.swp
```

Отмена — дерево, а не линейный стек: ветки правок не теряются (`:undotree()`, `g-`, `g+`).

## Подвохи

**Режим только для чтения не защищает от `:wq!` и не мешает правке в буфере** — он лишь отклоняет обычную запись:

```console
$ echo data > ro.txt
$ vim -Nu NONE -es -R -c 'normal! ggdd' -c 'wq' ro.txt < /dev/null; echo "exit=$?"
exit=1
$ cat ro.txt
data
```

- **`:%s` без `g`** меняет только первое вхождение в строке.
- **Спецсимволы в шаблоне Vim** отличаются от PCRE: `+` и `()` нужно экранировать (или `\v`).
- **`crontab -e`, `visudo`, `git commit`** могут открыть Vim — зависит от `$EDITOR`.
- **`vi` на минимальных системах** — это `vim.tiny` или BusyBox без многих возможностей.

## Альтернативы

- **nano** — прост, подсказки на экране.
- **Neovim** — современная ветка с Lua и LSP.
- **sed/awk** — для неинтерактивных правок.
- **VS Code Remote-SSH** — полноценная IDE на сервере, когда можно.

## Вопросы с собеседований

<details><summary>1. Как выйти из Vim без сохранения?</summary>

`Esc`, затем `:q!`.

→ [основы](basics.ru.md#режимы-сохранение-и-выход)

</details>

<details><summary>2. Чем `i` отличается от `o`?</summary>

`i` вставляет перед курсором, `o` — новой строкой ниже.

→ [основы](basics.ru.md#режимы-сохранение-и-выход)

</details>

<details><summary>3. Как перейти в конец файла?</summary>

`G`.

→ [основы](basics.ru.md#движение)

</details>

<details><summary>4. Что делает `dd` и `yy`?</summary>

Удаляет и копирует строку.

→ [основы](basics.ru.md#удаление-копирование-вставка)

</details>

<details><summary>5. Что делает `ci"`?</summary>

Удаляет содержимое кавычек и включает вставку.

→ [продвинутая](advanced.ru.md#текстовые-объекты)

</details>

<details><summary>6. Как заменить во всём файле все вхождения?</summary>

`:%s/a/b/g`.

→ [продвинутая](advanced.ru.md#замена-и-команды-по-строкам)

</details>

<details><summary>7. Что делает `.`?</summary>

Повторяет последнее изменение.

→ [продвинутая](advanced.ru.md#повтор-и-макросы)

</details>

<details><summary>8. Как записать и выполнить макрос?</summary>

`qa` … `q`, затем `@a`.

→ [продвинутая](advanced.ru.md#повтор-и-макросы)

</details>

<details><summary>9. Зачем swap-файл?</summary>

Для восстановления после сбоя и предупреждения о втором открытии.

→ [эксперт](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>10. Чем шаблоны Vim отличаются от PCRE?</summary>

Часть метасимволов требует обратной косой черты.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>11. Как открыть файл на нужной строке?</summary>

`vim +42 file`.

→ [эксперт](expert.ru.md#справочник)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [05 · Обработка текста](../../modules/05-text-processing/overview.ru.md)
- [01 · Установка и окружение](../../modules/01-setup/overview.ru.md)

## Источники

- [Vim: motion](https://vimhelp.org/motion.txt.html)
- [Vim: change (substitute, operators)](https://vimhelp.org/change.txt.html)
- [Vim: recording and macros](https://vimhelp.org/repeat.txt.html)
- [Vim: Ex mode and -es](https://vimhelp.org/starting.txt.html)
- [Vim user manual](https://vimhelp.org/usr_toc.txt.html)
