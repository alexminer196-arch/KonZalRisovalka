namespace Konskaya_Zalupa_Risovalka
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            comboBox1 = new ComboBox();
            trackBar1 = new TrackBar();
            label2 = new Label();
            OpenButton = new Button();
            SaveButton = new Button();
            ClearButton = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Cursor = Cursors.Cross;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1159, 856);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.MouseDown += pictureBox1_MouseDown;
            pictureBox1.MouseMove += pictureBox1_MouseMove;
            pictureBox1.MouseUp += pictureBox1_MouseUp;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.White;
            label1.Location = new Point(1177, 21);
            label1.Name = "label1";
            label1.Size = new Size(118, 46);
            label1.TabIndex = 1;
            label1.Text = "Цвет:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Красный", "Синий", "Зеленый", "Черный", "Оранжевый", "Голубой", "Серый", "Белый (ластик)" });
            comboBox1.Location = new Point(1301, 38);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(294, 28);
            comboBox1.TabIndex = 2;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(1376, 85);
            trackBar1.Maximum = 20;
            trackBar1.Minimum = 1;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(266, 56);
            trackBar1.TabIndex = 3;
            trackBar1.Value = 3;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Trebuchet MS", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.White;
            label2.Location = new Point(1177, 85);
            label2.Name = "label2";
            label2.Size = new Size(195, 46);
            label2.TabIndex = 4;
            label2.Text = "Толщина:";
            // 
            // OpenButton
            // 
            OpenButton.BackColor = Color.Transparent;
            OpenButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            OpenButton.Font = new Font("Trebuchet MS", 12F, FontStyle.Bold);
            OpenButton.Location = new Point(1507, 246);
            OpenButton.Name = "OpenButton";
            OpenButton.Size = new Size(135, 83);
            OpenButton.TabIndex = 5;
            OpenButton.Text = "Открыть";
            OpenButton.UseVisualStyleBackColor = false;
            OpenButton.Click += OpenButton_Click;
            // 
            // SaveButton
            // 
            SaveButton.BackColor = Color.Transparent;
            SaveButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            SaveButton.Font = new Font("Trebuchet MS", 12F, FontStyle.Bold);
            SaveButton.Location = new Point(1507, 147);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(135, 83);
            SaveButton.TabIndex = 6;
            SaveButton.Text = "Сохранить";
            SaveButton.UseVisualStyleBackColor = false;
            SaveButton.Click += SaveButton_Click;
            // 
            // ClearButton
            // 
            ClearButton.BackColor = Color.Transparent;
            ClearButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            ClearButton.Font = new Font("Trebuchet MS", 22.2F, FontStyle.Bold);
            ClearButton.Location = new Point(1187, 147);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(228, 83);
            ClearButton.TabIndex = 7;
            ClearButton.Text = "Очистить";
            ClearButton.UseVisualStyleBackColor = false;
            ClearButton.Click += ClearButton_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button1.Font = new Font("Trebuchet MS", 12F, FontStyle.Bold);
            button1.Location = new Point(1507, 347);
            button1.Name = "button1";
            button1.Size = new Size(135, 83);
            button1.TabIndex = 8;
            button1.Text = "О проге";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(1654, 880);
            Controls.Add(button1);
            Controls.Add(ClearButton);
            Controls.Add(SaveButton);
            Controls.Add(OpenButton);
            Controls.Add(label2);
            Controls.Add(trackBar1);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            Text = "Konskaya Zalupa Risovalka";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private ComboBox comboBox1;
        private TrackBar trackBar1;
        private Label label2;
        private Button OpenButton;
        private Button SaveButton;
        private Button ClearButton;
        private Button button1;
    }
}
