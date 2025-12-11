using System;
using System.Collections.Generic;
using System.Data.Entity;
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
using Sergeev_Kiku_UP2_322;


namespace Sergeev_Kiku_UP2_322.Pages
{
    /// <summary>
    /// Логика взаимодействия для UserPage.xaml
    /// </summary>
    public partial class UserPage : Page
    {
        private User currentUser;
        private Entities _context;
        public UserPage(User user)
        {
            InitializeComponent();
            currentUser = user;
            _context = new Entities();
            UpdateAnnouncement();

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

        private void UpdateAnnouncement()
        {

            if (!IsInitialized)
            {
                return;
            }
            try
            {
                _context = new Entities();
                List<Announcement> currentAnnouncement = Entities.GetContext().Announcements.Where(x => x.user_id == currentUser.user_id).ToList();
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
                        currentAnnouncement = currentAnnouncement.OrderBy(x => x.City?.city_name ?? "").ToList();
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

                listview_ads.ItemsSource = currentAnnouncement;
            }
            catch (Exception ex)
            {
            }
        }
        private void addbutton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddEditAdsPage(null, currentUser));
        }

        private void editbutton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditAdsPage((sender as Button).DataContext as Announcement, currentUser));
        }

        private void deletebutton_Click(object sender, RoutedEventArgs e)
        {
            var AnnouncementForRemoving = listview_ads.SelectedItems.Cast<Announcement>().ToList();

            if (MessageBox.Show($"Вы точно хотите удалить записи в количестве {AnnouncementForRemoving.Count()} элементов?",
                "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    Entities.GetContext().Announcements.RemoveRange(AnnouncementForRemoving);
                    Entities.GetContext().SaveChanges();
                    MessageBox.Show("Данные успешно удалены!");
                    UpdateAnnouncement();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        private void endadsbutton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new CompletedAdsPage(currentUser));
        }
    }
}
