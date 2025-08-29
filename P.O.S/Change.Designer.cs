namespace P.O.S
{
    partial class Change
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
            this.label4 = new System.Windows.Forms.Label();
            this.txtchange = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCustomerTotals = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTotals = new System.Windows.Forms.TextBox();
            this.btnPay = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Garamond", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(176, 164);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 22);
            this.label4.TabIndex = 25;
            this.label4.Text = "Change:";
            // 
            // txtchange
            // 
            this.txtchange.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtchange.ForeColor = System.Drawing.Color.Red;
            this.txtchange.Location = new System.Drawing.Point(377, 164);
            this.txtchange.Margin = new System.Windows.Forms.Padding(6);
            this.txtchange.Multiline = true;
            this.txtchange.Name = "txtchange";
            this.txtchange.ReadOnly = true;
            this.txtchange.Size = new System.Drawing.Size(171, 47);
            this.txtchange.TabIndex = 24;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Garamond", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 114);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(245, 22);
            this.label3.TabIndex = 23;
            this.label3.Text = "Total Cash From Customer:";
            // 
            // txtCustomerTotals
            // 
            this.txtCustomerTotals.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustomerTotals.ForeColor = System.Drawing.Color.Red;
            this.txtCustomerTotals.Location = new System.Drawing.Point(378, 107);
            this.txtCustomerTotals.Margin = new System.Windows.Forms.Padding(6);
            this.txtCustomerTotals.Multiline = true;
            this.txtCustomerTotals.Name = "txtCustomerTotals";
            this.txtCustomerTotals.Size = new System.Drawing.Size(170, 47);
            this.txtCustomerTotals.TabIndex = 22;
            this.txtCustomerTotals.TextChanged += new System.EventHandler(this.txtCustomerTotals_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Garamond", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(89, 57);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(168, 22);
            this.label2.TabIndex = 21;
            this.label2.Text = "Amount Tendered:";
            // 
            // txtTotals
            // 
            this.txtTotals.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotals.ForeColor = System.Drawing.Color.Red;
            this.txtTotals.Location = new System.Drawing.Point(377, 48);
            this.txtTotals.Margin = new System.Windows.Forms.Padding(6);
            this.txtTotals.Multiline = true;
            this.txtTotals.Name = "txtTotals";
            this.txtTotals.ReadOnly = true;
            this.txtTotals.Size = new System.Drawing.Size(171, 47);
            this.txtTotals.TabIndex = 20;
            this.txtTotals.TextChanged += new System.EventHandler(this.txtTotals_TextChanged);
            // 
            // btnPay
            // 
            this.btnPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnPay.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPay.Location = new System.Drawing.Point(343, 249);
            this.btnPay.Margin = new System.Windows.Forms.Padding(6);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(205, 82);
            this.btnPay.TabIndex = 26;
            this.btnPay.Text = "PAY";
            this.btnPay.UseVisualStyleBackColor = false;
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // Change
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.ClientSize = new System.Drawing.Size(643, 410);
            this.Controls.Add(this.btnPay);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtchange);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtCustomerTotals);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtTotals);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Change";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Change";
            this.Load += new System.EventHandler(this.Change_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtchange;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCustomerTotals;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTotals;
        private System.Windows.Forms.Button btnPay;
    }
}