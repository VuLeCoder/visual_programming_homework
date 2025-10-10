using FormProduct.Classes;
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
    public partial class Form1 : Form
    {
        private FormLogin login;

        Classes.DataProcesser dtBase = new Classes.DataProcesser();
        Classes.Function ft = new Classes.Function();
        string fileAnh = "";

        public Form1(FormLogin login)
        {
            InitializeComponent();
            this.login = login;
        }

        private void ResetValue()
        {
            txt_MaHang.Text = "";
            txt_TenHang.Text = "";
            cb_ChatLieu.Text = "";
            txt_SoLuong.Text = "";
            txt_DonGiaNhap.Text = "";
            txt_DonGiaBan.Text = "";
            pb_Anh.Image = null;
            txt_GhiChu.Text = "";

            txt_MaHang.Focus();
        }

        private void FormLoad(object sender, EventArgs e)
        {
            //Lấy dữ liệu của bảng chất liệu đổ vào cb_ChatLieu
            DataTable dtChatLieu = dtBase.DocBang("select * from tblChatLieu");
            ft.FillComboBox(cb_ChatLieu, dtChatLieu, "TenChatLieu", "MaChatLieu");
            cb_ChatLieu.SelectedIndex = -1;

            //Load dữ liệu lên dgv_Hang
            DataTable dtHang = dtBase.DocBang("select * from tblHang");
            dgv_Hang.DataSource = dtHang;

            //Định dạng dataGrid
            dgv_Hang.Columns[0].HeaderText = "Mã hàng";
            dgv_Hang.Columns[0].Width = 150;

            dgv_Hang.Columns[1].HeaderText = "Tên hàng";
            dgv_Hang.Columns[1].Width = 250;

            dgv_Hang.Columns[2].HeaderText = "Mã CL";
            dgv_Hang.Columns[2].Width = 150;

            dgv_Hang.Columns[3].HeaderText = "Số lượng";
            dgv_Hang.Columns[3].Width = 150;

            dgv_Hang.Columns[4].HeaderText = "Giá nhập";
            dgv_Hang.Columns[4].Width = 150;

            dgv_Hang.Columns[5].HeaderText = "Giá bán";
            dgv_Hang.Columns[5].Width = 150;

            dgv_Hang.Columns[6].HeaderText = "File ảnh";
            dgv_Hang.Columns[6].Width = 150;

            dgv_Hang.BackgroundColor = Color.LightBlue;
            dtHang.Dispose();

            //Cấm click các nút Sửa, Xóa, Lưu và Bỏ qua
            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;
            btn_Luu.Enabled = false;
            btn_BoQua.Enabled = false;

            btn_ThemMoi.Enabled = true;
        }

        private void btn_Anh_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlgAnh = new OpenFileDialog();
            dlgAnh.Filter = "Bitmap (*.bmp)|*.bmp |Gif (*.gif) |*.gif |All files (*.*)|*.*";
            dlgAnh.InitialDirectory = Application.StartupPath;
            dlgAnh.FilterIndex = 3;
            dlgAnh.Title = "Chọn ảnh để hiển thị";

            if(dlgAnh.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                //Lấy tên, đường dẫn ảnh khi người dùng chọn trong hộp hội thoại OpenDialog
                // Sau đố gán cho thuộc tính Imag của PictureBox
                pb_Anh.Image = Image.FromFile(dlgAnh.FileName);
                string[] str = dlgAnh.FileName.Split('\\'); //Cắt tên file ảnh để lưu vào CSDL
                fileAnh = str[str.Length - 1].ToString();
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            //Cấm click vào các nút Thêm, Xóa. Click được vào nút Lưu và Bỏ qua
            btn_ThemMoi.Enabled = false;
            btn_Xoa.Enabled = false;
            btn_Luu.Enabled = true;
            btn_BoQua.Enabled = true;
        }

        private void btn_ThemMoi_Click(object sender, EventArgs e)
        {
            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;

            btn_ThemMoi.Enabled = true;
            btn_Luu.Enabled = true;
            btn_BoQua.Enabled = true;

            ResetValue();
        }

        private void btn_BoQua_Click(object sender, EventArgs e)
        {
            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;
            btn_Luu.Enabled = false;
            btn_BoQua.Enabled = false;

            btn_ThemMoi.Enabled = true;

            ResetValue();
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if(txt_MaHang.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập mã hàng");
                txt_MaHang.Focus();
                return;
            }

            if (txt_TenHang.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập tên hàng");
                txt_TenHang.Focus();
                return;
            }

            if (cb_ChatLieu.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải chọn chất liệu");
                cb_ChatLieu.Focus();
                return;
            }

            if (txt_SoLuong.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập số lượng");
                txt_SoLuong.Focus();
                return;
            }

            if (txt_DonGiaNhap.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập đơn giá nhâp");
                txt_DonGiaNhap.Focus();
                return;
            }

            if (txt_DonGiaBan.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập đơn giá bán");
                txt_DonGiaBan.Focus();
                return;
            }

            //Thực hiện thêm mới và cập nhật lại dataGirdView
            if(btn_ThemMoi.Enabled == true)
            {
                DataTable dtSP = dtBase.DocBang("select * from tblHang where MaHang = '" + txt_MaHang.Text + "'");
                if(dtSP.Rows.Count > 0)
                {
                    MessageBox.Show("Mã sản phẩm đã tồn tại. Mời bạn nhập mã khác!");
                    txt_MaHang.Focus();
                    return;
                }

                string strInsert =
                    "Insert into tblHang values('" +
                        txt_MaHang.Text + "', N'" + txt_TenHang.Text + "', " + cb_ChatLieu.SelectedValue + ", " +
                        int.Parse(txt_SoLuong.Text) + ", " +
                        float.Parse(txt_DonGiaNhap.Text) + ", " + float.Parse(txt_DonGiaBan.Text) + ", '" +
                        fileAnh + "', N'" + txt_GhiChu.Text + "')";
                dtBase.CapNhatDuLieu(strInsert);
            }

            //Thực hiện sửa dữ liệu
            if(btn_Sua.Enabled == true)
            {
                string strUpdate =
                    "update tblHang set " +
                    "TenHang = N'" + txt_TenHang.Text + "', " +
                    "MaChatLieu = '" + cb_ChatLieu.SelectedValue + "', " +
                    "SoLuong = " + Convert.ToInt16(txt_SoLuong.Text) + ", " +
                    "DonGiaNhap = " + float.Parse(txt_DonGiaNhap.Text) + ", " +
                    "DonGiaBan = " + float.Parse(txt_DonGiaBan.Text) + ", " +
                    "FileAnh = '" + fileAnh + "', " +
                    "GhiChu = N'" + txt_GhiChu.Text + "' " +
                    "where MaHang = '" + txt_MaHang.Text + "'";
                dtBase.CapNhatDuLieu(strUpdate);
            }

            //Load dữ liệu lên dgv_Hang
            DataTable dtHang = dtBase.DocBang("select * from tblHang");
            dgv_Hang.DataSource = dtHang;

            //Đưa form về trạng thái ban đầu
            ResetValue();

            //Cầm click các nút Sửa, Xóa, Lưu và Bỏ qua
            //Chỉ click được nút Thêm mới
            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;
            btn_Luu.Enabled = false;
            btn_BoQua.Enabled = false;

            btn_ThemMoi.Enabled = true;
        }

        private void dgv_Hang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Nhấn được các nút Sửa, Xóa, Bỏ qua.
            // Vô hiệu hóa nút Thêm mới, Lưu
            btn_Sua.Enabled = true;
            btn_Xoa.Enabled = true;
            btn_BoQua.Enabled = true;

            btn_ThemMoi.Enabled = false;
            btn_Luu.Enabled = false;

            // Hiển thị dữ liệu chi tiết
            txt_MaHang.Text = dgv_Hang.CurrentRow.Cells[0].Value.ToString();
            txt_TenHang.Text = dgv_Hang.CurrentRow.Cells[1].Value.ToString();
            cb_ChatLieu.SelectedValue = dgv_Hang.CurrentRow.Cells[2].Value.ToString();
            txt_SoLuong.Text = dgv_Hang.CurrentRow.Cells[3].Value.ToString();
            txt_DonGiaNhap.Text = dgv_Hang.CurrentRow.Cells[4].Value.ToString();
            txt_DonGiaBan.Text = dgv_Hang.CurrentRow.Cells[5].Value.ToString();

            try
            {
                pb_Anh.Image = Image.FromFile("Images\\Hang\\" + dgv_Hang.CurrentRow.Cells[6].Value.ToString());
            }
            catch { }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Bạn có muốn xóa không?", "Xóa mặt hàng",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string strDelete =
                    "delete tblHang " +
                    "where MaHang = '" + txt_MaHang.Text + "'";
                dtBase.CapNhatDuLieu(strDelete);
                dgv_Hang.DataSource = dtBase.DocBang("select * from tblHang");
            }

            //Đưa form về trạng thái ban đầu
            ResetValue();

            //Cầm click các nút Sửa, Xóa, Lưu và Bỏ qua
            //Chỉ click được nút Thêm mới
            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;
            btn_Luu.Enabled = false;
            btn_BoQua.Enabled = false;

            btn_ThemMoi.Enabled = true;
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            if (
                txt_MaHang.Text.Trim() == "" &&
                txt_TenHang.Text.Trim() == "" &&
                cb_ChatLieu.Text.Trim() == "" &&
                txt_SoLuong.Text.Trim() == "" &&
                txt_DonGiaNhap.Text.Trim() == "" &&
                txt_DonGiaBan.Text.Trim() == ""
            )
            {
                MessageBox.Show("Bạn phải nhập ít nhất một thông tin hàng hóa để tìm kiếm");
                txt_MaHang.Focus();
                return;
            }

            string sql = "select * from tblHang where 1 = 1";

            if (txt_MaHang.Text.Trim() != "")
                sql += " and MaHang = '" + txt_MaHang.Text.Trim() + "'";

            if (txt_TenHang.Text.Trim() != "")
                sql += " and TenHang like N'%" + txt_TenHang.Text.Trim() + "%'";

            if (cb_ChatLieu.Text.Trim() != "")
                sql += " and MaChatLieu = '" + cb_ChatLieu.SelectedValue + "'";

            if (txt_SoLuong.Text.Trim() != "")
                sql += " and SoLuong = " + txt_SoLuong.Text.Trim();

            if (txt_DonGiaNhap.Text.Trim() != "")
                sql += " and DonGiaNhap = " + txt_DonGiaNhap.Text.Trim();

            if (txt_DonGiaBan.Text.Trim() != "")
                sql += " and DonGiaBan = " + txt_DonGiaBan.Text.Trim();

            // Đưa dữ liệu ra dgv_Hang
            dgv_Hang.DataSource = dtBase.DocBang(sql);
        }

        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn thoát không", "Thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            login.Show();
        }
    }
}
