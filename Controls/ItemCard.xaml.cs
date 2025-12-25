using System.Windows;
using System.Windows.Controls;

namespace LibraryApp.Controls
{
    public partial class ItemCard : UserControl
    {
        public static readonly DependencyProperty TitleOrNameProperty =
            DependencyProperty.Register("TitleOrName", typeof(string), typeof(ItemCard), new PropertyMetadata(string.Empty));

        public static readonly DependencyProperty DetailsProperty =
            DependencyProperty.Register("Details", typeof(string), typeof(ItemCard), new PropertyMetadata(string.Empty));

        public string TitleOrName
        {
            get => (string)GetValue(TitleOrNameProperty);
            set => SetValue(TitleOrNameProperty, value);
        }

        public string Details
        {
            get => (string)GetValue(DetailsProperty);
            set => SetValue(DetailsProperty, value);
        }

        public ItemCard()
        {
            InitializeComponent();
        }
    }
}