---
title: "10 · Безопасность"
lang: ru
track: django
kind: module
doc: overview
slug: 10-security
part: 2
levels: [1, 2, 3, 4]
tags: [django, web-security, csrf, xss, content-security-policy, sql-injection]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Безопасность

🌐 **Русский** · [English](overview.en.md)

> Django по умолчанию закрывает XSS, SQL-инъекции, CSRF и показ в чужой рамке. Дыры появляются там, где защиту обходят: `|safe`, SQL из f-строк, `csrf_exempt`, `DEBUG = True`.

## Коротко

Модуль показывает атаки на учебном магазине, защиту от них, CSP, проверку перенаправлений и настройки для production.

## Ключевые идеи

- Шаблоны экранируют всё, пока не попросить обратного.
- Значения в SQL передаются параметрами.
- Изменяющий запрос требует секретного токена формы.
- CSP ограничивает ущерб, если XSS всё же случился.
- `check --deploy` перечисляет забытые настройки.

## Минимальный пример

```python
import project  # noqa: F401

from django.template import Context, Template
from django.utils.html import format_html, json_script

note = "<script>steal()</script>"
context = Context({"note": note, "url": "javascript:steal()"})
print(Template("<p>{{ note }}</p>").render(context))
print(Template("<p>{{ note|safe }}</p>").render(context))
print(Template('<a href="{{ url }}">site</a>').render(context))
print(format_html("<b>{}</b>", note))
print(json_script({"note": note}, "data"))
```

## Когда использовать и когда нет

| Угроза | Кто отвечает |
|---|---|
| XSS в шаблоне, SQL через ORM, CSRF | Django |
| чужой объект по номеру в адресе | ваша проверка прав |
| ссылка `javascript:` в данных | ваша проверка |
| перебор паролей | ограничение частоты |
| уязвимые пакеты | обновления и `pip-audit` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | XSS, SQL-инъекция, CSRF: что Django закрывает сам |
| [2. Продвинутая теория](advanced.ru.md) | CSP, перенаправления, загрузки, подписи, `check --deploy` |
| [3. Экспертная теория](expert.ru.md) | устройство CSRF, HTTPS за прокси, справочник настроек, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn django 10-security level 5` |
| 6. Тесты | пока не создан — `/learn django 10-security level 6` |

## Связанные материалы

- [Аутентификация и права](../06-auth-and-permissions/overview.ru.md)
- [Формы и админка](../05-forms-and-admin/overview.ru.md)
- [XSS](../../../application-security/modules/03-xss/overview.ru.md)
- [Межсайтовые запросы](../../../application-security/modules/04-cross-site-requests/overview.ru.md)
- [Безопасность в браузере](../../../web-platform/modules/17-browser-security/overview.ru.md)
