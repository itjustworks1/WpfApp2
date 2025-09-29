using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp2.db;

namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для ListTypeOfTrainingWindow1.xaml
    /// </summary>
    public partial class ListTypeOfTrainingWindow1 : Window, INotifyPropertyChanged
    {

        _1135крыловСистемаУправленияТренировкамиСпортсменовContext db;
        private TypeOfTraining selectedTypeOfTraining;

        public event PropertyChangedEventHandler? PropertyChanged;
        void Signal([CallerMemberName] string prop = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        public List<TypeOfTraining> TypeOfTrainings { get; set; } = new();
        public TypeOfTraining SelectedTypeOfTraining { get => selectedTypeOfTraining; set { selectedTypeOfTraining = value; Signal(); } }
        public ListTypeOfTrainingWindow1()
        {
            InitializeComponent();
            DataContext = this;
            db = new _1135крыловСистемаУправленияТренировкамиСпортсменовContext();
            TypeOfTrainings = db.TypeOfTrainings.ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            db = new _1135крыловСистемаУправленияТренировкамиСпортсменовContext();
            db.SaveChanges();
            SelectedTypeOfTraining = new TypeOfTraining();
            SelectProducts();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

            db.SaveChanges();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Точно????", "Заголовок", MessageBoxButton.YesNoCancel) == MessageBoxResult.Yes)
            {
                db.TypeOfTrainings.Remove(SelectedTypeOfTraining);
                db.SaveChanges();

                SelectProducts();
            }
        }
        public void SelectProducts()
        {

            TypeOfTrainings = db.TypeOfTrainings.ToList();
        }
    }
}
