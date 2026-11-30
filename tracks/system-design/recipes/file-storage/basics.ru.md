---
title: "Файловое хранилище: базовая теория"
lang: ru
track: system-design
kind: recipe
doc: basics
slug: file-storage
part: 3
tags: [file-storage,chunking,deduplication,object-storage,sync,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Файловое хранилище: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процесс проектирования](../../modules/01-design-process/basics.ru.md), [хранение данных](../../modules/04-data-storage/basics.ru.md) · **Время:** ~2 ч

## 1. Требования

**Функциональные:** загрузить и скачать файл; синхронизировать между устройствами; хранить версии; делиться по ссылке.

**Нефункциональные:** файлы не теряются; большая загрузка продолжается после обрыва; повторно не передаётся то, что уже есть.

**Не делаем:** совместное редактирование документа в реальном времени.

## 2. Оценки

Допущения: 50 млн пользователей по 10 ГБ, три копии (или кодирование с таким же расходом), дедупликация экономит 30 %. Физический объём: 50 млн × 10 ГБ × 3 × 0,7 ≈ 1 050 ПБ. Байты и метаданные — это разные задачи, и хранят их по-разному.

## 3. API

| Запрос | Назначение |
|---|---|
| `POST /uploads/plan` `{ hashes }` | каких частей не хватает |
| `PUT /chunks/{hash}` | загрузить часть |
| `POST /files/{path}/versions` `{ baseVersion, hashes }` | зафиксировать версию |
| `GET /files/{path}` | список частей или ссылки на скачивание |
| `GET /changes?cursor=` | что изменилось с прошлой синхронизации |

## 4. Данные

Метаданные (дерево, версии, права) — в реляционной базе. Содержимое — в объектном хранилище под ключом-хэшем.

## 5. Части с адресом по содержимому

```csharp
public sealed class ChunkStore
{
    private readonly Dictionary<string, byte[]> _chunks = [];

    public int Count => _chunks.Count;

    public static string Hash(ReadOnlySpan<byte> data) => Convert.ToHexStringLower(SHA256.HashData(data));

    public static IEnumerable<byte[]> Split(byte[] file, int chunkSize) => file.Chunk(chunkSize);

    // The client sends hashes first and uploads only what the server does not have.
    public IReadOnlyList<string> Missing(IEnumerable<string> hashes) =>
        hashes.Distinct().Where(h => !_chunks.ContainsKey(h)).ToList();

    // The server computes the hash itself: a client must not name other people's content.
    public string Put(byte[] chunk)
    {
        var hash = Hash(chunk);
        _chunks.TryAdd(hash, chunk.ToArray());
        return hash;
    }

    public byte[] Assemble(IEnumerable<string> manifest) =>
        manifest.SelectMany(hash => _chunks[hash]).ToArray();

    public bool Remove(string hash) => _chunks.Remove(hash);

    public IReadOnlyCollection<string> Hashes => _chunks.Keys;
}
```

[Ex01_Chunks.cs](code/Examples/Ex01_Chunks.cs)

- Файл — это список хэшей (manifest).
- Одинаковые части хранятся один раз.
- Загрузка возобновляется: клиент спрашивает, чего не хватает.
- Сервер **сам считает хэш**, иначе можно подменить чужое содержимое.

## Ошибки новичка

- ❌ Хранить файлы в реляционной базе.
- ❌ Прокачивать байты через сервер приложения, когда можно выдать ссылку прямо в хранилище.
- ❌ Загружать большой файл одним запросом.

## Связанные материалы

- [Хранение данных](../../modules/04-data-storage/overview.ru.md)

## Источники

- [Valet Key pattern](https://learn.microsoft.com/azure/architecture/patterns/valet-key)
