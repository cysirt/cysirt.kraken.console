# cysirt.kraken.console

Windows forensic data collector for the command line. CYSIRT Kraken gathers live response and triage data from a running Windows system for digital forensics and incident response (DFIR): network connections, processes, persistence, execution artifacts, event logs and the USN journal. It runs as a single executable without installation, from a USB stick, a network share, a script or a remote shell.

## Download

Get the executable from the [latest release](https://github.com/cysirt/cysirt.kraken.release/releases/latest).

## What it collects

19 data sets, in the order of volatility (RFC 3227):

- **Network and processes:** TCP connections, UDP endpoints, running processes with their command lines and loaded modules, DNS cache, network configuration (adapters, routes, neighbor cache, hosts file, proxies, shares), logon sessions
- **System:** Windows services, kernel drivers, local user accounts, security configuration (Microsoft Defender, Windows Firewall), USB devices, auto-start entries (Run keys, Winlogon, startup folders, scheduled tasks, WMI subscriptions, PowerShell profiles, BITS jobs, browser extensions)
- **Execution traces:** Application Compatibility Cache (ShimCache), AmCache, Prefetch
- **Activity:** user activity (started programs, Run dialog, recent files, Remote Desktop targets, PowerShell history), browser history (Chrome, Edge, Brave, Vivaldi, Opera, Firefox), Windows Event Log (including Sysmon), NTFS USN journal

Referenced files are described with MD5, SHA-1, SHA-256 and SHA-512 hashes, entropy, version information, PE header data and their Authenticode signature. Large data sets can be limited to the last days.

## Output

An SQLite database, one JSON file, or one JSON file per data set. Several formats can be written at once, optionally compressed. The output also lists for every data set whether it was collected, empty, failed or not selected.

Command lines and the PowerShell history can contain passwords, so protect the output accordingly.

## Usage

Run as administrator for complete results:

```powershell
.\cysirt.kraken.console.exe collect --all --output-directory E:\cases\host01 --log-file E:\cases\host01\kraken.log
```

`collect --help` lists all data sets and options.

## Requirements

64-bit Windows 10, Windows 11, Windows Server 2016 and later (x64 executable) or 32-bit Windows 10 (x86 executable). The executable is self-contained, so no .NET installation is needed.

## Related projects

- [cysirt.kraken.release](https://github.com/cysirt/cysirt.kraken.release): downloads
- [cysirt.kraken.ui](https://github.com/cysirt/cysirt.kraken.ui): UI edition
- [cysirt.kraken.core](https://github.com/cysirt/cysirt.kraken.core): collection engine
- [cysirt.foundation](https://github.com/cysirt/cysirt.foundation): base library

## License

MIT License, see [LICENSE](LICENSE).
