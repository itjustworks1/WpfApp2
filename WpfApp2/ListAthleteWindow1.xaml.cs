using Microsoft.EntityFrameworkCore;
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
    /// Логика взаимодействия для ListAthleteWindow1.xaml
    /// </summary>
    public partial class ListAthleteWindow1 : Window, INotifyPropertyChanged
    {

        _1135крыловСистемаУправленияТренировкамиСпортсменовContext db;
        private Athlete selectedAthlete;
        private AthleteTrainingLevel selectedAthleteAthleteTrainingLevel;
        private AthleteCategory selectedAthleteCategory;
        private List<Athlete> athletes = new();

        public event PropertyChangedEventHandler? PropertyChanged;
        void Signal([CallerMemberName] string prop = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        public List<Athlete> Athletes { get => athletes; set { athletes = value; Signal(); } }
        public Athlete SelectedAthlete { get => selectedAthlete; set { selectedAthlete = value; Signal(); } }
        public List<AthleteCategory> AthleteCategories { get; set; } = new();
        public List<AthleteTrainingLevel> AthleteAthleteTrainingLevels { get; set; } = new();
        public ListAthleteWindow1()
        {////

            InitializeComponent();
            DataContext = this;
            SelectedAthlete = new Athlete();
            db = new _1135крыловСистемаУправленияТренировкамиСпортсменовContext();
            Athletes = db.Athletes.ToList();
            AthleteCategories = db.AthleteCategories.ToList();
            AthleteAthleteTrainingLevels = db.AthleteTrainingLevels.ToList();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ListAthleteCategoryWindow1 listAthleteCategoryWindow1 = new ListAthleteCategoryWindow1();
            listAthleteCategoryWindow1.ShowDialog();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            db = new _1135крыловСистемаУправленияТренировкамиСпортсменовContext();
            // чаще должен быть вариант, что DbContext уже содержит существующие данные
            // метод Add добавляет всю иерархию объекта в отслеживание
           Athlete newAthlete = new Athlete();
            newAthlete.IdAthleteCategory = SelectedAthlete.IdAthleteCategory;
            newAthlete.IdAthleteCategoryNavigation = SelectedAthlete.IdAthleteCategoryNavigation;
            newAthlete.IdAthleteSTrainingLevel = SelectedAthlete.IdAthleteSTrainingLevel;
            newAthlete.IdAthleteSTrainingLevelNavigation = SelectedAthlete.IdAthleteSTrainingLevelNavigation;
            newAthlete.LastName = SelectedAthlete.LastName;
            newAthlete.FirstName = SelectedAthlete.FirstName;
            newAthlete.Birthday = SelectedAthlete.Birthday;


            newAthlete.IdAthleteCategory = newAthlete.IdAthleteCategoryNavigation.Id;
            newAthlete.IdAthleteCategoryNavigation = null;
            newAthlete.IdAthleteSTrainingLevel = newAthlete.IdAthleteSTrainingLevelNavigation.Id;
            newAthlete.IdAthleteSTrainingLevelNavigation = null;
            db.Athletes.Add(newAthlete);
            db.SaveChanges();
            SelectedAthlete = new Athlete();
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
                db.Athletes.Remove(SelectedAthlete);
                db.SaveChanges();

                SelectProducts();
            }
        }
        public void SelectProducts()
        {
            var query = db.Athletes
                       .Include(s => s.IdAthleteSTrainingLevelNavigation)
                       .Include(s => s.IdAthleteSTrainingLevelNavigation);

            Athletes = query.ToList();
        }
    }
}
