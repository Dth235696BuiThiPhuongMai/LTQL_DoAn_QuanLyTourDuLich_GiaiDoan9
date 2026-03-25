namespace QuanLyTourDuLich.Reports
{
    partial class frmThongKeDoanhThu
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
            reportViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            panel1 = new Panel();
            btnHienThiKetQua = new Button();
            btnLocKQ = new Button();
            dtpDenNgay = new DateTimePicker();
            dtpTuNgay = new DateTimePicker();
            lbDenNgay = new Label();
            lbTuNgay = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // reportViewer
            // 
            reportViewer.Location = new Point(-8, 167);
            reportViewer.Name = "reportViewer";
            reportViewer.ServerReport.BearerToken = null;
            reportViewer.Size = new Size(1126, 446);
            reportViewer.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnHienThiKetQua);
            panel1.Controls.Add(btnLocKQ);
            panel1.Controls.Add(dtpDenNgay);
            panel1.Controls.Add(dtpTuNgay);
            panel1.Controls.Add(lbDenNgay);
            panel1.Controls.Add(lbTuNgay);
            panel1.Location = new Point(4, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1112, 161);
            panel1.TabIndex = 1;
            // 
            // btnHienThiKetQua
            // 
            btnHienThiKetQua.FlatStyle = FlatStyle.Popup;
            btnHienThiKetQua.Location = new Point(870, 50);
            btnHienThiKetQua.Name = "btnHienThiKetQua";
            btnHienThiKetQua.Size = new Size(143, 36);
            btnHienThiKetQua.TabIndex = 5;
            btnHienThiKetQua.Text = "Hiển thị tất cả";
            btnHienThiKetQua.UseVisualStyleBackColor = true;
            btnHienThiKetQua.Click += btnHienThiKetQua_Click;
            // 
            // btnLocKQ
            // 
            btnLocKQ.FlatStyle = FlatStyle.Popup;
            btnLocKQ.Location = new Point(712, 50);
            btnLocKQ.Name = "btnLocKQ";
            btnLocKQ.Size = new Size(138, 36);
            btnLocKQ.TabIndex = 4;
            btnLocKQ.Text = "Lọc kết quả";
            btnLocKQ.UseVisualStyleBackColor = true;
            btnLocKQ.Click += btnLocKQ_Click;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(510, 50);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(153, 31);
            dtpDenNgay.TabIndex = 3;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(226, 50);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(154, 31);
            dtpTuNgay.TabIndex = 2;
            // 
            // lbDenNgay
            // 
            lbDenNgay.AutoSize = true;
            lbDenNgay.Location = new Point(407, 49);
            lbDenNgay.Name = "lbDenNgay";
            lbDenNgay.Size = new Size(97, 25);
            lbDenNgay.TabIndex = 1;
            lbDenNgay.Text = "Đến ngày: ";
            // 
            // lbTuNgay
            // 
            lbTuNgay.AutoSize = true;
            lbTuNgay.Location = new Point(135, 49);
            lbTuNgay.Name = "lbTuNgay";
            lbTuNgay.Size = new Size(85, 25);
            lbTuNgay.TabIndex = 0;
            lbTuNgay.Text = "Từ ngày: ";
            // 
            // frmThongKeDoanhThu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1118, 609);
            Controls.Add(panel1);
            Controls.Add(reportViewer);
            Name = "frmThongKeDoanhThu";
            Text = "Thống kê doanh thu";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
        private Panel panel1;
        private DateTimePicker dtpDenNgay;
        private DateTimePicker dtpTuNgay;
        private Label lbDenNgay;
        private Label lbTuNgay;
        private Button btnHienThiKetQua;
        private Button btnLocKQ;
    }
}