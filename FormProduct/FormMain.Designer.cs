namespace FormProduct
{
    partial class FormMain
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.danhMụcToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ts_ChatLieu = new System.Windows.Forms.ToolStripMenuItem();
            this.ts_NhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.ts_KhachHang = new System.Windows.Forms.ToolStripMenuItem();
            this.ts_HangHoa = new System.Windows.Forms.ToolStripMenuItem();
            this.ts_HoaDon = new System.Windows.Forms.ToolStripMenuItem();
            this.tìmKiếmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.báoCáoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.trợGiúpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ts_Thoat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.danhMụcToolStripMenuItem,
            this.ts_HoaDon,
            this.tìmKiếmToolStripMenuItem,
            this.báoCáoToolStripMenuItem,
            this.trợGiúpToolStripMenuItem,
            this.ts_Thoat});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(998, 31);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // danhMụcToolStripMenuItem
            // 
            this.danhMụcToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ts_ChatLieu,
            this.ts_NhanVien,
            this.ts_KhachHang,
            this.ts_HangHoa});
            this.danhMụcToolStripMenuItem.Name = "danhMụcToolStripMenuItem";
            this.danhMụcToolStripMenuItem.Size = new System.Drawing.Size(103, 27);
            this.danhMụcToolStripMenuItem.Text = "Danh mục";
            // 
            // ts_ChatLieu
            // 
            this.ts_ChatLieu.Name = "ts_ChatLieu";
            this.ts_ChatLieu.Size = new System.Drawing.Size(224, 28);
            this.ts_ChatLieu.Text = "Chất liệu";
            this.ts_ChatLieu.Click += new System.EventHandler(this.ts_ChatLieu_Click);
            // 
            // ts_NhanVien
            // 
            this.ts_NhanVien.Name = "ts_NhanVien";
            this.ts_NhanVien.Size = new System.Drawing.Size(224, 28);
            this.ts_NhanVien.Text = "Nhân viên";
            this.ts_NhanVien.Click += new System.EventHandler(this.ts_NhanVien_Click);
            // 
            // ts_KhachHang
            // 
            this.ts_KhachHang.Name = "ts_KhachHang";
            this.ts_KhachHang.Size = new System.Drawing.Size(224, 28);
            this.ts_KhachHang.Text = "Khách hàng";
            this.ts_KhachHang.Click += new System.EventHandler(this.ts_KhachHang_Click);
            // 
            // ts_HangHoa
            // 
            this.ts_HangHoa.Name = "ts_HangHoa";
            this.ts_HangHoa.Size = new System.Drawing.Size(224, 28);
            this.ts_HangHoa.Text = "Hàng hóa";
            this.ts_HangHoa.Click += new System.EventHandler(this.ts_HangHoa_Click);
            // 
            // ts_HoaDon
            // 
            this.ts_HoaDon.Name = "ts_HoaDon";
            this.ts_HoaDon.Size = new System.Drawing.Size(90, 27);
            this.ts_HoaDon.Text = "Hóa đơn";
            this.ts_HoaDon.Click += new System.EventHandler(this.ts_HoaDon_Click);
            // 
            // tìmKiếmToolStripMenuItem
            // 
            this.tìmKiếmToolStripMenuItem.Name = "tìmKiếmToolStripMenuItem";
            this.tìmKiếmToolStripMenuItem.Size = new System.Drawing.Size(93, 27);
            this.tìmKiếmToolStripMenuItem.Text = "Tìm kiếm";
            // 
            // báoCáoToolStripMenuItem
            // 
            this.báoCáoToolStripMenuItem.Name = "báoCáoToolStripMenuItem";
            this.báoCáoToolStripMenuItem.Size = new System.Drawing.Size(85, 27);
            this.báoCáoToolStripMenuItem.Text = "Báo cáo";
            // 
            // trợGiúpToolStripMenuItem
            // 
            this.trợGiúpToolStripMenuItem.Name = "trợGiúpToolStripMenuItem";
            this.trợGiúpToolStripMenuItem.Size = new System.Drawing.Size(87, 27);
            this.trợGiúpToolStripMenuItem.Text = "Trợ giúp";
            // 
            // ts_Thoat
            // 
            this.ts_Thoat.Name = "ts_Thoat";
            this.ts_Thoat.Size = new System.Drawing.Size(68, 27);
            this.ts_Thoat.Text = "Thoát";
            this.ts_Thoat.Click += new System.EventHandler(this.ts_Thoat_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::FormProduct.Properties.Resources.java_map;
            this.ClientSize = new System.Drawing.Size(998, 543);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormMain";
            this.Text = "FormMain";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem danhMụcToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ts_ChatLieu;
        private System.Windows.Forms.ToolStripMenuItem ts_NhanVien;
        private System.Windows.Forms.ToolStripMenuItem ts_KhachHang;
        private System.Windows.Forms.ToolStripMenuItem ts_HangHoa;
        private System.Windows.Forms.ToolStripMenuItem ts_HoaDon;
        private System.Windows.Forms.ToolStripMenuItem tìmKiếmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem báoCáoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem trợGiúpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ts_Thoat;
    }
}