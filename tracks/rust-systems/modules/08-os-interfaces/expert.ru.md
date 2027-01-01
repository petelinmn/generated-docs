---
title: "08 · Интерфейсы ОС: экспертная теория"
lang: ru
track: rust-systems
kind: module
doc: expert
slug: 08-os-interfaces
part: 2
tags: [rust, system-calls, mmap, file-io, sockets]
versions: "Rust 1.101, libc 0.2, Linux"
status: draft
updated: 2027-01-01
---

# 08 · Интерфейсы ОС: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## epoll: один поток и тысячи соединений

Поток на соединение прост, но десять тысяч потоков дороги. Ядро умеет сказать, **какие** из дескрипторов готовы:

```rust
use std::{
    collections::HashMap,
    io::{self, Read, Write},
    net::{TcpListener, TcpStream},
    os::fd::{AsRawFd, FromRawFd, OwnedFd},
    thread,
};

struct Poller(OwnedFd);

impl Poller {
    fn new() -> io::Result<Self> {
        match unsafe { libc::epoll_create1(libc::EPOLL_CLOEXEC) } {
            -1 => Err(io::Error::last_os_error()),
            fd => Ok(Self(unsafe { OwnedFd::from_raw_fd(fd) })), // SAFETY: new and ours
        }
    }
    fn add(&self, source: &impl AsRawFd) -> io::Result<()> {
        let fd = source.as_raw_fd();
        let mut event = libc::epoll_event { events: libc::EPOLLIN as u32, u64: fd as u64 };
        // SAFETY: both descriptors are open, the kernel copies `event`.
        match unsafe { libc::epoll_ctl(self.0.as_raw_fd(), libc::EPOLL_CTL_ADD, fd, &mut event) } {
            -1 => Err(io::Error::last_os_error()),
            _ => Ok(()),
        }
    }
    fn wait(&self) -> io::Result<Vec<i32>> {
        let mut events = [libc::epoll_event { events: 0, u64: 0 }; 16];
        // SAFETY: the kernel writes no more than 16 events.
        let n = unsafe { libc::epoll_wait(self.0.as_raw_fd(), events.as_mut_ptr(), 16, -1) };
        if n == -1 { return Err(io::Error::last_os_error()); }
        Ok(events[..n as usize].iter().map(|e| e.u64 as i32).collect())
    }
}

fn main() -> io::Result<()> {
    let listener = TcpListener::bind("127.0.0.1:0")?;
    listener.set_nonblocking(true)?;
    let address = listener.local_addr()?;
    let client = thread::spawn(move || -> io::Result<usize> {
        let mut all: Vec<_> = (0..50).map(|_| TcpStream::connect(address)).collect::<Result<_, _>>()?;
        for (n, stream) in all.iter_mut().enumerate().rev() { write!(stream, "{n:>3}")?; }
        let mut answers = 0;
        for stream in &mut all { answers += stream.read(&mut [0; 2])?; }
        Ok(answers)
    });

    let (poller, mut clients) = (Poller::new()?, HashMap::new());
    poller.add(&listener)?;
    let mut served = 0;
    while served < 50 { // one thread serves everyone
        for fd in poller.wait()? {
            if fd == listener.as_raw_fd() {
                while let Ok((stream, _)) = listener.accept() {
                    poller.add(&stream)?;
                    clients.insert(stream.as_raw_fd(), stream);
                }
            } else if let Some(mut stream) = clients.remove(&fd) { // dropping closes it and leaves epoll
                stream.read_exact(&mut [0; 3])?;
                stream.write_all(b"ok")?;
                served += 1;
            }
        }
    }
    println!("served {served}, the clients got {} bytes", client.join().unwrap()?);
    Ok(())
}
```

```text
served 50, the clients got 100 bytes
```

1. Список наблюдения живёт в ядре, дескриптор добавляют один раз.
2. `epoll_wait` спит, пока не готов хоть один, и возвращает только готовые.
3. Закрытие дескриптора убирает его из списка.

Упрощение: `read_exact` на соединении здесь ждёт. Настоящий сервер ставит `set_nonblocking`, хранит недочитанное для каждого клиента и возвращается к ожиданию при `WouldBlock`. Именно это состояние и хранит `async fn`; `tokio` построен на crate `mio`, а тот — на epoll.

| Система | Средство |
|---|---|
| Linux | `epoll`, `io_uring` |
| macOS, BSD | `kqueue` |
| Windows | IOCP |

**По уровню** (по умолчанию): напоминает, пока данные есть. **По фронту** (`EPOLLET`): один раз при появлении — надо читать до `WouldBlock`, иначе соединение замрёт.

## Запись в закрытое соединение

