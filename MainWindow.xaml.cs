using System.Threading.Tasks;
using System.Windows;

namespace Client_LibraryApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void addNewBook_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddBookWindow { Owner = this };
            bool? saved = addWindow.ShowDialog();

            if (saved == true)
            {
                var listWindow = new BookListWindow { Owner = this };
                listWindow.Show();
                await listWindow.LoadBooksAsync();
            }
        }

        private async void viewBook_Click(object sender, RoutedEventArgs e)
        {
            var listWindow = new BookListWindow { Owner = this };
            listWindow.Show();
            await listWindow.LoadBooksAsync();
        }
    }
}