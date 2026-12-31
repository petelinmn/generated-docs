---
title: "10 · Безопасность: продвинутая теория"
lang: ru
track: django
kind: module
doc: advanced
slug: 10-security
part: 2
tags: [django, web-security, csrf, xss, content-security-policy, sql-injection]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 10 · Безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## CSP: вторая линия

**Content Security Policy** — заголовок со списком разрешённых источников сценариев. С Django 6.0 поддержка встроена:

```python
import re

import django
from django.conf import settings
from django.utils.csp import CSP

settings.configure(
    SECRET_KEY="only-for-experiments",
    ROOT_URLCONF=__name__,
    ALLOWED_HOSTS=["testserver"],
    MIDDLEWARE=[
        "django.middleware.security.SecurityMiddleware",
        "django.middleware.csp.ContentSecurityPolicyMiddleware",
        "django.middleware.clickjacking.XFrameOptionsMiddleware",
    ],
    SECURE_CSP={"default-src": [CSP.SELF], "script-src": [CSP.SELF, CSP.NONCE]},
    TEMPLATES=[{
        "BACKEND": "django.template.backends.django.DjangoTemplates",
        "OPTIONS": {"context_processors": ["django.template.context_processors.csp"]},
    }],
)
django.setup()

from django.http import HttpResponse
from django.template import engines
from django.test import Client
from django.urls import path

page = engines["django"].from_string('<script nonce="{{ csp_nonce }}">start()</script>')
urlpatterns = [path("", lambda request: HttpResponse(page.render({}, request)))]

if __name__ == "__main__":
    response = Client().get("/")
    hide = lambda text: re.sub(r"(nonce[-=]\"?)[\w-]+", r"\1<random>", text)
    print(hide(response.content.decode()))
    for name in sorted(response.headers):
        if name != "Content-Type":
            print(f"{name}: {hide(response[name])}")
```

- `'self'` разрешает файлы своего сайта. Встроенный сценарий выполнится только с **nonce** — случайным значением, новым для каждого ответа.
- Внедрённый `<script>` этого значения не знает, и браузер его отвергнет.
- Начинают с `SECURE_CSP_REPORT_ONLY`: браузер сообщает о нарушениях, но ничего не блокирует.
- Остальные заголовки ставят `SecurityMiddleware` и `XFrameOptionsMiddleware`; последний запрещает показ в чужой рамке.

## Перенаправления и подписи

```python
from django.conf import settings

settings.configure(SECRET_KEY="only-for-experiments", USE_TZ=True)

from django.core import signing
from django.utils.http import url_has_allowed_host_and_scheme

for target in ("/orders/", "https://evil.example/", "//evil.example/", "javascript:steal()"):
    print(target, url_has_allowed_host_and_scheme(target, allowed_hosts={"shop.example"}))

link = signing.dumps({"order": 17}, salt="unsubscribe")
print(signing.loads(link, salt="unsubscribe", max_age=3600))
for value, salt in ((link + "x", "unsubscribe"), (link, "reset-password")):
    try:
        signing.loads(value, salt=salt)
    except signing.BadSignature as error:
        print(type(error).__name__)
```

```bash
python tools.py
```

```text
/orders/ True
https://evil.example/ False
//evil.example/ False
javascript:steal() False
{'order': 17}
BadSignature
BadSignature
```

- Адрес из `?next=` проверяют: `//evil.example/` — тоже чужой сайт. Иначе ссылка с вашим доменом приведёт на поддельный вход.
- Подпись не скрывает данные, но не даёт их изменить. `salt` разделяет назначения: ссылка для отписки не подойдёт для сброса пароля. `max_age` ограничивает срок.

## Загруженные файлы

Имя и `content_type` прислал клиент, верить им нельзя. Проверяйте размер и содержимое (Pillow для картинок), храните под своим именем, отдавайте с отдельного домена. Загруженный SVG или HTML на основном домене — это XSS.

## Проверка перед выпуском

```bash
django-admin startproject shop .
python manage.py check --deploy 2>&1 | grep -o "security.W[0-9]*.*" | cut -c1-110
```

```text
security.W004) You have not set a value for the SECURE_HSTS_SECONDS setting. If your entire site is served onl
security.W008) Your SECURE_SSL_REDIRECT setting is not set to True. Unless your site should be available over 
security.W009) Your SECRET_KEY has less than 50 characters, less than 5 unique characters, or it's prefixed wi
security.W012) SESSION_COOKIE_SECURE is not set to True. Using a secure-only session cookie makes it more diff
security.W016) You have 'django.middleware.csrf.CsrfViewMiddleware' in your MIDDLEWARE, but you have not set C
security.W018) You should not have DEBUG set to True in deployment.
security.W020) ALLOWED_HOSTS must not be empty in deployment.
```

Минимум для production:

```python
DEBUG = False
SECRET_KEY = os.environ["DJANGO_SECRET_KEY"]
ALLOWED_HOSTS = ["shop.example"]
CSRF_TRUSTED_ORIGINS = ["https://shop.example"]

SECURE_SSL_REDIRECT = True
SESSION_COOKIE_SECURE = True
CSRF_COOKIE_SECURE = True
SECURE_HSTS_SECONDS = 3600  # raise step by step up to a year
```

## Связанные материалы

- [Аутентификация и права](../06-auth-and-permissions/overview.ru.md)
- [Формы и админка](../05-forms-and-admin/overview.ru.md)
- [XSS](../../../application-security/modules/03-xss/overview.ru.md)
- [Межсайтовые запросы](../../../application-security/modules/04-cross-site-requests/overview.ru.md)
- [Безопасность в браузере](../../../web-platform/modules/17-browser-security/overview.ru.md)

## Источники

- [Django: CSP](https://docs.djangoproject.com/en/6.1/ref/csp/)
- [Django: deployment checklist](https://docs.djangoproject.com/en/6.1/howto/deployment/checklist/)
- [Django: signing](https://docs.djangoproject.com/en/6.1/topics/signing/)
