using System;
using System.Threading.Tasks;
using System.Windows;

namespace Client_LibraryApp
{
    public partial class BookListWindow : Window
    {
        public BookListWindow()
        {
            InitializeComponent();
        }

        public async Task LoadBooksAsync()
        {
            try
            {
                var books = await ApiService.GetBooksAsync();
                BooksGrid.ItemsSource = books;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בטעינת הספרים: {ex.Message}", "שגיאה",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}