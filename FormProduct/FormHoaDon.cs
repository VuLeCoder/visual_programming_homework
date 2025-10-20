using System;
using System.Collections;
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
        private const string QUERY_HDB = "select * from tblHDBan where MaHDBan = ";

        private const string QUERY_CT = "select ct.MaHang, h.TenHang, ct.SoLuong, h.DonGiaBan, ct.GiamGia, ct.ThanhTien " +
                                     "from tblChiTietHDBan ct " +
                                     "join tblHang h on h.MaHang = ct.MaHang " +
                                     "where ct.MaHDBan = ";
        
        private const string QUERY_NV = "select TenNhanVien from tblNhanVien where MaNhanVien = ";
        private const string QUERY_KH = "select * from tblKhachHang where MaKhachHang = ";
        private const string QUERY_H = "select TenHang, SoLuong, DonGiaBan from tblHang where MaHang = ";

        private int id = 1;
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
            txt_MaHoaDon.Text = "";
            date_NgayBan.Text = "";
            cb_MaKhachHang.SelectedIndex = -1;
            //cb_MaNhanVien.SelectedIndex = -1;

            cb_MaHang.SelectedIndex = -1;
            num_SoLuong.Value = 0;
            txt_GiamGia.Text = "0";
        }

        private void setNhanVien(string MaNhanVien)
        {
            txt_MaNhanVien.Text = MaNhanVien;

            string query = QUERY_NV + "N'" + MaNhanVien + "'";
            DataTable nv = dtBase.DocBang(query);
            if (nv.Rows.Count > 0)
            {
                txt_NhanVien.Text = nv.Rows[0]["TenNhanVien"].ToString();
            }
        }

        private void FormHoaDon_Load(object sender, EventArgs e)
        {
            //ft.FillComboBox(cb_MaNhanVien, dtBase.DocBang("select MaNhanVien from tblNhanVien"), "MaNhanVien", "MaNhanVien");
            //cb_MaNhanVien.SelectedIndex = -1;
            setNhanVien(formMain.getUser());

            ft.FillComboBox(cb_MaKhachHang, dtBase.DocBang("select MaKhachHang from tblKhachHang"), "MaKhachHang", "MaKhachHang");
            cb_MaKhachHang.SelectedIndex = -1;

            ft.FillComboBox(cb_MaHang, dtBase.DocBang("select MaHang from tblHang"), "MaHang", "MaHang");
            cb_MaHang.SelectedIndex = -1;

            ft.FillComboBox(cb_TKMaHoaDon, dtBase.DocBang("select MaHDBan from tblHDBan"), "MaHDBan", "MaHDBan");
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

        //private void cb_MaNhanVien_SelectedValueChanged(object sender, EventArgs e)
        //{
        //    if (cb_MaNhanVien.SelectedIndex == -1) { txt_NhanVien.Text = ""; return; }
            
        //    string MaNhanVien = cb_MaNhanVien.SelectedValue.ToString();
        //    string query = QUERY_NV + "N'" + MaNhanVien + "'";

        //    DataTable nv = dtBase.DocBang(query);
        //    if (nv.Rows.Count > 0)
        //    {
        //        txt_NhanVien.Text = nv.Rows[0]["TenNhanVien"].ToString();
        //    }
        //}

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
            if(cnt > 0)
            {
                updateChiTietHD();
            }
        }

        private void updateChiTietHD()
        {
            string strInsert = "Insert into tblChiTietHDBan values('" +
                txt_MaHoaDon.Text + "', N'" + cb_MaHang.Text + "', " + (int)num_SoLuong.Value + ", " +
                float.Parse(txt_GiamGia.Text) + ", " + float.Parse(txt_ThanhTien.Text) + ")";
            dtBase.CapNhatDuLieu(strInsert);

            txt_TongTien.Text = (float.Parse(txt_TongTien.Text) + float.Parse(txt_ThanhTien.Text)).ToString();

            dgv_MatHang.DataSource = dtBase.DocBang("select MaHang, SoLuong, GiamGia, ThanhTien from tblChiTietHDBan where MaHDBan ='" + txt_MaHoaDon.Text + "'");
            //dgv_MatHang.Columns.Add("MaHang", "Mã hàng");
            dgv_MatHang.Columns[0].HeaderText = "Mã hàng";
            dgv_MatHang.Columns[0].Width = 150;

            //dgv_MatHang.Columns.Add("SoLuong", "Số lượng");
            dgv_MatHang.Columns[1].HeaderText = "Số lượng";
            dgv_MatHang.Columns[1].Width = 150;

            //dgv_MatHang.Columns.Add("GiamGia", "Giảm giá");
            dgv_MatHang.Columns[2].HeaderText = "Giảm giá";
            dgv_MatHang.Columns[2].Width = 150;

            //dgv_MatHang.Columns.Add("ThanhTien", "Thành tiền");
            dgv_MatHang.Columns[3].HeaderText = "Thành tiền";
            dgv_MatHang.Columns[3].Width = 150;
        }

        private void txt_GiamGia_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode != Keys.Enter) { return; }
            changeThanhTien();
        }

        private void num_SoLuong_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode != Keys.Enter) { return; }
            changeThanhTien();
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            ResetValue();
            //sinh mã hóa đơn HDB_ddMMyyyy0xxx
            string MaHD = "HĐB_";

            string dateString = date_NgayBan.Value.ToString("ddMMyyyy");
            MaHD += dateString;

            DataTable dtHD = dtBase.DocBang("select * from tblHDBan where MaHDBan = '" + MaHD + id.ToString("D4") + "'");
            while (dtHD.Rows.Count > 0)
            {
                ++id;
                dtHD = dtBase.DocBang("select * from tblHDBan where MaHDBan = '" + MaHD + id.ToString("D4") + "'");
            }

            MaHD += id.ToString("D4");
            txt_MaHoaDon.Text = MaHD;
            txt_TongTien.Text = "0";

            // check valid

            //if (btn_Them.Enabled == true)
            //{
            //    DataTable dtSP = dtBase.DocBang("select * from tblHDBan where MaHDBan = '" + txt_MaHoaDon.Text + "'");
            //    if (dtSP.Rows.Count > 0)
            //    {
            //        MessageBox.Show("Mã hóa đơn đã tồn tại. Mời bạn nhập mã khác!");
            //        txt_MaHoaDon.Focus();
            //        return;
            //    }

            //    txt_TongTien.Text = "100";
            //    string strInsert =
            //        "Insert into tblHDBan values('" +
            //            txt_MaHoaDon.Text + "', N'" + cb_MaNhanVien.Text + "', '" + date_NgayBan.Text + "', '" +
            //            cb_MaKhachHang.Text + "', " + int.Parse(txt_TongTien.Text) + ")";
            //    dtBase.CapNhatDuLieu(strInsert);
            //}
        }

        private void FormHoaDon_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void FormHoaDon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //Check valid
                
            }
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if(cb_MaKhachHang.Text.Trim().Length == 0)
            {
                cb_MaKhachHang.Focus();
                return;
            }

            string strInsert = "Insert into tblHDBan values ('" + 
                txt_MaHoaDon.Text + "', '" + txt_MaNhanVien.Text + "', '" + 
                date_NgayBan.Text + "', '" + cb_MaKhachHang.Text + "', " + 
                float.Parse(txt_TongTien.Text) + ")";
            dtBase.CapNhatDuLieu(strInsert);
        }

        private void btn_In_Click(object sender, EventArgs e)
        {

        }

        private void cb_TKMaHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            if(cb_TKMaHoaDon.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa chọn mã hóa đơn!");
                cb_TKMaHoaDon.Focus();
                return;
            }
            
            string query_hd = QUERY_HDB + "'" + cb_TKMaHoaDon.Text + "'";
            DataTable tbl_hd = dtBase.DocBang(query_hd);
            if(tbl_hd.Rows.Count > 0)
            {
                txt_MaHoaDon.Text = tbl_hd.Rows[0]["MaHDBan"].ToString();
                //cb_MaNhanVien.SelectedValue = tbl_hd.Rows[0]["MaNhanVien"].ToString();
                setNhanVien(tbl_hd.Rows[0]["MaNhanVien"].ToString());
                cb_MaKhachHang.SelectedValue = tbl_hd.Rows[0]["MaKhachHang"].ToString();
                txt_TongTien.Text = tbl_hd.Rows[0]["TongTien"].ToString();

                string query = QUERY_CT + "'" + cb_TKMaHoaDon.Text + "'";
                dgv_MatHang.DataSource = dtBase.DocBang(query);
            }           
        }

        private void txt_SDT_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) { return; }

            if (txt_SDT.Text.Trim().Length == 0) { return; }
            if (txt_SDT.Text.Trim().Length < 10)
            {
                MessageBox.Show("Số điện thoại phải có 10 chữ số");
                txt_SDT.Focus();
                return;
            }

            string querySDT = "select * from tblKhachHang where SoDienThoai = '" + txt_SDT.Text + "'";
            DataTable kh = dtBase.DocBang(querySDT);
            if (kh.Rows.Count > 0)
            {
                cb_MaKhachHang.SelectedValue = kh.Rows[0]["MaKhachHang"].ToString();
                txt_TenKhachHang.Text = kh.Rows[0]["TenKhachHang"].ToString();
                txt_DiaChi.Text = kh.Rows[0]["DiaChi"].ToString(); ;
                return;
            }

            if(MessageBox.Show("Bạn có muốn thêm khách hàng mới", "Thêm khách hàng",
                MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }

            txt_DiaChi.Text = "";
            txt_NhanVien.Text = "";
            cb_MaKhachHang.Text = SinhMaKhach();

            txt_TenKhachHang.Enabled = true;
            txt_DiaChi.Enabled = true;
            cb_MaKhachHang.Enabled = false;

            txt_NhanVien.Focus();
        }

        private string SinhMaKhach()
        {
            int idKH = dtBase.DocBang("select MaKhachHang from tblKhachHang").Rows.Count;
            string MaKH = idKH.ToString("D3");
            DataTable dtKhach = dtBase.DocBang("select * from tblKhachHang where MaKhachHang = '" + MaKH + "'");
            while (dtKhach.Rows.Count > 0)
            {
                ++idKH;
                MaKH = idKH.ToString("D3");
                dtKhach = dtBase.DocBang("select * from tblKhachHang where MaKhachHang = '" + MaKH + "'");
            }
            return MaKH;
        }

        private void AddNewKhachHang()
        {
            if(txt_DiaChi.Text.Trim().Length == 0)
            {
                return;
            }

            if (txt_TenKhachHang.Text.Trim().Length == 0)
            {
                return;
            }

            //if(cb_MaKhachHang.Text.Trim().Length == 0)
            //{

            //}

            //DataTable dtKhach = dtBase.DocBang("select * from tblKhachHang where MaKhachHang = '" + cb_MaKhachHang.Text + "'");
            //if (dtKhach.Rows.Count > 0)
            //{
            //    MessageBox.Show("Mã khách hàng đã tồn tại. Mời bạn nhập mã khác!");
            //    cb_MaKhachHang.Focus();
            //    return;
            //}

            string strInsert =
                "Insert into tblKhachHang values('" +
                    cb_MaKhachHang.Text + "', N'" + txt_TenKhachHang.Text + "', " +
                    "N'" + txt_DiaChi.Text + "', '" + txt_SDT.Text + "')";
            dtBase.CapNhatDuLieu(strInsert);

            MessageBox.Show("Thêm Khách hàng thành công!");
            txt_TenKhachHang.Enabled = false;
            txt_DiaChi.Enabled = false;
            cb_MaKhachHang.Enabled = true;
        }

        private void cb_MaKhachHang_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode != Keys.Enter) { return; }
            AddNewKhachHang();
        }

        private void txt_TenKhachHang_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) { return; }
            AddNewKhachHang();
        }

        private void txt_DiaChi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) { return; }
            AddNewKhachHang();
        }

        private void dgv_MatHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) { return; }
            
            DataGridViewRow row = dgv_MatHang.Rows[e.RowIndex];
            string queryDel = "delete tblChiTietHDBan where MaHDBan = '" + 
                txt_MaHoaDon.Text + "' and MaHang = '" + row.Cells["MaHang"].Value.ToString() + "'";
            dtBase.CapNhatDuLieu(queryDel);

            dgv_MatHang.DataSource = dtBase.DocBang("select MaHang, SoLuong, GiamGia, ThanhTien from tblChiTietHDBan where MaHDBan ='" + txt_MaHoaDon.Text + "'");

            //MessageBox.Show("Xóa thành công");
        }
    }
}
