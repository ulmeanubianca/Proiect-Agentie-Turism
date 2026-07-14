namespace proiect
{
    partial class FormIstoric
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
            this.dgvIstoric = new System.Windows.Forms.DataGridView();
            this.btnInchide = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIstoric)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvIstoric
            // 
            this.dgvIstoric.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIstoric.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIstoric.Location = new System.Drawing.Point(0, 11);
            this.dgvIstoric.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvIstoric.Name = "dgvIstoric";
            this.dgvIstoric.RowHeadersWidth = 51;
            this.dgvIstoric.RowTemplate.Height = 24;
            this.dgvIstoric.Size = new System.Drawing.Size(598, 306);
            this.dgvIstoric.TabIndex = 0;
            // 
            // btnInchide
            // 
            this.btnInchide.Location = new System.Drawing.Point(269, 336);
            this.btnInchide.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnInchide.Name = "btnInchide";
            this.btnInchide.Size = new System.Drawing.Size(56, 19);
            this.btnInchide.TabIndex = 1;
            this.btnInchide.Text = "Inchide";
            this.btnInchide.UseVisualStyleBackColor = true;
            this.btnInchide.Click += new System.EventHandler(this.btnInchide_Click);
            // 
            // FormIstoric
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.btnInchide);
            this.Controls.Add(this.dgvIstoric);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FormIstoric";
            this.Text = "FormIstoric";
            this.Load += new System.EventHandler(this.FormIstoric_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIstoric)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvIstoric;
        private System.Windows.Forms.Button btnInchide;
    }
}