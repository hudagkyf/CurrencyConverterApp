using Currency_ConverterApp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace Currency_ConverterApp
{
    public partial class FavoritesForm : Form
    {
        private readonly ICurrencyArchiveService? _archiveService;
        private readonly string _favoritesFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "favorites.json");

        private List<string> _favorites = new();

        public event Action<string>? OpenPairRequested;

        public FavoritesForm()
        {
            InitializeComponent();
            LoadFavoritesFromFile();
            LoadFavorites();
        }

        public FavoritesForm(ICurrencyArchiveService archiveService) : this()
        {
            _archiveService = archiveService ?? throw new ArgumentNullException(nameof(archiveService));
        }

        private void LoadFavoritesFromFile()
        {
            if (File.Exists(_favoritesFilePath))
            {
                var json = File.ReadAllText(_favoritesFilePath);
                _favorites = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            }
            else
            {
                _favorites = new List<string> { "USD/EUR", "EUR/GBP", "USD/SAR" };
                SaveFavoritesToFile();
            }
        }

        private void SaveFavoritesToFile()
        {
            var json = JsonSerializer.Serialize(_favorites, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_favoritesFilePath, json);
        }

        private void LoadFavorites()
        {
            listBox1.Items.Clear();
            foreach (var pair in _favorites.Distinct())
            {
                listBox1.Items.Add(pair);
            }
        }

        private void button1_Click(object sender, EventArgs e) // حذف زوج مفضّل
        {
            if (listBox1.SelectedItem == null) return;

            var selectedPair = listBox1.SelectedItem.ToString()!;
            _favorites.Remove(selectedPair);
            SaveFavoritesToFile();
            LoadFavorites();
        }

        private void button2_Click(object sender, EventArgs e) // فتح في المحوّل
        {
            if (listBox1.SelectedItem == null) return;

            var selectedPair = listBox1.SelectedItem.ToString()!;
            OpenPairRequested?.Invoke(selectedPair);
        }
    }
        
    }
