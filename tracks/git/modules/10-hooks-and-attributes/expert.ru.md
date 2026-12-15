---
title: "Хуки и атрибуты: экспертная теория"
lang: ru
track: git
kind: module
doc: expert
slug: 10-hooks-and-attributes
part: 2
tags: [git, hooks, pre-commit, gitattributes, line-endings, crlf, filters]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Хуки и атрибуты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Git ищет исполняемый файл `<hooksPath>/<имя-события>`, запускает его в корне рабочего дерева (для серверных хуков — в каталоге репозитория), передаёт аргументы и окружение (`GIT_DIR`, `GIT_INDEX_FILE` и др.). Для хуков, умеющих отменять, ненулевой код прерывает операцию.

Атрибуты читаются из `.gitattributes` (в любом каталоге, действуют на его поддерево), `.git/info/attributes` (локально, **приоритетнее**) и глобального файла из `core.attributesFile`. Для одного атрибута побеждает более специфичное правило; при равенстве — последнее в файле.

Нормализация концов строк происходит при **добавлении в индекс** и при **checkout**: `text` → в индекс только `LF`; при checkout `eol` или `core.eol` и `core.autocrlf` задают конец строки рабочей копии.

## Справочник

### Клиентские хуки

| Хук | Когда | Может отменить |
|---|---|---|
| `pre-commit` | до сообщения | да |
| `prepare-commit-msg` | до редактора | да |
| `commit-msg` | после ввода сообщения | да |
| `post-commit` | после коммита | нет |
| `pre-rebase` | перед rebase | да |
| `post-checkout`, `post-merge`, `post-rewrite` | после операции | нет |
| `pre-push` | перед отправкой | да |
| `pre-merge-commit` | перед коммитом слияния | да |
| `pre-auto-gc` | перед автоматическим `gc` | да |

### Серверные хуки

| Хук | Когда |
|---|---|
| `pre-receive` | один раз перед приёмом всех ссылок; нулевой код нужен для приёма |
| `update` | по разу на каждую ссылку |
| `post-receive` | после приёма (уведомления, развёртывание) |
| `push-to-checkout` | при отправке в текущую ветку не-bare репозитория |

### Основные атрибуты

| Атрибут | Значение |
|---|---|
| `text`, `text=auto`, `-text` | считать текстом; определить; не трогать |
| `eol=lf`, `eol=crlf` | конец строки в рабочем каталоге |
| `binary` | то же, что `-diff -merge -text` |
| `diff=<драйвер>`, `-diff` | как сравнивать; не сравнивать построчно |
| `merge=<драйвер>`, `-merge` | как сливать; не сливать автоматически |
| `filter=<имя>` | фильтры `clean`/`smudge` |
| `export-ignore`, `export-subst` | поведение `git archive` |
| `linguist-*` | подсказки для хостинга (GitHub), не для самого Git |

### Настройки

| Параметр | Значение |
|---|---|
| `core.hooksPath` | каталог хуков |
| `core.autocrlf` | `true`/`input`/`false`: преобразование на клиенте |
| `core.eol`, `core.safecrlf` | конец строки по умолчанию; защита |
| `core.attributesFile` | глобальные атрибуты |
| `diff.<имя>.textconv`/`command`, `merge.<имя>.driver` | драйверы |
| `filter.<имя>.clean`/`smudge`/`required` | фильтры |

## Подвохи

### Хук не клонируется

```console
$ git config core.hooksPath .githooks      # a folder inside the repository
$ git commit -qam "fix: shared"
shared pre-commit ran
$ ls c2/.git/hooks | head -3               # a fresh clone: only the samples
applypatch-msg.sample
commit-msg.sample
fsmonitor-watchman.sample
```

Свежий клон содержит только образцы: правила команды не применяются, пока не выполнен `core.hooksPath` или установка хуков.

### --no-verify

```console
$ cat .git/hooks/pre-commit
#!/bin/sh
if git diff --cached --name-only | grep -q '\.env$'; then
  echo "pre-commit: refusing to commit a .env file" >&2
  exit 1
fi
$ git add .env
$ git commit -m "add env"; echo "exit $?"
pre-commit: refusing to commit a .env file
exit 1
$ git commit --no-verify -m "add env anyway"; echo "exit $?"
[main 1d56791] add env anyway
 1 file changed, 1 insertion(+)
 create mode 100644 .env
exit 0
```

Любой клиентский хук обходится. Обязательные правила — на сервере (`pre-receive`, защита ветки, CI).

### merge=ours нужен драйвер

```console
$ git config merge.ours.driver true           # "true" = keep our side, exit 0
$ echo 'config.ini merge=ours' >> .gitattributes
$ git merge b -m merge                        # both sides changed config.ini
Auto-merging config.ini
Merge made by the 'ort' strategy.
$ cat config.ini
M
```

Атрибут `merge=ours` без настройки `merge.ours.driver` ничего не делает; драйвер `true` оставляет нашу версию, но только при **конфликтующих** изменениях обеих сторон. Стратегия `-s ours` — другое: она отбрасывает всё чужое.

