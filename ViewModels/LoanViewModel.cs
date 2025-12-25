using LibraryApp.Models;
using LibraryApp.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows;

namespace LibraryApp.ViewModels
{
    public class LoanViewModel : NotifyProperty
    {
        private readonly LibraryDbContext _context = new LibraryDbContext();
        public ObservableCollection<Loan> Loans { get; set; } = new ObservableCollection<Loan>();

        private Loan _selectedLoan;
        public Loan SelectedLoan
        {
            get => _selectedLoan;
            set
            {
                _selectedLoan = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddLoanCommand { get; }
        public ICommand ReturnLoanCommand { get; }
        public ICommand DeleteLoanCommand { get; }

        public LoanViewModel()
        {
            LoadLoans();
            AddLoanCommand = new RelayCommand(AddLoan);
            ReturnLoanCommand = new RelayCommand(ReturnLoan, o => SelectedLoan != null && SelectedLoan.ReturnDate == null);
            DeleteLoanCommand = new RelayCommand(DeleteLoan, o => SelectedLoan != null);
        }

        private void LoadLoans()
        {
            Loans.Clear();
            var loans = _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Reader)
                .ToList();
            foreach (var loan in loans)
            {
                Loans.Add(loan);
            }
        }

        private void AddLoan(object obj)
        {
            var book = _context.Books.FirstOrDefault();
            var reader = _context.Readers.FirstOrDefault();

            if (book == null || reader == null)
            {
                MessageBox.Show("Нельзя выдать книгу: нет доступных книг или читателей в базе.");
                return;
            }

            // Отладка
            MessageBox.Show($"Выдаём книгу:\n" +
                            $"Книга: {book.Title}\n" +
                            $"Читатель: {reader.Name}");

            var newLoan = new Loan
            {
                BookId = book.Id,
                ReaderId = reader.Id,
                LoanDate = DateTime.Now
            };

            try
            {
                _context.Loans.Add(newLoan);
                _context.SaveChanges();
                LoadLoans();  // перезагружаем с Include

                MessageBox.Show("Книга выдана!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка выдачи: " + ex.Message);
            }
        }

        private void ReturnLoan(object obj)
        {
            if (SelectedLoan != null && SelectedLoan.ReturnDate == null)
            {
                SelectedLoan.ReturnDate = DateTime.Now;
                try
                {
                    _context.SaveChanges();
                    LoadLoans();
                    MessageBox.Show("Книга возвращена!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка возврата: " + ex.Message);
                }
            }
        }

        private void DeleteLoan(object obj)
        {
            if (SelectedLoan == null) return;

            try
            {
                _context.Loans.Remove(SelectedLoan);
                _context.SaveChanges();
                Loans.Remove(SelectedLoan);
                MessageBox.Show("Запись удалена");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
        }
    }
}
