namespace P.O.S
{
    partial class ItemsToRefill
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
            this.btbclose = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btbclose
            // 
            this.btbclose.BackColor = System.Drawing.Color.Cyan;
            this.btbclose.Font = new System.Drawing.Font("Garamond", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btbclose.ForeColor = System.Drawing.Color.Black;
            this.btbclose.Location = new System.Drawing.Point(543, 42);
            this.btbclose.Margin = new System.Windows.Forms.Padding(6);
            this.btbclose.Name = "btbclose";
            this.btbclose.Size = new System.Drawing.Size(139, 73);
            this.btbclose.TabIndex = 41;
            this.btbclose.Text = "Close";
            this.btbclose.UseVisualStyleBackColor = false;
            this.btbclose.Click += new System.EventHandler(this.btbclose_Click);
            // 
            // btnView
            // 
            this.btnView.BackColor = System.Drawing.Color.Cyan;
            this.btnView.Font = new System.Drawing.Font("Garamond", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.ForeColor = System.Drawing.Color.Black;
            this.btnView.Location = new System.Drawing.Point(279, 42);
            this.btnView.Margin = new System.Windows.Forms.Padding(6);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(123, 73);
            this.btnView.TabIndex = 40;
            this.btnView.Text = "View";
            this.btnView.UseVisualStyleBackColor = false;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // ItemsToRefill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightCyan;
            this.ClientSize = new System.Drawing.Size(904, 189);
            this.Controls.Add(this.btbclose);
            this.Controls.Add(this.btnView);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ItemsToRefill";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Items To Refill";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btbclose;
        private System.Windows.Forms.Button btnView;
    }
}