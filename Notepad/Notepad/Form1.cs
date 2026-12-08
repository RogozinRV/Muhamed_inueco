using System.IO;

namespace Notepad
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Текстовые файлы|*.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.Text = File.ReadAllText(dialog.FileName);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Текстовые файлы|*.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(dialog.FileName, richTextBox1.Text);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            richTextBox1.Font = new Font("Arial", richTextBox1.Font.Size);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            richTextBox1.Font = new Font("Times New Roman", richTextBox1.Font.Size);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            richTextBox1.Font = new Font("Courier New", richTextBox1.Font.Size);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            float size = richTextBox1.Font.Size + 2;
            if (size > 72) size = 72;
            richTextBox1.Font = new Font(richTextBox1.Font.FontFamily, size);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            float size = richTextBox1.Font.Size - 2;
            if (size < 6) size = 6;
            richTextBox1.Font = new Font(richTextBox1.Font.FontFamily, size);
        }
    }
}