using FlappyBird.Denetimler;

namespace FlappyBird;

partial class OyunFormu
{
    private System.ComponentModel.IContainer components = null!;

    private CizimPaneli oyunAlani = null!;
    private Button btnYeniOyun = null!;
    private System.Windows.Forms.Timer oyunZamanlayicisi = null!;
    private StatusStrip durumSeridi = null!;
    private ToolStripStatusLabel durumEtiketi = null!;
    private ToolStripStatusLabel skorEtiketi = null!;
    private ToolStripStatusLabel rekorEtiketi = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _cizici.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        oyunAlani = new CizimPaneli();
        btnYeniOyun = new Button();
        oyunZamanlayicisi = new System.Windows.Forms.Timer(components);
        durumSeridi = new StatusStrip();
        durumEtiketi = new ToolStripStatusLabel();
        skorEtiketi = new ToolStripStatusLabel();
        rekorEtiketi = new ToolStripStatusLabel();

        SuspendLayout();

        // Oyun döngüsü: saniyede yaklaşık 50 kare
        oyunZamanlayicisi.Interval = 20;

        btnYeniOyun.Text = "Yeni Oyun (R)";
        btnYeniOyun.Size = new Size(120, 30);
        btnYeniOyun.Location = new Point(360, 60);
        btnYeniOyun.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnYeniOyun.FlatStyle = FlatStyle.System;
        btnYeniOyun.TabStop = false;

        oyunAlani.Dock = DockStyle.Fill;
        oyunAlani.BackColor = Color.FromArgb(129, 212, 250);
        oyunAlani.Controls.Add(btnYeniOyun);

        durumEtiketi.Text = "Başlamak için SPACE tuşuna basın.";
        durumEtiketi.Spring = true;
        durumEtiketi.TextAlign = ContentAlignment.MiddleLeft;

        skorEtiketi.Text = "Skor: 0";
        skorEtiketi.BorderSides = ToolStripStatusLabelBorderSides.Left;

        rekorEtiketi.Text = "Rekor: 0";
        rekorEtiketi.BorderSides = ToolStripStatusLabelBorderSides.Left;

        durumSeridi.Items.AddRange(new ToolStripItem[] { durumEtiketi, skorEtiketi, rekorEtiketi });
        durumSeridi.SizingGrip = false;

        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(500, 700);
        DoubleBuffered = true;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        KeyPreview = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Flappy Bird";
        Controls.Add(oyunAlani);
        Controls.Add(durumSeridi);
        ResumeLayout(false);
        PerformLayout();
    }
}
