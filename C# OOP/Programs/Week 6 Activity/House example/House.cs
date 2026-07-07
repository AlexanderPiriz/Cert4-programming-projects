// See https://aka.ms/new-console-template for more information
namespace House
{
    class House
    {
        private int door;
        private int window;

        public House(int aDoor, int aWindow)
        {
            door = aDoor;
            window = aWindow;
        }

        public int Door
        {
            get { return door; }
            set { door = value; }
        }
        public int Window
        {
            get { return window; }
            set { window = value; }
        }
    }
}
