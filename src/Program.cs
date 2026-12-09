// CertBlocker Lite - минимальная версия без прав администратора.
// Блокирует сертификат из файла через CurrentUser\Disallowed (без UAC и Настроек).
// Интерфейс на двух языках (русский / английский), переключается на лету.
using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Windows.Forms;

namespace CertBlockerLite
{
    static class Program
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool SetDefaultDllDirectories(uint f);
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool SetDllDirectory(string p);

        [STAThread]
        static void Main(string[] args)
        {
            try { SetDefaultDllDirectories(0x800); } catch { }
            try { SetDllDirectory(string.Empty); } catch { }
            I18n.Set(I18n.Detect(args));
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LiteForm());
        }
    }

    enum Lang { Ru, En }

    static class I18n
    {
        public static Lang Current = Lang.Ru;

        // Язык при запуске: параметр --lang=ru|en (или /lang:en), иначе язык
        // интерфейса Windows. Выбор намеренно нигде не сохраняется: программа
        // не пишет в систему ничего, кроме хранилища Disallowed.
        public static Lang Detect(string[] args)
        {
            foreach (var a in args)
            {
                var s = a.TrimStart('-', '/').ToLowerInvariant();
                if (s == "lang=ru" || s == "lang:ru") return Lang.Ru;
                if (s == "lang=en" || s == "lang:en") return Lang.En;
            }
            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ru" ? Lang.Ru : Lang.En;
        }

        public static void Set(Lang lang)
        {
            Current = lang;
            // Тексты исключений .NET попадают в строку состояния; так они
            // будут на выбранном языке, если он установлен в системе.
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(lang == Lang.Ru ? "ru-RU" : "en-US");
        }
    }

    // Строка интерфейса сразу на обоих языках: пропустить перевод нельзя —
    // конструктор требует оба варианта.
    sealed class Str
    {
        readonly string ru, en;

        public Str(string ru, string en) { this.ru = ru; this.en = en; }

        public override string ToString() { return I18n.Current == Lang.Ru ? ru : en; }

        public string Format(params object[] args) { return string.Format(ToString(), args); }

        public static implicit operator string(Str s) { return s.ToString(); }
    }

    static class T
    {
        public static readonly Str Header = new Str(
            "Блокировка сертификатов без прав администратора (для текущего пользователя).",
            "Block certificates without administrator rights (for the current user).");
        public static readonly Str LangName = new Str("Язык интерфейса", "Interface language");
        public static readonly Str BtnAdd = new Str("Заблокировать из файла…", "Block from file…");
        public static readonly Str BtnRefresh = new Str("Обновить", "Refresh");
        public static readonly Str BtnRemove = new Str("Разблокировать выбранный", "Unblock selected");
        public static readonly Str ColCert = new Str("Заблокированный сертификат", "Blocked certificate");
        public static readonly Str ColThumbprint = new Str("Отпечаток", "Thumbprint");

        public static readonly Str StBlockedCount = new Str("Заблокировано: {0}", "Blocked: {0}");
        public static readonly Str StBlocked = new Str("Заблокировано: {0}", "Blocked: {0}");
        public static readonly Str StAlreadyBlocked = new Str("Уже заблокирован.", "Already blocked.");
        public static readonly Str StSelect = new Str("Выберите сертификат.", "Select a certificate.");
        public static readonly Str StUnblocked = new Str("Разблокировано.", "Unblocked.");
        public static readonly Str StError = new Str("Ошибка: {0}", "Error: {0}");

        public static readonly Str OpenFilter = new Str(
            "Сертификаты (*.cer;*.crt;*.der;*.pem)|*.cer;*.crt;*.der;*.pem|Все файлы (*.*)|*.*",
            "Certificates (*.cer;*.crt;*.der;*.pem)|*.cer;*.crt;*.der;*.pem|All files (*.*)|*.*");
    }

    class LiteForm : Form
    {
        readonly ListView list = new ListView();
        readonly Label status = new Label();
        readonly Label lbl = new Label();
        readonly Button btnAdd = new Button();
        readonly Button btnRefresh = new Button();
        readonly Button btnRemove = new Button();
        readonly ComboBox cmbLang = new ComboBox();

        // Последнее сообщение хранится как шаблон + аргументы, чтобы при
        // смене языка строка состояния перевелась вместе с остальным окном.
        Str statusMsg;
        object[] statusArgs;
        bool statusErr;

        static X509Store Store()
        {
            return new X509Store(StoreName.Disallowed, StoreLocation.CurrentUser);
        }
        static string Name(X509Certificate2 c)
        {
            if (!string.IsNullOrEmpty(c.FriendlyName)) return c.FriendlyName;
            var n = c.GetNameInfo(X509NameType.SimpleName, false);
            return string.IsNullOrEmpty(n) ? c.Subject : n;
        }

        public LiteForm()
        {
            Text = "CertBlocker Lite";
            ClientSize = new Size(560, 420);
            MinimumSize = new Size(460, 320);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9F);

            lbl.Location = new Point(12, 10);
            lbl.Size = new Size(536, 20);
            lbl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lbl);

            btnAdd.Location = new Point(12, 36);
            btnAdd.Size = new Size(200, 30);
            btnAdd.Click += (s, e) => BlockFromFile();
            Controls.Add(btnAdd);

            btnRefresh.Location = new Point(220, 36);
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.Click += (s, e) => Reload();
            Controls.Add(btnRefresh);

            list.Location = new Point(12, 74);
            list.Size = new Size(536, 300);
            list.View = View.Details; list.FullRowSelect = true; list.GridLines = true; list.MultiSelect = false;
            list.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            list.Columns.Add("", 340);
            list.Columns.Add("", 190);
            Controls.Add(list);

            btnRemove.Location = new Point(12, 382);
            btnRemove.Size = new Size(220, 28);
            btnRemove.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRemove.Click += (s, e) => Unblock();
            Controls.Add(btnRemove);

            status.Location = new Point(240, 386);
            status.Size = new Size(308, 22);
            status.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            status.ForeColor = Color.FromArgb(0, 100, 0);
            Controls.Add(status);

            cmbLang.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLang.Location = new Point(448, 40);
            cmbLang.Size = new Size(100, 23);
            cmbLang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbLang.Items.Add("Русский");
            cmbLang.Items.Add("English");
            cmbLang.SelectedIndex = I18n.Current == Lang.Ru ? 0 : 1;
            cmbLang.SelectedIndexChanged += (s, e) =>
            {
                I18n.Set(cmbLang.SelectedIndex == 0 ? Lang.Ru : Lang.En);
                ApplyLanguage();
            };
            Controls.Add(cmbLang);

            Reload();
            ApplyLanguage();
        }

        void ApplyLanguage()
        {
            lbl.Text = T.Header;
            cmbLang.AccessibleName = T.LangName;
            btnAdd.Text = T.BtnAdd;
            btnRefresh.Text = T.BtnRefresh;
            btnRemove.Text = T.BtnRemove;
            list.Columns[0].Text = T.ColCert;
            list.Columns[1].Text = T.ColThumbprint;
            RenderStatus();
        }

        void SetStatus(bool err, Str msg, params object[] args)
        {
            statusMsg = msg;
            statusArgs = args;
            statusErr = err;
            RenderStatus();
        }

        void RenderStatus()
        {
            status.Text = statusMsg.Format(statusArgs);
            status.ForeColor = statusErr ? Color.FromArgb(160, 0, 0) : Color.FromArgb(0, 100, 0);
        }

        void Reload()
        {
            list.BeginUpdate();
            list.Items.Clear();
            var st = Store();
            try
            {
                st.Open(OpenFlags.ReadOnly);
                foreach (var c in st.Certificates)
                {
                    var it = new ListViewItem(Name(c));
                    it.SubItems.Add(c.Thumbprint);
                    it.Tag = c.Thumbprint;
                    list.Items.Add(it);
                    c.Dispose();
                }
                SetStatus(false, T.StBlockedCount, list.Items.Count);
            }
            catch (Exception ex) { SetStatus(true, T.StError, ex.Message); }
            finally { st.Close(); list.EndUpdate(); }
        }

        void BlockFromFile()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = T.OpenFilter;
                if (dlg.ShowDialog() != DialogResult.OK) return;
                X509Certificate2 pub = null;
                var st = Store();
                try
                {
                    using (var loaded = new X509Certificate2(dlg.FileName))
                        pub = new X509Certificate2(loaded.RawData);
                    st.Open(OpenFlags.ReadWrite);
                    bool exists = false;
                    foreach (var c in st.Certificates) { if (c.Thumbprint == pub.Thumbprint) exists = true; c.Dispose(); }
                    if (exists) { SetStatus(false, T.StAlreadyBlocked); return; }
                    st.Add(pub);
                    SetStatus(false, T.StBlocked, Name(pub));
                }
                catch (Exception ex) { SetStatus(true, T.StError, ex.Message); }
                finally { st.Close(); if (pub != null) pub.Dispose(); Reload(); }
            }
        }

        void Unblock()
        {
            if (list.SelectedItems.Count == 0) { SetStatus(true, T.StSelect); return; }
            var thumb = (string)list.SelectedItems[0].Tag;
            var st = Store();
            try
            {
                st.Open(OpenFlags.ReadWrite);
                foreach (var c in st.Certificates)
                    if (c.Thumbprint == thumb) { st.Remove(c); break; }
                SetStatus(false, T.StUnblocked);
            }
            catch (Exception ex) { SetStatus(true, T.StError, ex.Message); }
            finally { st.Close(); Reload(); }
        }
    }
}
