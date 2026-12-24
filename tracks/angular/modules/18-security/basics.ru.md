---
title: "18 · Безопасность: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 18-security
part: 3
tags: [angular, security, xss, csrf]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-24
---

# 18 · Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 16](../16-ssr-and-hydration/basics.ru.md) страница строилась на сервере, а в [модуле 08](../08-http/basics.ru.md) данные приходили из сети: и то и другое — внешний ввод. К концу модуля читатель умеет:

- объяснить, как Angular защищает шаблоны от внедрения кода (XSS);
- безопасно выводить HTML, адреса и ссылки и понимать, когда защита отключается;
- помнить, что проверки в браузере не заменяют серверные.

## Модель: пропускной пункт

**Межсайтовый скриптинг** (cross-site scripting, XSS) — атака, при которой злоумышленник добавляет в страницу свой код, например через отзыв, и этот код выполняется в браузере другого пользователя: он может украсть сессию. Angular считает любое значение из шаблона недоверенным и ставит на входе пропускной пункт: текст **экранирует** (превращает `<` в `&lt;`), а разметку и адреса **очищает** (sanitize): оставляет безопасное, а опасное (обработчики `onerror`, схема `javascript:`, теги `script`) убирает. Исключение делает только разработчик, явно доверяя значению (`bypassSecurityTrust…`).

```mermaid
flowchart LR
  I["untrusted input"] --> T{"template binding"}
  T -->|"{{ }}"| E["escaped as text"]
  T -->|"[innerHTML], [href]"| S["sanitized: unsafe parts removed"]
  T -->|"bypassSecurityTrust..."| R["raw: your responsibility"]
```

## Экранирование и очистка

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-comment', template: `<p>{{ text() }}</p><div [innerHTML]="text()"></div>` })
class Comment {
  readonly text = signal('<b>hi</b><img src="x" onerror="alert(1)"><script>alert(2)</script>');
}

console.log(html(await render(Comment)));
```

```text
<p>&lt;b&gt;hi&lt;/b&gt;&lt;img src="x" onerror="alert(1)"&gt;&lt;script&gt;alert(2)&lt;/script&gt;</p><div><b>hi</b><img src="x"></div>
WARNING: sanitizing HTML stripped some content, see https://angular.dev/best-practices/security#preventing-cross-site-scripting-xss
```

В абзаце вся строка показана как текст. В `div` остались безопасные теги, а `onerror` и `script` удалены.

## Ссылки

```ts
import { Component, signal } from '@angular/core';
import { render, html } from './harness';

@Component({ selector: 'app-link', template: `<a [href]="url()">profile</a>` })
class Link {
  readonly url = signal('javascript:alert(document.cookie)');
}

