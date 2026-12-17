// 알랑이 알림 창. 사용법: Alangi.exe "<제목>" "<기한>" ["<태그>"] ["<확인 기록 파일>"]
using System;
using System.Drawing;
using System.Windows.Forms;

class Alangi
{
    [STAThread]
    static void Main(string[] a)
    {
        string title = a.Length > 0 ? a[0] : "일정";
        string due = a.Length > 1 ? a[1] : "";
        string tagText = a.Length > 2 ? a[2] : "다가오는 일정";
        string ackPath = a.Length > 3 ? a[3] : null;
        Application.EnableVisualStyles();

        Color ink = Color.FromArgb(28, 28, 30), muted = Color.FromArgb(110, 110, 115), accent = Color.FromArgb(37, 84, 199);
        var f = new Form {
            Text = "알랑이", TopMost = true, StartPosition = FormStartPosition.CenterScreen,
            ClientSize = new Size(520, 210), FormBorderStyle = FormBorderStyle.FixedSingle,
            MaximizeBox = false, MinimizeBox = false, BackColor = Color.White,
            Font = new Font("Malgun Gothic", 10),
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
        };
        var bar = new Panel { BackColor = accent, Dock = DockStyle.Left, Width = 6 };
        var tag = new Label { Text = tagText, ForeColor = accent, AutoSize = true,
            Font = new Font("Malgun Gothic", 10, FontStyle.Bold), Location = new Point(32, 24) };
        var t = new Label { Text = title, ForeColor = ink, AutoEllipsis = true,
            Font = new Font("Malgun Gothic", 17, FontStyle.Bold), Location = new Point(30, 48), Size = new Size(460, 64) };
        var d = new Label { Text = due, ForeColor = muted, AutoSize = true,
            Font = new Font("Malgun Gothic", 11), Location = new Point(32, 116) };
        var ok = new Button { Text = "확인", FlatStyle = FlatStyle.Flat, BackColor = ink, ForeColor = Color.White,
            Cursor = Cursors.Hand, Font = new Font("Malgun Gothic", 10, FontStyle.Bold),
            Size = new Size(120, 38), Location = new Point(376, 154) };
        ok.FlatAppearance.BorderSize = 0;
        ok.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 64);
        ok.Click += (s, e) => {
            // 확인을 눌렀다는 기록: 다음 날 다시 알릴지 판단하는 데 쓴다
            if (!string.IsNullOrEmpty(ackPath)) {
                try { System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ackPath)); System.IO.File.WriteAllText(ackPath, DateTime.Now.ToString("o")); } catch { }
            }
            f.Close();
        };
        f.Controls.AddRange(new Control[] { bar, tag, t, d, ok });
        f.AcceptButton = ok;
        f.Shown += (s, e) => { f.Activate(); ok.Focus(); };
        Application.Run(f);
    }
}
