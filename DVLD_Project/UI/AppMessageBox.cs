using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DVLD_Project
{
    // بديل MessageBox بتصميم التطبيق. نفس التوقيعات ونفس القيمة المرجعة (DialogResult)،
    // لذلك يكفي استبدال MessageBox.Show بـ AppMessageBox.Show دون أي تغيير آخر.
    public static class AppMessageBox
    {
        public static DialogResult Show(string text)
        {
            return Show(text, "", MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        }

        public static DialogResult Show(string text, string caption)
        {
            return Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons)
        {
            return Show(text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return Show(text, caption, buttons, icon, MessageBoxDefaultButton.Button1);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons,
                                        MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        {
            using (MessageDialog dlg = new MessageDialog(text ?? "", caption ?? "", buttons, icon, defaultButton))
            {
                PlaySound(icon);
                Form owner = Form.ActiveForm;
                if (owner != null && !owner.IsDisposed && owner.Visible && !(owner is MessageDialog))
                    return dlg.ShowDialog(owner);
                dlg.StartPosition = FormStartPosition.CenterScreen;
                return dlg.ShowDialog();
            }
        }

        static void PlaySound(MessageBoxIcon icon)
        {
            switch (icon)
            {
                case MessageBoxIcon.Error: SystemSounds.Hand.Play(); break;
                case MessageBoxIcon.Warning: SystemSounds.Exclamation.Play(); break;
                case MessageBoxIcon.Question: SystemSounds.Question.Play(); break;
                case MessageBoxIcon.Information: SystemSounds.Asterisk.Play(); break;
            }
        }
    }

    // أيقونة التحقق الموحّدة لكل ErrorProvider: دائرة حمراء بعلامة تعجب.
    public static class ValidationIcon
    {
        static Icon _icon;

        public static Icon Default
        {
            get
            {
                if (_icon == null)
                {
                    using (Bitmap bmp = new Bitmap(16, 16))
                    {
                        using (Graphics g = Graphics.FromImage(bmp))
                        using (SolidBrush red = new SolidBrush(Color.FromArgb(220, 38, 38)))
                        using (SolidBrush white = new SolidBrush(Color.White))
                        {
                            g.SmoothingMode = SmoothingMode.AntiAlias;
                            g.FillEllipse(red, 0.5f, 0.5f, 15f, 15f);
                            g.FillRectangle(white, 7f, 3.5f, 2f, 6f);
                            g.FillEllipse(white, 7f, 11f, 2f, 2f);
                        }
                        _icon = Icon.FromHandle(bmp.GetHicon());
                    }
                }
                return _icon;
            }
        }
    }

    // نافذة الرسالة نفسها: بطاقة بيضاء بزوايا مستديرة، أيقونة ملوّنة حسب النوع، عنوان ونص، وأزرار بأسفلها.
    internal class MessageDialog : Form
    {
        enum Kind { Info, Success, Error, Warning, Question }

        const int DialogWidth = 480;
        const int Pad = 28;
        const int IconSize = 46;
        const int FooterHeight = 72;

        static readonly Color Navy = Color.FromArgb(15, 42, 92);
        static readonly Color Body = Color.FromArgb(71, 85, 105);
        static readonly Color Line = Color.FromArgb(226, 232, 240);
        static readonly Color FooterBack = Color.FromArgb(248, 250, 252);

        readonly string _text, _caption;
        readonly Kind _kind;
        readonly Panel _footer = new Panel();

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
        [DllImport("user32.dll")] static extern bool ReleaseCapture();
        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        public MessageDialog(string text, string caption, MessageBoxButtons buttons,
                             MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        {
            _text = text.Trim();
            _kind = KindOf(icon, _text);
            _caption = string.IsNullOrWhiteSpace(caption) ? DefaultTitle(_kind) : caption.Trim();

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            ShowIcon = false;
            KeyPreview = true;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10.5F);
            DoubleBuffered = true;
            Padding = new Padding(1); // حتى لا يغطي الشريط السفلي الإطار
            Text = _caption;

            BuildLayout(buttons, defaultButton);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x00020000; // CS_DROPSHADOW
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int round = 2; // Windows 11: DWMWA_WINDOW_CORNER_PREFERENCE = DWMWCP_ROUND
            try { DwmSetWindowAttribute(Handle, 33, ref round, sizeof(int)); } catch { }
        }

        static Kind KindOf(MessageBoxIcon icon, string text)
        {
            switch (icon)
            {
                case MessageBoxIcon.Error: return Kind.Error;
                case MessageBoxIcon.Warning: return Kind.Warning;
                case MessageBoxIcon.Question: return Kind.Question;
                default:
                    return text.IndexOf("success", StringComparison.OrdinalIgnoreCase) >= 0 ? Kind.Success : Kind.Info;
            }
        }

        static string DefaultTitle(Kind k)
        {
            switch (k)
            {
                case Kind.Error: return "Something went wrong";
                case Kind.Warning: return "Warning";
                case Kind.Question: return "Please confirm";
                case Kind.Success: return "Done";
                default: return "Information";
            }
        }

        void Style(out string glyph, out Color tint, out Color fore)
        {
            switch (_kind)
            {
                case Kind.Success: glyph = ""; tint = Color.FromArgb(220, 252, 231); fore = Color.FromArgb(22, 163, 74); break;
                case Kind.Error: glyph = ""; tint = Color.FromArgb(254, 226, 226); fore = Color.FromArgb(220, 38, 38); break;
                case Kind.Warning: glyph = ""; tint = Color.FromArgb(254, 243, 199); fore = Color.FromArgb(217, 119, 6); break;
                case Kind.Question: glyph = ""; tint = Color.FromArgb(219, 234, 254); fore = Color.FromArgb(37, 99, 235); break;
                default: glyph = ""; tint = Color.FromArgb(219, 234, 254); fore = Color.FromArgb(37, 99, 235); break;
            }
        }

        void BuildLayout(MessageBoxButtons buttons, MessageBoxDefaultButton defaultButton)
        {
            string glyph; Color tint, fore;
            Style(out glyph, out tint, out fore);

            RoundedIcon icn = new RoundedIcon
            {
                Glyph = glyph,
                BackTint = tint,
                IconColor = fore,
                Radius = IconSize / 2,
                Size = new Size(IconSize, IconSize),
                Location = new Point(Pad, Pad),
                BackColor = Color.White
            };

            int textX = Pad + IconSize + 16;
            int textW = DialogWidth - textX - Pad;

            Label title = new Label
            {
                Text = _caption,
                Font = new Font("Segoe UI Semibold", 14.25F),
                ForeColor = Navy,
                AutoSize = false,
                UseMnemonic = false,
                Location = new Point(textX, Pad - 2)
            };
            title.Size = new Size(textW, TextRenderer.MeasureText(_caption, title.Font, new Size(textW, 0),
                TextFormatFlags.WordBreak).Height);

            Label body = new Label
            {
                Text = _text,
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Body,
                AutoSize = false,
                UseMnemonic = false,
                Location = new Point(textX, title.Bottom + 6)
            };
            body.Size = new Size(textW, TextRenderer.MeasureText(_text, body.Font, new Size(textW, 0),
                TextFormatFlags.WordBreak).Height + 4);

            int contentBottom = Math.Max(icn.Bottom, body.Bottom) + Pad - 4;

            _footer.BackColor = FooterBack;
            _footer.Dock = DockStyle.Bottom;
            _footer.Height = FooterHeight;
            _footer.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Line)) e.Graphics.DrawLine(p, 0, 0, _footer.Width, 0);
            };

            ClientSize = new Size(DialogWidth, contentBottom + FooterHeight);
            Controls.Add(icn);
            Controls.Add(title);
            Controls.Add(body);
            Controls.Add(_footer);

            AddButtons(buttons, defaultButton);

            foreach (Control c in new Control[] { this, icn, title, body })
                c.MouseDown += DragWindow;
        }

        void AddButtons(MessageBoxButtons buttons, MessageBoxDefaultButton defaultButton)
        {
            // ترتيب العرض من اليسار لليمين؛ الزر الأساسي (OK / Yes / Retry) أزرق في أقصى اليمين.
            DialogResult[] results;
            switch (buttons)
            {
                case MessageBoxButtons.OKCancel: results = new[] { DialogResult.Cancel, DialogResult.OK }; break;
                case MessageBoxButtons.YesNo: results = new[] { DialogResult.No, DialogResult.Yes }; break;
                case MessageBoxButtons.YesNoCancel: results = new[] { DialogResult.Cancel, DialogResult.No, DialogResult.Yes }; break;
                case MessageBoxButtons.RetryCancel: results = new[] { DialogResult.Cancel, DialogResult.Retry }; break;
                case MessageBoxButtons.AbortRetryIgnore: results = new[] { DialogResult.Abort, DialogResult.Ignore, DialogResult.Retry }; break;
                default: results = new[] { DialogResult.OK }; break;
            }

            const int bw = 112, bh = 40, gap = 10;
            int x = DialogWidth - Pad - (results.Length * bw + (results.Length - 1) * gap);
            RoundedButton[] made = new RoundedButton[results.Length];

            for (int i = 0; i < results.Length; i++)
            {
                DialogResult r = results[i];
                bool primary = i == results.Length - 1;
                RoundedButton b = new RoundedButton
                {
                    Text = LabelOf(r),
                    DialogResult = r,
                    Size = new Size(bw, bh),
                    Location = new Point(x, (FooterHeight - bh) / 2),
                    Radius = 10,
                    Font = new Font("Segoe UI Semibold", 10.5F),
                    UseVisualStyleBackColor = false
                };
                b.Image = null; // بلا أيقونة: النص في المنتصف تماماً
                if (primary)
                {
                    bool danger = _kind == Kind.Error;
                    b.BackColor = danger ? Color.FromArgb(220, 38, 38) : Color.FromArgb(37, 99, 235);
                    b.HoverColor = danger ? Color.FromArgb(185, 28, 28) : Color.FromArgb(29, 78, 216);
                    b.PressColor = danger ? Color.FromArgb(153, 27, 27) : Color.FromArgb(30, 64, 175);
                    b.ForeColor = Color.White;
                }
                else
                {
                    b.BackColor = Color.White;
                    b.BorderColor = Color.FromArgb(203, 213, 225);
                    b.BorderSize = 1;
                    b.HoverColor = Color.FromArgb(241, 245, 249);
                    b.PressColor = Color.FromArgb(226, 232, 240);
                    b.ForeColor = Navy;
                }
                _footer.Controls.Add(b);
                made[i] = b;
                x += bw + gap;
            }

            // الزر الافتراضي: Button1 هو الأساسي كما في MessageBox، ثم ما بعده.
            int primaryIndex = results.Length - 1;
            int def = primaryIndex;
            if (defaultButton == MessageBoxDefaultButton.Button2) def = Math.Max(0, primaryIndex - 1);
            else if (defaultButton == MessageBoxDefaultButton.Button3) def = Math.Max(0, primaryIndex - 2);
            AcceptButton = made[def];
            ActiveControl = made[def];

            foreach (RoundedButton b in made)
                if (b.DialogResult == DialogResult.Cancel || b.DialogResult == DialogResult.No) { CancelButton = b; break; }
            if (CancelButton == null && results.Length == 1) CancelButton = made[0];
        }

        static string LabelOf(DialogResult r)
        {
            switch (r)
            {
                case DialogResult.Yes: return "Yes";
                case DialogResult.No: return "No";
                case DialogResult.Cancel: return "Cancel";
                case DialogResult.Retry: return "Retry";
                case DialogResult.Abort: return "Abort";
                case DialogResult.Ignore: return "Ignore";
                default: return "OK";
            }
        }

        void DragWindow(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero); // WM_NCLBUTTONDOWN, HTCAPTION
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            // Ctrl+C ينسخ نص الرسالة كما في MessageBox.
            if (e.Control && e.KeyCode == Keys.C)
            {
                try { Clipboard.SetText(_caption + Environment.NewLine + _text); } catch { }
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // إطار رفيع حول النافذة (بدون شريط عنوان).
            using (Pen p = new Pen(Color.FromArgb(203, 213, 225)))
                e.Graphics.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
        }
    }
}
