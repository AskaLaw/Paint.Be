namespace I_207.be
{
    public partial class Form1 : Form
    {
        private Point end;
        private Point start;
        private string figura = "квадрат";
        private Pen pen = new Pen(Color.Black, 2);
        private Bitmap risovashki;
        private Graphics grafika;
        private SolidBrush kist = new SolidBrush(Color.Transparent);


        public Form1()
        {
            InitializeComponent();

            risovashki = new Bitmap(pictureBox21.Width, pictureBox21.Height);
            grafika = Graphics.FromImage(risovashki);
            grafika.Clear(Color.White);
            pictureBox21.Image = risovashki;

        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {

        }

        private void groupBox6_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox21_MouseDown(object sender, MouseEventArgs e)
        {
            start = e.Location;
        }

        private void pictureBox21_MouseUp(object sender, MouseEventArgs e)
        {
            end = e.Location;

            int x = Math.Min(start.X, end.X);
            int y = Math.Min(start.Y, end.Y);
            int dlina = Math.Abs(end.X - start.X);
            int visota = Math.Abs(end.Y - start.Y);

            if (figura == "")
            {

            }
            else if (figura == "квадрат")
            {
                grafika.FillRectangle(kist, x, y, dlina, visota);
                grafika.DrawRectangle(pen, x, y, dlina, visota);
            }
            else if (figura == "круг")
            {
                grafika.FillRectangle(kist, x, y, dlina, visota);
                grafika.DrawEllipse(pen, x, y, dlina, visota);
            }
            else if (figura == "треугольник")
            {
                Point P1 = new Point(x + dlina / 2, y);
                Point P2 = new Point(x, y + visota);
                Point P3 = new Point(x + dlina, y + visota);
                grafika.DrawPolygon(pen, new Point[] { P1, P2, P3 });
            }
            else if (figura == "прямая")
            {
                grafika.DrawLine(pen, start, e.Location);
            }
            
            pictureBox21.Invalidate();

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            figura = "круг";
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            figura = "квадрат";
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            figura = "треугольник";
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            figura = "прямая";
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void zalivka(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            kist.Color = btn.BackColor;
        }
        private void obvodka(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            pen.Color = btn.BackColor;
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            
        }
    }
}
