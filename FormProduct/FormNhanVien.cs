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
        private FormMain form;
        Classes.DataProcesser dtBase = new Classes.DataProcesser();

        public FormNhanVien(FormMain form)
        {
            this.form = form;
            InitializeComponent();
        }

        private void FormNhanVien_Load(object sender, EventArgs e)
        {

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
    }
}
