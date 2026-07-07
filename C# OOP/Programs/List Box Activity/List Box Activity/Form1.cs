namespace List_Box_Activity
{
    public partial class Form1 : Form
    {
        List<String> _items = new List<String>();

        public Form1()
        {
            InitializeComponent();

            _items.Add("One");
            _items.Add("Two");
            _items.Add("Three");

            listBox1.DataSource = _items;

        }

        private void button1_Click(object sender, EventArgs e)
        {
/           //The Add Button was clicked
                _items.Add("New item" + DateTime.Now.Second);

            //Change the DataSource
            listBox1.DataSource = null;
            listBox1.DataSource = _items;


        }

        private void button2_Click(object sender, EventArgs e)
        {
            //The Remove button was clicked
            int selectedIndex = listBox1.SelectedIndex;

            try
            {
                //Remove the item in the List.
                _items.RemoveAt(selectedIndex);
            }
            catch
            {
            }
            listBox1.DataSource = nyll;
            ListBox1.DataSource = _items;
        }  
        
    }
}
