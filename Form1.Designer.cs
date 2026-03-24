namespace forms_program_2
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnadd = new System.Windows.Forms.Button();
            this.btnsubtract = new System.Windows.Forms.Button();
            this.btnmultiply = new System.Windows.Forms.Button();
            this.btndivide = new System.Windows.Forms.Button();
            this.lbladd = new System.Windows.Forms.Label();
            this.lblsubtract = new System.Windows.Forms.Label();
            this.lblmultiply = new System.Windows.Forms.Label();
            this.lbldivide = new System.Windows.Forms.Label();
            this.lblinstructions = new System.Windows.Forms.Label();
            this.btnquit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnadd
            // 
            this.btnadd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnadd.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadd.Location = new System.Drawing.Point(21, 140);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(116, 50);
            this.btnadd.TabIndex = 0;
            this.btnadd.Text = "+";
            this.btnadd.UseVisualStyleBackColor = false;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // btnsubtract
            // 
            this.btnsubtract.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsubtract.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsubtract.Location = new System.Drawing.Point(17, 213);
            this.btnsubtract.Name = "btnsubtract";
            this.btnsubtract.Size = new System.Drawing.Size(120, 54);
            this.btnsubtract.TabIndex = 1;
            this.btnsubtract.Text = "-";
            this.btnsubtract.UseVisualStyleBackColor = false;
            this.btnsubtract.Click += new System.EventHandler(this.btnsubtract_Click);
            // 
            // btnmultiply
            // 
            this.btnmultiply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnmultiply.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmultiply.Location = new System.Drawing.Point(14, 283);
            this.btnmultiply.Name = "btnmultiply";
            this.btnmultiply.Size = new System.Drawing.Size(123, 55);
            this.btnmultiply.TabIndex = 2;
            this.btnmultiply.Text = "X";
            this.btnmultiply.UseVisualStyleBackColor = false;
            this.btnmultiply.MouseHover += new System.EventHandler(this.btnmultiply_MouseHover);
            // 
            // btndivide
            // 
            this.btndivide.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btndivide.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndivide.Location = new System.Drawing.Point(12, 358);
            this.btndivide.Name = "btndivide";
            this.btndivide.Size = new System.Drawing.Size(125, 55);
            this.btndivide.TabIndex = 3;
            this.btndivide.Text = "÷";
            this.btndivide.UseVisualStyleBackColor = false;
            this.btndivide.MouseHover += new System.EventHandler(this.btndivide_MouseHover);
            // 
            // lbladd
            // 
            this.lbladd.AutoSize = true;
            this.lbladd.Font = new System.Drawing.Font("Monotype Corsiva", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbladd.Location = new System.Drawing.Point(161, 154);
            this.lbladd.Name = "lbladd";
            this.lbladd.Size = new System.Drawing.Size(63, 28);
            this.lbladd.TabIndex = 4;
            this.lbladd.Text = "label1";
            this.lbladd.Visible = false;
            // 
            // lblsubtract
            // 
            this.lblsubtract.AutoSize = true;
            this.lblsubtract.Font = new System.Drawing.Font("Monotype Corsiva", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsubtract.Location = new System.Drawing.Point(161, 229);
            this.lblsubtract.Name = "lblsubtract";
            this.lblsubtract.Size = new System.Drawing.Size(63, 28);
            this.lblsubtract.TabIndex = 5;
            this.lblsubtract.Text = "label2";
            this.lblsubtract.Visible = false;
            // 
            // lblmultiply
            // 
            this.lblmultiply.AutoSize = true;
            this.lblmultiply.Font = new System.Drawing.Font("Monotype Corsiva", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmultiply.Location = new System.Drawing.Point(161, 299);
            this.lblmultiply.Name = "lblmultiply";
            this.lblmultiply.Size = new System.Drawing.Size(63, 28);
            this.lblmultiply.TabIndex = 6;
            this.lblmultiply.Text = "label3";
            this.lblmultiply.Visible = false;
            // 
            // lbldivide
            // 
            this.lbldivide.AutoSize = true;
            this.lbldivide.Font = new System.Drawing.Font("Monotype Corsiva", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldivide.Location = new System.Drawing.Point(161, 374);
            this.lbldivide.Name = "lbldivide";
            this.lbldivide.Size = new System.Drawing.Size(63, 28);
            this.lbldivide.TabIndex = 7;
            this.lbldivide.Text = "label4";
            this.lbldivide.Visible = false;
            // 
            // lblinstructions
            // 
            this.lblinstructions.AutoSize = true;
            this.lblinstructions.Font = new System.Drawing.Font("Monotype Corsiva", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblinstructions.Location = new System.Drawing.Point(12, 58);
            this.lblinstructions.Name = "lblinstructions";
            this.lblinstructions.Size = new System.Drawing.Size(657, 56);
            this.lblinstructions.TabIndex = 8;
            this.lblinstructions.Text = "Click add, subtract and then run your mouse over multiply and divide to see \r\nthe" +
    " answers for 8\'s";
            this.lblinstructions.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnquit
            // 
            this.btnquit.BackColor = System.Drawing.Color.LightCoral;
            this.btnquit.Font = new System.Drawing.Font("MV Boli", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnquit.Location = new System.Drawing.Point(403, 213);
            this.btnquit.Name = "btnquit";
            this.btnquit.Size = new System.Drawing.Size(178, 70);
            this.btnquit.TabIndex = 9;
            this.btnquit.Text = "QUIT";
            this.btnquit.UseVisualStyleBackColor = false;
            this.btnquit.Visible = false;
            this.btnquit.Click += new System.EventHandler(this.btnquit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnquit);
            this.Controls.Add(this.lblinstructions);
            this.Controls.Add(this.lbldivide);
            this.Controls.Add(this.lblmultiply);
            this.Controls.Add(this.lblsubtract);
            this.Controls.Add(this.lbladd);
            this.Controls.Add(this.btndivide);
            this.Controls.Add(this.btnmultiply);
            this.Controls.Add(this.btnsubtract);
            this.Controls.Add(this.btnadd);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button btnsubtract;
        private System.Windows.Forms.Button btnmultiply;
        private System.Windows.Forms.Button btndivide;
        private System.Windows.Forms.Label lbladd;
        private System.Windows.Forms.Label lblsubtract;
        private System.Windows.Forms.Label lblmultiply;
        private System.Windows.Forms.Label lbldivide;
        private System.Windows.Forms.Label lblinstructions;
        private System.Windows.Forms.Button btnquit;
    }
}

