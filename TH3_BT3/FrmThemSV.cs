using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TH3_BT3
{
    public partial class FrmThemSV : Form
    {
        public string MaSV { get; set; }
        public string TenSV { get; set; }
        public string Khoa { get; set; }
        public double DiemTB { get; set; }

        public List<string> DanhSachMaSV { get; set; } = new List<string>();

        public FrmThemSV()
        {
            InitializeComponent();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text) || string.IsNullOrWhiteSpace(txtTenSV.Text) ||
                cmbKhoa.SelectedItem == null || string.IsNullOrWhiteSpace(txtDTB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DanhSachMaSV.Contains(txtMSSV.Text.Trim()))
            {
                MessageBox.Show("Mã sinh viên này đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtDTB.Text, out double diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm TB không hợp lệ (phải nằm trong khoảng 0-10)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MaSV = txtMSSV.Text;
            TenSV = txtTenSV.Text;
            Khoa = cmbKhoa.SelectedItem?.ToString() ?? "";
            DiemTB = diem;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmThemSV_Load(object sender, EventArgs e)
        {
            cmbKhoa.SelectedIndex = 0;
        }
    }
}
