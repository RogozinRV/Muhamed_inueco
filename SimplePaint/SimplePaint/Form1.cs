using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace SimplePaint
{
    public partial class Form1 : Form
    {
        Bitmap canvas;
        bool drawing = false;
        Point lastPoint;
        Color penColor = Color.Black;
        int penSize = 5;

        public Form1()
        {
            InitializeComponent();

            canvas = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            using (Graphics g = Graphics.FromImage(canvas))
                g.Clear(Color.White);
            pictureBox1.Image = canvas;

            pictureBox1.MouseDown += PictureBox1_MouseDown;
            pictureBox1.MouseMove += PictureBox1_MouseMove;
            pictureBox1.MouseUp += PictureBox1_MouseUp;

            button1.Click += Button1_Click;
            button2.Click += Button2_Click;
            button4.Click += Button4_Click;
            button6.Click += Button6_Click;
            button8.Click += Button8_Click;
            button9.Click += Button9_Click;
            button10.Click += Button10_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button3_Click(object sender, EventArgs e)
        {
            penColor = Color.Black;
            penSize = 5;
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            penColor = Color.White;
            penSize = 20;
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "PNG (*.png)|*.png";
            if (dialog.ShowDialog() == DialogResult.OK)
                canvas.Save(dialog.FileName, ImageFormat.Png);
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "PNG (*.png)|*.png";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                canvas = new Bitmap(dialog.FileName);
                pictureBox1.Image = canvas;
            }
        }

        private void PictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            drawing = true;
            lastPoint = e.Location;
        }

        private void PictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!drawing) return;

            using (Graphics g = Graphics.FromImage(canvas))
            using (Pen pen = new Pen(penColor, penSize))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawLine(pen, lastPoint, e.Location);
            }

            lastPoint = e.Location;
            pictureBox1.Invalidate();
        }

        private void PictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            drawing = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            using (Graphics g = Graphics.FromImage(canvas))
            using (Pen pen = new Pen(penColor, penSize))
            {
                int x = (canvas.Width - 100) / 2;
                int y = (canvas.Height - 100) / 2;
                g.DrawRectangle(pen, x, y, 100, 100);
            }
            pictureBox1.Invalidate();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            penColor = Color.Green;
            penSize = 5;
        }

        private void Button6_Click(object sender, EventArgs e)
        {
            using (Graphics g = Graphics.FromImage(canvas))
            using (Pen pen = new Pen(penColor, penSize))
            {
                int x = (canvas.Width - 100) / 2;
                int y = (canvas.Height - 100) / 2;
                g.DrawEllipse(pen, x, y, 100, 100);
            }
            pictureBox1.Invalidate();
        }

        private void Button8_Click(object sender, EventArgs e)
        {
            penColor = Color.Red;
            penSize = 5;
        }

        private void Button9_Click(object sender, EventArgs e)
        {
            penColor = Color.Blue;
            penSize = 5;
        }

        private void Button10_Click(object sender, EventArgs e)
        {
            penColor = Color.Black;
            penSize = 5;
        }
    }
}