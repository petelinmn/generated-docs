---
title: "07 · Запись отчёта"
lang: ru
track: golang
kind: code-review
doc: task
slug: 07-report-writer
part: 2
tags: [code-review]
versions: "Go 1.27"
status: draft
updated: 2026-12-16
---


# 07 · Запись отчёта 🟡

🌐 **Русский** · [English](07-report-writer.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Отчёт пишется в поток, который даёт вызывающий. Требования:

- `Write` пишет строки CSV; значения могут содержать запятые и кавычки.
- Поток закрывается функцией.
- **Любая** ошибка записи или закрытия доходит до вызывающего: по `nil` он удаляет исходные данные.

## Код

`reportwriter.go`:

```go
package reportwriter

import (
	"bufio"
	"io"
	"strings"
)

func Write(out io.WriteCloser, rows [][]string) (err error) {
	defer out.Close()

	w := bufio.NewWriter(out)
	defer w.Flush()

	for _, row := range rows {
		_, err := w.WriteString(strings.Join(row, ",") + "\n")
		if err != nil {
			break
		}
	}
	return err
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 10 · блокер · ошибка `Close` теряется**

Часть систем сообщает о неудачной записи только при закрытии. Вызывающий получает `nil` и удаляет исходные данные. Присвой ошибку именованному результату в `defer`, например через `errors.Join`.

**Комментарий к PR:** «Блокер: ошибка закрытия должна возвращаться»

</details>

<details><summary>Проблема 2</summary>

**Строка 13 · блокер · ошибка `Flush` теряется**

`bufio` накапливает данные, и настоящая запись происходит в `Flush` — после `return`. Её ошибка отброшена. Вызывай `Flush` явно до возврата и проверяй результат.

**Комментарий к PR:** «Блокер: данные не записаны, а вернулся `nil`»

</details>

<details><summary>Проблема 3</summary>

**Строка 16 · важно · `err` затенён внутри цикла**

`:=` создаёт новую переменную в блоке цикла. После `break` возвращается внешний `err`, равный `nil`. Присваивай через `=` или сразу `return err`.

**Комментарий к PR:** «Затенение: ошибка из цикла не возвращается»

</details>

<details><summary>Проблема 4</summary>

**Строка 16 · важно · CSV собирается вручную**

Запятая, кавычка или перевод строки в значении ломают колонки. Используй `encoding/csv`.

**Комментарий к PR:** «Нужен `encoding/csv`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 9.** Именованный результат здесь не лишний: только через него отложенная функция может изменить возвращаемую ошибку.

</details>

<details><summary>Замечания вне счёта</summary>

То, что функция закрывает чужой поток, стоит записать в комментарии: обычно закрывает тот, кто открыл.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/reportwriter/reportwriter.go](code/fixed/reportwriter/reportwriter.go), [code/tests/reportwriter/reportwriter_test.go](code/tests/reportwriter/reportwriter_test.go).

```bash
cd tracks/golang/code-review/code
go test ./tests/reportwriter
```

</details>

<details><summary>Связанные материалы</summary>

- [11 · Ввод-вывод и кодирование](../modules/11-io-and-encoding/overview.ru.md)
- [05 · Ошибки](../modules/05-errors/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [bufio.Writer.Flush](https://pkg.go.dev/bufio#Writer.Flush)
- [csv.Writer.Error](https://pkg.go.dev/encoding/csv#Writer.Error)
- [errors.Join](https://pkg.go.dev/errors#Join)

</details>
