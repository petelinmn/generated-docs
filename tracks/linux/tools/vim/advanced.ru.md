---
title: "Vim: продвинутая теория"
lang: ru
track: linux
kind: library
doc: advanced
slug: vim
part: 1
tags: [vim, editor, modal-editing]
versions: "Vim 9 (Ubuntu 26.04)"
status: draft
updated: 2026-12-07
---

# Vim: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Текстовые объекты

`i` — «внутри», `a` — «вместе с границами»: `ci"` заменить содержимое кавычек, `di(` удалить содержимое скобок, `dap` — абзац.

```console
$ echo 'url = "http://old.example" (timeout, 30)' > c.py
$ vi-run c.py 'normal! ggf"ci"http://new.example' 'normal! 0f(di('
$ cat c.py
url = "http://new.example" ()
```

## Замена и команды по строкам

`:%s/шаблон/замена/флаги` — по всему файлу; флаг `g` — все вхождения в строке, `c` — с подтверждением. `:g/шаблон/команда` выполняет команду на подходящих строках.

```console
$ printf '%s\n' 'port=80' 'host=localhost' '# port=81' 'port=82' > app.conf
$ vi-run app.conf '%s/^port=/PORT=/'
$ vi-run app.conf 'g/^#/d'
$ cat app.conf
PORT=80
host=localhost
PORT=82
```

Сортировка и пропуск диапазона через внешнюю программу:

```console
$ printf '%s\n' c a b a > list.txt
$ vi-run list.txt 'sort u'
$ cat list.txt
a
b
c
$ vi-run list.txt '%!tac'
$ cat list.txt
c
b
a
```

## Повтор и макросы

`.` повторяет последнее изменение:

```console
$ printf '%s\n' 'x = 1' 'y = 2' 'z = 3' > v.py
$ vi-run v.py 'normal! ggA;' 'normal! j.j.'
$ cat v.py
x = 1;
y = 2;
z = 3;
```

Макрос: `qq` начать запись в регистр `q`, `q` закончить, `3@q` выполнить трижды. Регистр можно заполнить и напрямую:

```console
$ printf '%s\n' apple banana cherry > fruit.txt
$ vi-run fruit.txt 'let @q = "I- \<Esc>A,\<Esc>j"' 'normal! gg3@q'
$ cat fruit.txt
- apple,
- banana,
- cherry,
```

## Настройка

```console
$ printf '%s\n' 'set number' 'set expandtab shiftwidth=4 tabstop=4' 'set ignorecase smartcase' 'syntax on' > ~/.vimrc
$ vim -es -u ~/.vimrc -c 'redir! > /lab/opts | set number? shiftwidth? ignorecase? | redir END | q' < /dev/null > /dev/null 2>&1
$ tr -s ' \n' '  ' < opts; echo
 number shiftwidth=4 ignorecase 
```

На сервере без настроек помогают `:set number`, `:set paste` (вставка без автоотступов), `:syntax on`.

## Частые ошибки

- **Печатать в normal-режиме:** клавиши выполняются как команды. `Esc`, затем `u`.
- **`E45: 'readonly' option is set`:** файл только для чтения; `:w !sudo tee %` или открывайте через `sudoedit`.
- **Нажали `Ctrl+s` и терминал «завис»:** это XOFF, разморозить — `Ctrl+q`.
- **Предупреждение о swap-файле:** файл открыт ещё где-то или Vim упал.

> ⚠️ Проверить: интерактивные сообщения и поведение терминала взяты из документации и здесь не воспроизводились.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [05 · Обработка текста](../../modules/05-text-processing/overview.ru.md)
- [01 · Установка и окружение](../../modules/01-setup/overview.ru.md)

## Источники

- [Vim: motion](https://vimhelp.org/motion.txt.html)
- [Vim: change (substitute, operators)](https://vimhelp.org/change.txt.html)
- [Vim: recording and macros](https://vimhelp.org/repeat.txt.html)
- [Vim: Ex mode and -es](https://vimhelp.org/starting.txt.html)
- [Vim user manual](https://vimhelp.org/usr_toc.txt.html)
