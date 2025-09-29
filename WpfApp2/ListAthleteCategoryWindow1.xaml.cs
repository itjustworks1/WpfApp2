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
    /// Логика взаимодействия для ListAthleteCategoryWindow1.xaml
    /// </summary>
    public partial class ListAthleteCategoryWindow1 : Window, INotifyPropertyChanged
    {
        _1135крыловСистемаУправленияТренировкамиСпортсменовContext db;
        private AthleteCategory selectedAthleteCategory;
        private List<AthleteCategory> athleteCategories = new();

        public event PropertyChangedEventHandler? PropertyChanged;
        void Signal([CallerMemberName] string prop = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        public List<AthleteCategory> AthleteCategories { get => athleteCategories; set { athleteCategories = value; Signal(); } }
        public AthleteCategory SelectedAthleteCategory { get => selectedAthleteCategory; set { selectedAthleteCategory = value; Signal(); } }
        public ListAthleteCategoryWindow1()
        {
            InitializeComponent();
            DataContext = this;
            SelectedAthleteCategory = new AthleteCategory();
            db = new _1135крыловСистемаУправленияТренировкамиСпортсменовContext();
            AthleteCategories = db.AthleteCategories.ToList();
            SelectProducts();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            db = new _1135крыловСистемаУправленияТренировкамиСпортсменовContext();
            // чаще должен быть вариант, что DbContext уже содержит существующие данные
            // метод Add добавляет всю иерархию объекта в отслеживание
            db.AthleteCategories.Add(SelectedAthleteCategory);
            db.SaveChanges();
            SelectedAthleteCategory = new AthleteCategory();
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
                db.AthleteCategories.Remove(SelectedAthleteCategory);
                db.SaveChanges();

                SelectProducts();
            }
        }
        public void SelectProducts()
        {

            AthleteCategories = db.AthleteCategories.ToList();
        }
    }
}
