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
        private Athlete selectedAthlete;
        private Training selectedTraining;
        private Participation selectedParticipation;

        public event PropertyChangedEventHandler? PropertyChanged;
        void Signal([CallerMemberName] string prop = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        public List<Athlete> Athletes { get; set; } = new();
        public Athlete SelectedAthlete { get => selectedAthlete; set { selectedAthlete = value; Signal(); } }
        public List<Training> Trainings { get; set; } = new();
        public Training SelectedTraining { get => selectedTraining; set { selectedTraining = value; Signal(); } }
        public List<Participation> Participations { get; set; } = new();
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

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {

        }
    }
}
