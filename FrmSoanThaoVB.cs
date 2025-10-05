using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TranNguyenNgocTram_2380602292_TH3
{
    public partial class FrmSoanThaoVB : Form
    {
        bool isTextChanged = false;
        string currentFilePath = "";
        public FrmSoanThaoVB()
        {
            InitializeComponent();
        }

        private void FrmSoanThaoVB_Load(object sender, EventArgs e)
        {
            foreach (FontFamily font in FontFamily.Families)
            {
                cmbFonts.Items.Add(font.Name);
            }
            int[] fontSizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int size in fontSizes)
            {
                cmbSizes.Items.Add(size);
            }
            cmbFonts.SelectedItem = "Tahoma";
            cmbSizes.SelectedItem = 14;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            cmbFonts.SelectedItem = "Tahoma";
            cmbSizes.SelectedItem = 14;

            btnBold.Checked = false;
            btnItalic.Checked = false;
            btnUnderline.Checked = false;
            richTextBox1.SelectionFont = new Font("Tahoma", 14, FontStyle.Regular);
            richTextBox1.SelectionColor = Color.Black;

            UpdateRichTextBoxFont();
        }
        private void UpdateRichTextBoxFont()
        {
            if (cmbFonts.SelectedItem != null && cmbSizes.SelectedItem != null)
            {
                string selectedFont = cmbFonts.SelectedItem.ToString();
                float selectedSize = Convert.ToSingle(cmbSizes.SelectedItem);
                richTextBox1.SelectionFont = new Font(selectedFont, selectedSize);
                if (richTextBox1.SelectionLength > 0)
                {
                    richTextBox1.SelectionFont = new Font(selectedFont, selectedSize);
                }
                else
                {
                    richTextBox1.SelectionFont = new Font(selectedFont, selectedSize);
                }
            }
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            fontDialog.ShowColor = true;
            fontDialog.ShowApply = true;
            fontDialog.ShowEffects = true;
            fontDialog.ShowHelp = true;
            if (fontDialog.ShowDialog() != DialogResult.Cancel )
            {
                richTextBox1.ForeColor = fontDialog.Color;
                richTextBox1.Font = fontDialog.Font;
            }
        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf";
            openFileDialog.Title = "Mở File RTF";

            if (openFileDialog.ShowDialog() == DialogResult.OK ) 
            { 
                richTextBox1.LoadFile( openFileDialog.FileName, RichTextBoxStreamType.RichText );
                MessageBox.Show("File đã được mở thành công!", "Thông Báo");
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isTextChanged)
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có muốn lưu lại trước khi thoát không?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    btnSave_Click(sender, e);
                    Application.Exit();
                }
                else if (result == DialogResult.No)
                {
                    Application.Exit();
                }
            }
            else
            {
                Application.Exit();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SaveFile(saveFileDialog.FileName, RichTextBoxStreamType.RichText);
                currentFilePath = saveFileDialog.FileName;
                isTextChanged = false;
                MessageBox.Show("File đã được lưu thành công!", "Thông Báo");
            }
        }

        private void FrmSoanThaoVB_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isTextChanged)
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có muốn lưu lại trước khi thoát không?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    btnSave_Click(sender, e);
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true; 
                }
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            isTextChanged = true;
        }

        private void cmbFonts_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRichTextBoxFont();
        }

        private void cmbSizes_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRichTextBoxFont();
        }

        private void ToggleFontStyle(FontStyle style)
        {
            if (richTextBox1.SelectionFont == null) return;

            Font currentFont = richTextBox1.SelectionFont;
            FontStyle newStyle;

            if (currentFont.Style.HasFlag(style))
            {
                newStyle = currentFont.Style & ~style;
            }
            else
            {
                newStyle = currentFont.Style | style;
            }

            richTextBox1.SelectionFont = new Font(currentFont, newStyle);
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Bold);
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Italic);
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Underline);
        }

        private void richTextBox1_SelectionChanged(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                btnBold.Checked = richTextBox1.SelectionFont.Bold;
                btnItalic.Checked = richTextBox1.SelectionFont.Italic;
                btnUnderline.Checked = richTextBox1.SelectionFont.Underline;

                string fontName = richTextBox1.SelectionFont.FontFamily.Name;
                float fontSize = richTextBox1.SelectionFont.Size;

                if (cmbFonts.Items.Contains(fontName))
                    cmbFonts.SelectedItem = fontName;

                if (cmbSizes.Items.Contains((int)fontSize))
                    cmbSizes.SelectedItem = (int)fontSize;
                else
                    cmbSizes.Text = fontSize.ToString();
            }
        }
    }
}
