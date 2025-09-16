using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
        private void label2_Click(object sender, EventArgs e)
        {
        }
        private void label3_Click(object sender, EventArgs e)
        {
        }
        
        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
        }



        private void button1_Click_1(object sender, EventArgs e)
        {
            string hoTen = textBox1.Text;
            string ngaySinh = dateTimePicker1.Value.ToShortDateString();
            string gioiTinh = radioButton1.Checked ? "Nam" : (radioButton2.Checked ? "Nữ" : "Khác");
            List<string> soThich = new List<string>();
            if (checkBox1.Checked) soThich.Add("Thể thao");
            if (checkBox2.Checked) soThich.Add("Phim ảnh");
            if (checkBox3.Checked) soThich.Add("Du lịch");
            string soThichStr = soThich.Count > 0 ? string.Join(", ", soThich) : "Không có sở thích";
            string ketQua = $"Họ tên: {hoTen}\r\nNgày sinh: {ngaySinh}\r\nGiới tính: {gioiTinh}\r\nSở thích: {soThichStr}";
            MessageBox.Show(ketQua, "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
