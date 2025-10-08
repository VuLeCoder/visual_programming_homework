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
        public Form1()
        {
            InitializeComponent();
        }

        private void FormLoad(object sender, EventArgs e)
        {
            //Lay du lieu bang chat lieu
            DataTable dtChatLieu = dtBase.DocBang("Select * from tblChatLieu");
            ft.FillCombox(cb_ChatLieu, dtChatLieu, "TenChatLieu", "MaChatLieu");
            cb_ChatLieu.SelectedIndex = -1;

            //Load du lieu len dgv_Hang
            DataTable dtHang = dtBase.DocBang("select * from tblHang");
            dgv_Hang.DataSource = dtHang;

            //Dinh dang dataGrid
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


        }
    }
}
