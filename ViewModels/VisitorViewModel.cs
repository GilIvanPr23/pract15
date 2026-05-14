using pract15.Models;
using pract15.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace pract15.ViewModels
{
    public class VisitorViewModel : BaseViewModel
    {
        protected DatabaseService _dbService;

        public ObservableCollection<Product> Products { get; set; }
        public ObservableCollection<Category> Categories { get; set; }
        public ObservableCollection<Brand> Brands { get; set; }

        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set { SetProperty(ref _searchText, value); ApplyFilters(); }
        }

        private Category _selectedCategory;
        public Category SelectedCategory
        {
            get => _selectedCategory;
            set { SetProperty(ref _selectedCategory, value); ApplyFilters(); }
        }

        private Brand _selectedBrand;
        public Brand SelectedBrand
        {
            get => _selectedBrand;
            set { SetProperty(ref _selectedBrand, value); ApplyFilters(); }
        }

        private string _minPriceText = "";
        public string MinPriceText
        {
            get => _minPriceText;
            set { SetProperty(ref _minPriceText, value); ApplyFilters(); }
        }

        private string _maxPriceText = "";
        public string MaxPriceText
        {
            get => _maxPriceText;
            set { SetProperty(ref _maxPriceText, value); ApplyFilters(); }
        }

        private string _selectedSort = "Name";
        public string SelectedSort
        {
            get => _selectedSort;
            set { SetProperty(ref _selectedSort, value); ApplyFilters(); }
        }

        private bool _isAscending = true;
        public bool IsAscending
        {
            get => _isAscending;
            set { SetProperty(ref _isAscending, value); ApplyFilters(); }
        }

        private int _totalProductsCount;
        public int TotalProductsCount
        {
            get => _totalProductsCount;
            set => SetProperty(ref _totalProductsCount, value);
        }

        private int _displayedProductsCount;
        public int DisplayedProductsCount
        {
            get => _displayedProductsCount;
            set => SetProperty(ref _displayedProductsCount, value);
        }

        public ICommand ClearFiltersCommand { get; }
        public ICommand SortByNameCommand { get; }
        public ICommand SortByPriceCommand { get; }
        public ICommand SortByQuantityCommand { get; }

        public VisitorViewModel()
        {
            _dbService = new DatabaseService();
            Products = new ObservableCollection<Product>();
            Categories = new ObservableCollection<Category>();
            Brands = new ObservableCollection<Brand>();

            ClearFiltersCommand = new RelayCommand(_ => ClearFilters());
            SortByNameCommand = new RelayCommand(_ => SetSort("Name"));
            SortByPriceCommand = new RelayCommand(_ => SetSort("Price"));
            SortByQuantityCommand = new RelayCommand(_ => SetSort("Quantity"));

            LoadData();
        }

        public void LoadData()
        {
            try
            {
                var categories = _dbService.GetAllCategories();
                Categories.Clear();
                Categories.Add(new Category { CategoryId = 0, Name = "Все категории" });
                foreach (var c in categories) Categories.Add(c);
                SelectedCategory = Categories[0];

                var brands = _dbService.GetAllBrands();
                Brands.Clear();
                Brands.Add(new Brand { BrandId = 0, Name = "Все бренды" });
                foreach (var b in brands) Brands.Add(b);
                SelectedBrand = Brands[0];

                var allProducts = _dbService.GetAllProducts();
                TotalProductsCount = allProducts.Count;
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        public void ApplyFilters()
        {
            try
            {
                int? catId = SelectedCategory?.CategoryId > 0 ? SelectedCategory.CategoryId : null;
                int? brId = SelectedBrand?.BrandId > 0 ? SelectedBrand.BrandId : null;

                decimal? minP = null;
                if (decimal.TryParse(MinPriceText, out decimal min)) minP = min;

                decimal? maxP = null;
                if (decimal.TryParse(MaxPriceText, out decimal max)) maxP = max;

                var filtered = _dbService.GetFilteredProducts(
                    SearchText, catId, brId, minP, maxP, SelectedSort, IsAscending);

                Products.Clear();
                foreach (var p in filtered) Products.Add(p);
                DisplayedProductsCount = Products.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка фильтрации: " + ex.Message);
            }
        }

        private void ClearFilters()
        {
            SearchText = "";
            SelectedCategory = Categories.FirstOrDefault();
            SelectedBrand = Brands.FirstOrDefault();
            MinPriceText = "";
            MaxPriceText = "";
            SelectedSort = "Name";
            IsAscending = true;
        }

        private void SetSort(string sortBy)
        {
            if (SelectedSort == sortBy)
                IsAscending = !IsAscending;
            else
            {
                SelectedSort = sortBy;
                IsAscending = true;
            }
        }
    }
}