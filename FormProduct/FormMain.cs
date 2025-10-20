using FormProduct.Login;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormProduct
{
    public partial class FormMain : Form
    {
        private FormLogin login;
        public FormMain(FormLogin login)
        {
            this.login = login;
            InitializeComponent();
        }

        public string getUser()
        {
            return login.getUser();
        } 

        private void ts_ChatLieu_Click(object sender, EventArgs e)
        {
            FormChatLieu formChatLieu = new FormChatLieu(this);
            formChatLieu.Show();
            this.Hide();
        }

        private void ts_NhanVien_Click(object sender, EventArgs e)
        {
            FormNhanVien formNhanVien = new FormNhanVien(this);
            formNhanVien.Show();
            this.Hide();
        }

        private void ts_KhachHang_Click(object sender, EventArgs e)
        {
            FormKhachHang formKhachHang = new FormKhachHang(this);
            formKhachHang.Show();
            this.Hide();
        }

        private void ts_HangHoa_Click(object sender, EventArgs e)
        {
            Form1 formHangHoa = new Form1(this);
            formHangHoa.Show();
            this.Hide();
        }

        private void ts_HoaDon_Click(object sender, EventArgs e)
        {
            FormHoaDon formHoaDon = new FormHoaDon(this);
            formHoaDon.Show();
            this.Hide();
        }

        private void ts_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            login.Show();
        }
    }
}
