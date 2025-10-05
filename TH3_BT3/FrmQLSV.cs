using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TH3_BT3
{
    public partial class FrmQLSV : Form
    {
        public FrmQLSV()
        {
            InitializeComponent();
        }

        private void tsbtnNew_Click(object sender, EventArgs e)
        {
            FrmThemSV frm = new FrmThemSV();

            List<string> dsMaSV = new List<string>();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["MSSV"].Value != null)
                    dsMaSV.Add(row.Cells["MSSV"].Value.ToString());
            }
            frm.DanhSachMaSV = dsMaSV;


            if (frm.ShowDialog() == DialogResult.OK)
            {
                dataGridView1.Rows.Add(
                    dataGridView1.Rows.Count, // số thứ tự
                    frm.MaSV,
                    frm.TenSV,
                    frm.Khoa,
                    frm.DiemTB
                );
            }
        }

        private string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            text = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (var c in text)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private void txtFindName_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtFindName.Text.Trim();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string tenSV = row.Cells["TenSV"].Value?.ToString() ?? "";

                bool matchCoDau = tenSV.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;

                bool matchKhongDau = false;
                if (RemoveDiacritics(keyword) == keyword) // tức là từ khóa không có dấu
                {
                    matchKhongDau = RemoveDiacritics(tenSV)
                        .IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
                }

                row.Visible = matchCoDau || matchKhongDau;
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Có chắc muốn thoát không?", "Xác nhận",
                         MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                this.Close();
        }
    }
}
