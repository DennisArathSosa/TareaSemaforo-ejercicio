namespace TareaSemaforo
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
            btnRojo = new Button();
            btnAmarillo = new Button();
            btnVerde = new Button();
            lblRojo = new Label();
            lblAmarillo = new Label();
            lblVerde = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnRojo
            // 
            btnRojo.Location = new Point(53, 71);
            btnRojo.Name = "btnRojo";
            btnRojo.Size = new Size(112, 34);
            btnRojo.TabIndex = 0;
            btnRojo.Text = "Rojo";
            btnRojo.UseVisualStyleBackColor = true;
            btnRojo.Click += btnRojo_Click;
            // 
            // btnAmarillo
            // 
            btnAmarillo.Location = new Point(185, 71);
            btnAmarillo.Name = "btnAmarillo";
            btnAmarillo.Size = new Size(112, 34);
            btnAmarillo.TabIndex = 1;
            btnAmarillo.Text = "Amarillo";
            btnAmarillo.UseVisualStyleBackColor = true;
            btnAmarillo.Click += btnAmarillo_Click;
            // 
            // btnVerde
            // 
            btnVerde.Location = new Point(303, 71);
            btnVerde.Name = "btnVerde";
            btnVerde.Size = new Size(112, 34);
            btnVerde.TabIndex = 2;
            btnVerde.Text = "Verde";
            btnVerde.UseVisualStyleBackColor = true;
            btnVerde.Click += btnVerde_Click;
            // 
            // lblRojo
            // 
            lblRojo.AutoSize = true;
            lblRojo.Location = new Point(59, 34);
            lblRojo.Name = "lblRojo";
            lblRojo.Size = new Size(0, 25);
            lblRojo.TabIndex = 3;
            // 
            // lblAmarillo
            // 
            lblAmarillo.AutoSize = true;
            lblAmarillo.Location = new Point(193, 33);
            lblAmarillo.Name = "lblAmarillo";
            lblAmarillo.Size = new Size(77, 25);
            lblAmarillo.TabIndex = 4;
            lblAmarillo.Text = "             ";
            // 
            // lblVerde
            // 
            lblVerde.AutoSize = true;
            lblVerde.Location = new Point(299, 38);
            lblVerde.Name = "lblVerde";
            lblVerde.Size = new Size(72, 25);
            lblVerde.TabIndex = 5;
            lblVerde.Text = "            ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(65, 34);
            label1.Name = "label1";
            label1.Size = new Size(87, 25);
            label1.TabIndex = 6;
            label1.Text = "               ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(lblVerde);
            Controls.Add(lblAmarillo);
            Controls.Add(lblRojo);
            Controls.Add(btnVerde);
            Controls.Add(btnAmarillo);
            Controls.Add(btnRojo);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRojo;
        private Button btnAmarillo;
        private Button btnVerde;
        private Label lblRojo;
        private Label lblAmarillo;
        private Label lblVerde;
        private Label label1;
    }
}
