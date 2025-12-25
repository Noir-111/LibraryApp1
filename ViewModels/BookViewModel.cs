using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryApp.Models;
using LibraryApp.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows;

namespace LibraryApp.ViewModels
{
    public class BookViewModel : NotifyProperty
    {
        private readonly LibraryDbContext _context = new LibraryDbContext();
        public ObservableCollection<Book> Books { get; set; } = new ObservableCollection<Book>();

        private Book _selectedBook;
        public Book SelectedBook
        {
            get => _selectedBook;
            set
            {
                _selectedBook = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddBookCommand { get; }
        public ICommand UpdateBookCommand { get; }
        public ICommand DeleteBookCommand { get; }

        public BookViewModel()
        {
            LoadBooks();
            SelectedBook = new Book();  

            AddBookCommand = new RelayCommand(AddBook);
            UpdateBookCommand = new RelayCommand(UpdateBook, o => SelectedBook != null);
            DeleteBookCommand = new RelayCommand(DeleteBook, o => SelectedBook != null);
        }

        private void LoadBooks()
        {
            Books.Clear();
            var booksFromDb = _context.Books.ToList();
            foreach (var book in booksFromDb)
            {
                Books.Add(book);
            }
        }

        private void AddBook(object obj)
        {
            MessageBox.Show($"Добавляем книгу:\n" +
                            $"Название: {SelectedBook?.Title ?? "ПУСТО"}\n" +
                            $"Автор: {SelectedBook?.Author ?? "ПУСТО"}\n" +
                            $"Год: {SelectedBook?.Year}");

            if (string.IsNullOrWhiteSpace(SelectedBook?.Title))
            {
                MessageBox.Show("Введите хотя бы название книги!");
                return;
            }

            var newBook = new Book
            {
                Title = SelectedBook.Title.Trim(),
                Author = string.IsNullOrWhiteSpace(SelectedBook.Author) ? "Не указан" : SelectedBook.Author.Trim(),
                Year = SelectedBook.Year
            };

            try
            {
                _context.Books.Add(newBook);
                _context.SaveChanges();
                Books.Add(newBook);

                SelectedBook = new Book();

                MessageBox.Show("Книга успешно добавлена!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void UpdateBook(object obj)
        {
            try
            {
                _context.SaveChanges();
                LoadBooks();
                MessageBox.Show("Изменения сохранены");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message);
            }
        }

        private void DeleteBook(object obj)
        {
            if (SelectedBook == null) return;

            try
            {
                _context.Books.Remove(SelectedBook);
                _context.SaveChanges();
                Books.Remove(SelectedBook);
                SelectedBook = new Book();
                MessageBox.Show("Книга удалена");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
        }
    }
}
