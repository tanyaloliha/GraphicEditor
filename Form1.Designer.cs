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
            btnEllipse = new Button();
            btnRect = new Button();
            btnLine = new Button();
            btnPencil = new Button();
            canvasBox = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)canvasBox).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnEllipse);
            panel1.Controls.Add(btnRect);
            panel1.Controls.Add(btnLine);
            panel1.Controls.Add(btnPencil);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 45);
            panel1.TabIndex = 0;
            // 
            // btnEllipse
            // 
            btnEllipse.Location = new Point(402, 5);
            btnEllipse.Name = "btnEllipse";
            btnEllipse.Size = new Size(112, 34);
            btnEllipse.TabIndex = 3;
            btnEllipse.Text = "Овал";
            btnEllipse.UseVisualStyleBackColor = true;
            btnEllipse.Click += btnEllipse_Click;
            // 
            // btnRect
            // 
            btnRect.Location = new Point(239, 5);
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
            btnLine.Size = new Size(112, 34);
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
            canvasBox.Location = new Point(0, 45);
            canvasBox.Name = "canvasBox";
            canvasBox.Size = new Size(800, 405);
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
            ClientSize = new Size(800, 450);
            Controls.Add(canvasBox);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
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
    }
}
