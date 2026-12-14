---
title: "Упражнения: межсайтовый скриптинг"
lang: ru
track: application-security
kind: module
doc: exercises
slug: 03-xss
part: 1
tags: [security, application-security, xss, content-security-policy, output-encoding, trusted-types]
versions: ".NET 11, Python 3.14, Edge 159"
status: draft
updated: 2026-12-14
---

# Упражнения: межсайтовый скриптинг

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Безопасный комментарий

**Задача:** собери HTML комментария из имени, текста и адреса сайта. Адрес — только `http` или `https`.

**Ожидаемый результат:**

```text
<article><a href="#" rel="nofollow noopener">Bob &lt;b&gt;</a><p>1 &lt; 2 &amp; 3</p></article>
<article><a href="https://a.example/?q=&quot;&gt;&lt;script&gt;" rel="nofollow noopener">&quot;x</a><p>ok</p></article>
```

<details><summary>Подсказка</summary>

Проверка схемы и кодирование — две разные меры, нужны обе.

</details>

<details><summary>Решение</summary>

```python
import html

def comment(author, text, site):
    safe_site = site if site.lower().startswith(("http://", "https://")) else "#"
    return (f'<article><a href="{html.escape(safe_site)}" rel="nofollow noopener">{html.escape(author)}</a>'
            f"<p>{html.escape(text)}</p></article>")

print(comment("Bob <b>", "1 < 2 & 3", "javascript:alert(1)"))
print(comment('"x', "ok", 'https://a.example/?q="><script>'))
```

Каждое значение кодируется, а адрес дополнительно проверяется по схеме.

</details>

## 2. 🟡 Данные для скрипта

**Задача:** вставь JSON в страницу так, чтобы никакое значение не смогло закрыть элемент `script`, а данные после разбора не изменились.

**Ожидаемый результат:**

```text
<script type="application/json" id="data">{"bio": "</script><script>alert(1)</script> & <!--"}</script>
1 True
```

<details><summary>Подсказка</summary>

Внутри JSON-строки `<` означает тот же символ `<`.

</details>

<details><summary>Решение</summary>

```python
import json

def embed_json(data):
    text = json.dumps(data)
    text = text.replace("<", "\\u003c").replace(">", "\\u003e").replace("&", "\\u0026")
    return f'<script type="application/json" id="data">{text}</script>'

value = {"bio": "</script><script>alert(1)</script> & <!--"}
page = embed_json(value)
print(page)
print(page.count("</script>"), json.loads(page[page.index(">") + 1:page.rindex("<")]) == value)
```

В тексте страницы остаётся ровно один `</script>` — настоящий.

</details>

## 3. 🔴 Строгий CSP

**Задача:** функция возвращает новый nonce и заголовок политики для каждого ответа.

**Ожидаемый результат:**

```text
24 True script-src 'nonce-RANDOM' 'strict-dynamic'; object-src 'none'; base-uri 'none'
```

<details><summary>Подсказка</summary>

Нужен криптографически стойкий генератор.

</details>

<details><summary>Решение</summary>

```python
import secrets

def csp():
    nonce = secrets.token_urlsafe(18)
    policy = f"script-src 'nonce-{nonce}' 'strict-dynamic'; object-src 'none'; base-uri 'none'"
    return nonce, policy

n1, p1 = csp()
n2, _ = csp()
print(len(n1), n1 != n2, p1.replace(n1, "RANDOM"))
```

Тот же nonce нужно поставить в атрибут своих элементов `script`; кешировать такой HTML общим кешем нельзя.

</details>
