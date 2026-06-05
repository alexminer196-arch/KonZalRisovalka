using System.Drawing.Text;

namespace Konskaya_Zalupa_Risovalka
{
    public partial class Form1 : Form {

        private Bitmap bitmap;
        private Graphics graphics;
        private bool isDrawing = false;
        private Point lastPoint;
        private Pen currentPen = new Pen(Color.Black, 3f);

        public Form1() {
            InitializeComponent();

            bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.White);
            pictureBox1.Image = bitmap;
            currentPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            currentPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            comboBox1.SelectedIndex = 0;
        }

        private void Form1_Load(object sender, EventArgs e) {

        }

        private void trackBar1_Scroll(object sender, EventArgs e) {
            currentPen.Width = trackBar1.Value;
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e) {
            isDrawing = true;
            lastPoint = e.Location;
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e) {
            if (isDrawing) {
                graphics.DrawLine(currentPen, lastPoint, e.Location);
                lastPoint = e.Location;
                pictureBox1.Invalidate();
            }
        }
        private void pictureBox1_MouseUp(object sender, MouseEventArgs e) {
            isDrawing = false;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) {
            switch (comboBox1.SelectedItem.ToString()) {
                case "Красный": currentPen.Color = Color.Red; break;
                case "Синий": currentPen.Color = Color.Blue; break;
                case "Зеленый": currentPen.Color = Color.Green; break;
                case "Черный": currentPen.Color = Color.Black; break;
                case "Оранжевый": currentPen.Color = Color.Orange; break;
                case "Голубой": currentPen.Color = Color.Cyan; break;
                case "Серый": currentPen.Color = Color.Gray; break;
                case "Белый(ластик)": currentPen.Color = Color.White; break;
            }
        }

        private void ClearButton_Click(object sender, EventArgs e) {
            graphics.Clear(Color.White);
            pictureBox1.Invalidate();
        }

        private void SaveButton_Click(object sender, EventArgs e) {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Изображения (*.png)|*.png";
            if (sfd.ShowDialog() == DialogResult.OK) {
                bitmap.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                MessageBox.Show("Вы успешно сохранили файл!");
            }
        }

        private void OpenButton_Click(object sender, EventArgs e) {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Изображения (*.png) | *.png";
            if (ofd.ShowDialog() == DialogResult.OK) {
                Image li = Image.FromFile(ofd.FileName);
                bitmap = new Bitmap(li, pictureBox1.Height, pictureBox1.Width);
                graphics = Graphics.FromImage(bitmap);

                pictureBox1.Image = bitmap;
                pictureBox1.Invalidate();
                MessageBox.Show("Вы успешно открыли файл!");
            }
        }

        private void button1_Click(object sender, EventArgs e) {
            MessageBox.Show("Konskaya Zalupa Risovalka - бесплатная программа от Aristotel Studios, входящая в линейку Konskaya Zalupa Software. В программе можно рисовать, сохранять и открывать картинки.", "Сообщение");
        }
    }
}
