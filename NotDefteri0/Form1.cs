using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace NotDefteri
{
    public class Form1 : Form
    {
        private TextBox txtNot;
        private MenuStrip menu;
        private ToolStripMenuItem dosyaMenu;
        private ToolStripMenuItem yeniMenu;
        private ToolStripMenuItem acMenu;
        private ToolStripMenuItem kaydetMenu;
        private ToolStripMenuItem farkliKaydetMenu;
        private ToolStripMenuItem cikisMenu;

        private ToolStrip toolBar;
        private ToolStripButton btnYeni;
        private ToolStripButton btnAc;
        private ToolStripButton btnKaydet;
        private ToolStripButton btnFarkliKaydet;
        private ToolStripButton btnCikis;

        private string currentFilePath = null;

        public Form1()
        {
            this.Text = "Basit Not Defteri";
            this.Width = 800;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterScreen;

            menu = new MenuStrip();
            dosyaMenu = new ToolStripMenuItem("Dosya");
            yeniMenu = new ToolStripMenuItem("Yeni", null, YeniMenu_Click);
            acMenu = new ToolStripMenuItem("Aç", null, AcMenu_Click);
            kaydetMenu = new ToolStripMenuItem("Kaydet", null, KaydetMenu_Click);
            farkliKaydetMenu = new ToolStripMenuItem("Farklı Kaydet", null, FarkliKaydetMenu_Click);
            cikisMenu = new ToolStripMenuItem("Çıkış", null, CikisMenu_Click);

            kaydetMenu.ShortcutKeys = Keys.Control | Keys.S;
            yeniMenu.ShortcutKeys = Keys.Control | Keys.N;
            acMenu.ShortcutKeys = Keys.Control | Keys.O;

            dosyaMenu.DropDownItems.Add(yeniMenu);
            dosyaMenu.DropDownItems.Add(acMenu);
            dosyaMenu.DropDownItems.Add(new ToolStripSeparator());
            dosyaMenu.DropDownItems.Add(kaydetMenu);
            dosyaMenu.DropDownItems.Add(farkliKaydetMenu);
            dosyaMenu.DropDownItems.Add(new ToolStripSeparator());
            dosyaMenu.DropDownItems.Add(cikisMenu);

            menu.Items.Add(dosyaMenu);
            this.MainMenuStrip = menu;
            this.Controls.Add(menu);

            toolBar = new ToolStrip();
            btnYeni = new ToolStripButton("Yeni");
            btnAc = new ToolStripButton("Aç");
            btnKaydet = new ToolStripButton("Kaydet");
            btnFarkliKaydet = new ToolStripButton("Farklı Kaydet");
            btnCikis = new ToolStripButton("Çıkış");

            btnYeni.Click += YeniMenu_Click;
            btnAc.Click += AcMenu_Click;
            btnKaydet.Click += KaydetMenu_Click;
            btnFarkliKaydet.Click += FarkliKaydetMenu_Click;
            btnCikis.Click += CikisMenu_Click;

            toolBar.Items.Add(btnYeni);
            toolBar.Items.Add(btnAc);
            toolBar.Items.Add(new ToolStripSeparator());
            toolBar.Items.Add(btnKaydet);
            toolBar.Items.Add(btnFarkliKaydet);
            toolBar.Items.Add(new ToolStripSeparator());
            toolBar.Items.Add(btnCikis);

            toolBar.Dock = DockStyle.Top;
            this.Controls.Add(toolBar);
            menu.BringToFront();

            txtNot = new TextBox();
            txtNot.Multiline = true;
            txtNot.Dock = DockStyle.Fill;
            txtNot.ScrollBars = ScrollBars.Both;
            txtNot.Font = new Font("Consolas", 12);
            txtNot.AcceptsTab = true;
            txtNot.WordWrap = true;
            this.Controls.Add(txtNot);

            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                Kaydet();
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.N)
            {
                Yeni();
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.O)
            {
                Ac();
                e.SuppressKeyPress = true;
            }
        }

        private void YeniMenu_Click(object sender, EventArgs e) => Yeni();
        private void Yeni()
        {
            if (!String.IsNullOrEmpty(txtNot.Text))
            {
                var dr = MessageBox.Show("Mevcut not kaydedilsin mi?", "Yeni Dosya", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Cancel) return;
                if (dr == DialogResult.Yes)
                {
                    if (!Kaydet()) return; // Kaydetme iptal edilirse yeni açma işlemini iptal et
                }
            }

            txtNot.Clear();
            currentFilePath = null;
            this.Text = "Basit Not Defteri - Yeni";
        }

        private void AcMenu_Click(object sender, EventArgs e) => Ac();
        private void Ac()
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Metin Dosyası|*.txt|Tüm Dosyalar|*.*";
            open.Title = "Dosya Aç";
            if (open.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    txtNot.Text = File.ReadAllText(open.FileName);
                    currentFilePath = open.FileName;
                    this.Text = "Basit Not Defteri - " + Path.GetFileName(currentFilePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void KaydetMenu_Click(object sender, EventArgs e) => Kaydet();
        private bool Kaydet()
        {
            try
            {
                if (string.IsNullOrEmpty(currentFilePath))
                {
                    return FarkliKaydet();
                }
                else
                {
                    File.WriteAllText(currentFilePath, txtNot.Text);
                    MessageBox.Show("Not başarıyla kaydedildi.", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydetme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void FarkliKaydetMenu_Click(object sender, EventArgs e) => FarkliKaydet();
        private bool FarkliKaydet()
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Metin Dosyası|*.txt";
            save.Title = "Farklı Kaydet";
            save.FileName = string.IsNullOrEmpty(currentFilePath) ? "yeni_not.txt" : Path.GetFileName(currentFilePath);
            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(save.FileName, txtNot.Text);
                    currentFilePath = save.FileName;
                    this.Text = "Basit Not Defteri - " + Path.GetFileName(currentFilePath);
                    MessageBox.Show("Not başarıyla kaydedildi.", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kaydetme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return false; 
        }

       
        private void CikisMenu_Click(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(txtNot.Text))
            {
                var dr = MessageBox.Show("Çıkmadan önce kaydetmek istiyor musunuz?", "Çıkış", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (dr == DialogResult.Cancel) return;
                if (dr == DialogResult.Yes)
                {
                    if (!Kaydet()) return; 
                }
            }
            Application.Exit();
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
