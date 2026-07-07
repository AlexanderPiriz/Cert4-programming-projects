namespace City_Add_Remove_List
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CityList1.Items.Remove(CityList1.SelectedItem);
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            CityList1.Items.Add(textBox1.Text);
        }

        private void CountButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show(CityList1.Items.Count.ToString());
        }
    }
}
