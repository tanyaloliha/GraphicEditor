namespace GraphicEditor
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
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnSave = new Button();
            btnClear = new Button();
            numWidth = new NumericUpDown();
            btnColor = new Button();
            btnEllipse = new Button();
            btnRect = new Button();
            btnLine = new Button();
            btnPencil = new Button();
            canvasBox = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)canvasBox).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(numWidth);
            panel1.Controls.Add(btnColor);
            panel1.Controls.Add(btnEllipse);
            panel1.Controls.Add(btnRect);
            panel1.Controls.Add(btnLine);
            panel1.Controls.Add(btnPencil);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 44);
            panel1.TabIndex = 0;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(672, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 7;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(568, 5);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(98, 34);
            btnClear.TabIndex = 6;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // numWidth
            // 
            numWidth.Location = new Point(500, 8);
            numWidth.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numWidth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numWidth.Name = "numWidth";
            numWidth.Size = new Size(62, 31);
            numWidth.TabIndex = 5;
            numWidth.Value = new decimal(new int[] { 2, 0, 0, 0 });
            numWidth.ValueChanged += numWidth_ValueChanged;
            // 
            // btnColor
            // 
            btnColor.Location = new Point(434, 5);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(60, 34);
            btnColor.TabIndex = 4;
            btnColor.Text = "Цвет";
            btnColor.UseVisualStyleBackColor = true;
            btnColor.Click += btnColor_Click;
            // 
            // btnEllipse
            // 
            btnEllipse.Location = new Point(363, 5);
            btnEllipse.Name = "btnEllipse";
            btnEllipse.Size = new Size(65, 34);
            btnEllipse.TabIndex = 3;
            btnEllipse.Text = "Овал";
            btnEllipse.UseVisualStyleBackColor = true;
            btnEllipse.Click += btnEllipse_Click;
            // 
            // btnRect
            // 
            btnRect.Location = new Point(200, 5);
            btnRect.Name = "btnRect";
            btnRect.Size = new Size(157, 34);
            btnRect.TabIndex = 2;
            btnRect.Text = "Прямоугольник";
            btnRect.UseVisualStyleBackColor = true;
            btnRect.Click += btnRect_Click;
            // 
            // btnLine
            // 
            btnLine.Location = new Point(121, 5);
            btnLine.Name = "btnLine";
            btnLine.Size = new Size(73, 34);
            btnLine.TabIndex = 1;
            btnLine.Text = "Линия";
            btnLine.UseVisualStyleBackColor = true;
            btnLine.Click += btnLine_Click;
            // 
            // btnPencil
            // 
            btnPencil.Location = new Point(3, 5);
            btnPencil.Name = "btnPencil";
            btnPencil.Size = new Size(112, 34);
            btnPencil.TabIndex = 0;
            btnPencil.Text = "Карандаш";
            btnPencil.UseVisualStyleBackColor = true;
            btnPencil.Click += btnPencil_Click;
            // 
            // canvasBox
            // 
            canvasBox.BackColor = Color.White;
            canvasBox.Dock = DockStyle.Fill;
            canvasBox.Location = new Point(0, 44);
            canvasBox.Name = "canvasBox";
            canvasBox.Size = new Size(800, 406);
            canvasBox.TabIndex = 0;
            canvasBox.TabStop = false;
            canvasBox.Paint += canvasBox_Paint;
            canvasBox.MouseDown += canvasBox_MouseDown;
            canvasBox.MouseMove += canvasBox_MouseMove;
            canvasBox.MouseUp += canvasBox_MouseUp;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(canvasBox);
            Controls.Add(panel1);
            Name = "Form1";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)canvasBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox canvasBox;
        private Button btnPencil;
        private Button btnRect;
        private Button btnLine;
        private Button btnEllipse;
        private Button btnClear;
        private NumericUpDown numWidth;
        private Button btnColor;
        private Button btnSave;
    }
}
