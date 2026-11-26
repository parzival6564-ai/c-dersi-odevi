// [DOSYA: PartsForm.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Yedek parça envanteri - parça ekleme/güncelleme/silme, stok ekleme, düşük stok vurgusu (teknisyen için salt okunur)]

using TeknikServisOtomasyonu.Business;
using TeknikServisOtomasyonu.Entities;
using TeknikServisOtomasyonu.Utilities;

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > PartsForm]
    // [AMAÇ: Parça ve stok yönetimi arayüzü; değiştirme yetkisi yalnız Admin'dedir (InventoryManager → Session.RequireAdmin)]
    public partial class PartsForm : Form
    {
        // [BÖLÜM: Forms > PartsForm > Alanlar]
        // [AMAÇ: İş katmanı servisi, bellekteki parça listesi, seçili parça ve düşük stok satır rengi]
        private static readonly Color LowStockRowColor = Color.FromArgb(255, 243, 214);
        private readonly InventoryManager _inventoryManager = new InventoryManager();
        private List<Part> _allParts = new List<Part>();
        private Part? _selectedPart;
        private bool _isReadOnly;

        // [BÖLÜM: Forms > PartsForm > Kurucu]
        // [AMAÇ: Designer kontrollerini yükler, temayı uygular, grid'i elle tanımlı sütunlara bağlar]
        public PartsForm()
        {
            InitializeComponent();
            ApplyTheme();
            dgvParts.AutoGenerateColumns = false;
        }

        // [BÖLÜM: Forms > PartsForm > ApplyTheme]
        // [AMAÇ: Grupları, butonları, metin kutularını ve grid'i UiTheme ile stillendirir]
        private void ApplyTheme()
        {
            UiTheme.ApplyForm(this);
            UiTheme.StyleGroupBox(grpPart);
            UiTheme.StyleGroupBox(grpRestock);
            foreach (TextBox textBox in new[] { txtName, txtCode, txtSearch })
                UiTheme.StyleTextBox(textBox);
            UiTheme.StyleSuccessButton(btnAdd);
            UiTheme.StylePrimaryButton(btnUpdate);
            UiTheme.StyleDangerButton(btnDelete);
            UiTheme.StyleSecondaryButton(btnClear);
            UiTheme.StyleWarningButton(btnRestock);
            UiTheme.StyleDataGridView(dgvParts);
            UiTheme.StyleMutedLabel(lblCount);
            UiTheme.StyleMutedLabel(lblSearch);
            UiTheme.StyleMutedLabel(lblReadOnlyInfo);

            tipPart.SetToolTip(chkLowStockOnly, "Show only parts at or below their minimum stock level");
            tipPart.SetToolTip(btnRestock, "Increase the stock of the selected part");
        }

        // [BÖLÜM: Forms > PartsForm > PartsForm_Load]
        // [AMAÇ: Rol kısıtlarını uygular ve parça listesini yükler]
        private void PartsForm_Load(object? sender, EventArgs e)
        {
            try
            {
                ApplyRolePermissions();
                LoadParts();
                ClearFields();
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("loading parts", ex);
            }
        }

        // [BÖLÜM: Forms > PartsForm > ApplyRolePermissions]
        // [AMAÇ: Teknisyen rolünde ekranı salt okunur yapar]
        // [İÇERİK: Ekle/Güncelle/Sil/Temizle ve stok ekleme gizlenir, alanlar kilitlenir, bilgi etiketi gösterilir]
        private void ApplyRolePermissions()
        {
            _isReadOnly = !Session.IsAdmin;
            if (!_isReadOnly)
                return;

            foreach (Control control in new Control[] { btnAdd, btnUpdate, btnDelete, btnClear, grpRestock })
                control.Visible = false;
            txtName.ReadOnly = true;
            txtCode.ReadOnly = true;
            FormHelper.SetControlsEnabled(false, nudStock, nudMinStock, nudPrice);
            grpPart.Height = btnAdd.Top;
            grpPart.Text = "Part Details (read-only)";
            lblReadOnlyInfo.Location = new Point(grpPart.Left, grpPart.Bottom + 8);
            lblReadOnlyInfo.Visible = true;
            lblLowStockWarning.Top = lblReadOnlyInfo.Bottom + 8;
        }

        // [BÖLÜM: Forms > PartsForm > LoadParts]
        // [AMAÇ: Parçaları veritabanından yükler, filtreyi ve düşük stok uyarısını günceller]
        private void LoadParts(int? selectId = null)
        {
            _allParts = _inventoryManager.GetAll();
            ApplyFilter(selectId);
            UpdateLowStockWarning();
        }

        // [BÖLÜM: Forms > PartsForm > ApplyFilter]
        // [AMAÇ: Arama metni ve "Low stock only" seçeneğine göre listeyi bellekte filtreler]
        private void ApplyFilter(int? selectId = null)
        {
            string term = txtSearch.Text.Trim();
            IEnumerable<Part> query = _allParts;
            if (chkLowStockOnly.Checked)
                query = query.Where(p => p.IsLowStock);
            if (term.Length > 0)
                query = query.Where(p => p.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase)
                                         || p.PartCode.Contains(term, StringComparison.CurrentCultureIgnoreCase));

            List<Part> filtered = query.ToList();
            dgvParts.DataSource = null;
            dgvParts.DataSource = filtered;
            lblCount.Text = $"{filtered.Count} part(s)  ·  {_allParts.Count(p => p.IsLowStock)} low stock";

            if (!selectId.HasValue)
                return;
            foreach (DataGridViewRow row in dgvParts.Rows)
            {
                if (row.DataBoundItem is Part part && part.Id == selectId.Value)
                {
                    dgvParts.CurrentCell = row.Cells[0];
                    row.Selected = true;
                    break;
                }
            }
        }

        // [BÖLÜM: Forms > PartsForm > UpdateLowStockWarning]
        // [AMAÇ: InventoryManager.GetLowStockWarning metnini uyarı kutusunda gösterir; sorun yoksa yeşil bilgi verir]
        private void UpdateLowStockWarning()
        {
            string? warning = _inventoryManager.GetLowStockWarning();
            if (string.IsNullOrWhiteSpace(warning))
            {
                lblLowStockWarning.Text = "✔  All parts are above their minimum stock level.";
                lblLowStockWarning.BackColor = Color.FromArgb(229, 246, 237);
                lblLowStockWarning.ForeColor = Color.FromArgb(20, 110, 70);
            }
            else
            {
                lblLowStockWarning.Text = "⚠  " + warning;
                lblLowStockWarning.BackColor = Color.FromArgb(255, 247, 230);
                lblLowStockWarning.ForeColor = Color.FromArgb(146, 90, 0);
            }
        }

        // [BÖLÜM: Forms > PartsForm > Filter_Changed]
        // [AMAÇ: Arama kutusu veya düşük stok filtresi değişince listeyi yeniler]
        private void Filter_Changed(object? sender, EventArgs e)
        {
            try
            {
                ApplyFilter(_selectedPart?.Id);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("filtering parts", ex);
            }
        }

        // [BÖLÜM: Forms > PartsForm > dgvParts_CellFormatting]
        // [AMAÇ: Düşük stoklu satırları amber zeminle vurgular, fiyatı ₺ biçiminde, durumu "LOW / OUT / OK" olarak gösterir]
        private void dgvParts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle == null || dgvParts.Rows[e.RowIndex].DataBoundItem is not Part part)
                return;

            DataGridViewColumn column = dgvParts.Columns[e.ColumnIndex];
            if (part.IsLowStock)
                e.CellStyle.BackColor = LowStockRowColor;

            if (column == colPrice && e.Value is decimal price)
            {
                e.Value = Formatters.FormatCurrency(price);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                e.FormattingApplied = true;
            }
            else if (column == colState)
            {
                bool outOfStock = part.StockQuantity == 0;
                e.Value = outOfStock ? "OUT" : part.IsLowStock ? "LOW" : "OK";
                e.CellStyle.Font = UiTheme.FontBold;
                e.CellStyle.ForeColor = outOfStock ? UiTheme.Danger : part.IsLowStock ? UiTheme.WarningHover : UiTheme.Success;
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                e.FormattingApplied = true;
            }
            else if (column == colStock && part.IsLowStock)
            {
                e.CellStyle.Font = UiTheme.FontBold;
                e.CellStyle.ForeColor = part.StockQuantity == 0 ? UiTheme.Danger : UiTheme.WarningHover;
            }
        }

        // [BÖLÜM: Forms > PartsForm > dgvParts_SelectionChanged]
        // [AMAÇ: Seçilen parçanın bilgilerini alanlara doldurur ve stok uyarısını ipucu olarak gösterir]
        private void dgvParts_SelectionChanged(object? sender, EventArgs e)
        {
            try
            {
                if (dgvParts.SelectedRows.Count == 0 || dgvParts.SelectedRows[0].DataBoundItem is not Part part)
                    return;

                _selectedPart = part;
                errPart.Clear();
                txtName.Text = part.Name;
                txtCode.Text = part.PartCode;
                nudStock.Value = Math.Min(nudStock.Maximum, part.StockQuantity);
                nudMinStock.Value = Math.Min(nudMinStock.Maximum, part.MinStock);
                nudPrice.Value = Math.Min(nudPrice.Maximum, part.UnitPrice);
                tipPart.SetToolTip(nudStock, InventoryManager.GetStockWarning(part) ?? "Stock level is fine");
                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("loading the part", ex);
            }
        }

        // [BÖLÜM: Forms > PartsForm > ValidateInputs]
        // [AMAÇ: Kaydetmeden önce ad/kod zorunluluğunu ve fiyatın sıfırdan büyük olmasını kontrol eder (ErrorProvider)]
        private bool ValidateInputs()
        {
            errPart.Clear();
            var checks = new (Control control, string? error)[]
            {
                (txtName, ValidationHelper.Required(txtName.Text, "Part name")
                          ?? ValidationHelper.MaxLength(txtName.Text, ValidationHelper.MaxNameLength, "Part name")),
                (txtCode, ValidationHelper.Required(txtCode.Text, "Part code")
                          ?? ValidationHelper.MaxLength(txtCode.Text, ValidationHelper.MaxShortTextLength, "Part code")),
                (nudPrice, ValidationHelper.Positive(nudPrice.Value, "Unit price"))
            };

            Control? firstInvalid = null;
            foreach (var (control, error) in checks)
            {
                if (error == null) continue;
                errPart.SetError(control, error);
                firstInvalid ??= control;
            }

            firstInvalid?.Focus();
            return firstInvalid == null;
        }

        // [BÖLÜM: Forms > PartsForm > BuildPartFromFields]
        // [AMAÇ: Alanlardan Part nesnesi oluşturur (doğrulamadan sonra çağrılır)]
        private Part BuildPartFromFields()
        {
            return new Part
            {
                Name = txtName.Text.Trim(),
                PartCode = txtCode.Text.Trim(),
                StockQuantity = (int)nudStock.Value,
                MinStock = (int)nudMinStock.Value,
                UnitPrice = nudPrice.Value
            };
        }

        // [BÖLÜM: Forms > PartsForm > btnAdd_Click]
        // [AMAÇ: Yeni parçayı kaydeder ve listede seçer]
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            btnAdd.Enabled = false;
            try
            {
                int newId = _inventoryManager.Add(BuildPartFromFields());
                LoadParts(newId);
                DialogHelper.ShowInfo("Part added successfully.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("adding the part", ex);
            }
            finally
            {
                UpdateButtonStates();
            }
        }

        // [BÖLÜM: Forms > PartsForm > btnUpdate_Click]
        // [AMAÇ: Seçili parçanın bilgilerini günceller]
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedPart == null)
            {
                DialogHelper.ShowWarning("Please select a part to update.");
                return;
            }
            if (!ValidateInputs())
                return;

            btnUpdate.Enabled = false;
            try
            {
                Part part = BuildPartFromFields();
                part.Id = _selectedPart.Id;
                part.CreatedAt = _selectedPart.CreatedAt;
                _inventoryManager.Update(part);
                LoadParts(part.Id);
                DialogHelper.ShowInfo("Part updated successfully.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("updating the part", ex);
            }
            finally
            {
                UpdateButtonStates();
            }
        }

        // [BÖLÜM: Forms > PartsForm > btnDelete_Click]
        // [AMAÇ: Onay alarak seçili parçayı siler (fişlerde kullanılmış parçayı iş katmanı reddeder)]
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedPart == null)
            {
                DialogHelper.ShowWarning("Please select a part to delete.");
                return;
            }
            if (!DialogHelper.Confirm($"Delete part '{_selectedPart.PartCode} - {_selectedPart.Name}'?"))
                return;

            try
            {
                _inventoryManager.Delete(_selectedPart.Id);
                ClearFields();
                LoadParts();
                DialogHelper.ShowInfo("Part deleted.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("deleting the part", ex);
            }
        }

        // [BÖLÜM: Forms > PartsForm > btnRestock_Click]
        // [AMAÇ: Seçili parçanın stoğunu girilen adet kadar artırır (InventoryManager.RestockPart)]
        private void btnRestock_Click(object? sender, EventArgs e)
        {
            if (_selectedPart == null)
            {
                DialogHelper.ShowWarning("Please select a part to restock.");
                return;
            }

            btnRestock.Enabled = false;
            try
            {
                Part updated = _inventoryManager.RestockPart(_selectedPart.Id, (int)nudRestock.Value);
                LoadParts(updated.Id);
                DialogHelper.ShowInfo($"Stock of '{updated.Name}' is now {updated.StockQuantity}.");
            }
            catch (BusinessException ex)
            {
                DialogHelper.ShowError(ex.Message);
            }
            catch (Exception ex)
            {
                FormHelper.ShowUnexpectedError("restocking the part", ex);
            }
            finally
            {
                UpdateButtonStates();
            }
        }

        // [BÖLÜM: Forms > PartsForm > btnClear_Click]
        // [AMAÇ: Alanları temizleyerek yeni parça girişine hazırlar]
        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        // [BÖLÜM: Forms > PartsForm > ClearFields]
        // [AMAÇ: Alanları varsayılan değerlere döndürür ve seçimi kaldırır]
        private void ClearFields()
        {
            _selectedPart = null;
            errPart.Clear();
            txtName.Clear();
            txtCode.Clear();
            nudStock.Value = 0;
            nudMinStock.Value = 5;
            nudPrice.Value = 0;
            dgvParts.ClearSelection();
            UpdateButtonStates();
        }

        // [BÖLÜM: Forms > PartsForm > UpdateButtonStates]
        // [AMAÇ: Seçim yokken Güncelle/Sil/Stok Ekle butonlarını pasif yapar]
        private void UpdateButtonStates()
        {
            bool hasSelection = _selectedPart != null;
            btnAdd.Enabled = !_isReadOnly;
            btnUpdate.Enabled = hasSelection && !_isReadOnly;
            btnDelete.Enabled = hasSelection && !_isReadOnly;
            btnRestock.Enabled = hasSelection && !_isReadOnly;
        }
    }
}
