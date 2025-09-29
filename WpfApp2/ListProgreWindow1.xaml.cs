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
    /// Логика взаимодействия для ListProgreWindow1.xaml
    /// </summary>
    public partial class ListProgreWindow1 : Window, INotifyPropertyChanged
    {

        _1135крыловСистемаУправленияТренировкамиСпортсменовContext db;
        private Progre selectedProgre;
        private List<Progre> progress = new();
        private List<Participation> participations = new();

        public event PropertyChangedEventHandler? PropertyChanged;
        void Signal([CallerMemberName] string prop = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        public List<Participation> Participations { get => participations; set { participations = value; Signal(); } }
        public List<Progre> Progress { get => progress; set { progress = value; Signal(); } }
        public Progre SelectedProgre { get => selectedProgre; set { selectedProgre = value; Signal(); } }
        public ListProgreWindow1()
        {
            InitializeComponent();
            DataContext = this;
            db = new _1135крыловСистемаУправленияТренировкамиСпортсменовContext();
            Participations = db.Participations.ToList();
            Progress = db.Progres.ToList();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            db = new _1135крыловСистемаУправленияТренировкамиСпортсменовContext();
            Progre newObj = new Progre();
            newObj.IdParticipation = SelectedProgre.IdParticipation;
            newObj.IdParticipationNavigation = SelectedProgre.IdParticipationNavigation;


            newObj.IdParticipation = newObj.IdParticipationNavigation.Id;
            newObj.IdParticipationNavigation = null;
            db.Progres.Add(newObj);
            db.SaveChanges();
            SelectedProgre = new Progre();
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
                db.Progres.Remove(SelectedProgre);
                db.SaveChanges();

                SelectProducts();
            }
        }
        public void SelectProducts()
        {
            var query = db.Progres
                       .Include(s => s.IdParticipationNavigation);

            Progress = query.ToList();
        }
    }
}
