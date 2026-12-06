
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SistemaDeSeguridadWPF.Views.Components
{
    public partial class AlertCard : UserControl
    {
        public AlertCard()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(
                nameof(Title), typeof(string),
                typeof(AlertCard),
                new PropertyMetadata("Alerta"));

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.Register(
                nameof(Description), typeof(string),
                typeof(AlertCard),
                new PropertyMetadata("Sin descripción"));

        public string Description
        {
            get => (string)GetValue(DescriptionProperty);
            set => SetValue(DescriptionProperty, value);
        }

        public static readonly DependencyProperty TimeProperty =
            DependencyProperty.Register(
                nameof(Time), typeof(string),
                typeof(AlertCard),
                new PropertyMetadata(""));

        public string Time
        {
            get => (string)GetValue(TimeProperty);
            set => SetValue(TimeProperty, value);
        }

        public static readonly DependencyProperty AlertColorProperty =
            DependencyProperty.Register(
                nameof(AlertColor), typeof(Brush),
                typeof(AlertCard),
                new PropertyMetadata(Brushes.Orange));

        public Brush AlertColor
        {
            get => (Brush)GetValue(AlertColorProperty);
            set => SetValue(AlertColorProperty, value);
        }
    }
}
