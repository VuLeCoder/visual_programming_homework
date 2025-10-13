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
    public partial class FormKhachHang : Form
    {
        private const string QUERY = "select * from tblKhachHang";

        private FormMain form;
        Classes.DataProcesser dtBase = new Classes.DataProcesser();

        public FormKhachHang(FormMain form)
        {
            InitializeComponent();
            this.form = form;
        }

        private void ResetValue()
        {
            txt_MaKhach.Text = "";
            txt_TenKhach.Text = "";
            txt_DiaChi.Text = "";
            txt_SDT.Text = "";
        }

        private void FormKhachHang_Load(object sender, EventArgs e)
        {
            dgv_Khach.DataSource = dtBase.DocBang(QUERY);

            dgv_Khach.Columns[0].HeaderText = "Mã khách hàng";
            dgv_Khach.Columns[0].Width = 150;

            dgv_Khach.Columns[1].HeaderText = "Tên khách hàng";
            dgv_Khach.Columns[1].Width = 250;

            dgv_Khach.Columns[2].HeaderText = "Địa chỉ";
            dgv_Khach.Columns[2].Width = 300;

            dgv_Khach.Columns[3].HeaderText = "Số điện thoại";
            dgv_Khach.Columns[3].Width = 150;

            btn_Them.Enabled = true;
            btn_Thoat.Enabled = true;

            btn_Luu.Enabled = false;
            btn_Sua.Enabled = false;
            btn_BoQua.Enabled = false;
            btn_Xoa.Enabled = false;
        }

        private void FormKhachHang_FormClosed(object sender, FormClosedEventArgs e)
        {
            form.Show();
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormKhachHang_FormClosing(object sender, FormClosingEventArgs e)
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

        private void btn_BoQua_Click(object sender, EventArgs e)
        {
            btn_Them.Enabled = false;
            btn_Xoa.Enabled = false;
            btn_Luu.Enabled = true;
            btn_BoQua.Enabled = true;
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (txt_MaKhach.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập mã khách hàng");
                txt_MaKhach.Focus();
                return;
            }

            if (txt_TenKhach.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập tên khách hàng");
                txt_TenKhach.Focus();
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

            if (btn_Them.Enabled == true)
            {
                DataTable dtKhach = dtBase.DocBang(QUERY + " where MaKhachHang = '" + txt_MaKhach.Text + "'");
                if (dtKhach.Rows.Count > 0)
                {
                    MessageBox.Show("Mã khách hàng đã tồn tại. Mời bạn nhập mã khác!");
                    txt_MaKhach.Focus();
                    return;
                }

                string strInsert =
                    "Insert into tblKhachHang values('" +
                        txt_MaKhach.Text + "', N'" + txt_TenKhach.Text + "', " +
                        "N'" + txt_DiaChi.Text + "', '" + txt_SDT.Text + "')";
                dtBase.CapNhatDuLieu(strInsert);
            }

            if (btn_Sua.Enabled == true)
            {
                string strUpdate =
                    "update tblKhachHang set " +
                    "TenKhachHang = N'" + txt_TenKhach.Text + "', " +
                    "DiaChi = '" + txt_DiaChi.Text + "', " +
                    "SoDienThoai = '" + txt_SDT.Text + "', " +
                    "where MaKhachHang = '" + txt_MaKhach.Text + "'";
                dtBase.CapNhatDuLieu(strUpdate);
            }

            dgv_Khach.DataSource = dtBase.DocBang(QUERY);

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
            if (MessageBox.Show("Bạn có muốn xóa không?", "Xóa mặt hàng",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string strDelete =
                    "delete tblKhachHang " +
                    "where MaKhachHang = '" + txt_MaKhach.Text + "'";
                dtBase.CapNhatDuLieu(strDelete);
                dgv_Khach.DataSource = dtBase.DocBang(QUERY);
            }

            ResetValue();

            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;
            btn_Luu.Enabled = false;
            btn_BoQua.Enabled = false;

            btn_Them.Enabled = true;
        }

        private void dgv_Khach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            btn_Sua.Enabled = true;
            btn_Xoa.Enabled = true;
            btn_BoQua.Enabled = true;

            btn_Them.Enabled = false;
            btn_Luu.Enabled = false;

            txt_MaKhach.Text = dgv_Khach.CurrentRow.Cells[0].Value.ToString();
            txt_TenKhach.Text = dgv_Khach.CurrentRow.Cells[1].Value.ToString();
            txt_DiaChi.Text = dgv_Khach.CurrentRow.Cells[2].Value.ToString();
            txt_SDT.Text = dgv_Khach.CurrentRow.Cells[3].Value.ToString();
        }
    }
}
