---
title: "03 · Чтение конфигурации из файлов"
lang: ru
track: golang
kind: code-review
doc: task
slug: 03-config-files
part: 1
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 03 · Чтение конфигурации из файлов 🟢

🌐 **Русский** · [English](03-config-files.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Утилита читает файлы `key=value`. Требования:

- `Load` читает все файлы по порядку, более поздние переопределяют ранние.
- Отсутствие файла — не ошибка; любая другая ошибка возвращается.
- Значение может содержать `=`. Пустые строки и строки с `#` пропускаются; строка без `=` — ошибка.
- Файлов может быть очень много.

## Код

`configfiles.go`:

```go
package configfiles

import (
	"bufio"
	"io/fs"
	"strings"
)

func Load(fsys fs.FS, names []string) (map[string]string, error) {
	config := map[string]string{}
	for _, name := range names {
		file, err := fsys.Open(name)
		if err != nil {
			continue
		}
		defer file.Close()

		scanner := bufio.NewScanner(file)
		for scanner.Scan() {
			parts := strings.Split(scanner.Text(), "=")
			if len(parts) == 2 {
				config[parts[0]] = parts[1]
			}
		}
	}
	return config, nil
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 4 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 13 · важно · пропускается любая ошибка открытия**

`continue` глотает и «нет прав», и ошибку диска. Приложение запустится с неполной конфигурацией. Пропускай только `errors.Is(err, fs.ErrNotExist)`.

**Комментарий к PR:** «Только `ErrNotExist` можно пропускать»

</details>

<details><summary>Проблема 2</summary>

**Строка 16 · важно · `defer` внутри цикла**

Отложенные вызовы выполняются при выходе из **функции**, а не из итерации. Все файлы остаются открытыми, и на тысяче файлов кончаются дескрипторы. Вынеси тело цикла в функцию.

**Комментарий к PR:** «Файлы копятся открытыми — вынеси в функцию»

</details>

<details><summary>Проблема 3</summary>

**Строка 19 · важно · не проверяется `scanner.Err`**

`Scan` возвращает `false` и при конце файла, и при ошибке. Строка длиннее 64 КиБ молча обрывает чтение. После цикла верни `scanner.Err()`.

**Комментарий к PR:** «Проверь `scanner.Err()`»

</details>

<details><summary>Проблема 4</summary>

**Строки 20 и 21 · важно · значения с `=` пропадают молча**

`url=x?a=1` даёт три части, и строка игнорируется без сообщения; строки без `=` — тоже. Используй `strings.Cut` и возвращай ошибку с номером строки.

**Комментарий к PR:** «`strings.Cut` и ошибка на битой строке»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 10.** Пустой литерал карты создаёт настоящую карту, в неё можно писать. Это не то же самое, что `var config map[string]string`.

</details>

<details><summary>Замечания вне счёта</summary>

Приём `fs.FS` вместо путей — хорошо: функция тестируется без диска. Пробелы вокруг `=` не обрезаются — уточни формат.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/configfiles/configfiles.go](code/fixed/configfiles/configfiles.go), [code/tests/configfiles/configfiles_test.go](code/tests/configfiles/configfiles_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/configfiles
```

</details>

<details><summary>Связанные материалы</summary>

- [11 · Ввод-вывод и кодирование](../modules/11-io-and-encoding/overview.ru.md)
- [05 · Ошибки](../modules/05-errors/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Defer statements](https://go.dev/ref/spec#Defer_statements)
- [bufio.Scanner](https://pkg.go.dev/bufio#Scanner)
- [strings.Cut](https://pkg.go.dev/strings#Cut)

</details>
