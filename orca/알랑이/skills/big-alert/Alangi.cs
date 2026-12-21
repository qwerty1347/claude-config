// 알랑이 알림 창. 사용법: Alangi.exe "<제목>" "<기한>" ["<태그>"] ["<확인 기록 파일>"]
// 확인 기록 파일이 없으면(일정 알림) "완료" 버튼도 보인다. 누르면 %LOCALAPPDATA%\Alangi\done\<제목>.done 을 만들어 이후 알림을 끈다.
using System;
using System.Drawing;
using System.Windows.Forms;

class Alangi
{
    [STAThread]
    static void Main(string[] a)
    {
        string title = a.Length > 0 ? a[0] : "일정";
        string due = a.Length > 1 ? a[1].Replace("\\n", "\n") : ""; // 주간 요약은 \n 으로 일정 여러 줄을 넘긴다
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
            Font = new Font("Malgun Gothic", 11), Location = new Point(32, 116),
            MaximumSize = new Size(860, 0) }; // 긴 줄은 창을 넓혀 한 줄로, 그래도 넘치면 다음 줄로
        int extra = Math.Max(0, d.PreferredHeight - 22); // 줄이 늘어난 만큼 창과 버튼을 내린다
        int wide = Math.Max(0, d.PreferredWidth - 460); // 가장 긴 줄만큼 창을 넓힌다
        f.ClientSize = new Size(520 + wide, 210 + extra);
        var ok = new Button { Text = "확인", FlatStyle = FlatStyle.Flat, BackColor = ink, ForeColor = Color.White,
            Cursor = Cursors.Hand, Font = new Font("Malgun Gothic", 10, FontStyle.Bold),
            Size = new Size(120, 38), Location = new Point(376 + wide, 154 + extra) };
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
        if (string.IsNullOrEmpty(ackPath)) {
            Color green = Color.FromArgb(22, 128, 61);
            var done = new Button { Text = "완료", FlatStyle = FlatStyle.Flat, BackColor = green, ForeColor = Color.White,
                Cursor = Cursors.Hand, Font = new Font("Malgun Gothic", 10, FontStyle.Bold),
                Size = new Size(120, 38), Location = new Point(244 + wide, 154 + extra) };
            done.FlatAppearance.BorderSize = 0;
            done.FlatAppearance.MouseOverBackColor = Color.FromArgb(17, 102, 49);
            done.Click += (s, e) => {
                string name = title;
                foreach (char c in System.IO.Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
                string dir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Alangi", "done");
                try { System.IO.Directory.CreateDirectory(dir); System.IO.File.WriteAllText(System.IO.Path.Combine(dir, name + ".done"), DateTime.Now.ToString("o")); } catch { }
                f.Close();
            };
            f.Controls.Add(done);
        }
        f.AcceptButton = ok;
        f.Shown += (s, e) => { f.Activate(); ok.Focus(); };
        Application.Run(f);
    }
}
