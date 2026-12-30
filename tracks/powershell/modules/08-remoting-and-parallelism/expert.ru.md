---
title: "Удалённое управление и параллельность: экспертная теория"
lang: ru
track: powershell
kind: module
doc: expert
slug: 08-remoting-and-parallelism
part: 3
tags: [powershell, remoting, parallel, jobs, ssh]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Удалённое управление и параллельность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Сериализация

Результаты с удалённой машины и из `Start-Job` проходят CLIXML: тип получает приставку `Deserialized.`, методы исчезают.

## Second hop

Удалённый сеанс по умолчанию не может передать учётные данные дальше, на третью машину.

## Подвохи

- Объект по `$using:` в `-Parallel` — та же ссылка, а не копия: изменения конкурентны.
- Модули в новых runspace загружаются заново.
- `-Parallel` дороже обычного цикла на мелких задачах.
- WinRM по умолчанию только в Windows.

## Компромиссы

Скорость против нагрузки на цели и сложности отладки.

## Code review

Плохо:

```powershell
$result = @()
1..100 | ForEach-Object -Parallel { $result += $_ }
```

Замечания: `$result` внутри блока другой: массив снаружи останется пустым.

Лучше: `$result = 1..100 | ForEach-Object -Parallel { $_ }`.

## Чек-лист code review

- Нужна ли параллельность?
- Есть ли `$using:`?
- Потокобезопасно ли общее?
- Ограничены ли нагрузка и время?

## Вопросы с собеседований

**1. `-ThrottleLimit` по умолчанию?**

<details><summary>Ответ</summary>

5.

</details>

**2. Зачем `$using:`?**

<details><summary>Ответ</summary>

Передать внешнюю переменную.

</details>

**3. `Start-Job` против `Start-ThreadJob`?**

<details><summary>Ответ</summary>

Процесс против потока.

</details>

**4. Что с методами удалённого объекта?**

<details><summary>Ответ</summary>

Нет.

</details>

**5. Транспорты remoting?**

<details><summary>Ответ</summary>

WSMan и SSH.

</details>

**6. Что такое second hop?**

<details><summary>Ответ</summary>

Передача учётных данных дальше.

</details>

**7. Как получить результат задания?**

<details><summary>Ответ</summary>

`Receive-Job`.

</details>

**8. Безопасна ли хеш-таблица для записи из потоков?**

<details><summary>Ответ</summary>

Нет.

</details>

**9. Когда параллельность вредит?**

<details><summary>Ответ</summary>

Мелкие задачи.

</details>

**10. Что такое PSSession?**

<details><summary>Ответ</summary>

Постоянный сеанс.

</details>

## Шпаргалка

- `-Parallel` + `$using:` + `-ThrottleLimit`.

## Связанные материалы

- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [about_Remote_Output](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_remote_output)
- [about_Scopes: using](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_remote_variables)
