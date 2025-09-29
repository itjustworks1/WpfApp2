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
    /// Логика взаимодействия для ListTrainingWindow1.xaml
    /// </summary>
    public partial class ListTrainingWindow1 : Window, INotifyPropertyChanged
    {

        _1135крыловСистемаУправленияТренировкамиСпортсменовContext db;
        private Training selectedTraining;
        private TypeOfTraining selectedTypeOfTraining;

        public event PropertyChangedEventHandler? PropertyChanged;
        void Signal([CallerMemberName] string prop = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        public List<Training> Trainings { get; set; } = new();
        public Training SelectedTraining { get => selectedTraining; set { selectedTraining = value; Signal(); } }
        public List<TypeOfTraining> TypeOfTrainings { get; set; } = new();
        
        public ListTrainingWindow1()
        {
            InitializeComponent();
            DataContext = this;
            db = new _1135крыловСистемаУправленияТренировкамиСпортсменовContext();
            Trainings = db.Training.ToList();
            TypeOfTrainings = db.TypeOfTrainings.ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ListTypeOfTrainingWindow1 typeOfTrainingWindow1 = new();
            typeOfTrainingWindow1.ShowDialog();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            db = new _1135крыловСистемаУправленияТренировкамиСпортсменовContext();
            Training newObj = new Training();
            newObj.IdTypeOfTraining = SelectedTraining.IdTypeOfTraining;
            newObj.IdTypeOfTrainingNavigation = SelectedTraining.IdTypeOfTrainingNavigation;


            newObj.IdTypeOfTraining = newObj.IdTypeOfTrainingNavigation.Id;
            newObj.IdTypeOfTrainingNavigation = null;
            db.Training.Add(newObj);
            db.SaveChanges();
            SelectedTraining = new Training();
            SelectProducts();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {

            db.SaveChanges();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Точно????", "Заголовок", MessageBoxButton.YesNoCancel) == MessageBoxResult.Yes)
            {
                db.Training.Remove(SelectedTraining);
                db.SaveChanges();

                SelectProducts();
            }
        }
        public void SelectProducts()
        {
            var query = db.Training
                       .Include(s => s.IdTypeOfTrainingNavigation);

            Trainings = query.ToList();
        }
    }
}
