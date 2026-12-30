---
title: "Словарь терминов: веб-платформа"
lang: ru
track: web-platform
kind: track
doc: glossary
slug: web-platform
tags: [web-platform, glossary]
versions: "HTML Living Standard; Microsoft Edge 159 (Chromium)"
status: draft
updated: 2026-12-30
---

# Словарь терминов: веб-платформа

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## DOM

<!-- match: =DOM, дерево DOM -->

Дерево объектов, которое браузер строит из HTML и которое меняют скрипты. [Подробнее](modules/01-how-a-page-works/basics.ru.md)

## DevTools

<!-- match: =DevTools -->

Инструменты разработчика в браузере (F12): элементы, консоль, сеть. [Подробнее](modules/01-how-a-page-works/basics.ru.md)

## Режим совместимости

<!-- match: режим совместимости, режиме совместимости, режима совместимости, quirks mode -->

Режим, в котором браузер без doctype подражает старым браузерам. [Подробнее](modules/01-how-a-page-works/basics.ru.md)

## Дерево доступности

<!-- match: дерево доступности, дерева доступности, дереве доступности, accessibility tree -->

Дерево ролей, имён и состояний, которое браузер строит для программ чтения с экрана. [Подробнее](modules/02-html-semantics/basics.ru.md)

## Ориентиры

<!-- match: landmarks, ориентиры, ориентир, ориентирами -->

Крупные области страницы (шапка, навигация, основное содержимое), между которыми переходят программы чтения. [Подробнее](modules/02-html-semantics/basics.ru.md)

## Каскад

<!-- match: =Каскад, ~каскад, ~каскада, ~каскаде -->

Порядок, по которому браузер выбирает одно объявление CSS из нескольких. [Подробнее](modules/03-css-cascade-and-selectors/basics.ru.md)

## Специфичность

<!-- match: специфичность, специфичности, специфичностью, specificity -->

Вес селектора: количество ID, классов и имён элементов. [Подробнее](modules/03-css-cascade-and-selectors/basics.ru.md)

## Селектор

<!-- match: селектор, селектора, селекторы, селекторов -->

Часть правила CSS, определяющая, к каким элементам оно применяется. [Подробнее](modules/03-css-cascade-and-selectors/basics.ru.md)

## Блочная модель

<!-- match: блочная модель, блочной модели, блочную модель, box model -->

Устройство коробки элемента: содержимое, padding, border, margin. [Подробнее](modules/04-box-model-and-flow/basics.ru.md)

## Обычный поток

<!-- match: обычный поток, обычного потока, обычном потоке, normal flow -->

Раскладка по умолчанию: блоки друг под другом, строчные элементы в строке. [Подробнее](modules/04-box-model-and-flow/basics.ru.md)

## Контекст наложения

<!-- match: контекст наложения, контекста наложения, контексты наложения, контекстов наложения, stacking context -->

Группа элементов, внутри которой `z-index` сравнивается отдельно от остальной страницы. [Подробнее](modules/04-box-model-and-flow/basics.ru.md)

## Flexbox

<!-- match: =Flexbox -->

Раскладка элементов вдоль одной оси с распределением свободного места. [Подробнее](modules/05-flexbox-and-grid/basics.ru.md)

## CSS Grid

<!-- match: =Grid -->

Раскладка по строкам и колонкам одновременно. [Подробнее](modules/05-flexbox-and-grid/basics.ru.md)

## Viewport

<!-- match: ~viewport, =Viewport -->

Область окна, в которой рисуется страница. [Подробнее](modules/06-responsive-design/basics.ru.md)

## Медиазапрос

<!-- match: медиазапрос, медиазапросы, медиазапроса, медиазапросов, медиазапросах, `@media` -->

Условие CSS, включающее правила по свойствам окна и устройства. [Подробнее](modules/06-responsive-design/basics.ru.md)

## Контейнерный запрос

<!-- match: контейнерный запрос, контейнерные запросы, контейнерных запросов, `@container` -->

Условие CSS по размеру контейнера-предка. [Подробнее](modules/06-responsive-design/basics.ru.md)

## FormData

<!-- match: `FormData` -->

Объект с парами имя–значение, которые отправила бы форма. [Подробнее](modules/07-forms/basics.ru.md)

## Доступность

<!-- match: доступность, доступности, доступностью, accessibility, a11y -->

Свойство сайта, при котором им могут пользоваться люди с любыми возможностями: с клавиатуры, со скринридером, с увеличением. [Подробнее](modules/08-accessibility/basics.ru.md)

## Дерево доступности

<!-- match: дерево доступности, дереве доступности, accessibility tree -->

Представление страницы для вспомогательных технологий: роли, имена и состояния элементов. [Подробнее](modules/08-accessibility/basics.ru.md)

## ARIA

<!-- match: =ARIA -->

