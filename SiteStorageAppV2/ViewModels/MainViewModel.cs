using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using SiteStorageAppV2.Infrastructure;
using SiteStorageAppV2.Models;
using SiteStorageAppV2.Services;

namespace SiteStorageAppV2.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly User _currentUser;
        private readonly UserDataService _userDataService = new UserDataService();
        private readonly LogService _logService = new LogService();
        private readonly HttpSiteService _httpSiteService = new HttpSiteService();

        private SiteItem _selectedSite;
        private FavoriteSite _selectedFavorite;
        private string _name;
        private string _url;
        private string _apiPath;
        private string _description;
        private string _responseText;
        private string _summaryText;
        private BitmapImage _responseImage;
        private bool _isImageVisible;
        private bool _isAdmin;
        private string _header;

        public ObservableCollection<SiteItem> Sites { get; private set; }
        public ObservableCollection<FavoriteSite> Favorites { get; private set; }
        public ObservableCollection<UserLog> Logs { get; private set; }

        public SiteItem SelectedSite
        {
            get { return _selectedSite; }
            set
            {
                _selectedSite = value;
                OnPropertyChanged();

                if (value != null)
                {
                    Name = value.Name;
                    Url = value.Url;
                    ApiPath = value.ApiPath;
                    Description = value.Description;
                }
            }
        }

        public FavoriteSite SelectedFavorite
        {
            get { return _selectedFavorite; }
            set { _selectedFavorite = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged(); }
        }

        public string Url
        {
            get { return _url; }
            set { _url = value; OnPropertyChanged(); }
        }

        public string ApiPath
        {
            get { return _apiPath; }
            set { _apiPath = value; OnPropertyChanged(); }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; OnPropertyChanged(); }
        }

        public string ResponseText
        {
            get { return _responseText; }
            set { _responseText = value; OnPropertyChanged(); }
        }

        public string SummaryText
        {
            get { return _summaryText; }
            set { _summaryText = value; OnPropertyChanged(); }
        }

        public BitmapImage ResponseImage
        {
            get { return _responseImage; }
            set { _responseImage = value; OnPropertyChanged(); }
        }

        public bool IsImageVisible
        {
            get { return _isImageVisible; }
            set { _isImageVisible = value; OnPropertyChanged(); }
        }

        public bool IsAdmin
        {
            get { return _isAdmin; }
            set { _isAdmin = value; OnPropertyChanged(); }
        }

        public string Header
        {
            get { return _header; }
            set { _header = value; OnPropertyChanged(); }
        }

        public RelayCommand AddSiteCommand { get; private set; }
        public RelayCommand DeleteSiteCommand { get; private set; }
        public RelayCommand AddFavoriteCommand { get; private set; }
        public RelayCommand RemoveFavoriteCommand { get; private set; }
        public RelayCommand RefreshCommand { get; private set; }
        public RelayCommand SendHttpCommand { get; private set; }

        public MainViewModel(User currentUser)
        {
            _currentUser = currentUser;

            Sites = new ObservableCollection<SiteItem>();
            Favorites = new ObservableCollection<FavoriteSite>();
            Logs = new ObservableCollection<UserLog>();

            IsAdmin = currentUser.Role == UserRole.Admin;
            Header = "Пользователь: " + currentUser.Login + " | Роль: " + currentUser.Role;

            AddSiteCommand = new RelayCommand(_ => AddSite(), _ => IsAdmin);
            DeleteSiteCommand = new RelayCommand(_ => DeleteSite(), _ => IsAdmin && SelectedSite != null);
            AddFavoriteCommand = new RelayCommand(_ => AddFavorite(), _ => SelectedSite != null);
            RemoveFavoriteCommand = new RelayCommand(_ => RemoveFavorite(), _ => SelectedFavorite != null);
            RefreshCommand = new RelayCommand(_ => LoadAll());
            SendHttpCommand = new RelayCommand(async _ => await SendHttpAsync(), _ => SelectedSite != null);

            LoadAll();
        }

        public void LoadAll()
        {
            Sites.Clear();
            foreach (var site in _userDataService.GetSites())
                Sites.Add(site);

            Favorites.Clear();
            foreach (var favorite in _userDataService.GetFavorites(_currentUser.Id))
                Favorites.Add(favorite);

            Logs.Clear();
            foreach (var log in _userDataService.GetLogs(_currentUser.Id))
                Logs.Add(log);
        }

        private void AddSite()
        {
            _userDataService.AddSite(new SiteItem
            {
                Name = Name,
                Url = Url,
                ApiPath = ApiPath,
                Description = Description
            });

            _logService.AddLog(_currentUser.Id, "Админ добавил сайт");
            LoadAll();
        }

        private void DeleteSite()
        {
            if (SelectedSite == null)
                return;

            _userDataService.DeleteSite(SelectedSite.Id);
            _logService.AddLog(_currentUser.Id, "Админ удалил сайт");
            LoadAll();
        }

        private void AddFavorite()
        {
            if (SelectedSite == null)
                return;

            _userDataService.AddFavorite(_currentUser.Id, SelectedSite.Id);
            _logService.AddLog(_currentUser.Id, "Сайт добавлен в избранное");
            LoadAll();
        }

        private void RemoveFavorite()
        {
            if (SelectedFavorite == null)
                return;

            _userDataService.RemoveFavorite(SelectedFavorite.Id);
            _logService.AddLog(_currentUser.Id, "Сайт удален из избранного");
            LoadAll();
        }

        private async Task SendHttpAsync()
        {
            if (SelectedSite == null)
                return;

            SummaryText = "Выполняется запрос...";
            ResponseText = string.Empty;
            ResponseImage = null;
            IsImageVisible = false;

            var result = await _httpSiteService.SendGetAsync(SelectedSite.Url, SelectedSite.ApiPath);

            SummaryText = result.Summary ?? "Нет данных";

            if (result.IsImage && result.ImageBytes != null)
            {
                using (var ms = new MemoryStream(result.ImageBytes))
                {
                    var image = new BitmapImage();
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.StreamSource = ms;
                    image.EndInit();
                    image.Freeze();

                    ResponseImage = image;
                    IsImageVisible = true;
                    ResponseText = "Получено изображение.";
                }
            }
            else
            {
                IsImageVisible = false;
                ResponseImage = null;
                ResponseText = result.TextContent;
            }

            _logService.AddLog(_currentUser.Id, "HTTP запрос к сайту: " + SelectedSite.Name);
            LoadAll();
        }

        private void LoadLogsOnly()
        {
            Logs.Clear();
            foreach (var log in _userDataService.GetLogs(_currentUser.Id))
                Logs.Add(log);
        }

        private BitmapImage CreateBitmap(byte[] bytes)
        {
            using (var ms = new MemoryStream(bytes))
            {
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = ms;
                image.EndInit();
                image.Freeze();
                return image;
            }
        }
    }
}