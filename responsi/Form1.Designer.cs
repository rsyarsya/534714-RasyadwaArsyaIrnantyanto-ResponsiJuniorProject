using System.Xml.Linq;

namespace Responsi;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblJudul = new Label();
        lblNama = new Label();
        tbNama = new TextBox();
        lblProyek = new Label();
        cbProyek = new ComboBox();
        lblStatus = new Label();
        cbStatus = new ComboBox();
        lblFitur = new Label();
        numFitur = new NumericUpDown();
        lblBug = new Label();
        numBug = new NumericUpDown();
        btnInsert = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        lblGaji = new Label();
        dgvData = new DataGridView();
        groupBox1 = new GroupBox();
        groupBox2 = new GroupBox();
        groupBox3 = new GroupBox();
        pictureBox1 = new PictureBox();
        label1 = new Label();
        ((System.ComponentModel.ISupportInitialize)numFitur).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numBug).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
        groupBox2.SuspendLayout();
        groupBox3.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        SuspendLayout();
        // 
        // lblJudul
        // 
        lblJudul.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblJudul.ForeColor = Color.FromArgb(24, 53, 81);
        lblJudul.Location = new Point(325, 9);
        lblJudul.Name = "lblJudul";
        lblJudul.Size = new Size(280, 36);
        lblJudul.TabIndex = 0;
        lblJudul.Text = "App Diapakan dulu Itulah";
        lblJudul.Click += lblJudul_Click;
        // 
        // lblNama
        // 
        lblNama.Location = new Point(6, 25);
        lblNama.Name = "lblNama";
        lblNama.Size = new Size(190, 22);
        lblNama.TabIndex = 1;
        lblNama.Text = "Nama developer";
        lblNama.Click += lblNama_Click;
        // 
        // tbNama
        // 
        tbNama.Location = new Point(255, 22);
        tbNama.MaxLength = 100;
        tbNama.Name = "tbNama";
        tbNama.Size = new Size(210, 23);
        tbNama.TabIndex = 2;
        // 
        // lblProyek
        // 
        lblProyek.Location = new Point(6, 54);
        lblProyek.Name = "lblProyek";
        lblProyek.Size = new Size(190, 22);
        lblProyek.TabIndex = 3;
        lblProyek.Text = "Proyek";
        // 
        // cbProyek
        // 
        cbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
        cbProyek.Location = new Point(255, 51);
        cbProyek.Name = "cbProyek";
        cbProyek.Size = new Size(210, 23);
        cbProyek.TabIndex = 4;
        // 
        // lblStatus
        // 
        lblStatus.Location = new Point(6, 83);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(158, 22);
        lblStatus.TabIndex = 5;
        lblStatus.Text = "Status kontrak";
        // 
        // cbStatus
        // 
        cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cbStatus.Items.AddRange(new object[] { "Fulltime", "Freelance" });
        cbStatus.Location = new Point(255, 80);
        cbStatus.Name = "cbStatus";
        cbStatus.Size = new Size(210, 23);
        cbStatus.TabIndex = 6;
        // 
        // lblFitur
        // 
        lblFitur.Location = new Point(6, 28);
        lblFitur.Name = "lblFitur";
        lblFitur.Size = new Size(105, 22);
        lblFitur.TabIndex = 7;
        lblFitur.Text = "Fitur selesai";
        // 
        // numFitur
        // 
        numFitur.Location = new Point(255, 26);
        numFitur.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numFitur.Name = "numFitur";
        numFitur.Size = new Size(105, 23);
        numFitur.TabIndex = 8;
        // 
        // lblBug
        // 
        lblBug.Location = new Point(6, 60);
        lblBug.Name = "lblBug";
        lblBug.Size = new Size(105, 22);
        lblBug.TabIndex = 9;
        lblBug.Text = "Jumlah bug";
        // 
        // numBug
        // 
        numBug.Location = new Point(255, 58);
        numBug.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numBug.Name = "numBug";
        numBug.Size = new Size(105, 23);
        numBug.TabIndex = 10;
        // 
        // btnInsert
        // 
        btnInsert.Location = new Point(24, 383);
        btnInsert.Name = "btnInsert";
        btnInsert.Size = new Size(100, 36);
        btnInsert.TabIndex = 11;
        btnInsert.Text = "Insert";
        btnInsert.Click += btnInsert_Click;
        // 
        // btnEdit
        // 
        btnEdit.Location = new Point(405, 383);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(100, 36);
        btnEdit.TabIndex = 12;
        btnEdit.Text = "Update";
        btnEdit.Click += btnEdit_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(748, 383);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(100, 36);
        btnDelete.TabIndex = 13;
        btnDelete.Text = "Delete";
        btnDelete.Click += btnDelete_Click;
        // 
        // lblGaji
        // 
        lblGaji.AutoSize = true;
        lblGaji.ForeColor = Color.Teal;
        lblGaji.Location = new Point(270, 203);
        lblGaji.Name = "lblGaji";
        lblGaji.Size = new Size(0, 15);
        lblGaji.TabIndex = 16;
        // 
        // dgvData
        // 
        dgvData.AllowUserToAddRows = false;
        dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvData.BackgroundColor = Color.WhiteSmoke;
        dgvData.Location = new Point(24, 459);
        dgvData.MultiSelect = false;
        dgvData.Name = "dgvData";
        dgvData.ReadOnly = true;
        dgvData.RowHeadersVisible = false;
        dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvData.Size = new Size(824, 205);
        dgvData.TabIndex = 17;
        dgvData.CellClick += dgvData_CellClick;
        // 
        // groupBox1
        // 
        groupBox1.Location = new Point(24, 434);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new Size(824, 110);
        groupBox1.TabIndex = 18;
        groupBox1.TabStop = false;
        groupBox1.Text = "DAFTAR PERFORMA TIM";
        groupBox1.Enter += groupBox1_Enter;
        // 
        // groupBox2
        // 
        groupBox2.Controls.Add(lblFitur);
        groupBox2.Controls.Add(lblBug);
        groupBox2.Controls.Add(numFitur);
        groupBox2.Controls.Add(numBug);
        groupBox2.Location = new Point(24, 281);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new Size(824, 96);
        groupBox2.TabIndex = 19;
        groupBox2.TabStop = false;
        groupBox2.Text = "DATA KINERJA";
        // 
        // groupBox3
        // 
        groupBox3.Controls.Add(tbNama);
        groupBox3.Controls.Add(lblNama);
        groupBox3.Controls.Add(lblProyek);
        groupBox3.Controls.Add(cbStatus);
        groupBox3.Controls.Add(cbProyek);
        groupBox3.Controls.Add(lblStatus);
        groupBox3.Location = new Point(24, 153);
        groupBox3.Name = "groupBox3";
        groupBox3.Size = new Size(824, 122);
        groupBox3.TabIndex = 20;
        groupBox3.TabStop = false;
        groupBox3.Text = "DATA DEVELOPER";
        groupBox3.Enter += groupBox3_Enter;
        // 
        // pictureBox1
        // 
        pictureBox1.ErrorImage = responsi.Properties.Resources.Jokowi_2;
        pictureBox1.InitialImage = responsi.Properties.Resources.Jokowi_2;
        pictureBox1.Location = new Point(12, 12);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new Size(100, 72);
        pictureBox1.TabIndex = 21;
        pictureBox1.TabStop = false;
        pictureBox1.Click += pictureBox1_Click;
        // 
        // label1
        // 
        label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        label1.ForeColor = Color.FromArgb(24, 53, 81);
        label1.Location = new Point(261, 48);
        label1.Name = "label1";
        label1.Size = new Size(414, 36);
        label1.TabIndex = 22;
        label1.Text = "Developer Team Performance Tracker";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(866, 686);
        Controls.Add(label1);
        Controls.Add(pictureBox1);
        Controls.Add(groupBox3);
        Controls.Add(groupBox2);
        Controls.Add(lblJudul);
        Controls.Add(btnInsert);
        Controls.Add(btnEdit);
        Controls.Add(btnDelete);
        Controls.Add(lblGaji);
        Controls.Add(dgvData);
        Controls.Add(groupBox1);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Responsi";
        Load += Form1_Load;
        ((System.ComponentModel.ISupportInitialize)numFitur).EndInit();
        ((System.ComponentModel.ISupportInitialize)numBug).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
        groupBox2.ResumeLayout(false);
        groupBox3.ResumeLayout(false);
        groupBox3.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblJudul;
    private Label lblNama;
    private TextBox tbNama;
    private Label lblProyek;
    private ComboBox cbProyek;
    private Label lblStatus;
    private ComboBox cbStatus;
    private Label lblFitur;
    private NumericUpDown numFitur;
    private Label lblBug;
    private NumericUpDown numBug;
    private Button btnInsert;
    private Button btnEdit;
    private Button btnDelete;
    private Label lblGaji;
    private DataGridView dgvData;
    private GroupBox groupBox1;
    private GroupBox groupBox2;
    private GroupBox groupBox3;
    private PictureBox pictureBox1;
    private Label label1;
}