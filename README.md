# CertBlocker-Lite

> **Подробное руководство:** [Открыть пошаговую инструкцию по блокировке и разблокировке сертификатов](docs/USER_GUIDE_RU.md).

Минимальная версия [CertBlocker](https://github.com/1565gfd/CertBlocker), для работы которой не требуются права администратора. Программа предоставляет простое окно для блокировки сертификата из файла, просмотра списка заблокированных сертификатов и их разблокировки. Изменения вносятся в хранилище `CurrentUser\\Disallowed`; повышение прав через UAC не требуется.

![platform](https://img.shields.io/badge/platform-Windows%207–11-0078D6?logo=windows&logoColor=white)
![framework](https://img.shields.io/badge/.NET%20Framework-4.x-512BD4)
![admin](https://img.shields.io/badge/admin-not%20required-2ECC71)
![license](https://img.shields.io/badge/license-MIT-2ECC71)

## Возможности

- Блокировка сертификата из файла (`.cer`, `.crt`, `.der`, `.pem`).
- Просмотр списка заблокированных сертификатов и их разблокировка.


## Инструкция

Интерфейс приложения в настоящее время отображается на русском языке. Выполните следующие действия, ориентируясь на указанные ниже названия кнопок.

1. **Запуск.** Скачайте сборку из Releases и откройте `CertBlockerLite.exe`. Права администратора не требуются.
2. **Поиск сертификата.** Найдите в окне приложения список заблокированных сертификатов.
3. **Выбор сертификата.** Нажмите на сертификат, который хотите разблокировать, и проверьте его имя.
4. **Разблокировка.** Нажмите кнопку `Разблокировать выбранный`. Если появится диалоговое окно с запросом подтверждения, подтвердите действие.
5. **Область действия.** Сертификат удаляется из `CurrentUser\Disallowed`; изменение применяется только к текущему пользователю. Lite предоставляет основные функции блокировки и разблокировки.

**Важно:** проверяйте сертификат перед блокировкой. Неизвестная запись может повлиять на доступ к сайтам и приложениям. Некоторые программы используют собственные хранилища сертификатов.

**Если что-то не работает:** проверьте формат и целостность файла, перезапустите целевое приложение и убедитесь, что оно использует хранилище Windows.

## Требования

- Windows 7–11.
- .NET Framework 4.x (входит в состав Windows).

## Сборка

Выполните команду в PowerShell из корневой папки проекта:

```powershell
powershell -ExecutionPolicy Bypass -File .\\build.ps1
```

- Выбор не сохраняется между запусками: программа не записывает настройки ни в реестр, ни в файлы.
- Системный диалог выбора файла и тексты ошибок Windows отображаются на языке системы.

## Проверка целостности

Чтобы вычислить SHA-256 хеш файла, выполните:

```powershell
Get-FileHash -Algorithm SHA256 .\\CertBlockerLite.exe
```

Хеш, опубликованный в оригинальном репозитории, относится к официальному релизу **v1.0.1** и с этой модифицированной сборкой не совпадает.

## Примечания

- Приложение не подписано сертификатом разработчика. При первом запуске Windows SmartScreen может показать предупреждение.
- Для запуска необходимо, чтобы в системе было разрешено выполнение файлов `.exe`. Если действуют политики AppLocker или SRP, запуск сторонних программ может быть заблокирован.

## Другие редакции

- [CertBlocker](https://github.com/1565gfd/CertBlocker) — системная редакция; для изменения системного хранилища нужны права администратора.
- [CertBlocker-NoAdmin](https://github.com/1565gfd/CertBlocker-NoAdmin) — редакция для текущего пользователя с поиском установленных сертификатов.

## Отказ от ответственности

Программа предоставляется «как есть», без каких-либо явных или подразумеваемых гарантий. Автор не несёт ответственности за действия пользователей при работе с программой, включая её ненадлежащее использование, изменение настроек доверия к сертификатам, перебои в работе служб, проблемы безопасности, потерю данных и любые другие последствия — в максимально допустимой применимым законодательством степени. Пользователь самостоятельно отвечает за понимание принципов работы программы и наличие полномочий на её использование в соответствующих системах. Ничто в этом отказе от ответственности не исключает и не ограничивает ответственность в случаях, когда такое исключение или ограничение запрещено применимым законодательством.

## Лицензия

[MIT](LICENSE)

---

## English translation

A minimal edition of [CertBlocker](https://github.com/1565gfd/CertBlocker) that does not require administrator privileges. It provides a simple window for blocking a certificate from a file, viewing blocked certificates, and unblocking them. Changes are made in the `CurrentUser\\Disallowed` store; UAC elevation is not required.

## Features

- Block certificates from files (`.cer`, `.crt`, `.der`, `.pem`).
- View the list of blocked certificates and unblock them.

## Instructions

The application interface is currently displayed in Russian. Follow these steps using the Russian button names shown below.

1. **Launch.** Download the package from Releases and open `CertBlockerLite.exe`. Administrator privileges are not required.
2. **Block a certificate.** Click `Заблокировать из файла…`, select a certificate file (`.cer`, `.crt`, `.der`, or `.pem`), and wait for the status message.
3. **Check the list.** Make sure the certificate appears in the list. Click `Обновить` if necessary.
4. **Unblock a certificate.** Select the entry, verify its name and thumbprint, and click `Разблокировать выбранный`. If a confirmation dialog appears, verify the selected entry before confirming.
5. **Scope.** Blocking adds the certificate to `CurrentUser\\Disallowed`; unblocking removes it from that store. The change applies only to the current Windows user.
## Safety and troubleshooting

Do not block certificates whose purpose you do not understand. An incorrect change can affect websites and applications used by the current Windows user. Some applications use their own certificate stores. If a file cannot be opened, verify its format and integrity; if an application does not reflect the change, restart it and check which certificate store it uses.

## Requirements

- Windows 7–11.
- .NET Framework 4.x (included with Windows).

## Build

Run this command in PowerShell from the project root:

```powershell
powershell -ExecutionPolicy Bypass -File .\\build.ps1
```

## Integrity check

To calculate the file's SHA-256 hash, run:

```powershell
Get-FileHash -Algorithm SHA256 .\\CertBlockerLite.exe
```

The hash published in the original repository belongs to the official **v1.0.1** release and does not match this modified build.

## Notes

- The application is not signed with a developer certificate. Windows SmartScreen may display a warning on first launch.
- Execution of `.exe` files must be allowed by the system. If AppLocker or Software Restriction Policies (SRP) are enforced, launching third-party applications may be blocked.

## Other editions

- [CertBlocker](https://github.com/1565gfd/CertBlocker) — system-wide edition; administrator privileges are required to modify the system store.
- [CertBlocker-NoAdmin](https://github.com/1565gfd/CertBlocker-NoAdmin) — current-user edition with installed-certificate search.

## Disclaimer

This software is provided "as is", without express or implied warranties. To the maximum extent permitted by applicable law, the author is not responsible for improper use, changes to certificate trust settings, service interruptions, security issues, data loss, or other consequences resulting from use of the software. Users are responsible for understanding how the software works and ensuring they have the authority to use it on the relevant systems. Nothing in this disclaimer excludes or limits liability where such exclusion or limitation is prohibited by applicable law.

## License

[MIT](LICENSE)
