using Sergeev_Kiku_UP2_322.Pages;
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
    /// Логика взаимодействия для AddEditAdsPage.xaml
    /// </summary>
    public partial class AddEditAdsPage : Page
    {
        private Announcement _currentAnnouncement = new Announcement();
        private Entities _context = new Entities();
        private User _currentUser;
        public AddEditAdsPage(Announcement selectedAnnouncement, User currentUser)
        {
            InitializeComponent();
            if (selectedAnnouncement != null)
            {
                _currentAnnouncement = selectedAnnouncement;
            }
            else
            {
                _currentAnnouncement.user_id = currentUser?.user_id ?? 0;
            }
            DataContext = _currentAnnouncement;
            LoadComboBoxData();
            _currentUser = currentUser;
        }

        private void LoadComboBoxData()
        {
            try
            {
                comboboxcity.ItemsSource = _context.Cities.ToList();
                comboboxcategory.ItemsSource = _context.Categories.ToList();
                comboboxtype.ItemsSource = _context.AnnouncementTypes.ToList();
                comboboxstatus.ItemsSource = _context.Status.ToList();

                comboboxcity.SelectedValuePath = "city_id";
                comboboxcategory.SelectedValuePath = "category_id";
                comboboxtype.SelectedValuePath = "type_id";
                comboboxstatus.SelectedValuePath = "status_id";

                if (_currentAnnouncement.announcement_id != 0)
                {
                    comboboxcity.SelectedValue = _currentAnnouncement.city_id;
                    comboboxcategory.SelectedValue = _currentAnnouncement.category_id;
                    comboboxtype.SelectedValue = _currentAnnouncement.announcement_type_id;
                    comboboxstatus.SelectedValue = _currentAnnouncement.announcement_status_id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void savebutton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (_currentUser == null)
            {
                errors.AppendLine("Ошибка: пользователь не авторизован!");
            }

            if (string.IsNullOrWhiteSpace(_currentAnnouncement.announcement_title))
                errors.AppendLine("Укажите название объявления!");
            if (string.IsNullOrWhiteSpace(_currentAnnouncement.announcement_description))
                errors.AppendLine("Укажите описание объявления!");
            if (string.IsNullOrWhiteSpace(_currentAnnouncement.photo_url))
                errors.AppendLine("Укажите фото объявления!");
            if (_currentAnnouncement.announcement_post_date == null || _currentAnnouncement.announcement_post_date == DateTime.MinValue)
                errors.AppendLine("Укажите корректную дату!");
            if (string.IsNullOrWhiteSpace(pricetextbox.Text) || !decimal.TryParse(pricetextbox.Text, out decimal priceValue) || priceValue <= 0)
                errors.AppendLine("Укажите корректную цену!");
            else
                _currentAnnouncement.price = priceValue;

            if (comboboxcity.SelectedItem == null)
                errors.AppendLine("Укажите город!");
            else
                _currentAnnouncement.city_id = (int)comboboxcity.SelectedValue;

            if (comboboxcategory.SelectedItem == null)
                errors.AppendLine("Укажите категорию!");
            else
                _currentAnnouncement.category_id = (int)comboboxcategory.SelectedValue;

            if (comboboxtype.SelectedItem == null)
                errors.AppendLine("Укажите тип!");
            else
                _currentAnnouncement.announcement_type_id = (int)comboboxtype.SelectedValue;

            if (comboboxstatus.SelectedItem == null)
                errors.AppendLine("Укажите статус!");
            else
                _currentAnnouncement.announcement_status_id = (int)comboboxstatus.SelectedValue;

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Проверьте введенные данные",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_currentAnnouncement.user_id == 0 && _currentUser != null)
                {
                    _currentAnnouncement.user_id = _currentUser.user_id;
                }

                if (_currentAnnouncement.announcement_id == 0)
                {
                    _context.Announcements.Add(_currentAnnouncement);
                }
                else
                {
                    var existingAdt = _context.Announcements.Find(_currentAnnouncement.announcement_id);
                    if (existingAdt != null)
                    {
                        _context.Entry(existingAdt).CurrentValues.SetValues(_currentAnnouncement);
                    }
                }

                _context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService?.Navigate(new UserPage(_currentUser));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ButtonClean_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите очистить все поля?", "Подтверждение очистки",
                                       MessageBoxButton.YesNo, MessageBoxImage.Question);

            _currentAnnouncement = new Announcement();
            DataContext = _currentAnnouncement;
            comboboxcity.SelectedIndex = -1;
            comboboxcategory.SelectedIndex = -1;
            comboboxtype.SelectedIndex = -1;
            comboboxstatus.SelectedIndex = -1;

            MessageBox.Show("Все поля очищены", "Информация",
                              MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
