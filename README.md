# CertBlocker-Lite

Минимальная версия [CertBlocker](https://github.com/1565gfd/CertBlocker), для работы которой не требуются права администратора. Программа предоставляет простое окно для блокировки сертификата из файла, просмотра списка заблокированных сертификатов и их разблокировки. Изменения вносятся в хранилище `CurrentUser\\Disallowed`; повышение прав через UAC не требуется.

![platform](https://img.shields.io/badge/platform-Windows%207–11-0078D6?logo=windows&logoColor=white)
![framework](https://img.shields.io/badge/.NET%20Framework-4.x-512BD4)
![admin](https://img.shields.io/badge/admin-not%20required-2ECC71)
![license](https://img.shields.io/badge/license-MIT-2ECC71)

> **Версия RU/EN.** Это модификация оригинального [CertBlocker-Lite](https://github.com/1565gfd/CertBlocker-Lite) v1.0.1 (коммит `e1ebf16`): добавлено переключение языка интерфейса между русским и английским. Работа с сертификатами не менялась.

## Возможности

- Интерфейс на русском и английском с переключением без перезапуска.
- Блокировка сертификата из файла (`.cer`, `.crt`, `.der`, `.pem`).
- Просмотр списка заблокированных сертификатов и их разблокировка.

## Инструкция

1. **Запуск.** Скачайте сборку из Releases и откройте `CertBlockerLite.exe`. Права администратора не требуются.
2. **Блокировка.** Выберите блокировку сертификата из файла, укажите `.cer`, `.crt`, `.der` или `.pem`, проверьте выбранный сертификат и подтвердите действие.
3. **Просмотр.** Откройте список заблокированных сертификатов и найдите нужную запись.
4. **Разблокировка.** Выберите запись и выполните разблокировку.
5. **Область действия.** Сертификат добавляется в `CurrentUser\Disallowed`; изменение действует только для текущего пользователя. Lite — минимальная редакция с базовыми функциями блокировки и разблокировки.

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

## Язык интерфейса

- При запуске язык выбирается по языку интерфейса Windows: русский — для русской системы, английский — для остальных.
- Переключить язык можно в любой момент в списке «Русский / English» справа от кнопок в верхней части окна.
- Язык можно задать параметром запуска: `CertBlockerLite.exe --lang=en` или `CertBlockerLite.exe --lang=ru` (например, в свойствах ярлыка).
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

> **Unofficial English documentation / Неофициальная английская документация.** The English version has not been officially released. / Англоязычная версия ещё не выпущена официально.


# CertBlocker-Lite

A minimal edition of [CertBlocker](https://github.com/1565gfd/CertBlocker) that does not require administrator privileges. It provides a simple window for blocking a certificate from a file, viewing the list of blocked certificates, and unblocking them. Changes are made in the `CurrentUser\\Disallowed` store; UAC elevation is not required.

> **RU/EN edition.** This is a modification of the original [CertBlocker-Lite](https://github.com/1565gfd/CertBlocker-Lite) v1.0.1 (commit `e1ebf16`) that adds switching of the interface language between Russian and English. Certificate handling is unchanged.

## Features

- Russian and English interface, switchable without a restart.
- Block a certificate from a file (`.cer`, `.crt`, `.der`, `.pem`).
- View the list of blocked certificates and unblock them.

## Usage

1. **Launch.** Download the build from Releases and open `CertBlockerLite.exe`. Administrator privileges are not required.
2. **Block.** Choose the block-from-file action, select a `.cer`, `.crt`, `.der`, or `.pem` file, verify the certificate, and confirm.
3. **View.** Open the blocked certificates list and locate the intended entry.
4. **Unblock.** Select the entry and use the unblock action.
5. **Scope.** The certificate is added to `CurrentUser\Disallowed`, affecting only the current Windows user. Lite is the minimal edition with basic blocking and unblocking features.

**Safety:** Verify certificates before blocking them. An unknown entry may affect access to websites and applications. Some programs use their own certificate stores.

**Troubleshooting:** Check the file format and integrity, restart the target application, and verify that it uses the Windows certificate store.

## Requirements

- Windows 7–11.
- .NET Framework 4.x (included with Windows).

## Build

Run the following command in PowerShell from the project root directory:

```powershell
powershell -ExecutionPolicy Bypass -File .\\build.ps1
```

## Interface language

- At startup the language follows the Windows display language: Russian on a Russian system, English otherwise.
- The language can be switched at any time with the "Русский / English" list to the right of the buttons at the top of the window.
- The language can also be set with a launch parameter: `CertBlockerLite.exe --lang=en` or `CertBlockerLite.exe --lang=ru` (for example, in a shortcut's properties).
- The choice is not remembered between launches: the application writes no settings to the registry or to files.
- The system file picker and Windows error messages appear in the system language.

## Integrity verification

To calculate the file's SHA-256 hash, run:

```powershell
Get-FileHash -Algorithm SHA256 .\\CertBlockerLite.exe
```

The hash published in the original repository refers to the official **v1.0.1** release and does not match this modified build.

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
