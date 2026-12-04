# CertBlocker-Lite

Минимальная версия [CertBlocker](https://github.com/1565gfd/CertBlocker), для работы которой не требуются права администратора. Программа предоставляет простое окно для блокировки сертификата из файла, просмотра списка заблокированных сертификатов и их разблокировки. Изменения вносятся в хранилище `CurrentUser\\Disallowed`; повышение прав через UAC не требуется.

![platform](https://img.shields.io/badge/platform-Windows%207–11-0078D6?logo=windows&logoColor=white)
![framework](https://img.shields.io/badge/.NET%20Framework-4.x-512BD4)
![admin](https://img.shields.io/badge/admin-not%20required-2ECC71)
![license](https://img.shields.io/badge/license-MIT-2ECC71)

## Возможности

- Блокировка сертификата из файла (`.cer`, `.crt`, `.der`, `.pem`).
- Просмотр списка заблокированных сертификатов и их разблокировка.

## Требования

- Windows 7–11.
- .NET Framework 4.x (входит в состав Windows).

## Сборка

Выполните команду в PowerShell из корневой папки проекта:

```powershell
powershell -ExecutionPolicy Bypass -File .\\build.ps1
```

## Проверка целостности

Чтобы вычислить SHA-256 хеш файла, выполните:

```powershell
Get-FileHash -Algorithm SHA256 .\\CertBlockerLite.exe
```

SHA-256 релиза **v1.0.1**:

```
8838EF8D037DE8232F7A0526877323A24C640C207644FC191B814FB3A981A2C8
```

## Примечания

- Приложение не подписано сертификатом разработчика. При первом запуске Windows SmartScreen может показать предупреждение.
- Для запуска необходимо, чтобы в системе было разрешено выполнение файлов `.exe`. Если действуют политики AppLocker или SRP, запуск сторонних программ может быть заблокирован.

## Другие версии

- [CertBlocker](https://github.com/1565gfd/CertBlocker) — системная версия; требуются права администратора.
- [CertBlocker-NoAdmin](https://github.com/1565gfd/CertBlocker-NoAdmin) — версия для текущего пользователя; права администратора не требуются.
- [CertBlocker-Lite](https://github.com/1565gfd/CertBlocker-Lite) — минимальная версия без прав администратора.

## Отказ от ответственности

Программа предоставляется «как есть», без каких-либо явных или подразумеваемых гарантий. Автор не несёт ответственности за действия пользователей при работе с программой, включая её ненадлежащее использование, изменение настроек доверия к сертификатам, перебои в работе служб, проблемы безопасности, потерю данных и любые другие последствия — в максимально допустимой применимым законодательством степени. Пользователь самостоятельно отвечает за понимание принципов работы программы и наличие полномочий на её использование в соответствующих системах. Ничто в этом отказе от ответственности не исключает и не ограничивает ответственность в случаях, когда такое исключение или ограничение запрещено применимым законодательством.

## Лицензия

[MIT](LICENSE)

---

## English version

# CertBlocker-Lite

A minimal edition of [CertBlocker](https://github.com/1565gfd/CertBlocker) that does not require administrator privileges. It provides a simple window for blocking a certificate from a file, viewing the list of blocked certificates, and unblocking them. Changes are made in the `CurrentUser\\Disallowed` store; UAC elevation is not required.

## Features

- Block a certificate from a file (`.cer`, `.crt`, `.der`, `.pem`).
- View the list of blocked certificates and unblock them.

## Requirements

- Windows 7–11.
- .NET Framework 4.x (included with Windows).

## Build

Run the following command in PowerShell from the project root directory:

```powershell
powershell -ExecutionPolicy Bypass -File .\\build.ps1
```

## Integrity verification

To calculate the file's SHA-256 hash, run:

```powershell
Get-FileHash -Algorithm SHA256 .\\CertBlockerLite.exe
```

SHA-256 for release **v1.0.1**:

```
8838EF8D037DE8232F7A0526877323A24C640C207644FC191B814FB3A981A2C8
```

## Notes

- The application is not signed with a developer certificate. Windows SmartScreen may display a warning on first launch.
- Execution of `.exe` files must be permitted by the system. If AppLocker or Software Restriction Policies (SRP) are enforced, launching third-party applications may be blocked.

## Other editions

- [CertBlocker](https://github.com/1565gfd/CertBlocker) — system-wide edition; administrator privileges are required.
- [CertBlocker-NoAdmin](https://github.com/1565gfd/CertBlocker-NoAdmin) — current-user edition; administrator privileges are not required.
- [CertBlocker-Lite](https://github.com/1565gfd/CertBlocker-Lite) — minimal edition without administrator privileges.

## Disclaimer

This software is provided **"as is"**, without warranty of any kind, express or implied. The author is not responsible for actions taken by users with this software, including improper use, changes to certificate trust settings, service interruptions, security issues, data loss, or other consequences, to the maximum extent permitted by applicable law. Users are responsible for ensuring that they understand the software's operation and have the authority to use it on the systems concerned. Nothing in this disclaimer excludes or limits liability where such exclusion or limitation is prohibited by applicable law.

## License

[MIT](LICENSE)
