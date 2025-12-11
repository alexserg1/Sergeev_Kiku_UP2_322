using Sergeev_Kiku_UP2_322;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Sergeev_Kiku_UP2_322.Pages
{
    /// <summary>
    /// Логика взаимодействия для StartPage.xaml
    /// </summary>
    public partial class StartPage : Page
    {
        public StartPage()
        {
            InitializeComponent();
            listview_announcement.Items.Clear();
            var currentAnnouncement = Entities.GetContext().Announcements.ToList();
            listview_announcement.ItemsSource = currentAnnouncement;
        }
        private void clearFilterButton_Click(object sender, RoutedEventArgs e)
        {
            titlefilter.Text = "";
            sortcombobox.SelectedIndex = 0;
        }

        private void titlefilter_textchanged(object sender, TextChangedEventArgs e)
        {
            UpdateAnnouncement();
        }
        private void sortcombobox_selectionchanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAnnouncement();
        }

        private void authButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Pages.AuthPage());
        }

        private void UpdateAnnouncement()
        {
            if (!IsInitialized)
            {
                return;
            }
            try
            {
                List<Announcement> currentAnnouncement = Entities.GetContext().Announcements.ToList();
                //Фильтрация
                if (!string.IsNullOrWhiteSpace(titlefilter.Text))
                {
                    currentAnnouncement = currentAnnouncement.Where(x => x.announcement_title.ToLower().Contains(titlefilter.Text.ToLower())).ToList();
                }
                switch (sortcombobox.SelectedIndex)
                {
                    case 0: // По городу
                        currentAnnouncement = currentAnnouncement.OrderBy(x => x.City?.city_name ?? "").ToList();
                        break;
                    case 1: // По категории
                        currentAnnouncement = currentAnnouncement.OrderBy(x => x.Category?.category_name ?? "").ToList();
                        break;
                    case 2: // По типу
                        currentAnnouncement = currentAnnouncement.OrderBy(x => x.announcement_type_id).ToList();
                        break;
                    case 3: // По статусу
                        currentAnnouncement = currentAnnouncement.OrderBy(x => x.announcement_status_id).ToList();
                        break;
                    default:
                        currentAnnouncement = currentAnnouncement.OrderBy(x => x.City?.city_name ?? "").ToList();
                        break;
                }

                listview_announcement.ItemsSource = currentAnnouncement;
            }
            catch (Exception ex)
            {
            }
        }
    }
}
