---
title: "02 · Первый модуль в браузере"
lang: ru
track: rust-wasm
kind: module
doc: overview
slug: 02-first-module
part: 1
levels: [1, 2, 3, 4]
tags: [rust, webassembly, cdylib, browser, strings]
versions: "Rust 1.101, Node.js 24, Edge"
status: draft
updated: 2027-01-01
---

# 02 · Первый модуль в браузере

🌐 **Русский** · [English](overview.en.md)

> Страница скачивает `.wasm`, как картинку, и вызывает его функции, как обычные.

## Коротко

Модуль доводит функцию на Rust до настоящей страницы без вспомогательных библиотек: сборка, загрузка, строки вручную, сообщения о панике.

## Ключевые идеи

- `instantiateStreaming` компилирует файл во время скачивания.
- Сервер обязан отдавать `application/wasm`.
- Строка — байты UTF-8 в памяти: адрес и длина.
- Кто взял память, тот договаривается, кто её вернёт.
- Сборка `--release` меньше отладочной в тысячи раз.

## Минимальный пример

`src/lib.rs`:

```rust
#[unsafe(no_mangle)]
pub extern "C" fn total(price: u32, count: u32) -> u32 {
    let full = price * count;
    if count >= 10 { full - full * 15 / 100 } else { full }
}
```

`index.html`:

```html
<!doctype html>
<meta charset="utf-8">
<title>Tea shop</title>
<label>Packs: <input id="count" type="number" value="3"></label>
<p>Total: <output id="total"></output></p>

<script type="module">
  const { instance } = await WebAssembly.instantiateStreaming(fetch('shop.wasm'))
  const { total } = instance.exports

  const count = document.querySelector('#count')
  const show = () => {
    document.querySelector('#total').textContent = total(450, count.valueAsNumber) / 100
  }
  count.addEventListener('input', show)
  show()
  console.log('loaded, exports:', Object.keys(instance.exports).join(', '))
</script>
```

```text
loaded, exports: memory, total
3 packs: 13.5
10 packs: 38.25
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| одна-две функции с числами | как здесь, без библиотек |
| строки, структуры, ошибки | [wasm-bindgen](../../overview.ru.md#дорожная-карта) |
| плагин для нескольких языков | компонентная модель |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сборка, загрузка на странице, вызов из JavaScript |
| [2. Продвинутая теория](advanced.ru.md) | строки и структуры вручную, паника, размер |
| [3. Экспертная теория](expert.ru.md) | способы загрузки, жизнь экземпляра, кэш, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-wasm 02-first-module level 5` |
| 6. Тесты | пока не создан — `/learn rust-wasm 02-first-module level 6` |

## Связанные материалы

- [Модель WebAssembly](../01-wasm-model/overview.ru.md)
- [wasm-bindgen](../03-wasm-bindgen/overview.ru.md)
- [HTTP-кэш](../../../web-platform/modules/16-caching-and-service-workers/overview.ru.md)
- [Безопасность в браузере](../../../web-platform/modules/17-browser-security/overview.ru.md)
