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
    public partial class FormHoaDon : Form
    {
        private const string QUERY = "select ct.MaHang, h.TenHang, ct.SoLuong, ct.DonGia, ct.GiamGia, ct.ThanhTien" +
                                     "from tblChiTietHDBan ct" +
                                     "join tblHang h on h.MaHang = ct.MaHang" +
                                     "where ct.MaHDBan = ";
        
        private const string QUERY_HDB = "from tblHDBan";
        private const string QUERY_CT = "from tblChiTietHDBan";
        private const string QUERY_NV = "select TenNhanVien from tblNhanVien where MaNhanVien = ";
        private const string QUERY_KH = "select * from tblKhachHang where MaKhachHang = ";
        private const string QUERY_H = "select TenHang, SoLuong, DonGiaBan from tblHang where MaHang = ";
        
        private FormMain formMain;
        Classes.DataProcesser dtBase = new Classes.DataProcesser();
        Classes.Function ft = new Classes.Function();
        public FormHoaDon(FormMain formMain)
        {
            this.formMain = formMain;
            InitializeComponent();
        }

        private void ResetValue()
        {

        }

        private void FormHoaDon_Load(object sender, EventArgs e)
        {
            ft.FillComboBox(cb_MaNhanVien, dtBase.DocBang("select MaNhanVien from tblNhanVien"), "MaNhanVien", "MaNhanVien");
            cb_MaNhanVien.SelectedIndex = -1;

            ft.FillComboBox(cb_MaKhachHang, dtBase.DocBang("select MaKhachHang from tblKhachHang"), "MaKhachHang", "MaKhachHang");
            cb_MaKhachHang.SelectedIndex = -1;

            DataTable dtH = dtBase.DocBang("select MaHang from tblHang");
            ft.FillComboBox(cb_MaHang, dtH, "MaHang", "MaHang");
            cb_MaHang.SelectedIndex = -1;

            ft.FillComboBox(cb_TKMaHoaDon, dtH, "MaHang", "MaHang");
            cb_TKMaHoaDon.SelectedIndex = -1;

            
            txt_GiamGia.Text = "0";
        }

        private void FormHoaDon_FormClosed(object sender, FormClosedEventArgs e)
        {
            formMain.Show();
        }

        private void FormHoaDon_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn thoát không", "Thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cb_MaNhanVien_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cb_MaNhanVien.SelectedIndex == -1) { txt_NhanVien.Text = ""; return; }
            
            string MaNhanVien = cb_MaNhanVien.SelectedValue.ToString();
            string query = QUERY_NV + "N'" + MaNhanVien + "'";

            DataTable nv = dtBase.DocBang(query);
            if (nv.Rows.Count > 0)
            {
                txt_NhanVien.Text = nv.Rows[0]["TenNhanVien"].ToString();
            }
        }

        private void cb_MaKhachHang_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cb_MaKhachHang.SelectedIndex == -1) { 
                txt_TenKhachHang.Text = "";
                txt_DiaChi.Text = "";
                txt_SDT.Text = "";
                return; 
            }

            string MaKhachHang = cb_MaKhachHang.SelectedValue.ToString();
            string query = QUERY_KH + "N'" + MaKhachHang + "'";

            DataTable kh = dtBase.DocBang(query);
            if (kh.Rows.Count > 0)
            {
                txt_TenKhachHang.Text = kh.Rows[0]["TenKhachHang"].ToString();
                txt_DiaChi.Text = kh.Rows[0]["DiaChi"].ToString(); ;
                txt_SDT.Text = kh.Rows[0]["SoDienThoai"].ToString(); ;
            }
        }

        private void cb_MaHang_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cb_MaHang.SelectedIndex == -1)
            {
                txt_TenHang.Text = "";
                txt_DonGia.Text = "";
                txt_ThanhTien.Text = "";
                return;
            }

            string MaHang = cb_MaHang.SelectedValue.ToString();
            string query = QUERY_H + "N'" + MaHang + "'";

            DataTable h = dtBase.DocBang(query);
            if (h.Rows.Count > 0)
            {
                txt_TenHang.Text = h.Rows[0]["TenHang"].ToString();
                txt_DonGia.Text = h.Rows[0]["DonGiaBan"].ToString();
                num_SoLuong.Maximum = int.Parse(h.Rows[0]["SoLuong"].ToString());
            }
        }

        private void changeThanhTien()
        {
            int cnt = (int)num_SoLuong.Value;
            float giamGia = 0;
            if(txt_GiamGia.Text.Trim().Length > 0)
            {
                giamGia = float.Parse(txt_GiamGia.Text);
            }
            float donGia = 0;
            if (txt_DonGia.Text.Trim() != "")
            {
                donGia = float.Parse(txt_DonGia.Text);
            }

            txt_ThanhTien.Text = ((1.0 - giamGia/100) * donGia * cnt).ToString();
        }

        private void num_SoLuong_ValueChanged(object sender, EventArgs e)
        {
            changeThanhTien();
        }

        private void txt_GiamGia_TextChanged(object sender, EventArgs e)
        {
            changeThanhTien();
        }
    }
}