Атрибуты, уточняющие роль и состояние элемента для вспомогательных технологий; поведение они не добавляют. [Подробнее](modules/08-accessibility/basics.ru.md)

## Скринридер

<!-- match: скринридер, скринридера, скринридером, программа чтения с экрана, screen reader -->

Программа, озвучивающая содержимое экрана. [Подробнее](modules/08-accessibility/basics.ru.md)

## Раскладка (layout)

<!-- match: раскладка, раскладку, раскладки, reflow -->

Этап, на котором браузер вычисляет размеры и положение элементов. [Подробнее](modules/09-browser-rendering/basics.ru.md)

## Композитор

<!-- match: композитор, композитора, композитором, compositor -->

Часть браузера, собирающая кадр из слоёв; может работать отдельно от главного потока. [Подробнее](modules/09-browser-rendering/basics.ru.md)

## Долгая задача

<!-- match: долгая задача, долгой задачи, долгие задачи, долгих задач, long task -->

Задача главного потока дольше 50 мс: всё это время страница не отвечает. [Подробнее](modules/09-browser-rendering/basics.ru.md)

## Блокирующий ресурс

<!-- match: блокирующий ресурс, блокирующие ресурсы, render-blocking -->

Файл, без которого браузер не начинает рисовать или разбирать страницу дальше. [Подробнее](modules/10-resource-loading/basics.ru.md)

## Preload

<!-- match: `preload`, `preconnect` -->

Подсказки браузеру заранее получить ресурс или открыть соединение. [Подробнее](modules/10-resource-loading/basics.ru.md)

## Адаптивные изображения

<!-- match: `srcset`, `sizes` -->

Набор вариантов картинки, из которых браузер выбирает подходящий по ширине и плотности экрана. [Подробнее](modules/11-images-fonts-media/basics.ru.md)

## Ленивая загрузка

<!-- match: ленивая загрузка, ленивой загрузки, ленивую загрузку, lazy loading -->

Отложенная загрузка того, что пока не видно. [Подробнее](modules/11-images-fonts-media/basics.ru.md)

## Переход (CSS transition)

<!-- match: `transition` -->

Плавное изменение свойства от старого значения к новому. [Подробнее](modules/12-animations/basics.ru.md)

## Дизайн-токен

<!-- match: дизайн-токен, дизайн-токены, дизайн-токенов, design token -->

Именованное значение дизайна: цвет, отступ, шрифт. [Подробнее](modules/13-css-architecture/basics.ru.md)

## BEM

<!-- match: =BEM -->

Соглашение об именах классов: блок, элемент, модификатор. [Подробнее](modules/13-css-architecture/basics.ru.md)

## LCP

<!-- match: =LCP -->

Время отрисовки самого крупного элемента в окне. [Подробнее](modules/14-web-vitals/basics.ru.md)

## INP

<!-- match: =INP -->

Задержка от действия пользователя до следующего кадра. [Подробнее](modules/14-web-vitals/basics.ru.md)

## CLS

<!-- match: =CLS -->

Мера неожиданных сдвигов содержимого. [Подробнее](modules/14-web-vitals/basics.ru.md)

## Утечка памяти

<!-- match: утечка памяти, утечки памяти, утечку памяти -->

Ненужные объекты остаются достижимыми, и сборщик мусора их не освобождает. [Подробнее](modules/15-performance-diagnostics/basics.ru.md)

## Service worker

<!-- match: service worker, service workers, Service worker -->

Сценарий между страницей и сетью: перехватывает запросы и позволяет работать офлайн. [Подробнее](modules/16-caching-and-service-workers/basics.ru.md)

## Ревалидация

<!-- match: ревалидация, ревалидацию, ревалидации -->

Проверка у сервера, не изменился ли сохранённый ответ; при неизменности приходит 304. [Подробнее](modules/16-caching-and-service-workers/basics.ru.md)

## Источник (origin)

<!-- match: =origin, same-origin -->

Схема, хост и порт; граница изоляции в браузере. [Подробнее](modules/17-browser-security/basics.ru.md)

## CORS

<!-- match: =CORS -->

Правила, по которым сервер разрешает странице другого источника читать ответ. [Подробнее](modules/17-browser-security/basics.ru.md)

## XSS

<!-- match: =XSS -->

Внедрение чужого сценария на страницу. [Подробнее](modules/17-browser-security/basics.ru.md)

## CSP

<!-- match: =CSP, Content-Security-Policy -->

Политика в заголовке, ограничивающая, что может загружаться и выполняться на странице. [Подробнее](modules/17-browser-security/basics.ru.md)

## Shadow DOM

<!-- match: shadow DOM, Shadow DOM, shadow root -->

Изолированное поддерево элемента со своими стилями. [Подробнее](modules/18-web-components/basics.ru.md)

## Custom element

<!-- match: custom element, custom elements -->

Собственный HTML-тег, за которым стоит класс JavaScript. [Подробнее](modules/18-web-components/basics.ru.md)
