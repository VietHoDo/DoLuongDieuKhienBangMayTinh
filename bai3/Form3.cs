using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;

namespace bai3
{
    public partial class Form3 : Form
    {
        private SerialPort _serialPort;
        public Form3()
        {
            InitializeComponent();
            // wire up connect/disconnect buttons (designer may not have hooked them)
            this.button1.Click += button1_Click; // Kết nối
            this.button2.Click += button2_Click; // Ngắt kết nối
            // initialize status
            this.label2.Text = "Không kết nối";
        }

        private void groupBox6_Enter(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // avoid runtime-only code running in designer
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            // Populate available COM ports when the form loads
            try
            {
                var ports = SerialPort.GetPortNames();
                Array.Sort(ports);
                comboBox1.Items.Clear();
                comboBox1.Items.AddRange(ports);
                if (ports.Length > 0)
                    comboBox1.SelectedIndex = 0;
                else
                    label2.Text = "Không có cổng COM";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy danh sách cổng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Connect
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn cổng COM.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var portName = comboBox1.SelectedItem.ToString();
            try
            {
                if (_serialPort == null || !_serialPort.IsOpen)
                {
                    _serialPort = new SerialPort(portName, 9600);
                    _serialPort.Open();
                    label2.Text = "Đã kết nối: " + portName;
                    button1.Enabled = false;
                    button2.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Disconnect
            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    _serialPort.Close();
                    label2.Text = "Đã ngắt kết nối";
                    button1.Enabled = true;
                    button2.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ngắt kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close(); // Đóng Form hiện tại
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                try
                {
                    // send START_ALL command to Arduino
                    _serialPort.WriteLine("START_ALL");
                    MessageBox.Show("Đã gửi lệnh START.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi gửi lệnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Chưa kết nối cổng COM.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
