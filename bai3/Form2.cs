using bai3;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai3
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            // wire up designer events in case they are not hooked in the designer
            this.btnTiepTuc.Click += btnTiepTuc_Click;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // avoid executing runtime-only code in designer
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

        }

        private void btnTiepTuc_Click(object sender, EventArgs e)
        {
            // Open Form3 and hide Form2
            Form3 f3 = new Form3();
            f3.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
