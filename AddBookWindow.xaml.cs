using System;
using System.Windows;
using DAL;

namespace Client_LibraryApp
{
    public partial class AddBookWindow : Window
    {
        public AddBookWindow()
        {
            InitializeComponent();
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string title = TitleTextBox.Text.Trim();
                string author = AuthorTextBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(title))
                {
                    MessageBox.Show("יש להזין שם ספר.", "חסר מידע",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (title.Length > 35)
                {
                    MessageBox.Show("שם הספר יכול להכיל עד 35 תווים.", "נתון לא תקין",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(PageCountTextBox.Text.Trim(), out int pageCount) || pageCount <= 0)
                {
                    MessageBox.Show("יש להזין מספר עמודים תקין.", "נתון לא תקין",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(CategoryIdTextBox.Text.Trim(), out int categoryId) || categoryId <= 0)
                {
                    MessageBox.Show("יש להזין מזהה קטגוריה תקין.", "נתון לא תקין",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var newBook = new Book
                {
                    Title = title,
                    Author = author,
                    PageCount = pageCount,
                    CategoryId = categoryId
                };

                bool success = await ApiService.AddBookAsync(newBook);
                if (!success)
                {
                    MessageBox.Show("השרת דחה את הבקשה להוספת ספר.", "שגיאה",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (System.Windows.Interop.ComponentDispatcher.IsThreadModal)
                {
                    DialogResult = true;
                }
                Close();
               
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בשליחת הספר: {ex.Message}", "שגיאה",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}