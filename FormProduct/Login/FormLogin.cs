using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FormProduct.Classes;

namespace FormProduct.Login
{
    public partial class FormLogin : Form
    {
        DataProcesser db = new DataProcesser();
        private string username;

        public FormLogin()
        {
            InitializeComponent();
        }

        public string getUser()
        {
            return username;
        }

        private void btn_DangNhap_Click(object sender, EventArgs e)
        {
            if(txt_Username.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập tên đăng nhập!");
                txt_Username.Focus();
                return;
            }

            if(txt_Password.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập mật khẩu");
                txt_Password.Focus();
                return;
            }

            string queryUser = "select * from tblNhanVien where MaNhanVien = '" + txt_Username.Text + "' and password = '" + txt_Password.Text + "'";
            if(db.DocBang(queryUser).Rows.Count > 0)
            {
                username = txt_Username.Text;
                FormMain formMain = new FormMain(this);

                this.Hide();
                formMain.Show();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu chưa đúng");
                txt_Username.Focus();
            }
        }
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }

        private void btn_HuyBo_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn thoát không", "Thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void txt_Password_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Ngăn xuống dòng
            }
        }
        
        private void btn_DangKy_Click(object sender, EventArgs e)
        {

        }

        private void txt_Username_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
