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
        private FormMain formMain;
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
    }
}
