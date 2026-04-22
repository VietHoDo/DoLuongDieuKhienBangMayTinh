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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace bai3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // ensure designer didn't lose the click handler
            this.btnLogin.Click += btnLogin_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // simple validation: require non-empty MSSV and password
            string mssv = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(mssv) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập MSSV và mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Open Form2 (introduction) and hide Form1
            Form2 f2 = new Form2();
            // ensure application exits when Form2 is closed
            f2.FormClosed += (s, args) => Application.Exit();
            f2.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
