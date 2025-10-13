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
    public partial class FormNhanVien : Form
    {
        private string QUERY = "select * from tblNhanVien";
        private FormMain form;
        Classes.DataProcesser dtBase = new Classes.DataProcesser();

        public FormNhanVien(FormMain form)
        {
            this.form = form;
            InitializeComponent();
        }

        private void ResetValue()
        {
            txt_MaNhanVien.Text = "";
            txt_TenNhanVien.Text = "";
            txt_NgaySinh.Text = "";
            txt_DiaChi.Text = "";
            txt_SDT.Text = "";
            rdb_Nam.Checked = false;
            rdb_Nu.Checked = false;
        }

        private void FormNhanVien_Load(object sender, EventArgs e)
        {
            dgv_NhanVien.DataSource = dtBase.DocBang(QUERY);

            dgv_NhanVien.Columns[0].HeaderText = "Mã nhân viên";
            dgv_NhanVien.Columns[0].Width = 150;

            dgv_NhanVien.Columns[1].HeaderText = "Tên nhân viên";
            dgv_NhanVien.Columns[1].Width = 250;

            dgv_NhanVien.Columns[2].HeaderText = "Giới tính";
            dgv_NhanVien.Columns[2].Width = 100;

            dgv_NhanVien.Columns[3].HeaderText = "Ngày sinh";
            dgv_NhanVien.Columns[3].Width = 150;

            dgv_NhanVien.Columns[4].HeaderText = "Địa chỉ";
            dgv_NhanVien.Columns[4].Width = 300;

            dgv_NhanVien.Columns[5].HeaderText = "Số điện thoại";
            dgv_NhanVien.Columns[5].Width = 150;

            btn_Them.Enabled = true;
            btn_Thoat.Enabled = true;

            btn_Luu.Enabled = false;
            btn_Sua.Enabled = false;
            btn_BoQua.Enabled = false;
            btn_Xoa.Enabled = false;
        }

        private void FormNhanVien_FormClosed(object sender, FormClosedEventArgs e)
        {
            form.Show();
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormNhanVien_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn thoát không", "Thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;

            btn_Them.Enabled = true;
            btn_Luu.Enabled = true;
            btn_BoQua.Enabled = true;

            ResetValue();
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (txt_MaNhanVien.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập mã nhân viên");
                txt_MaNhanVien.Focus();
                return;
            }

            if (txt_TenNhanVien.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập tên nhân viên");
                txt_TenNhanVien.Focus();
                return;
            }

            if (txt_NgaySinh.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập ngày sinh");
                txt_NgaySinh.Focus();
                return;
            }

            if (txt_DiaChi.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập địa chỉ");
                txt_DiaChi.Focus();
                return;
            }

            if (txt_SDT.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập số điện thoại");
                txt_SDT.Focus();
                return;
            }

            if ((rdb_Nam.Checked | rdb_Nu.Checked) == false)
            {
                MessageBox.Show("Bạn phải chọn giới tính");
                rdb_Nam.Focus();
                return;
            }

            string GioiTinh = "Nữ";
            if(rdb_Nam.Checked) { GioiTinh = "Nam"; }

            if (btn_Them.Enabled == true)
            {
                DataTable dtNhanVien = dtBase.DocBang(QUERY + " where MaNhanVien = '" + txt_MaNhanVien.Text + "'");
                if (dtNhanVien.Rows.Count > 0)
                {
                    MessageBox.Show("Mã nhân viên đã tồn tại. Mời bạn nhập mã khác!");
                    txt_MaNhanVien.Focus();
                    return;
                }

                string strInsert =
                    "Insert into tblNhanVien values('" +
                        txt_MaNhanVien.Text + "', N'" + txt_TenNhanVien.Text + "', '" + 
                        txt_NgaySinh.Text + "', N'" + GioiTinh + "', N'" +
                        txt_DiaChi.Text + "', '" + txt_SDT.Text + "')";
                dtBase.CapNhatDuLieu(strInsert);
            }

            if (btn_Sua.Enabled == true)
            {
                string strUpdate =
                    "update tblNhanVien set " +
                    "TenNhanVien = N'" + txt_TenNhanVien.Text + "', " +
                    "NgaySinh = '" + txt_NgaySinh.Text + "', " +
                    "GioiTinh = '" + GioiTinh + "', " +
                    "DiaChi = '" + txt_DiaChi.Text + "', " +
                    "SoDienThoai = '" + txt_SDT.Text + "', " +
                    "where MaNhanVien = '" + txt_MaNhanVien.Text + "'";
                dtBase.CapNhatDuLieu(strUpdate);
            }

            dgv_NhanVien.DataSource = dtBase.DocBang(QUERY);

            ResetValue();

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
            if (MessageBox.Show("Bạn có muốn xóa không?", "Xóa nhân viên",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string strDelete =
                    "delete tblNhanVien " +
                    "where MaNhanVien = '" + txt_MaNhanVien.Text + "'";
                dtBase.CapNhatDuLieu(strDelete);
                dgv_NhanVien.DataSource = dtBase.DocBang(QUERY);
            }

            ResetValue();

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

            ResetValue();
        }

        private void dgv_NhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btn_Sua.Enabled = true;
            btn_Xoa.Enabled = true;
            btn_BoQua.Enabled = true;

            btn_Them.Enabled = false;
            btn_Luu.Enabled = false;

            txt_MaNhanVien.Text = dgv_NhanVien.CurrentRow.Cells[0].Value.ToString();
            txt_TenNhanVien.Text = dgv_NhanVien.CurrentRow.Cells[1].Value.ToString();
            txt_NgaySinh.Text = dgv_NhanVien.CurrentRow.Cells[3].Value.ToString();
            txt_DiaChi.Text = dgv_NhanVien.CurrentRow.Cells[4].Value.ToString();
            txt_SDT.Text = dgv_NhanVien.CurrentRow.Cells[5].Value.ToString();

            string GioiTinh = dgv_NhanVien.CurrentRow.Cells[2].Value.ToString();
            if(GioiTinh == "Nam") { rdb_Nam.Checked = true; }
            else { rdb_Nu.Checked = true; }
        }
    }
}
