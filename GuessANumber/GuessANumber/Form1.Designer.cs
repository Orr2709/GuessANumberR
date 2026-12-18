namespace GuessANumber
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
            this.btn = new System.Windows.Forms.Button();
            this.btnr = new System.Windows.Forms.Button();
            this.lbl = new System.Windows.Forms.Label();
            this.lblG = new System.Windows.Forms.Label();
            this.numGG = new System.Windows.Forms.Label();
            this.numUP = new System.Windows.Forms.NumericUpDown();
            this.rtxt = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numUP)).BeginInit();
            this.SuspendLayout();
            // 
            // btn
            // 
            this.btn.Location = new System.Drawing.Point(437, 250);
            this.btn.Name = "btn";
            this.btn.Size = new System.Drawing.Size(75, 23);
            this.btn.TabIndex = 0;
            this.btn.Text = " Check";
            this.btn.UseVisualStyleBackColor = true;
            this.btn.Click += new System.EventHandler(this.btn_Click);
            // 
            // btnr
            // 
            this.btnr.Location = new System.Drawing.Point(661, 252);
            this.btnr.Name = "btnr";
            this.btnr.Size = new System.Drawing.Size(75, 23);
            this.btnr.TabIndex = 1;
            this.btnr.Text = "Reset";
            this.btnr.UseVisualStyleBackColor = true;
            this.btnr.Click += new System.EventHandler(this.btnr_Click);
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Location = new System.Drawing.Point(170, 91);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(129, 13);
            this.lbl.TabIndex = 2;
            this.lbl.Text = "Guess the correct number";
            // 
            // lblG
            // 
            this.lblG.AutoSize = true;
            this.lblG.Location = new System.Drawing.Point(229, 178);
            this.lblG.Name = "lblG";
            this.lblG.Size = new System.Drawing.Size(109, 13);
            this.lblG.TabIndex = 3;
            this.lblG.Tag = "";
            this.lblG.Text = "Number of Attepmtes:";
            // 
            // numGG
            // 
            this.numGG.AutoSize = true;
            this.numGG.Location = new System.Drawing.Point(344, 178);
            this.numGG.Name = "numGG";
            this.numGG.Size = new System.Drawing.Size(13, 13);
            this.numGG.TabIndex = 4;
            this.numGG.Text = "0";
            // 
            // numUP
            // 
            this.numUP.Location = new System.Drawing.Point(518, 252);
            this.numUP.Name = "numUP";
            this.numUP.Size = new System.Drawing.Size(120, 20);
            this.numUP.TabIndex = 5;
            this.numUP.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // rtxt
            // 
            this.rtxt.Location = new System.Drawing.Point(490, 67);
            this.rtxt.Name = "rtxt";
            this.rtxt.Size = new System.Drawing.Size(174, 179);
            this.rtxt.TabIndex = 6;
            this.rtxt.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.rtxt);
            this.Controls.Add(this.numUP);
            this.Controls.Add(this.numGG);
            this.Controls.Add(this.lblG);
            this.Controls.Add(this.lbl);
            this.Controls.Add(this.btnr);
            this.Controls.Add(this.btn);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.numUP)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn;
        private System.Windows.Forms.Button btnr;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Label lblG;
        private System.Windows.Forms.Label numGG;
        private System.Windows.Forms.NumericUpDown numUP;
        private System.Windows.Forms.RichTextBox rtxt;
    }
}

