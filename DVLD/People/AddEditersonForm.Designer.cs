namespace DVLD.People
{
    partial class AddEditersonForm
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
            this.addNewPerson1 = new DVLD.AddEditPerson();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // addNewPerson1
            // 
            this.addNewPerson1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.addNewPerson1.Location = new System.Drawing.Point(0, -2);
            this.addNewPerson1.Name = "addNewPerson1";
            this.addNewPerson1.Size = new System.Drawing.Size(905, 508);
            this.addNewPerson1.TabIndex = 0;
            this.addNewPerson1.Load += new System.EventHandler(this.addNewPerson1_Load);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(402, 457);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(130, 35);
            this.button1.TabIndex = 1;
            this.button1.Text = "Close";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // AddEditersonForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(904, 504);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.addNewPerson1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "AddEditersonForm";
            this.Text = "Add and Edit Person";
            this.ResumeLayout(false);

        }

        #endregion

        private AddEditPerson addNewPerson1;
        private System.Windows.Forms.Button button1;
    }
}