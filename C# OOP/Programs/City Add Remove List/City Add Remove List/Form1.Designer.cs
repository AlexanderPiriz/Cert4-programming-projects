namespace City_Add_Remove_List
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
            CityList1 = new ListBox();
            AddButton = new Button();
            textBox1 = new TextBox();
            RemoveButton = new Button();
            CountButton = new Button();
            SuspendLayout();
            // 
            // CityList1
            // 
            CityList1.FormattingEnabled = true;
            CityList1.ItemHeight = 25;
            CityList1.Items.AddRange(new object[] { "Sydney", "Hobart", "Perth", "Brisbane" });
            CityList1.Location = new Point(602, 84);
            CityList1.Name = "CityList1";
            CityList1.Size = new Size(180, 129);
            CityList1.TabIndex = 0;
            // 
            // AddButton
            // 
            AddButton.Location = new Point(438, 113);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(112, 34);
            AddButton.TabIndex = 1;
            AddButton.Text = "Add City";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(411, 63);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 31);
            textBox1.TabIndex = 2;
            // 
            // RemoveButton
            // 
            RemoveButton.Location = new Point(438, 179);
            RemoveButton.Name = "RemoveButton";
            RemoveButton.Size = new Size(112, 34);
            RemoveButton.TabIndex = 3;
            RemoveButton.Text = "Remove";
            RemoveButton.UseVisualStyleBackColor = true;
            RemoveButton.Click += button1_Click;
            // 
            // CountButton
            // 
            CountButton.Location = new Point(438, 249);
            CountButton.Name = "CountButton";
            CountButton.Size = new Size(112, 34);
            CountButton.TabIndex = 4;
            CountButton.Text = "Count";
            CountButton.UseVisualStyleBackColor = true;
            CountButton.Click += CountButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(CountButton);
            Controls.Add(RemoveButton);
            Controls.Add(textBox1);
            Controls.Add(AddButton);
            Controls.Add(CityList1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox CityList1;
        private Button AddButton;
        private TextBox textBox1;
        private Button RemoveButton;
        private Button CountButton;
    }
}
