namespace pr_2_tps_CalcManager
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
            this.label1 = new System.Windows.Forms.Label();
            this.numN = new System.Windows.Forms.NumericUpDown();
            this.btnStartCalculators = new System.Windows.Forms.Button();
            this.listBoxLogs = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.numN)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(124, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(185, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Кількість калькуляторів (N):";
            // 
            // numN
            // 
            this.numN.Location = new System.Drawing.Point(337, 80);
            this.numN.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numN.Name = "numN";
            this.numN.Size = new System.Drawing.Size(120, 22);
            this.numN.TabIndex = 1;
            this.numN.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnStartCalculators
            // 
            this.btnStartCalculators.Location = new System.Drawing.Point(127, 124);
            this.btnStartCalculators.Name = "btnStartCalculators";
            this.btnStartCalculators.Size = new System.Drawing.Size(330, 35);
            this.btnStartCalculators.TabIndex = 2;
            this.btnStartCalculators.Text = "Запустити N калькуляторів";
            this.btnStartCalculators.UseVisualStyleBackColor = true;
            this.btnStartCalculators.Click += new System.EventHandler(this.btnStartCalculators_Click);
            // 
            // listBoxLogs
            // 
            this.listBoxLogs.FormattingEnabled = true;
            this.listBoxLogs.ItemHeight = 16;
            this.listBoxLogs.Location = new System.Drawing.Point(127, 183);
            this.listBoxLogs.Name = "listBoxLogs";
            this.listBoxLogs.Size = new System.Drawing.Size(330, 228);
            this.listBoxLogs.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(589, 450);
            this.Controls.Add(this.listBoxLogs);
            this.Controls.Add(this.btnStartCalculators);
            this.Controls.Add(this.numN);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.numN)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numN;
        private System.Windows.Forms.Button btnStartCalculators;
        private System.Windows.Forms.ListBox listBoxLogs;
    }
}