console.log(html(await render(Link)));
```

```text
<a href="unsafe:javascript:alert(document.cookie)">profile</a>
WARNING: sanitizing unsafe URL value javascript:alert(document.cookie) (see https://angular.dev/best-practices/security#preventing-cross-site-scripting-xss)
```

## Адреса ресурсов

```ts
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';

@Component({ selector: 'app-video', template: `<iframe [src]="url()"></iframe>` })
class Video {
  readonly url = signal('https://videos.test/embed/1');
}

console.error = () => {};
try {
  const fixture = TestBed.createComponent(Video);
  await fixture.whenStable();
} catch (e) {
  console.log((e as Error).message.split(' (see')[0]);
}
```

```text
NG0904: unsafe value used in a resource URL context
```

Адрес, по которому загружается код, очистить нельзя, поэтому обычная строка отклоняется.

## Права не проверяются в браузере

Guard маршрута и скрытая кнопка управляют только интерфейсом: код и запросы доступны пользователю. Каждое действие и каждый ответ с данными должен проверять сервер.

> ⚠️ Проверить: 

## Сценарий: отзыв покупателя

Отзыв — текст от внешнего пользователя, то есть недоверенный ввод. Он выводится тремя способами: интерполяцией, через `[innerHTML]` и в виде ссылки. Дополнительно показаны `bypassSecurityTrustHtml` (отключение защиты) и собственный список допустимых схем для адреса.

```ts
import { Component, SecurityContext, inject, signal } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { render, html } from './harness';

// An allow-list for a link taken from user input: only these schemes are acceptable
const safeUrl = (value: string): string => (/^https?:\/\//i.test(value) ? value : '#');

@Component({
  selector: 'app-review',
  template: `
    <p class="text">{{ text() }}</p>
    <div class="html" [innerHTML]="text()"></div>
    <div class="trusted" [innerHTML]="trusted"></div>
    <a [href]="safe(site())">site</a>
    <a [href]="site()">site (raw)</a>
  `,
})
class Review {
  private readonly sanitizer = inject(DomSanitizer);
  // A review written by a customer: untrusted input
  readonly text = signal('Great tea! <img src="x" onerror="alert(1)"><b>5/5</b>');
  readonly site = signal('javascript:alert(document.cookie)');
  // Bypassing the sanitizer: only for markup that YOU created
  protected readonly trusted = this.sanitizer.bypassSecurityTrustHtml('<img src="x" onerror="alert(1)">');

  protected safe = safeUrl;
  clean(): string | null {
    return this.sanitizer.sanitize(SecurityContext.HTML, this.text());
  }
}

const fixture = await render(Review);
const root = fixture.nativeElement as HTMLElement;
const part = (selector: string) => root.querySelector(selector)!.innerHTML;

console.log('text   :', part('.text'));
console.log('html   :', part('.html'));
console.log('trusted:', part('.trusted'));
console.log('links  :', [...root.querySelectorAll('a')].map((a) => a.getAttribute('href')).join(' | '));
console.log('sanitize():', fixture.componentInstance.clean());

```

```text
text   : Great tea! &lt;img src="x" onerror="alert(1)"&gt;&lt;b&gt;5/5&lt;/b&gt;
html   : Great tea! <img src="x"><b>5/5</b>
trusted: <img src="x" onerror="alert(1)">
links  : # | unsafe:javascript:alert(document.cookie)
sanitize(): Great tea! <img src="x"><b>5/5</b>
WARNING: sanitizing HTML stripped some content, see https://angular.dev/best-practices/security#preventing-cross-site-scripting-xss
WARNING: sanitizing unsafe URL value javascript:alert(document.cookie) (see https://angular.dev/best-practices/security#preventing-cross-site-scripting-xss)
WARNING: sanitizing HTML stripped some content, see https://angular.dev/best-practices/security#preventing-cross-site-scripting-xss
```

### Разбор

- Интерполяция `{{ }}` экранировала разметку: `<img ...>` и `<b>` выведены как текст (`&lt;img`), выполнить их нельзя.
- `[innerHTML]` пропустил безопасные теги (`<b>`), но Angular убрал `onerror`: обработчик события в разметке отфильтрован, а `WARNING` сообщает об изменении содержимого.
- `bypassSecurityTrustHtml` отключил проверку: атрибут `onerror` остался. Это и есть дыра XSS, если в такую разметку попадёт недоверенный ввод; доверять можно только строке, созданной самим приложением.
- Первая ссылка прошла через собственную проверку и стала `#`, а вторая, `[href]` с сырым значением, получила префикс `unsafe:`: Angular пометил схему `javascript:` как опасную, и она не выполнится.
- `sanitize()` возвращает ту же очищенную строку, что и `[innerHTML]`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| вывести пользовательский текст | `{{ }}` | `[innerHTML]` |
| вывести разметку, которую пишут пользователи (редактор, Markdown) | `[innerHTML]` с очисткой Angular | `bypassSecurityTrustHtml` |
| ссылка из пользовательского ввода | список допустимых схем (`http`, `https`) | прямая привязка `[href]` |
| встроить внешний ресурс (`iframe`, `src` скрипта) | значение из доверенного источника + `bypassSecurityTrustResourceUrl` для проверенных адресов | значение от пользователя |
| скрыть кнопку или маршрут для роли | интерфейсная проверка + проверка на сервере | только проверка в браузере |

Сравнение с аналогами: В [React](../../../react/overview.ru.md) строки в JSX тоже экранируются, а опасный вывод называется `dangerouslySetInnerHTML`; в Angular очистка встроена в привязку и срабатывает сама. Общий разбор угроз — в [безопасности JavaScript](../../../javascript/modules/20-security/basics.ru.md) и [безопасности приложений](../../../application-security/overview.ru.md). Защита шаблонов не касается сервера: проверки прав, ввода и запросов выполняются на сервере.

## Попробуйте сами

1. Что выведет `[innerHTML]`, если в отзыве есть `<script>alert(2)</script>`?
2. Почему `bypassSecurityTrustHtml` нельзя применять к значению из отзыва?
3. Чем скрытая кнопка «Удалить» отличается от проверки прав на сервере?

<details>
<summary>Ответы</summary>

1. Angular удалит тег `script` целиком (см. раздел «Экранирование и очистка»); код не выполнится, а в консоли будет предупреждение об очистке.
2. Метод отключает очистку: если значение пришло от пользователя, любой его скрипт или обработчик выполнится в браузере читателя.
3. Кнопка и охранник маршрута управляют только интерфейсом: запрос можно отправить напрямую. Права проверяет сервер при каждом действии.

</details>

## Итоги

- Любое значение в шаблоне недоверенное: `{{ }}` экранирует, `[innerHTML]` и `[href]` очищают.
- `javascript:` в адресе получает префикс `unsafe:`, а недопустимый адрес ресурса даёт ошибку `NG0904`.
- `bypassSecurityTrust…` отключает защиту; значение должно быть создано приложением, а не пользователем.
- Собственные проверки (список схем) дополняют защиту Angular.
- Права и проверки данных выполняет сервер: интерфейсные проверки не защита.

**Дальше:** приложение защищено на уровне шаблонов. Как организовать код, чтобы большое приложение оставалось понятным, — в [модуле 19](../19-architecture/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Шаблоны](../../modules/02-templates/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [16 · SSR и гидратация](../../modules/16-ssr-and-hydration/overview.ru.md)
- [Безопасность в JavaScript](../../../javascript/modules/20-security/overview.ru.md)

## Источники

- [Security](https://angular.dev/best-practices/security)
- [DomSanitizer](https://angular.dev/api/platform-browser/DomSanitizer)
- [CSP_NONCE](https://angular.dev/api/core/CSP_NONCE)
- [Content Security Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CSP)
- [Cross-site scripting](https://developer.mozilla.org/en-US/docs/Web/Security/Attacks/XSS)
