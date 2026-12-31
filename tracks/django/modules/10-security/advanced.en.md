---
title: "10 · Security: advanced"
lang: en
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

# 10 · Security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## CSP: the second line

**Content Security Policy** is a header with a list of allowed sources of scripts. Since Django 6.0 the support is built in:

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

- `'self'` allows the files of your own site. An inline script runs only with a **nonce**, a random value that is new for every response.
- An injected `<script>` does not know this value, and the browser rejects it.
- Start with `SECURE_CSP_REPORT_ONLY`: the browser reports violations but blocks nothing.
- The other headers are set by `SecurityMiddleware` and `XFrameOptionsMiddleware`; the latter forbids showing in someone else's frame.

## Redirects and signatures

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

- An address from `?next=` is checked: `//evil.example/` is a foreign site too. Otherwise a link with your domain leads to a fake login.
- A signature does not hide data but does not let it be changed. `salt` separates purposes: an unsubscribe link does not fit a password reset. `max_age` limits the lifetime.

## Uploaded files

The name and `content_type` were sent by the client, they cannot be trusted. Check the size and the contents (Pillow for pictures), store under your own name, serve from a separate domain. An uploaded SVG or HTML on the main domain is XSS.

## A check before a release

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

The minimum for production:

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

## Related materials

- [Authentication and permissions](../06-auth-and-permissions/overview.en.md)
- [Forms and the admin](../05-forms-and-admin/overview.en.md)
- [XSS](../../../application-security/modules/03-xss/overview.en.md)
- [Cross-site requests](../../../application-security/modules/04-cross-site-requests/overview.en.md)
- [Browser security](../../../web-platform/modules/17-browser-security/overview.en.md)

## Sources

- [Django: CSP](https://docs.djangoproject.com/en/6.1/ref/csp/)
- [Django: deployment checklist](https://docs.djangoproject.com/en/6.1/howto/deployment/checklist/)
- [Django: signing](https://docs.djangoproject.com/en/6.1/topics/signing/)
