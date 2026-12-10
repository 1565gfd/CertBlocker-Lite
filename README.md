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

## Подробная инструкция по использованию

### 1. Подготовка и запуск
1. Скачайте сборку из раздела Releases этого репозитория.
2. Если для релиза опубликован SHA-256, сравните его с хешем скачанного файла.
3. Запустите `CertBlockerLite.exe`. Права администратора и подтверждение UAC не требуются.

### 2. Блокировка сертификата
1. Подготовьте файл сертификата в формате `.cer`, `.crt`, `.der` или `.pem`.
2. В окне программы выберите действие блокировки сертификата из файла.
3. Укажите файл и проверьте, что выбрали нужный сертификат.
4. Подтвердите операцию.
5. Сертификат будет добавлен в `CurrentUser\Disallowed` и станет недоверенным для текущего пользователя Windows.

### 3. Просмотр заблокированных сертификатов
Откройте список заблокированных сертификатов. Перед любыми действиями внимательно проверьте запись и её отпечаток (thumbprint), если он доступен.

### 4. Разблокировка
1. Найдите нужный сертификат в списке заблокированных.
2. Убедитесь, что это именно та запись, которую требуется удалить из списка недоверенных.
3. Используйте действие разблокировки.
4. Проверьте результат в обновлённом списке.

### 5. Область действия и ограничения
- Lite — минимальная версия: она предназначена для блокировки сертификата из файла, просмотра заблокированных сертификатов и их разблокировки.
- Изменения вносятся только в `CurrentUser\Disallowed`; другие учётные записи Windows не затрагиваются.
- Программа не требует административных прав.
- В этой версии нет описанного в полной версии поиска установленных корневых сертификатов и экспорта сертификатов.
- Приложения, использующие собственное хранилище сертификатов, могут не учитывать системную запись. Firefox может использовать отдельное хранилище.

### 6. Меры предосторожности
Не блокируйте неизвестные сертификаты и не удаляйте записи без проверки. Блокировка может повлиять на доступ к сайтам и приложениям текущего пользователя. Убедитесь, что у вас есть разрешение управлять сертификатами этой учётной записи.

### 7. Решение проблем
- **Файл не открывается:** проверьте расширение, формат и целостность сертификата.
- **Список пуст:** проверьте, что сертификат ранее был добавлен именно для текущего пользователя.
- **Блокировка не повлияла на приложение:** перезапустите приложение и проверьте, какое хранилище сертификатов оно использует.
- **EXE не запускается:** проверьте совместимость Windows, .NET Framework 4.x и системные политики AppLocker/SRP.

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

# CertBlocker-Lite

A minimal edition of [CertBlocker](https://github.com/1565gfd/CertBlocker) that does not require administrator privileges. It provides a simple window for blocking a certificate from a file, viewing the list of blocked certificates, and unblocking them. Changes are made in the `CurrentUser\\Disallowed` store; UAC elevation is not required.

> **RU/EN edition.** This is a modification of the original [CertBlocker-Lite](https://github.com/1565gfd/CertBlocker-Lite) v1.0.1 (commit `e1ebf16`) that adds switching of the interface language between Russian and English. Certificate handling is unchanged.

## Features

- Russian and English interface, switchable without a restart.
- Block a certificate from a file (`.cer`, `.crt`, `.der`, `.pem`).
- View the list of blocked certificates and unblock them.

## Detailed Usage Guide

### 1. Preparation and launch
1. Download the build from this repository's Releases page.
2. If a SHA-256 checksum is published for the release, compare it with the downloaded file.
3. Run `CertBlockerLite.exe`. Administrator privileges and UAC confirmation are not required.

### 2. Block a certificate
1. Prepare a certificate file in `.cer`, `.crt`, `.der`, or `.pem` format.
2. In the application, choose the action for blocking a certificate from a file.
3. Select the file and verify that it is the intended certificate.
4. Confirm the operation.
5. The certificate will be added to `CurrentUser\Disallowed` and marked as untrusted for the current Windows user.

### 3. View blocked certificates
Open the list of blocked certificates. Before taking action, carefully verify the entry and its thumbprint, if available.

### 4. Unblock a certificate
1. Locate the intended certificate in the blocked list.
2. Make sure it is the exact entry you want to remove from the untrusted store.
3. Use the unblock action.
4. Check the updated list to verify the result.

### 5. Scope and limitations
- Lite is the minimal edition. It is intended for blocking a certificate from a file, viewing blocked certificates, and unblocking them.
- Changes are made only in `CurrentUser\Disallowed`; other Windows accounts are not affected.
- Administrator privileges are not required.
- This edition does not include the installed-root-certificate search and certificate export features described for the full edition.
- Applications using their own certificate stores may not observe the system entry. Firefox may use a separate store.

### 6. Safety precautions
Do not block unknown certificates or remove entries without checking them. Blocking may affect access to websites and applications for the current user. Make sure you are authorized to manage certificates in this account.

### 7. Troubleshooting
- **The file cannot be opened:** verify the extension, certificate format, and file integrity.
- **The list is empty:** check whether the certificate was previously added for the current user.
- **Blocking has no effect on an application:** restart it and check which certificate store it uses.
- **The EXE will not start:** check Windows compatibility, .NET Framework 4.x, and AppLocker/SRP execution policies.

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