```rust
use std::{io::Write, net::{TcpListener, TcpStream}};

fn main() {
    let listener = TcpListener::bind("127.0.0.1:0").unwrap();
    let mut client = TcpStream::connect(listener.local_addr().unwrap()).unwrap();
    drop(listener.accept().unwrap()); // the other side hung up
    std::thread::sleep(std::time::Duration::from_millis(50));
    println!("{:?}", client.write(b"first")); // accepted by the kernel, but nobody will read it
    std::thread::sleep(std::time::Duration::from_millis(50));
    println!("{:?}", client.write(b"second").map_err(|e| e.kind()));
}
```

```text
Ok(5)
Err(BrokenPipe)
```

Первая запись удалась: ядро приняло байты, а ответ «здесь никого нет» пришёл позже. **Успех `write` не значит, что данные получены** — нужен ответ на уровне протокола.

В C вторая запись убила бы процесс сигналом `SIGPIPE`. Rust этот сигнал выключает при запуске и отдаёт ошибку. Поэтому же `программа | head` в Rust паникует в `println!`, если не обработать `BrokenPipe`.

## Справочник вызовов

| Вызов | В Rust |
|---|---|
| `openat`, `read`, `write`, `close` | `File`, `OwnedFd` |
| `pread`, `pwrite` | `FileExt` |
| `fsync`, `fdatasync` | `sync_all`, `sync_data` |
| `mmap`, `munmap`, `madvise` | `memmap2` |
| `clone`, `futex` | `thread`, `Mutex` |
| `fork` + `execve` | `Command` |
| `flock` | `File::lock`, `File::try_lock` |
| `sendfile`, `copy_file_range` | `io::copy` выберет сам |

Посмотреть вызовы программы: `strace -f -e trace=file,network ./program`.

## Подвохи

- **`fork` в программе с потоками**: в потомке останется один поток, а чужие замки — закрыты навсегда. До `exec` можно только простейшие вызовы (`pre_exec`).
- **Повтор `close` после ошибки** на Linux закроет чужой дескриптор с тем же номером.
- **`O_APPEND`** пишет в конец неделимо на местной файловой системе, на NFS — нет.
- **Блокировка файла** добровольна: кто не спрашивает, тому она не мешает.
- **Время изменения файла** — не признак того, что содержимое записано.
- **`sync_data`** не пишет время изменения, но новый размер пишет.

## Вопросы с собеседований

<details>
<summary>Что такое файловый дескриптор?</summary>


Номер в таблице открытых файлов процесса.


</details>

<details>
<summary>Почему `errno` читают сразу?</summary>


Следующий вызов, даже внутри библиотеки, его перезапишет.


</details>

<details>
<summary>Данные после `write` переживут падение программы? Сервера?</summary>


Программы — да, сервера — только после `fsync`.


</details>

<details>
<summary>Как заменить файл без риска?</summary>


Временный, `fsync`, `rename`, `fsync` папки.


</details>

<details>
<summary>Чем опасен `mmap`?</summary>


Чужая запись нарушает `&[u8]`, укорачивание — `SIGBUS`.


</details>

<details>
<summary>Зачем `pread`?</summary>


Не трогает общую позицию: можно из нескольких потоков.


</details>

<details>
<summary>Чем `epoll` лучше `poll`?</summary>


Список в ядре, возвращаются лишь готовые.


</details>

<details>
<summary>Уровень против фронта?</summary>


Напоминает каждый раз против одного раза при изменении.


</details>

<details>
<summary>Почему первая запись в закрытый сокет удалась?</summary>


Ядро приняло в буфер, отказ пришёл позже.


</details>

<details>
<summary>Чем отличаются `OwnedFd` и `BorrowedFd`?</summary>


Первый закроет в `Drop`, второй — заём со временем жизни.


</details>

## Чек-лист code review

- Дескрипторы — в `OwnedFd` или типе на нём.
- `errno` прочитан первым делом, `EINTR` повторяется.
- «Готово» говорят после `fsync`.
- Замена файла — через `rename` в той же папке.
- У каждого `mmap` объяснено, кто ещё пишет в файл.
- Ошибка `fsync` не повторяется вслепую.

## Связанные материалы

- [Вызов C](../04-ffi/overview.ru.md)
- [Lock-free структуры](../09-lock-free/overview.ru.md)
- [Журнал и восстановление в базах данных](../../../databases-internals/modules/04-wal-and-recovery/overview.ru.md)
- [Асинхронность в Rust](../../../rust-async/modules/01-futures-and-executor/overview.ru.md)

## Источники

- [epoll(7)](https://man7.org/linux/man-pages/man7/epoll.7.html)
- [rustix](https://docs.rs/rustix/latest/rustix/)
- [PostgreSQL: fsync errors](https://wiki.postgresql.org/wiki/Fsync_Errors)
