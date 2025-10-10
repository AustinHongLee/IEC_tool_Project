using Kiosk.Wpf.Models;
using Kiosk.Wpf.Services.Api;
using Kiosk.Wpf.Utils;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Kiosk.Wpf.ViewModels
{
    public class FittingsRequestViewModel : BaseViewModel
    {
        private readonly IApiClient _api = ApiClientFactory.Create();

        // Catalog options
        private string[] _stdOptions = Array.Empty<string>();
        public string[] StdOptions { get => _stdOptions; set => SetProperty(ref _stdOptions, value); }

        private string[] _endTypeOptions = Array.Empty<string>();
        public string[] EndTypeOptions { get => _endTypeOptions; set => SetProperty(ref _endTypeOptions, value); }

        // Form fields
        public string Category { get => _category; set => SetProperty(ref _category, value); }
        private string _category = string.Empty;
        public string Std { get => _std; set => SetProperty(ref _std, value); }
        private string _std = string.Empty;
        public string EndType { get => _endType; set => SetProperty(ref _endType, value); }
        private string _endType = string.Empty;
        public string DN { get => _dn; set => SetProperty(ref _dn, value); }
        private string _dn = string.Empty;
        public string NPS { get => _nps; set => SetProperty(ref _nps, value); }
        private string _nps = string.Empty;
        public string Sch { get => _sch; set => SetProperty(ref _sch, value); }
        private string _sch = string.Empty;
        public string Thickness { get => _thickness; set => SetProperty(ref _thickness, value); }
        private string _thickness = string.Empty;
        public string Material { get => _material; set => SetProperty(ref _material, value); }
        private string _material = string.Empty;
        public string Rating { get => _rating; set => SetProperty(ref _rating, value); }
        private string _rating = string.Empty;
        public string Desc { get => _desc; set => SetProperty(ref _desc, value); }
        private string _desc = string.Empty;
        public int Qty { get => _qty; set => SetProperty(ref _qty, value); }
        private int _qty;
        public string Site { get => _site; set => SetProperty(ref _site, value); }
        private string _site = string.Empty;
        public string LineNum { get => _lineNum; set => SetProperty(ref _lineNum, value); }
        private string _lineNum = string.Empty;
        public string DwgNo { get => _dwgNo; set => SetProperty(ref _dwgNo, value); }
        private string _dwgNo = string.Empty;
        public DateTime? NeededDate { get => _neededDate; set => SetProperty(ref _neededDate, value); }
        private DateTime? _neededDate;
        public string Requester { get => _requester; set => SetProperty(ref _requester, value); }
        private string _requester = string.Empty;
        public string Priority { get => _priority; set => SetProperty(ref _priority, value); }
        private string _priority = "Normal";

        public ObservableCollection<FittingRequestItem> Cart { get; } = new();

        public RelayCommand SelectCategoryCommand { get; }
        public RelayCommand AddToCartCommand { get; }
        public RelayCommand SubmitCommand { get; }

        public FittingsRequestViewModel()
        {
            SelectCategoryCommand = new RelayCommand(cat => { Category = cat?.ToString() ?? string.Empty; });
            AddToCartCommand = new RelayCommand(_ => AddToCart());
            SubmitCommand = new RelayCommand(async _ => await SubmitAsync());
            _ = LoadCatalogAsync();
        }

        private async Task LoadCatalogAsync()
        {
            try
            {
                var c = await _api.GetFittingCatalogAsync();
                StdOptions = c.stdOptions;
                EndTypeOptions = c.endTypeOptions;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"載入 catalog 失敗: {ex.Message}");
            }
        }

        private void AddToCart()
        {
            Cart.Add(new FittingRequestItem
            {
                Category = Category,
                Std = Std,
                EndType = EndType,
                DN = DN,
                NPS = NPS,
                Sch = Sch,
                Thickness = Thickness,
                Material = Material,
                Rating = Rating,
                Desc = Desc,
                Qty = Qty,
                Site = Site,
                LineNum = LineNum,
                DwgNo = DwgNo,
                NeededDate = NeededDate,
                Requester = Requester,
                Priority = Priority
            });
        }

        private async Task SubmitAsync()
        {
            try
            {
                var resp = await _api.SubmitFittingRequestsAsync(Cart.ToList());
                MessageBox.Show($"送出成功\nBatch: {resp.batch_id}\nCount: {resp.count}\nCSV: {resp.export_csv}");
                Cart.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"送出失敗: {ex.Message}");
            }
        }
    }
}
