using LibraryApp.Models;
using LibraryApp.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows;

namespace LibraryApp.ViewModels
{
    public class ReaderViewModel : NotifyProperty
    {
        private readonly LibraryDbContext _context = new LibraryDbContext();
        public ObservableCollection<Reader> Readers { get; set; } = new ObservableCollection<Reader>();

        private Reader _selectedReader;
        public Reader SelectedReader
        {
            get => _selectedReader;
            set
            {
                _selectedReader = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddReaderCommand { get; }
        public ICommand UpdateReaderCommand { get; }
        public ICommand DeleteReaderCommand { get; }

        public ReaderViewModel()
        {
            LoadReaders();
            SelectedReader = new Reader();  // Пустой читатель для полей ввода

            AddReaderCommand = new RelayCommand(AddReader);
            UpdateReaderCommand = new RelayCommand(UpdateReader, o => SelectedReader != null);
            DeleteReaderCommand = new RelayCommand(DeleteReader, o => SelectedReader != null);
        }

        private void LoadReaders()
        {
            Readers.Clear();
            foreach (var reader in _context.Readers.ToList())
            {
                Readers.Add(reader);
            }
        }

        private void AddReader(object obj)
        {
            MessageBox.Show($"Добавляем читателя:\n" +
                            $"Имя: {SelectedReader?.Name ?? "ПУСТО"}\n" +
                            $"Email: {SelectedReader?.Email ?? "ПУСТО"}");

            if (string.IsNullOrWhiteSpace(SelectedReader?.Name))
            {
                MessageBox.Show("Введите имя читателя!");
                return;
            }

            var newReader = new Reader
            {
                Name = SelectedReader.Name.Trim(),
                Email = string.IsNullOrWhiteSpace(SelectedReader.Email) ? "не указан" : SelectedReader.Email.Trim()
            };

            try
            {
                _context.Readers.Add(newReader);
                _context.SaveChanges();
                Readers.Add(newReader);

                SelectedReader = new Reader();  // Очищаем поля

                MessageBox.Show("Читатель успешно добавлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void UpdateReader(object obj)
        {
            try
            {
                _context.SaveChanges();
                LoadReaders();
                MessageBox.Show("Изменения сохранены");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message);
            }
        }

        private void DeleteReader(object obj)
        {
            if (SelectedReader == null) return;

            try
            {
                _context.Readers.Remove(SelectedReader);
                _context.SaveChanges();
                Readers.Remove(SelectedReader);
                SelectedReader = new Reader();
                MessageBox.Show("Читатель удалён");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
        }
    }
}
