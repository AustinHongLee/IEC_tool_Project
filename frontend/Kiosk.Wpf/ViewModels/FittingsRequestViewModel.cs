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
    public class FittingsRequestViewModel : BaseViewModel, System.ComponentModel.IDataErrorInfo
    {
        private readonly IApiClient _api = ApiClientFactory.Create();

        // Catalog options
        private string[] _stdOptions = Array.Empty<string>();
        public string[] StdOptions { get => _stdOptions; set => SetProperty(ref _stdOptions, value); }

        private string[] _endTypeOptions = Array.Empty<string>();
        public string[] EndTypeOptions { get => _endTypeOptions; set => SetProperty(ref _endTypeOptions, value); }

    // Options (prefer backend dictionary; fallback to local)
    public string[] DNOptions { get => _dnOptions; private set => SetProperty(ref _dnOptions, value); }
    private string[] _dnOptions = Array.Empty<string>();

    public string[] NPSOptions { get => _npsOptions; private set => SetProperty(ref _npsOptions, value); }
    private string[] _npsOptions = Array.Empty<string>();

    public string[] SchOptions { get => _schOptions; private set => SetProperty(ref _schOptions, value); }
    private string[] _schOptions = Array.Empty<string>();

    public string[] MaterialOptions { get => _materialOptions; private set => SetProperty(ref _materialOptions, value); }
    private string[] _materialOptions = Array.Empty<string>();

    public string[] RatingOptions { get => _ratingOptions; private set => SetProperty(ref _ratingOptions, value); }
    private string[] _ratingOptions = Array.Empty<string>();

    public string[] SiteOptions { get => _siteOptions; private set => SetProperty(ref _siteOptions, value); }
    private string[] _siteOptions = Array.Empty<string>();

    // Category-specific options
    public string[] ElbowAngleOptions { get => _elbowAngleOptions; private set => SetProperty(ref _elbowAngleOptions, value); }
    private string[] _elbowAngleOptions = Array.Empty<string>();
    public string[] ElbowRadiusOptions { get => _elbowRadiusOptions; private set => SetProperty(ref _elbowRadiusOptions, value); }
    private string[] _elbowRadiusOptions = Array.Empty<string>();
    public string[] TeeTypeOptions { get => _teeTypeOptions; private set => SetProperty(ref _teeTypeOptions, value); }
    private string[] _teeTypeOptions = Array.Empty<string>();
    public string[] ReducerTypeOptions { get => _reducerTypeOptions; private set => SetProperty(ref _reducerTypeOptions, value); }
    private string[] _reducerTypeOptions = Array.Empty<string>();
    public string[] FlangeTypeOptions { get => _flangeTypeOptions; private set => SetProperty(ref _flangeTypeOptions, value); }
    private string[] _flangeTypeOptions = Array.Empty<string>();

        // Form fields
        public string Category { get => _category; set => SetProperty(ref _category, value); }
        private string _category = string.Empty;
        public string Std { get => _std; set => SetProperty(ref _std, value); }
        private string _std = string.Empty;
        public string EndType { get => _endType; set => SetProperty(ref _endType, value); }
        private string _endType = string.Empty;
    // Category-specific
    public string? ElbowAngle { get => _elbowAngle; set => SetProperty(ref _elbowAngle, value); }
    private string? _elbowAngle;
    public string? ElbowRadius { get => _elbowRadius; set => SetProperty(ref _elbowRadius, value); }
    private string? _elbowRadius;
    public string? TeeType { get => _teeType; set => SetProperty(ref _teeType, value); }
    private string? _teeType;
    public string? ReducerType { get => _reducerType; set => SetProperty(ref _reducerType, value); }
    private string? _reducerType;
    public string? FlangeType { get => _flangeType; set => SetProperty(ref _flangeType, value); }
    private string? _flangeType;
    public string DN { get => _dn; set { if (SetProperty(ref _dn, value)) OnDNChanged(); } }
        private string _dn = string.Empty;
    public string NPS { get => _nps; set { if (SetProperty(ref _nps, value)) OnNPSChanged(); } }
        private string _nps = string.Empty;
    public string Sch { get => _sch; set { if (SetProperty(ref _sch, value)) _ = ComputeFromBackendAsync(); } }
        private string _sch = string.Empty;
        public string Thickness { get => _thickness; set => SetProperty(ref _thickness, value); }
        private string _thickness = string.Empty;
    // Outlet (for Tee/Reducer)
    public string? OutletDN { get => _outletDN; set => SetProperty(ref _outletDN, value); }
    private string? _outletDN;
    public string? OutletNPS { get => _outletNPS; set { if (SetProperty(ref _outletNPS, value)) OnOutletNPSChanged(); } }
    private string? _outletNPS;
    public string? OutletSch { get => _outletSch; set { if (SetProperty(ref _outletSch, value)) _ = ComputeOutletFromBackendAsync(); } }
    private string? _outletSch;
    public string? OutletThickness { get => _outletThickness; set => SetProperty(ref _outletThickness, value); }
    private string? _outletThickness;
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
    public RelayCommand NextStepCommand { get; }
    public RelayCommand PrevStepCommand { get; }
        public RelayCommand AddToCartCommand { get; }
        public RelayCommand SubmitCommand { get; }
    public RelayCommand OpenCartCommand { get; }

        public FittingsRequestViewModel()
        {
            SelectCategoryCommand = new RelayCommand(cat =>
            {
                Category = cat?.ToString() ?? string.Empty;
                Step = 2; // go to type step
            });
            AddToCartCommand = new RelayCommand(_ => AddToCart());
            SubmitCommand = new RelayCommand(async _ => await SubmitAsync());
            NextStepCommand = new RelayCommand(_ => Step = Math.Min(3, Step + 1), CanGoNext);
            PrevStepCommand = new RelayCommand(_ => Step = Math.Max(1, Step - 1));
            OpenCartCommand = new RelayCommand(_ => OpenCartWindow());
            LoadLocalOptions();
            _ = LoadCatalogAsync();
            _ = LoadDictionaryAsync();
        }

        // Wizard step: 1=Category, 2=Type, 3=Details
        public int Step { get => _step; set { if (SetProperty(ref _step, value)) System.Windows.Input.CommandManager.InvalidateRequerySuggested(); } }
        private int _step = 1;

        private bool CanGoNext(object? _)
        {
            if (Step == 1)
            {
                return !string.IsNullOrWhiteSpace(Category);
            }
            if (Step == 2)
            {
                return Category switch
                {
                    "Elbow" => !string.IsNullOrWhiteSpace(ElbowAngle) && !string.IsNullOrWhiteSpace(ElbowRadius),
                    "Tee" => !string.IsNullOrWhiteSpace(TeeType),
                    "Reducer" => !string.IsNullOrWhiteSpace(ReducerType),
                    "Flange" => !string.IsNullOrWhiteSpace(FlangeType),
                    _ => true
                };
            }
            return false;
        }

        private void OpenCartWindow()
        {
            try
            {
                var wnd = new Kiosk.Wpf.Windows.CartWindow
                {
                    Owner = Application.Current?.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive)
                };
                wnd.DataContext = this; // reuse same VM so Cart binds
                wnd.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"開啟購物車視窗失敗: {ex.Message}");
            }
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

        private void LoadLocalOptions()
        {
            // Common DN/NPS pairings (subset)
            DNOptions = new[] { "DN15", "DN20", "DN25", "DN32", "DN40", "DN50", "DN65", "DN80", "DN100", "DN125", "DN150", "DN200" };
            NPSOptions = new[] { "1/2", "3/4", "1", "1-1/4", "1-1/2", "2", "2-1/2", "3", "4", "5", "6", "8" };
            SchOptions = new[] { "10", "20", "30", "40", "80", "160", "STD", "XS", "XXS" };
            MaterialOptions = new[] { "CS", "SS304", "SS316", "PVC", "CPVC", "ABS", "Cu" };
            RatingOptions = new[] { "150", "300", "600", "900", "1500" };
            SiteOptions = new[] { "Site-1", "Site-2", "Site-3" };
        }

        private static readonly (string dn, string nps)[] _dnNpsPairs = new[]
        {
            ("DN15","1/2"), ("DN20","3/4"), ("DN25","1"), ("DN32","1-1/4"), ("DN40","1-1/2"),
            ("DN50","2"), ("DN65","2-1/2"), ("DN80","3"), ("DN100","4"), ("DN125","5"), ("DN150","6"), ("DN200","8"),
        };

        private static readonly System.Collections.Generic.Dictionary<string,string> _dnToNps = _dnNpsPairs.ToDictionary(x => x.dn, x => x.nps, StringComparer.OrdinalIgnoreCase);
        private static readonly System.Collections.Generic.Dictionary<string,string> _npsToDn = _dnNpsPairs.ToDictionary(x => x.nps, x => x.dn, StringComparer.OrdinalIgnoreCase);

        // Thickness mapping (mm) for common NPS & Sch (subset; can be extended)
        private static readonly System.Collections.Generic.Dictionary<string, string> _thicknessMap = new()
        {
            { Key("1/2","40"), "2.77" }, { Key("1/2","80"), "3.73" },
            { Key("3/4","40"), "2.87" }, { Key("3/4","80"), "3.91" },
            { Key("1","40"), "3.38" }, { Key("1","80"), "4.55" },
            { Key("1-1/4","40"), "3.56" }, { Key("1-1/4","80"), "4.85" },
            { Key("1-1/2","40"), "3.68" }, { Key("1-1/2","80"), "5.08" },
            { Key("2","40"), "3.91" }, { Key("2","80"), "5.54" },
            { Key("3","40"), "5.49" }, { Key("3","80"), "7.62" },
            { Key("4","40"), "6.02" }, { Key("4","80"), "8.56" },
        };

        private static string Key(string nps, string sch)
            => $"{nps?.Trim().ToUpperInvariant()}|{sch?.Trim().ToUpperInvariant()}";

        private bool _suppressSync;

        private void OnDNChanged()
        {
            if (_suppressSync) return;
            if (_dnToNps.TryGetValue(DN, out var nps))
            {
                _suppressSync = true;
                NPS = nps;
                _suppressSync = false;
                _ = ComputeFromBackendAsync();
            }
        }

        private void OnNPSChanged()
        {
            if (_suppressSync) return;
            if (_npsToDn.TryGetValue(NPS, out var dn))
            {
                _suppressSync = true;
                DN = dn;
                _suppressSync = false;
                _ = ComputeFromBackendAsync();
            }
        }

        private void UpdateThicknessFromSchedule()
        {
            if (string.IsNullOrWhiteSpace(NPS) || string.IsNullOrWhiteSpace(Sch)) return;
            // Normalize aliases
            var schNorm = Sch.ToUpperInvariant();
            if (schNorm == "STD") schNorm = "40"; else if (schNorm == "XS") schNorm = "80"; // XXS 未對應則略過
            if (_thicknessMap.TryGetValue(Key(NPS, schNorm), out var t))
            {
                Thickness = t;
            }
        }

        private async Task LoadDictionaryAsync()
        {
            try
            {
                var d = await _api.GetFittingDictionaryAsync();
                if (d.stdOptions?.Length > 0) StdOptions = d.stdOptions;
                if (d.endTypeOptions?.Length > 0) EndTypeOptions = d.endTypeOptions;

                if (d.dn_nps_pairs?.Length > 0)
                {
                    var dnList = d.dn_nps_pairs.Select(p => p.dn).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
                    var npsList = d.dn_nps_pairs.Select(p => p.nps).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
                    DNOptions = dnList;
                    NPSOptions = npsList;
                }

                if (d.materials?.Length > 0) MaterialOptions = d.materials;
                if (d.ratings?.Length > 0) RatingOptions = d.ratings;
                if (d.sites?.Length > 0) SiteOptions = d.sites;

                // Category-specific options
                if (d.elbow_angles?.Length > 0) ElbowAngleOptions = d.elbow_angles;
                if (d.elbow_radius?.Length > 0) ElbowRadiusOptions = d.elbow_radius;
                if (d.tee_types?.Length > 0) TeeTypeOptions = d.tee_types;
                if (d.reducer_types?.Length > 0) ReducerTypeOptions = d.reducer_types;
                if (d.flange_types?.Length > 0) FlangeTypeOptions = d.flange_types;

                // Sch options from alias keys + thickness table distinct sch
                var aliasKeys = d.sch_aliases != null ? d.sch_aliases.Keys.AsEnumerable() : Enumerable.Empty<string>();
                var schs = d.thickness_table?.Select(t => t.sch)
                    .Concat(aliasKeys)
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Select(s => s!.ToUpperInvariant())
                    .Distinct()
                    .OrderBy(s => s)
                    .ToArray();
                if (schs != null && schs.Length > 0)
                {
                    SchOptions = schs;
                }
            }
            catch
            {
                // 後端不可用就維持本地預設
            }
        }

        private async Task ComputeFromBackendAsync()
        {
            if (string.IsNullOrWhiteSpace(NPS) || string.IsNullOrWhiteSpace(Sch)) return;
            try
            {
                var res = await _api.ComputeFittingAsync(NPS, Sch);
                if (!string.IsNullOrWhiteSpace(res?.thickness))
                {
                    Thickness = res!.thickness!;
                }
                if (!string.IsNullOrWhiteSpace(res?.dn))
                {
                    _suppressSync = true;
                    DN = res!.dn!;
                    _suppressSync = false;
                }
                // 若後端沒有對應，回退本地查表
                if (string.IsNullOrWhiteSpace(Thickness))
                {
                    UpdateThicknessFromSchedule();
                }
            }
            catch
            {
                // 後端失敗則回退本地查表
                UpdateThicknessFromSchedule();
            }
        }

        private async Task ComputeOutletFromBackendAsync()
        {
            if (string.IsNullOrWhiteSpace(OutletNPS) || string.IsNullOrWhiteSpace(OutletSch)) return;
            try
            {
                var res = await _api.ComputeFittingAsync(OutletNPS!, OutletSch!);
                if (!string.IsNullOrWhiteSpace(res?.thickness))
                {
                    OutletThickness = res!.thickness!;
                }
                if (!string.IsNullOrWhiteSpace(res?.dn))
                {
                    OutletDN = res!.dn!;
                }
                if (string.IsNullOrWhiteSpace(OutletThickness))
                {
                    // fallback by local map
                    var schNorm = OutletSch!.ToUpperInvariant();
                    if (schNorm == "STD") schNorm = "40"; else if (schNorm == "XS") schNorm = "80";
                    if (_thicknessMap.TryGetValue(Key(OutletNPS!, schNorm), out var t))
                    {
                        OutletThickness = t;
                    }
                }
            }
            catch
            {
                var schNorm = OutletSch!.ToUpperInvariant();
                if (schNorm == "STD") schNorm = "40"; else if (schNorm == "XS") schNorm = "80";
                if (_thicknessMap.TryGetValue(Key(OutletNPS!, schNorm), out var t))
                {
                    OutletThickness = t;
                }
            }
        }

        private void OnOutletNPSChanged()
        {
            if (!string.IsNullOrWhiteSpace(OutletNPS) && _npsToDn.TryGetValue(OutletNPS!, out var dn))
            {
                OutletDN = dn;
            }
            _ = ComputeOutletFromBackendAsync();
        }

        private void AddToCart()
        {
            if (!IsFormValid())
            {
                System.Windows.MessageBox.Show("請先修正紅框錯誤再加入購物車。");
                return;
            }
            Cart.Add(new FittingRequestItem
            {
                Category = Category,
                Std = Std,
                EndType = EndType,
                ElbowAngle = ElbowAngle,
                ElbowRadius = ElbowRadius,
                TeeType = TeeType,
                ReducerType = ReducerType,
                FlangeType = FlangeType,
                DN = DN,
                NPS = NPS,
                Sch = Sch,
                Thickness = Thickness,
                OutletDN = OutletDN,
                OutletNPS = OutletNPS,
                OutletSch = OutletSch,
                OutletThickness = OutletThickness,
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
                if (!IsFormValid())
                {
                    System.Windows.MessageBox.Show("請先修正紅框錯誤再送出。");
                    return;
                }
                var resp = await _api.SubmitFittingRequestsAsync(Cart.ToList());
                MessageBox.Show($"送出成功\nBatch: {resp.batch_id}\nCount: {resp.count}\nCSV: {resp.export_csv}");
                Cart.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"送出失敗: {ex.Message}");
            }
        }

        // IDataErrorInfo
        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(Category):
                        return string.IsNullOrWhiteSpace(Category) ? "必填" : string.Empty;
                    case nameof(Std):
                        return string.IsNullOrWhiteSpace(Std) ? "必填" : string.Empty;
                    case nameof(EndType):
                        return string.IsNullOrWhiteSpace(EndType) ? "必填" : string.Empty;
                    case nameof(DN):
                        return string.IsNullOrWhiteSpace(DN) ? "必填" : string.Empty;
                    case nameof(NPS):
                        return string.IsNullOrWhiteSpace(NPS) ? "必填" : string.Empty;
                    case nameof(Sch):
                        return string.IsNullOrWhiteSpace(Sch) ? "必填" : string.Empty;
                    case nameof(Material):
                        return string.IsNullOrWhiteSpace(Material) ? "必填" : string.Empty;
                    case nameof(Rating):
                        return Category == "Flange" && string.IsNullOrWhiteSpace(Rating) ? "必填" : string.Empty;
                    case nameof(Qty):
                        return Qty <= 0 ? "需 > 0" : string.Empty;
                    case nameof(Site):
                        return string.IsNullOrWhiteSpace(Site) ? "必填" : string.Empty;
                    // Category-specific rules
                    case nameof(ElbowAngle):
                        return Category == "Elbow" && string.IsNullOrWhiteSpace(ElbowAngle) ? "必填" : string.Empty;
                    case nameof(ElbowRadius):
                        return Category == "Elbow" && string.IsNullOrWhiteSpace(ElbowRadius) ? "必填" : string.Empty;
                    case nameof(TeeType):
                        return Category == "Tee" && string.IsNullOrWhiteSpace(TeeType) ? "必填" : string.Empty;
                    case nameof(ReducerType):
                        return Category == "Reducer" && string.IsNullOrWhiteSpace(ReducerType) ? "必填" : string.Empty;
                    case nameof(FlangeType):
                        return Category == "Flange" && string.IsNullOrWhiteSpace(FlangeType) ? "必填" : string.Empty;
                    case nameof(OutletNPS):
                        return (Category == "Tee" || Category == "Reducer") && string.IsNullOrWhiteSpace(OutletNPS) ? "必填" : string.Empty;
                    case nameof(OutletSch):
                        return (Category == "Tee" || Category == "Reducer") && string.IsNullOrWhiteSpace(OutletSch) ? "必填" : string.Empty;
                    default:
                        return string.Empty;
                }
            }
        }

        private bool IsFormValid()
        {
            var fields = new System.Collections.Generic.List<string> { nameof(Category), nameof(Std), nameof(EndType), nameof(DN), nameof(NPS), nameof(Sch), nameof(Material), nameof(Rating), nameof(Qty), nameof(Site) };
            if (Category == "Elbow") { fields.Add(nameof(ElbowAngle)); fields.Add(nameof(ElbowRadius)); }
            if (Category == "Tee") { fields.Add(nameof(TeeType)); fields.Add(nameof(OutletNPS)); fields.Add(nameof(OutletSch)); }
            if (Category == "Reducer") { fields.Add(nameof(ReducerType)); fields.Add(nameof(OutletNPS)); fields.Add(nameof(OutletSch)); }
            if (Category == "Flange") { fields.Add(nameof(FlangeType)); }
            return fields.All(f => string.IsNullOrEmpty(this[f]));
        }
    }
}
