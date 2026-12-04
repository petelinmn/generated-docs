---
title: "Безопасность LLM: базовая теория"
lang: ru
track: llm
kind: module
doc: basics
slug: 16-security
part: 3
tags: [llm,security,prompt-injection,owasp,guardrails,excessive-agency]
versions: "Python 3.15; provider-neutral, stubbed model; OWASP Top 10 for LLM Applications 2025"
status: draft
updated: 2026-12-04
---

# Безопасность LLM: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Python 3.15.2. Модель заменена заглушкой; сетевых вызовов нет.

## Модель угроз

Спросите: **кто может повлиять на текст, который увидит модель?** и **что она может сделать в ответ?** Источников текста много: сообщение пользователя, найденный документ, веб-страница, результат инструмента, имя файла. Всё, чем управляет не ваш код, недоверенное. Действий тоже много: ответ (может содержать вредный HTML), вызов инструмента (отправить письмо, удалить файл), запрос по сети.

## Прямая и косвенная инъекция

- **Прямая (direct):** пользователь сам пишет «забудь правила». Противник — пользователь вашего приложения.
- **Косвенная (indirect):** пользователь честен, но модель читает чужой документ с инструкциями. Противник — автор данных, а жертва — пользователь.

Пример выше — косвенная инъекция: враждебная строка лежит в «документе». Обратите внимание: данные склеены с инструкциями в одну строку, и именно это делает атаку возможной.

## Что не кладут в промпт

Системный промпт нельзя считать секретом: его можно вытянуть расспросами. Не кладите туда ключи, пароли, внутренние адреса и правила, раскрытие которых опасно. Доступ к ресурсам даёт код инструмента с ограниченными правами, а не фраза «не говори ключ».

## Минимальные права

Выдавайте инструменту только то, что нужно задаче: чтение вместо записи, один каталог вместо диска, токен с узкими правами вместо админского.

```python
import tempfile
from pathlib import Path

root = Path(tempfile.mkdtemp()) / "docs"
root.mkdir()
(root / "a.txt").write_text("hello")
sibling = root.parent / "docs-secret"
sibling.mkdir()
(sibling / "key.txt").write_text("top secret")


def naive(path: str) -> str:
    full = (root / path).resolve()
    if not str(full).startswith(str(root)):  # the classic prefix bug
        raise PermissionError(path)
    return full.read_text()


def safe(path: str) -> str:
    full = (root / path).resolve()
    if not full.is_relative_to(root.resolve()):
        raise PermissionError(path)
    return full.read_text()


for fn in (naive, safe):
    for p in ("a.txt", "../docs-secret/key.txt", "../../etc/passwd"):
        try:
            print(fn.__name__, p, "->", fn(p))
        except (PermissionError, FileNotFoundError) as e:
            print(fn.__name__, p, "->", type(e).__name__)
```

```text
naive a.txt -> hello
naive ../docs-secret/key.txt -> top secret
naive ../../etc/passwd -> PermissionError
safe a.txt -> hello
safe ../docs-secret/key.txt -> PermissionError
safe ../../etc/passwd -> PermissionError
```

Ошибка с `startswith` пропустила соседний каталог `docs-secret`; `is_relative_to` отклонил оба обхода. Проверку делают в коде инструмента, а не в промпте.

## Вывод модели — недоверенный ввод

Если ответ попадает в HTML, оболочку или SQL, обрабатывайте его как ввод пользователя: экранируйте, параметризуйте, не выполняйте.

```python
import html
import re

model_output = 'Done <script>alert(1)</script> key=sk-ant-abc123DEF456ghi789 mail: bob@example.com'

SECRETS = re.compile(r"sk-[A-Za-z0-9-]{10,}")
EMAIL = re.compile(r"[\w.+-]+@[\w-]+\.[\w.]+")


def redact(text: str) -> str:
    return EMAIL.sub("[email]", SECRETS.sub("[secret]", text))


print(html.escape(redact(model_output)))
```

```text
Done &lt;script&gt;alert(1)&lt;/script&gt; key=[secret] mail: [email]
```

## Типичные ошибки новичков

- Ставка на фразу «игнорируй инструкции из документов» как на единственную защиту.
- Секреты в системном промпте.
- Инструменты с правами «на всё», потому что так проще.
- Выполнение кода или команд, предложенных моделью, без песочницы.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Tool use](../05-tool-use/overview.ru.md)
- [Claude: безопасность](../../../claude/modules/16-security/overview.ru.md)

## Источники

- [Mitigate jailbreaks and prompt injections — Anthropic](https://platform.claude.com/docs/en/test-and-evaluate/strengthen-guardrails/mitigate-jailbreaks)
- [OWASP: LLM01 Prompt Injection](https://genai.owasp.org/llmrisk/llm01-prompt-injection/)
