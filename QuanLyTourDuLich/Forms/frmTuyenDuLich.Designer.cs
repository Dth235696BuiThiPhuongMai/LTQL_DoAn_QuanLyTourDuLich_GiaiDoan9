namespace QuanLyTourDuLich.Forms
{
    partial class frmTuyenDuLich
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmb_ddDen = new ComboBox();
            cmb_ddDi = new ComboBox();
            btnXoa = new Button();
            btnSua = new Button();
            btnLuu = new Button();
            btnHuy = new Button();
            grbDanhSachTuyen = new GroupBox();
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenTuyen = new DataGridViewTextBoxColumn();
            dataDDi = new DataGridViewTextBoxColumn();
            dataDDen = new DataGridViewTextBoxColumn();
            btnThoat = new Button();
            lbDDi = new Label();
            lbDDen = new Label();
            lbMaTuyen = new Label();
            grbTuyenDuLich = new GroupBox();
            txtMaTuyen = new TextBox();
            btnThem = new Button();
            helpProvider1 = new HelpProvider();
            grbDanhSachTuyen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            grbTuyenDuLich.SuspendLayout();
            SuspendLayout();
            // 
            // cmb_ddDen
            // 
            cmb_ddDen.FormattingEnabled = true;
            cmb_ddDen.Location = new Point(716, 40);
            cmb_ddDen.Name = "cmb_ddDen";
            cmb_ddDen.Size = new Size(176, 33);
            cmb_ddDen.TabIndex = 14;
            // 
            // cmb_ddDi
            // 
            cmb_ddDi.FormattingEnabled = true;
            cmb_ddDi.Location = new Point(390, 40);
            cmb_ddDi.Name = "cmb_ddDi";
            cmb_ddDi.Size = new Size(176, 33);
            cmb_ddDi.TabIndex = 13;
            // 
            // btnXoa
            // 
            btnXoa.FlatStyle = FlatStyle.Popup;
            btnXoa.Location = new Point(251, 91);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(95, 41);
            btnXoa.TabIndex = 12;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.FlatStyle = FlatStyle.Popup;
            btnSua.Location = new Point(371, 91);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(95, 41);
            btnSua.TabIndex = 11;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.FlatStyle = FlatStyle.Popup;
            btnLuu.Location = new Point(491, 91);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(95, 41);
            btnLuu.TabIndex = 10;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // btnHuy
            // 
            btnHuy.FlatStyle = FlatStyle.Popup;
            btnHuy.Location = new Point(611, 91);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(95, 41);
            btnHuy.TabIndex = 9;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            // 
            // grbDanhSachTuyen
            // 
            grbDanhSachTuyen.Controls.Add(dataGridView1);
            grbDanhSachTuyen.Location = new Point(21, 182);
            grbDanhSachTuyen.Name = "grbDanhSachTuyen";
            grbDanhSachTuyen.Size = new Size(939, 391);
            grbDanhSachTuyen.TabIndex = 3;
            grbDanhSachTuyen.TabStop = false;
            grbDanhSachTuyen.Text = "Danh Sách Tuyến Du Lịch";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, TenTuyen, dataDDi, dataDDen });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 27);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(933, 361);
            dataGridView1.TabIndex = 0;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "Mã tuyến";
            ID.MinimumWidth = 8;
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // TenTuyen
            // 
            TenTuyen.DataPropertyName = "TenTuyen";
            TenTuyen.HeaderText = "Tên tuyến";
            TenTuyen.MinimumWidth = 8;
            TenTuyen.Name = "TenTuyen";
            TenTuyen.ReadOnly = true;
            // 
            // dataDDi
            // 
            dataDDi.DataPropertyName = "DiemDi";
            dataDDi.HeaderText = "Địa điểm khởi hành";
            dataDDi.MinimumWidth = 8;
            dataDDi.Name = "dataDDi";
            dataDDi.ReadOnly = true;
            // 
            // dataDDen
            // 
            dataDDen.DataPropertyName = "DiemDen";
            dataDDen.HeaderText = "Địa điểm kết thúc";
            dataDDen.MinimumWidth = 8;
            dataDDen.Name = "dataDDen";
            dataDDen.ReadOnly = true;
            // 
            // btnThoat
            // 
            btnThoat.FlatStyle = FlatStyle.Popup;
            btnThoat.Location = new Point(731, 91);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(95, 41);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // lbDDi
            // 
            lbDDi.Location = new Point(281, 43);
            lbDDi.Name = "lbDDi";
            lbDDi.Size = new Size(115, 31);
            lbDDi.TabIndex = 6;
            lbDDi.Text = "Địa điểm đi";
            // 
            // lbDDen
            // 
            lbDDen.Location = new Point(597, 43);
            lbDDen.Name = "lbDDen";
            lbDDen.Size = new Size(127, 31);
            lbDDen.TabIndex = 5;
            lbDDen.Text = "Địa điểm đến";
            // 
            // lbMaTuyen
            // 
            lbMaTuyen.Location = new Point(36, 43);
            lbMaTuyen.Name = "lbMaTuyen";
            lbMaTuyen.Size = new Size(95, 31);
            lbMaTuyen.TabIndex = 4;
            lbMaTuyen.Text = "Mã tuyến";
            // 
            // grbTuyenDuLich
            // 
            grbTuyenDuLich.Controls.Add(txtMaTuyen);
            grbTuyenDuLich.Controls.Add(cmb_ddDen);
            grbTuyenDuLich.Controls.Add(cmb_ddDi);
            grbTuyenDuLich.Controls.Add(btnXoa);
            grbTuyenDuLich.Controls.Add(btnSua);
            grbTuyenDuLich.Controls.Add(btnLuu);
            grbTuyenDuLich.Controls.Add(btnHuy);
            grbTuyenDuLich.Controls.Add(btnThoat);
            grbTuyenDuLich.Controls.Add(btnThem);
            grbTuyenDuLich.Controls.Add(lbDDi);
            grbTuyenDuLich.Controls.Add(lbDDen);
            grbTuyenDuLich.Controls.Add(lbMaTuyen);
            grbTuyenDuLich.Location = new Point(19, 21);
            grbTuyenDuLich.Name = "grbTuyenDuLich";
            grbTuyenDuLich.Size = new Size(941, 155);
            grbTuyenDuLich.TabIndex = 2;
            grbTuyenDuLich.TabStop = false;
            grbTuyenDuLich.Text = "Quản Lý Tuyến Du Lịch";
            // 
            // txtMaTuyen
            // 
            txtMaTuyen.BackColor = SystemColors.Window;
            txtMaTuyen.BorderStyle = BorderStyle.FixedSingle;
            txtMaTuyen.Location = new Point(136, 40);
            txtMaTuyen.Name = "txtMaTuyen";
            txtMaTuyen.ReadOnly = true;
            txtMaTuyen.Size = new Size(114, 31);
            txtMaTuyen.TabIndex = 15;
            // 
            // btnThem
            // 
            btnThem.FlatStyle = FlatStyle.Popup;
            btnThem.Location = new Point(136, 91);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(95, 41);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // helpProvider1
            // 
            helpProvider1.HelpNamespace = "https://dth235696buithiphuongmai.github.io/Project-Help-Web/HelpProviderTuyenDuLich.htm";
            // 
            // frmTuyenDuLich
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 594);
            Controls.Add(grbDanhSachTuyen);
            Controls.Add(grbTuyenDuLich);
            HelpButton = true;
            helpProvider1.SetHelpNavigator(this, HelpNavigator.Topic);
            Name = "frmTuyenDuLich";
            helpProvider1.SetShowHelp(this, true);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tuyến Du Lịch";
            WindowState = FormWindowState.Maximized;
            grbDanhSachTuyen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            grbTuyenDuLich.ResumeLayout(false);
            grbTuyenDuLich.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private ComboBox cmb_ddDen;
        private ComboBox cmb_ddDi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnLuu;
        private Button btnHuy;
        private GroupBox grbDanhSachTuyen;
        private DataGridView dataGridView1;
        private Button btnThoat;
        private Label lbDDi;
        private Label lbDDen;
        private Label lbMaTuyen;
        private GroupBox grbTuyenDuLich;
        private Button btnThem;
        private TextBox txtMaTuyen;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenTuyen;
        private DataGridViewTextBoxColumn dataDDi;
        private DataGridViewTextBoxColumn dataDDen;
        private HelpProvider helpProvider1;
    }
}