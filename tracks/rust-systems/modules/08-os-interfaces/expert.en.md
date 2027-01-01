---
title: "08 · OS interfaces: expert"
lang: en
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

# 08 · OS interfaces: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~50 min

## epoll: one thread and thousands of connections

A thread per connection is simple, but ten thousand threads are dear. The kernel can say **which** of the descriptors are ready:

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

1. The watch list lives in the kernel, a descriptor is added once.
2. `epoll_wait` sleeps until at least one is ready and returns only the ready ones.
3. Closing a descriptor removes it from the list.

A simplification: `read_exact` on a connection waits here. A real server sets `set_nonblocking`, keeps the unfinished part for every client and returns to waiting on `WouldBlock`. This is exactly the state that an `async fn` keeps; `tokio` is built on the crate `mio`, and that one on epoll.

| System | Means |
|---|---|
| Linux | `epoll`, `io_uring` |
| macOS, BSD | `kqueue` |
| Windows | IOCP |

**Level-triggered** (the default): it reminds while there are data. **Edge-triggered** (`EPOLLET`): once when they appear, so one has to read until `WouldBlock`, otherwise the connection freezes.

## Writing to a closed connection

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

The first write succeeded: the kernel accepted the bytes, and the answer "nobody is here" came later. **A success of `write` does not mean that the data were received**: an answer at the level of the protocol is needed.

In C the second write would kill the process with the signal `SIGPIPE`. Rust turns this signal off at the start and gives an error. For the same reason `program | head` in Rust panics in `println!` unless `BrokenPipe` is handled.

## Reference of calls

| Call | In Rust |
|---|---|
| `openat`, `read`, `write`, `close` | `File`, `OwnedFd` |
| `pread`, `pwrite` | `FileExt` |
| `fsync`, `fdatasync` | `sync_all`, `sync_data` |
| `mmap`, `munmap`, `madvise` | `memmap2` |
| `clone`, `futex` | `thread`, `Mutex` |
| `fork` + `execve` | `Command` |
| `flock` | `File::lock`, `File::try_lock` |
| `sendfile`, `copy_file_range` | `io::copy` chooses itself |

To see the calls of a program: `strace -f -e trace=file,network ./program`.

## Gotchas

- **`fork` in a program with threads**: one thread is left in the child, and the locks of others are closed forever. Before `exec` only the simplest calls are allowed (`pre_exec`).
- **Repeating `close` after an error** on Linux closes someone else's descriptor with the same number.
- **`O_APPEND`** writes to the end indivisibly on a local file system, on NFS it does not.
- **A file lock** is voluntary: it does not hinder those who do not ask.
- **The modification time of a file** is not a sign that the contents were written.
- **`sync_data`** does not write the modification time, but it does write the new size.

## Interview questions

<details>
<summary>What is a file descriptor?</summary>


A number in the table of open files of a process.


</details>

<details>
<summary>Why is `errno` read at once?</summary>


The next call, even inside a library, overwrites it.


</details>

<details>
<summary>Do data after `write` survive a crash of the program? Of the server?</summary>


Of the program yes, of the server only after `fsync`.


</details>

<details>
<summary>How to replace a file without risk?</summary>


A temporary one, `fsync`, `rename`, `fsync` of the folder.


</details>

<details>
<summary>What is dangerous about `mmap`?</summary>


Someone's write breaks a `&[u8]`, cutting gives `SIGBUS`.


</details>

<details>
<summary>Why `pread`?</summary>


It does not touch the common position: several threads may use it.


</details>

<details>
<summary>How is `epoll` better than `poll`?</summary>


The list is in the kernel, only the ready ones are returned.


</details>

<details>
<summary>Level against edge?</summary>


It reminds every time against once at a change.


</details>

<details>
<summary>Why did the first write to a closed socket succeed?</summary>


The kernel accepted it into a buffer, the refusal came later.


</details>

<details>
<summary>How do `OwnedFd` and `BorrowedFd` differ?</summary>


The first closes in `Drop`, the second is a borrow with a lifetime.


</details>

## Code review checklist

- Descriptors are in an `OwnedFd` or a type on it.
- `errno` is read first, `EINTR` is repeated.
- "Done" is said after `fsync`.
- A file is replaced through `rename` in the same folder.
- Every `mmap` explains who else writes to the file.
- An `fsync` error is not repeated blindly.

## Related materials

- [Calling C](../04-ffi/overview.en.md)
- [Lock-free structures](../09-lock-free/overview.en.md)
- [The log and recovery in databases](../../../databases-internals/modules/04-wal-and-recovery/overview.en.md)
- [Asynchrony in Rust](../../../rust-async/modules/01-futures-and-executor/overview.en.md)

## Sources

- [epoll(7)](https://man7.org/linux/man-pages/man7/epoll.7.html)
- [rustix](https://docs.rs/rustix/latest/rustix/)
- [PostgreSQL: fsync errors](https://wiki.postgresql.org/wiki/Fsync_Errors)
