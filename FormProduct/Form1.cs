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
        Classes.DataProcesser dtBase = new Classes.DataProcesser();
        Classes.Function ft = new Classes.Function();
        string fileAnh = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void FormLoad(object sender, EventArgs e)
        {
            //Lấy dữ liệu của bảng chất liệu đổ vào cb_ChatLieu
            DataTable dtChatLieu = dtBase.DocBang("Select * from tblChatLieu");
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
        }
    }
}
