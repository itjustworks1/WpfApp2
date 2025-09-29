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
    /// Логика взаимодействия для ListParticipationWindow1.xaml
    /// </summary>
    public partial class ListParticipationWindow1 : Window, INotifyPropertyChanged
    {

        _1135крыловСистемаУправленияТренировкамиСпортсменовContext db;
        private Participation selectedParticipation;
        private List<Participation> participations = new();
        private List<Training> trainings = new();
        private List<Athlete> athletes = new();

        public event PropertyChangedEventHandler? PropertyChanged;
        void Signal([CallerMemberName] string prop = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        public List<Athlete> Athletes { get => athletes; set { athletes = value; Signal(); } }
        public List<Training> Trainings { get => trainings; set { trainings = value; Signal(); } }
        public List<Participation> Participations { get => participations; set { participations = value; Signal(); } }
        public Participation SelectedParticipation { get => selectedParticipation; set { selectedParticipation = value; Signal(); } }
        public ListParticipationWindow1()
        {
            InitializeComponent();
            DataContext = this;
            db = new _1135крыловСистемаУправленияТренировкамиСпортсменовContext();
            Athletes = db.Athletes.ToList();
            Trainings = db.Training.ToList();
            Participations = db.Participations.ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            db = new _1135крыловСистемаУправленияТренировкамиСпортсменовContext();
            Participation newObj = new Participation();
            newObj.IdAthlete = SelectedParticipation.IdAthlete;
            newObj.IdAthleteNavigation = SelectedParticipation.IdAthleteNavigation;
            newObj.IdTraining = SelectedParticipation.IdTraining;
            newObj.IdTrainingNavigation = SelectedParticipation.IdTrainingNavigation;


            newObj.IdAthlete = newObj.IdAthleteNavigation.Id;
            newObj.IdAthleteNavigation = null;
            newObj.IdTraining = newObj.IdTrainingNavigation.Id;
            newObj.IdTrainingNavigation = null;
            db.Participations.Add(newObj);
            db.SaveChanges();
            SelectedParticipation = new Participation();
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
                db.Participations.Remove(SelectedParticipation);
                db.SaveChanges();

                SelectProducts();
            }
        }
        public void SelectProducts()
        {
            var query = db.Participations
                       .Include(s => s.IdAthleteNavigation)
                       .Include(s => s.IdTrainingNavigation);

            Participations = query.ToList();
        }
    }
}
