using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
namespace _26
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public int Count { get; set; }
        public override string ToString()
        {
            return $"«{Title}» – {Author} ({Year} г.) | В наличии: {Count} шт.";
        }
    }
    public class FileService
    {
        private readonly string _filePath;
        public FileService(string filePath = "books.txt")
        {
            _filePath = filePath;
        }
        public void WriteBooks(List<Book> books)
        {
            using (StreamWriter writer = new StreamWriter(_filePath, false, Encoding.UTF8))
            {
                foreach (var book in books)
                {
                    writer.WriteLine($"{book.Id};{book.Title};{book.Author};{book.Year};{book.Count}");
                }
            }
        }
        public List<Book> ReadBooks()
        {
            var result = new List<Book>();
            if (!File.Exists(_filePath))
            {
                return result;
            }
            using (StreamReader reader = new StreamReader(_filePath, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split(';');
                    if (parts.Length == 5 &&
                        int.TryParse(parts[0], out int id) &&
                        int.TryParse(parts[3], out int year) &&
                        int.TryParse(parts[4], out int count))
                    {
                        result.Add(new Book
                        {
                            Id = id,
                            Title = parts[1],
                            Author = parts[2],
                            Year = year,
                            Count = count
                        });
                    }
                }
            }
            return result;
        }
    }
    public static class BookStorage
    {
        private static readonly FileService _fileService = new FileService("books.txt");
        public static List<Book> Books { get; set; } = new List<Book>();
        public static void LoadFromFile()
        {
            var loadedBooks = _fileService.ReadBooks();
            if (loadedBooks.Any())
            {
                Books = loadedBooks;
            }
        }
        public static void SaveToFile()
        {
            _fileService.WriteBooks(Books);
        }
        public static List<Book> GetBooksCopy()
        {
            return Books.Select(b => new Book
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Year = b.Year,
                Count = b.Count
            }).ToList();
        }
        public static void SaveBook(Book book)
        {
            var existing = Books.FirstOrDefault(b => b.Id == book.Id);
            if (existing == null)
            {
                book.Id = Books.Any() ? Books.Max(b => b.Id) + 1 : 1;
                Books.Add(book);
            }
            else
            {
                existing.Title = book.Title;
                existing.Author = book.Author;
                existing.Year = book.Year;
                existing.Count = book.Count;
            }
            SaveToFile();
        }
    }
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Department(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
    public class Account
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public Account(string login, string password)
        {
            Login = login;
            Password = password;
        }
    }
    public abstract class User
    {
        public string FullName { get; set; }
        public Account Account { get; set; }
        protected User(string fullName, Account account)
        {
            FullName = fullName;
            Account = account;
        }
        public abstract string GetRoleInfo();
    }
    public class Client : User
    {
        public string ReaderTicketNumber { get; set; }
        public Client(string fullName, Account account, string ticketNumber)
            : base(fullName, account)
        {
            ReaderTicketNumber = ticketNumber;
        }
        public override string GetRoleInfo()
        {
            return $"Клиент: {FullName} (Билет №{ReaderTicketNumber})";
        }
    }
    public class Employee : User
    {
        public string Position { get; set; }
        public Department Department { get; set; }

        public Employee(string fullName, Account account, string position, Department department)
            : base(fullName, account)
        {
            Position = position;
            Department = department;
        }
        public override string GetRoleInfo()
        {
            return $"Сотрудник: {FullName} | {Position} ({Department.Name})";
        }
    }
    public partial class MainWindow : Window
    {
        private List<User> _users;
        private List<Book> _clientBooks;
        private Book _selectedBook;
        public MainWindow()
        {
            InitializeComponent();
            InitializeData();
        }
        private void InitializeData()
        {
            var depAbonement = new Department(1, "Отдел абонемента");
            var depArchive = new Department(2, "Книгохранилище");
            _users = new List<User>
            {
                new Client("Расулинова Алина Армановна", new Account("client", "123"), "ЧБ-1045"),
                new Employee("Леурдо Ева Викторовна", new Account("admin", "321"), "Старший библиотекарь", depAbonement),
                new Employee("Яковлева Оливия Владимировна", new Account("staff", "132"), "Архивариус", depArchive)
            };
            BookStorage.LoadFromFile();
            if (!BookStorage.Books.Any())
            {
                BookStorage.Books = new List<Book>
                {
                    new Book { Id = 1, Title = "Маленький принц", Author = "Антуан де Сент-Экзюпери", Year = 1943, Count = 5 },
                    new Book { Id = 2, Title = "Преступление и наказание", Author = "Ф. М. Достоевский", Year = 1866, Count = 3 },
                    new Book { Id = 3, Title = "Мастер и Маргарита", Author = "М. А. Булгаков", Year = 1967, Count = 7 },
                    new Book { Id = 4, Title = "Гарри Поттер и философский камень", Author = "Джоан Роулинг", Year = 1997, Count = 2 }
                };
                BookStorage.SaveToFile();
            }
            _clientBooks = BookStorage.GetBooksCopy();
        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            User currentUser = _users.FirstOrDefault(u =>
                u.Account.Login == login && u.Account.Password == password);

            if (currentUser == null)
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка входа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            BookStorage.LoadFromFile();
            LoginPanel.Visibility = Visibility.Collapsed;
            BooksPanel.Visibility = Visibility.Visible;
            UserInfoTextBlock.Text = currentUser.GetRoleInfo();
            if (currentUser is Client)
            {
                _clientBooks = BookStorage.GetBooksCopy();
                ClientBooksListBox.Visibility = Visibility.Visible;
                EmployeeBooksDataGrid.Visibility = Visibility.Collapsed;
                RefreshButton.Visibility = Visibility.Visible;
                EmployeeActionsPanel.Visibility = Visibility.Collapsed;
                ClientBooksListBox.ItemsSource = null;
                ClientBooksListBox.ItemsSource = _clientBooks;
            }
            else if (currentUser is Employee)
            {
                EmployeeBooksDataGrid.Visibility = Visibility.Visible;
                ClientBooksListBox.Visibility = Visibility.Collapsed;
                RefreshButton.Visibility = Visibility.Collapsed;
                EmployeeActionsPanel.Visibility = Visibility.Visible;
                EmployeeBooksDataGrid.ItemsSource = null;
                EmployeeBooksDataGrid.ItemsSource = BookStorage.GetBooksCopy();
            }
        }
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            LoginTextBox.Clear();
            PasswordBox.Clear();
            BooksPanel.Visibility = Visibility.Collapsed;
            BookEditPanel.Visibility = Visibility.Collapsed;
            ClientBooksListBox.Visibility = Visibility.Collapsed;
            EmployeeBooksDataGrid.Visibility = Visibility.Collapsed;
            RefreshButton.Visibility = Visibility.Collapsed;
            EmployeeActionsPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            BookStorage.LoadFromFile();
            _clientBooks = BookStorage.GetBooksCopy();
            ClientBooksListBox.ItemsSource = null;
            ClientBooksListBox.ItemsSource = _clientBooks;
        }
        private void AddBookButton_Click(object sender, RoutedEventArgs e)
        {
            _selectedBook = null;
            EditTitleTextBlock.Text = "Добавление книги";
            TitleTextBox.Clear();
            AuthorTextBox.Clear();
            YearTextBox.Clear();
            CountTextBox.Clear();
            BooksPanel.Visibility = Visibility.Collapsed;
            BookEditPanel.Visibility = Visibility.Visible;
        }
        private void EditBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (EmployeeBooksDataGrid.SelectedItem is Book book)
            {
                _selectedBook = book;
                EditTitleTextBlock.Text = "Редактирование книги";
                TitleTextBox.Text = book.Title;
                AuthorTextBox.Text = book.Author;
                YearTextBox.Text = book.Year.ToString();
                CountTextBox.Text = book.Count.ToString();
                BooksPanel.Visibility = Visibility.Collapsed;
                BookEditPanel.Visibility = Visibility.Visible;
            }
            else
            {
                MessageBox.Show("Выберите книгу!");
            }
        }
        private void SaveBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(YearTextBox.Text, out int year) || !int.TryParse(CountTextBox.Text, out int count))
            {
                MessageBox.Show("Введите числа в поля Год и Количество!");
                return;
            }
            BookStorage.SaveBook(new Book
            {
                Id = _selectedBook != null ? _selectedBook.Id : 0,
                Title = TitleTextBox.Text,
                Author = AuthorTextBox.Text,
                Year = year,
                Count = count
            });
            BookEditPanel.Visibility = Visibility.Collapsed;
            BooksPanel.Visibility = Visibility.Visible;
            EmployeeBooksDataGrid.ItemsSource = null;
            EmployeeBooksDataGrid.ItemsSource = BookStorage.GetBooksCopy();
        }
        private void CancelEditButton_Click(object sender, RoutedEventArgs e)
        {
            BookEditPanel.Visibility = Visibility.Collapsed;
            BooksPanel.Visibility = Visibility.Visible;
        }
    }
}