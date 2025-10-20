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
    public partial class FormChatLieu : Form
    {
        Classes.DataProcesser dtBase = new Classes.DataProcesser();
        private FormMain form;
        public FormChatLieu(FormMain form)
        {
            this.form = form;
            InitializeComponent();
        }

        private void ResetForm()
        {
            txt_MaChatLieu.Text = "";
            txt_TenChatLieu.Text = "";
            txt_MaChatLieu.Enabled = true;
        }

        private void FormChatLieu_Load(object sender, EventArgs e)
        {
            //Load dữ liệu lên dgv_Hang
            DataTable dtChatLieu = dtBase.DocBang("select * from tblChatLieu");
            dgv_ChatLieu.DataSource = dtChatLieu;

            //Định dạng dataGrid
            dgv_ChatLieu.Columns[0].HeaderText = "Mã chất liệu";
            dgv_ChatLieu.Columns[0].Width = 150;

            dgv_ChatLieu.Columns[1].HeaderText = "Tên chất liệu";
            dgv_ChatLieu.Columns[1].Width = 250;

            dgv_ChatLieu.BackgroundColor = Color.LightBlue;
            dtChatLieu.Dispose();

            //Cấm click các nút Sửa, Xóa, Lưu và Bỏ qua
            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;
            btn_Luu.Enabled = false;
            btn_BoQua.Enabled = false;

            btn_Them.Enabled = true;
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;

            btn_Them.Enabled = true;
            btn_Luu.Enabled = true;
            btn_BoQua.Enabled = true;

            ResetForm();
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (txt_MaChatLieu.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập mã chất liệu");
                txt_MaChatLieu.Focus();
                return;
            }

            if (txt_TenChatLieu.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập tên chất liệu");
                txt_TenChatLieu.Focus();
                return;
            }

            if (btn_Them.Enabled == true)
            {
                DataTable dtCL = dtBase.DocBang("select * from tblChatLieu where MaChatLieu = '" + txt_MaChatLieu.Text + "'");
                if (dtCL.Rows.Count > 0)
                {
                    MessageBox.Show("Mã chất liệu đã tồn tại. Mời bạn nhập mã khác!");
                    txt_MaChatLieu.Focus();
                    return;
                }

                string strInsert =
                    "Insert into tblChatLieu values('" +
                        txt_MaChatLieu.Text + "', N'" + txt_TenChatLieu.Text + "')";
                dtBase.CapNhatDuLieu(strInsert);
            }

            if (btn_Sua.Enabled == true)
            {
                string strUpdate =
                    "update tblChatLieu set " +
                    "TenChatLieu = '" + txt_TenChatLieu.Text + "' " +
                    "where MaChatLieu = '" + txt_MaChatLieu.Text +"'";
                dtBase.CapNhatDuLieu(strUpdate);
            }

            //Load dữ liệu lên dgv_Hang
            DataTable dtChatLieu = dtBase.DocBang("select * from tblChatLieu");
            dgv_ChatLieu.DataSource = dtChatLieu;

            //Đưa form về trạng thái ban đầu
            ResetForm();

            //Cầm click các nút Sửa, Xóa, Lưu và Bỏ qua
            //Chỉ click được nút Thêm mới
            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;
            btn_Luu.Enabled = false;
            btn_BoQua.Enabled = false;

            btn_Them.Enabled = true;
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            btn_Them.Enabled = false;
            btn_Xoa.Enabled = false;
            btn_Luu.Enabled = true;
            btn_BoQua.Enabled = true;
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn xóa không?", "Xóa chất liệu",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string strDelete =
                    "delete tblChatLieu " +
                    "where MaChatLieu = '" + txt_MaChatLieu.Text + "'";
                dtBase.CapNhatDuLieu(strDelete);
                dgv_ChatLieu.DataSource = dtBase.DocBang("select * from tblChatLieu");
            }

            //Đưa form về trạng thái ban đầu
            ResetForm();

            //Cầm click các nút Sửa, Xóa, Lưu và Bỏ qua
            //Chỉ click được nút Thêm mới
            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;
            btn_Luu.Enabled = false;
            btn_BoQua.Enabled = false;

            btn_Them.Enabled = true;
        }

        private void btn_BoQua_Click(object sender, EventArgs e)
        {
            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;
            btn_Luu.Enabled = false;
            btn_BoQua.Enabled = false;

            btn_Them.Enabled = true;

            ResetForm();
        }

        private void dgv_ChatLieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txt_MaChatLieu.Enabled = false;
            // Nhấn được các nút Sửa, Xóa, Bỏ qua.
            // Vô hiệu hóa nút Thêm mới, Lưu
            btn_Sua.Enabled = true;
            btn_Xoa.Enabled = true;
            btn_BoQua.Enabled = true;

            btn_Them.Enabled = false;
            btn_Luu.Enabled = false;

            // Hiển thị dữ liệu chi tiết
            txt_MaChatLieu.Text = dgv_ChatLieu.CurrentRow.Cells[0].Value.ToString();
            txt_TenChatLieu.Text = dgv_ChatLieu.CurrentRow.Cells[1].Value.ToString();
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormChatLieu_FormClosed(object sender, FormClosedEventArgs e)
        {
            form.Show();
        }

        private void FormChatLieu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn thoát không", "Thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
