namespace FormProduct
{
    partial class FormHoaDon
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
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txt_MaNhanVien = new System.Windows.Forms.TextBox();
            this.date_NgayBan = new System.Windows.Forms.DateTimePicker();
            this.cb_MaKhachHang = new System.Windows.Forms.ComboBox();
            this.txt_DiaChi = new System.Windows.Forms.TextBox();
            this.txt_SDT = new System.Windows.Forms.TextBox();
            this.txt_TenKhachHang = new System.Windows.Forms.TextBox();
            this.txt_NhanVien = new System.Windows.Forms.TextBox();
            this.txt_MaHoaDon = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.num_SoLuong = new System.Windows.Forms.NumericUpDown();
            this.btn_Them = new System.Windows.Forms.Button();
            this.btn_Thoat = new System.Windows.Forms.Button();
            this.btn_In = new System.Windows.Forms.Button();
            this.btn_Huy = new System.Windows.Forms.Button();
            this.btn_Luu = new System.Windows.Forms.Button();
            this.label_TongTien = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.txt_TongTien = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.dgv_MatHang = new System.Windows.Forms.DataGridView();
            this.cb_MaHang = new System.Windows.Forms.ComboBox();
            this.txt_ThanhTien = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txt_GiamGia = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txt_DonGia = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txt_TenHang = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btn_TimKiem = new System.Windows.Forms.Button();
            this.label19 = new System.Windows.Forms.Label();
            this.cb_TKMaHoaDon = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_SoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_MatHang)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(350, 19);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(267, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "HÓA ĐƠN BÁN HÀNG";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txt_MaNhanVien);
            this.groupBox1.Controls.Add(this.date_NgayBan);
            this.groupBox1.Controls.Add(this.cb_MaKhachHang);
            this.groupBox1.Controls.Add(this.txt_DiaChi);
            this.groupBox1.Controls.Add(this.txt_SDT);
            this.groupBox1.Controls.Add(this.txt_TenKhachHang);
            this.groupBox1.Controls.Add(this.txt_NhanVien);
            this.groupBox1.Controls.Add(this.txt_MaHoaDon);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.groupBox1.Location = new System.Drawing.Point(33, 51);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(920, 215);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin chung";
            // 
            // txt_MaNhanVien
            // 
            this.txt_MaNhanVien.Enabled = false;
            this.txt_MaNhanVien.Location = new System.Drawing.Point(169, 126);
            this.txt_MaNhanVien.Name = "txt_MaNhanVien";
            this.txt_MaNhanVien.ReadOnly = true;
            this.txt_MaNhanVien.Size = new System.Drawing.Size(250, 26);
            this.txt_MaNhanVien.TabIndex = 0;
            // 
            // date_NgayBan
            // 
            this.date_NgayBan.Location = new System.Drawing.Point(169, 78);
            this.date_NgayBan.Name = "date_NgayBan";
            this.date_NgayBan.Size = new System.Drawing.Size(250, 26);
            this.date_NgayBan.TabIndex = 2;
            // 
            // cb_MaKhachHang
            // 
            this.cb_MaKhachHang.FormattingEnabled = true;
            this.cb_MaKhachHang.Location = new System.Drawing.Point(622, 40);
            this.cb_MaKhachHang.Name = "cb_MaKhachHang";
            this.cb_MaKhachHang.Size = new System.Drawing.Size(250, 28);
            this.cb_MaKhachHang.TabIndex = 4;
            this.cb_MaKhachHang.SelectedValueChanged += new System.EventHandler(this.cb_MaKhachHang_SelectedValueChanged);
            this.cb_MaKhachHang.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cb_MaKhachHang_KeyDown);
            // 
            // txt_DiaChi
            // 
            this.txt_DiaChi.Enabled = false;
            this.txt_DiaChi.Location = new System.Drawing.Point(622, 123);
            this.txt_DiaChi.Name = "txt_DiaChi";
            this.txt_DiaChi.Size = new System.Drawing.Size(250, 26);
            this.txt_DiaChi.TabIndex = 7;
            this.txt_DiaChi.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_DiaChi_KeyDown);
            // 
            // txt_SDT
            // 
            this.txt_SDT.Location = new System.Drawing.Point(622, 167);
            this.txt_SDT.Name = "txt_SDT";
            this.txt_SDT.Size = new System.Drawing.Size(250, 26);
            this.txt_SDT.TabIndex = 8;
            this.txt_SDT.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_SDT_KeyDown);
            // 
            // txt_TenKhachHang
            // 
            this.txt_TenKhachHang.Enabled = false;
            this.txt_TenKhachHang.Location = new System.Drawing.Point(622, 80);
            this.txt_TenKhachHang.Name = "txt_TenKhachHang";
            this.txt_TenKhachHang.Size = new System.Drawing.Size(250, 26);
            this.txt_TenKhachHang.TabIndex = 6;
            this.txt_TenKhachHang.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_TenKhachHang_KeyDown);
            // 
            // txt_NhanVien
            // 
            this.txt_NhanVien.Enabled = false;
            this.txt_NhanVien.Location = new System.Drawing.Point(169, 167);
            this.txt_NhanVien.Name = "txt_NhanVien";
            this.txt_NhanVien.ReadOnly = true;
            this.txt_NhanVien.Size = new System.Drawing.Size(250, 26);
            this.txt_NhanVien.TabIndex = 4;
            // 
            // txt_MaHoaDon
            // 
            this.txt_MaHoaDon.Location = new System.Drawing.Point(169, 40);
            this.txt_MaHoaDon.Name = "txt_MaHoaDon";
            this.txt_MaHoaDon.Size = new System.Drawing.Size(250, 26);
            this.txt_MaHoaDon.TabIndex = 1;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(475, 170);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(106, 20);
            this.label9.TabIndex = 0;
            this.label9.Text = "Số điện thoại";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(475, 126);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 20);
            this.label8.TabIndex = 0;
            this.label8.Text = "Địa chỉ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(475, 83);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(127, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "Tên khách hàng";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(475, 43);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(122, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "Mã khách hàng";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(28, 170);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(113, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "Tên nhân viên";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 126);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Mã nhân viên";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 83);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Ngày bán";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Mã hóa đơn";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.num_SoLuong);
            this.groupBox2.Controls.Add(this.btn_Them);
            this.groupBox2.Controls.Add(this.btn_Thoat);
            this.groupBox2.Controls.Add(this.btn_In);
            this.groupBox2.Controls.Add(this.btn_Huy);
            this.groupBox2.Controls.Add(this.btn_Luu);
            this.groupBox2.Controls.Add(this.label_TongTien);
            this.groupBox2.Controls.Add(this.label18);
            this.groupBox2.Controls.Add(this.txt_TongTien);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.dgv_MatHang);
            this.groupBox2.Controls.Add(this.cb_MaHang);
            this.groupBox2.Controls.Add(this.txt_ThanhTien);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.txt_GiamGia);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.txt_DonGia);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.txt_TenHang);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.groupBox2.Location = new System.Drawing.Point(33, 273);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(920, 529);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Thông tin các mặt hàng";
            // 
            // num_SoLuong
            // 
            this.num_SoLuong.Location = new System.Drawing.Point(150, 75);
            this.num_SoLuong.Name = "num_SoLuong";
            this.num_SoLuong.Size = new System.Drawing.Size(148, 26);
            this.num_SoLuong.TabIndex = 12;
            this.num_SoLuong.KeyDown += new System.Windows.Forms.KeyEventHandler(this.num_SoLuong_KeyDown);
            // 
            // btn_Them
            // 
            this.btn_Them.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_Them.Location = new System.Drawing.Point(58, 474);
            this.btn_Them.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Them.Name = "btn_Them";
            this.btn_Them.Size = new System.Drawing.Size(153, 38);
            this.btn_Them.TabIndex = 16;
            this.btn_Them.Text = "Thêm hóa đơn";
            this.btn_Them.UseVisualStyleBackColor = true;
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            // 
            // btn_Thoat
            // 
            this.btn_Thoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_Thoat.Location = new System.Drawing.Point(708, 474);
            this.btn_Thoat.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Thoat.Name = "btn_Thoat";
            this.btn_Thoat.Size = new System.Drawing.Size(153, 38);
            this.btn_Thoat.TabIndex = 20;
            this.btn_Thoat.Text = "Thoát";
            this.btn_Thoat.UseVisualStyleBackColor = true;
            this.btn_Thoat.Click += new System.EventHandler(this.btn_Thoat_Click);
            // 
            // btn_In
            // 
            this.btn_In.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_In.Location = new System.Drawing.Point(547, 474);
            this.btn_In.Margin = new System.Windows.Forms.Padding(4);
            this.btn_In.Name = "btn_In";
            this.btn_In.Size = new System.Drawing.Size(153, 38);
            this.btn_In.TabIndex = 19;
            this.btn_In.Text = "In hóa đơn";
            this.btn_In.UseVisualStyleBackColor = true;
            this.btn_In.Click += new System.EventHandler(this.btn_In_Click);
            // 
            // btn_Huy
            // 
            this.btn_Huy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_Huy.Location = new System.Drawing.Point(383, 474);
            this.btn_Huy.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Huy.Name = "btn_Huy";
            this.btn_Huy.Size = new System.Drawing.Size(153, 38);
            this.btn_Huy.TabIndex = 18;
            this.btn_Huy.Text = "Hủy hóa đơn";
            this.btn_Huy.UseVisualStyleBackColor = true;
            // 
            // btn_Luu
            // 
            this.btn_Luu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_Luu.Location = new System.Drawing.Point(219, 474);
            this.btn_Luu.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Luu.Name = "btn_Luu";
            this.btn_Luu.Size = new System.Drawing.Size(153, 38);
            this.btn_Luu.TabIndex = 17;
            this.btn_Luu.Text = "Lưu";
            this.btn_Luu.UseVisualStyleBackColor = true;
            this.btn_Luu.Click += new System.EventHandler(this.btn_Luu_Click);
            // 
            // label_TongTien
            // 
            this.label_TongTien.AutoSize = true;
            this.label_TongTien.Location = new System.Drawing.Point(125, 435);
            this.label_TongTien.Name = "label_TongTien";
            this.label_TongTien.Size = new System.Drawing.Size(97, 20);
            this.label_TongTien.TabIndex = 0;
            this.label_TongTien.Text = "Không đồng";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(34, 435);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(85, 20);
            this.label18.TabIndex = 0;
            this.label18.Text = "Bằng chữ:";
            // 
            // txt_TongTien
            // 
            this.txt_TongTien.Enabled = false;
            this.txt_TongTien.Location = new System.Drawing.Point(690, 385);
            this.txt_TongTien.Name = "txt_TongTien";
            this.txt_TongTien.ReadOnly = true;
            this.txt_TongTien.Size = new System.Drawing.Size(199, 26);
            this.txt_TongTien.TabIndex = 15;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(583, 388);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(78, 20);
            this.label17.TabIndex = 0;
            this.label17.Text = "Tổng tiền";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.ForeColor = System.Drawing.Color.Red;
            this.label16.Location = new System.Drawing.Point(34, 388);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(243, 20);
            this.label16.TabIndex = 0;
            this.label16.Text = "Kích đúp một dòng hàng để xóa";
            // 
            // dgv_MatHang
            // 
            this.dgv_MatHang.AllowUserToAddRows = false;
            this.dgv_MatHang.AllowUserToDeleteRows = false;
            this.dgv_MatHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_MatHang.Location = new System.Drawing.Point(7, 118);
            this.dgv_MatHang.Name = "dgv_MatHang";
            this.dgv_MatHang.ReadOnly = true;
            this.dgv_MatHang.RowHeadersWidth = 51;
            this.dgv_MatHang.RowTemplate.Height = 24;
            this.dgv_MatHang.Size = new System.Drawing.Size(907, 251);
            this.dgv_MatHang.TabIndex = 0;
            this.dgv_MatHang.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_MatHang_CellClick);
            // 
            // cb_MaHang
            // 
            this.cb_MaHang.FormattingEnabled = true;
            this.cb_MaHang.Location = new System.Drawing.Point(150, 33);
            this.cb_MaHang.Name = "cb_MaHang";
            this.cb_MaHang.Size = new System.Drawing.Size(148, 28);
            this.cb_MaHang.TabIndex = 9;
            this.cb_MaHang.SelectedValueChanged += new System.EventHandler(this.cb_MaHang_SelectedValueChanged);
            // 
            // txt_ThanhTien
            // 
            this.txt_ThanhTien.Enabled = false;
            this.txt_ThanhTien.Location = new System.Drawing.Point(741, 75);
            this.txt_ThanhTien.Name = "txt_ThanhTien";
            this.txt_ThanhTien.ReadOnly = true;
            this.txt_ThanhTien.Size = new System.Drawing.Size(148, 26);
            this.txt_ThanhTien.TabIndex = 14;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(634, 78);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(87, 20);
            this.label15.TabIndex = 0;
            this.label15.Text = "Thành tiền";
            // 
            // txt_GiamGia
            // 
            this.txt_GiamGia.Location = new System.Drawing.Point(449, 75);
            this.txt_GiamGia.Name = "txt_GiamGia";
            this.txt_GiamGia.Size = new System.Drawing.Size(148, 26);
            this.txt_GiamGia.TabIndex = 13;
            this.txt_GiamGia.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_GiamGia_KeyDown);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(335, 78);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(108, 20);
            this.label14.TabIndex = 0;
            this.label14.Text = "Giảm giá (%)";
            // 
            // txt_DonGia
            // 
            this.txt_DonGia.Enabled = false;
            this.txt_DonGia.Location = new System.Drawing.Point(741, 36);
            this.txt_DonGia.Name = "txt_DonGia";
            this.txt_DonGia.ReadOnly = true;
            this.txt_DonGia.Size = new System.Drawing.Size(148, 26);
            this.txt_DonGia.TabIndex = 11;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(634, 42);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(66, 20);
            this.label13.TabIndex = 0;
            this.label13.Text = "Đơn giá";
            // 
            // txt_TenHang
            // 
            this.txt_TenHang.Enabled = false;
            this.txt_TenHang.Location = new System.Drawing.Point(449, 36);
            this.txt_TenHang.Name = "txt_TenHang";
            this.txt_TenHang.ReadOnly = true;
            this.txt_TenHang.Size = new System.Drawing.Size(148, 26);
            this.txt_TenHang.TabIndex = 10;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(335, 39);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(78, 20);
            this.label12.TabIndex = 0;
            this.label12.Text = "Tên hàng";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(34, 78);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(74, 20);
            this.label11.TabIndex = 0;
            this.label11.Text = "Số lượng";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(34, 36);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(73, 20);
            this.label10.TabIndex = 0;
            this.label10.Text = "Mã hàng";
            // 
            // btn_TimKiem
            // 
            this.btn_TimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_TimKiem.Location = new System.Drawing.Point(416, 821);
            this.btn_TimKiem.Margin = new System.Windows.Forms.Padding(4);
            this.btn_TimKiem.Name = "btn_TimKiem";
            this.btn_TimKiem.Size = new System.Drawing.Size(153, 28);
            this.btn_TimKiem.TabIndex = 22;
            this.btn_TimKiem.Text = "Tìm kiếm";
            this.btn_TimKiem.UseVisualStyleBackColor = true;
            this.btn_TimKiem.Click += new System.EventHandler(this.btn_TimKiem_Click);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label19.Location = new System.Drawing.Point(42, 824);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(96, 20);
            this.label19.TabIndex = 0;
            this.label19.Text = "Mã hóa đơn";
            // 
            // cb_TKMaHoaDon
            // 
            this.cb_TKMaHoaDon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cb_TKMaHoaDon.FormattingEnabled = true;
            this.cb_TKMaHoaDon.Location = new System.Drawing.Point(164, 821);
            this.cb_TKMaHoaDon.Name = "cb_TKMaHoaDon";
            this.cb_TKMaHoaDon.Size = new System.Drawing.Size(220, 28);
            this.cb_TKMaHoaDon.TabIndex = 21;
            this.cb_TKMaHoaDon.SelectedIndexChanged += new System.EventHandler(this.cb_TKMaHoaDon_SelectedIndexChanged);
            // 
            // FormHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(994, 873);
            this.Controls.Add(this.cb_TKMaHoaDon);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.btn_TimKiem);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "FormHoaDon";
            this.Text = "FormHoaDon";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormHoaDon_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormHoaDon_FormClosed);
            this.Load += new System.EventHandler(this.FormHoaDon_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormHoaDon_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.FormHoaDon_KeyPress);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_SoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_MatHang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txt_DiaChi;
        private System.Windows.Forms.TextBox txt_SDT;
        private System.Windows.Forms.TextBox txt_TenKhachHang;
        private System.Windows.Forms.TextBox txt_NhanVien;
        private System.Windows.Forms.TextBox txt_MaHoaDon;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cb_MaKhachHang;
        private System.Windows.Forms.DateTimePicker date_NgayBan;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txt_ThanhTien;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txt_GiamGia;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txt_DonGia;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txt_TenHang;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cb_MaHang;
        private System.Windows.Forms.DataGridView dgv_MatHang;
        private System.Windows.Forms.Label label_TongTien;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txt_TongTien;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Button btn_Them;
        private System.Windows.Forms.Button btn_Thoat;
        private System.Windows.Forms.Button btn_In;
        private System.Windows.Forms.Button btn_Huy;
        private System.Windows.Forms.Button btn_Luu;
        private System.Windows.Forms.Button btn_TimKiem;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.ComboBox cb_TKMaHoaDon;
        private System.Windows.Forms.NumericUpDown num_SoLuong;
        private System.Windows.Forms.TextBox txt_MaNhanVien;
    }
}