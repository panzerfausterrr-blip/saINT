# saininit

A small .NET 11 init process for supervising a single main process inside a Linux container or PID namespace.

## Build

```sh
dotnet build -c Release
```

Self-contained Linux publish:

```sh
dotnet publish -c Release -r linux-x64 --self-contained true
dotnet publish -c Release -r linux-arm64 --self-contained true
```

The output is written to `bin/Release/net11.0/<RID>/publish/saininit`. The .NET runtime is included. Linux targets also require the `setsid` command from `util-linux`. The Linux ARM64 build targets glibc-based Linux, not Android/Termux's Bionic environment.

## Usage

```sh
exec /path/to/saininit [--grace-period 10] -- /path/to/program arg1 arg2
```

The init starts the main command in a new session and process group with `setsid`. It forwards `SIGHUP`, `SIGINT`, `SIGQUIT`, `SIGTERM`, `SIGCONT`, and `SIGWINCH` to that process group. It reaps exited children with `waitpid(-1)`. When the main process exits, the remaining processes in its group receive `SIGTERM`; after the grace period, they receive `SIGKILL`. The init exits with the main process's exit code.

When it is not running as PID 1, the program tries to register as a Linux child subreaper so orphaned descendants can be adopted. Descendants that create a separate session or process group are outside the forwarded signal group.

This is a minimal process supervisor for a single container application. Do not use it as the host operating system's system init.
