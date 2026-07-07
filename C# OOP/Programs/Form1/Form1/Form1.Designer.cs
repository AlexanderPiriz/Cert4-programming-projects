namespace Form1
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
            FormBox2 = new ListBox();
            SuspendLayout();
            // 
            // FormBox2
            // 
            FormBox2.FormattingEnabled = true;
            FormBox2.ItemHeight = 25;
            FormBox2.Items.AddRange(new object[] { "Adalade", "Sydney", "Hobart", "Perth", "Darwin" });
            FormBox2.Location = new Point(200, 46);
            FormBox2.Name = "FormBox2";
            FormBox2.SelectionMode = SelectionMode.MultiSimple;
            FormBox2.Size = new Size(180, 129);
            FormBox2.TabIndex = 1;
            FormBox2.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(FormBox2);
            Name = "Form1";
            Text = "Enter Text";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion
        private ListBox FormBox2;
    }
}