### filter: что в репозитории и что на диске

```console
$ git config filter.upper.clean "tr a-z A-Z"
$ git config filter.upper.smudge cat
$ echo '*.shout filter=upper' >> .gitattributes
$ echo hello > a.shout && git add a.shout
$ git show :a.shout                           # what is stored
HELLO
$ cat a.shout                                 # what is on disk
hello
```

`clean` выполняется при добавлении в индекс, `smudge` — при checkout. Фильтр должен быть детерминированным и идемпотентным; `filter.<имя>.required=true` делает его отсутствие ошибкой.

### -diff не равно binary

```console
$ echo '*.lock -diff' >> .gitattributes
$ git diff deps.lock
diff --git a/deps.lock b/deps.lock
index 1f25f40..0d5b62c 100644
Binary files a/deps.lock and b/deps.lock differ
```

`-diff` отключает построчное сравнение, но файл остаётся текстом для слияния; `binary` отключает и слияние, и нормализацию.

### autocrlf против .gitattributes

`core.autocrlf` — личная настройка машины; `text`/`eol` в `.gitattributes` общие и имеют приоритет. Для команды полагайтесь на файл в репозитории.

### Смена правил не меняет коммиты

После добавления `* text=auto` старые файлы с `CRLF` остаются как есть, пока их не пересохранят или не выполнят `git add --renormalize .`.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| Хуки в `.git/hooks` | просто | не общие |
| `core.hooksPath` + папка в репозитории | общие и версионируются | нужен шаг подключения |
| Менеджер хуков (pre-commit и др.) | экосистема готовых проверок | зависимость от инструмента |
| Серверные хуки / CI | обязательность | позднее обнаружение |
| `core.autocrlf` | автомат на клиенте | не общий, неочевидный |
| `.gitattributes` | общий и явный | нужен единожды отрегулировать |

## Вопросы с собеседований

**1. Где хранятся хуки и передаются ли они при clone?**

<details><summary>Ответ</summary>

В `.git/hooks`; нет, не передаются. Команда кладёт их в репозиторий и подключает `core.hooksPath`.

</details>

**2. Как пропустить `pre-commit`?**

<details><summary>Ответ</summary>

`git commit --no-verify` (`-n`). Поэтому обязательный контроль делают на сервере.

</details>

**3. Какой код возврата отменяет операцию?**

<details><summary>Ответ</summary>

Любой ненулевой у хуков, которые могут отменять (`pre-commit`, `commit-msg`, `pre-push`…). У `post-*` код игнорируется.

</details>

**4. Чем клиентские хуки отличаются от серверных?**

<details><summary>Ответ</summary>

Клиентские запускаются на машине разработчика и необязательны; серверные (`pre-receive`, `update`, `post-receive`) работают при приёме push на сервере и обеспечивают политику.

</details>

**5. Что делает `* text=auto`?**

<details><summary>Ответ</summary>

Git сам определяет текстовые файлы и хранит их в репозитории с `LF`, преобразуя при checkout по настройкам.

</details>

**6. Как проверить, какие атрибуты действуют для файла?**

<details><summary>Ответ</summary>

`git check-attr -a путь`; концы строк в индексе и дереве — `git ls-files --eol`.

</details>

**7. Как исключить каталог из `git archive`?**

<details><summary>Ответ</summary>

`tests/ export-ignore` в `.gitattributes`.

</details>

**8. Зачем `git add --renormalize .`?**

<details><summary>Ответ</summary>

Пересчитывает уже отслеживаемые файлы по новым правилам нормализации после изменения `.gitattributes`.

</details>

**9. Что делают фильтры `clean` и `smudge`?**

<details><summary>Ответ</summary>

`clean` преобразует содержимое при добавлении в индекс, `smudge` — при checkout. Так работают, например, LFS.

</details>

**10. Подвох: атрибут `merge=ours` не сработал. Почему?**

<details><summary>Ответ</summary>

Не настроен драйвер `merge.ours.driver`; без него атрибут бесполезен.

</details>

**11. Чем `-diff` отличается от `binary`?**

<details><summary>Ответ</summary>

`-diff` отключает построчный diff; `binary` равен `-diff -merge -text`, то есть ещё и запрещает автослияние и нормализацию.

</details>

**12. Где хранить хуки, чтобы они были у всех?**

<details><summary>Ответ</summary>

В папке репозитория (например `.githooks`) с `core.hooksPath` или в менеджере хуков с шагом установки.

</details>

## Шпаргалка

```bash
git config core.hooksPath .githooks
git commit --no-verify
printf '* text=auto\n*.sh text eol=lf\n' > .gitattributes
git add --renormalize .
git ls-files --eol
git check-attr -a путь
git archive HEAD -o app.zip        # с export-ignore
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Удалённые репозитории](../03-remotes/expert.ru.md)

## Источники

- [githooks](https://git-scm.com/docs/githooks)
- [gitattributes](https://git-scm.com/docs/gitattributes)
- [git-config: core.autocrlf, core.safecrlf](https://git-scm.com/docs/git-config)
- [git-archive](https://git-scm.com/docs/git-archive)
