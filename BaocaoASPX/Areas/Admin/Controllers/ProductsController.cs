using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;
using BaocaoASPX.Models.ViewModels;

namespace BaocaoASPX.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class ProductsController : Controller
    {
        private const int MaxImageBytes = 5 * 1024 * 1024; // 5 MB
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private static readonly Regex HexColorRegex = new Regex(@"^#[0-9A-Fa-f]{6}$", RegexOptions.Compiled);

        private readonly SageTechDbContext _db = new SageTechDbContext();

        // GET: /Admin/Products
        // Khớp giao diện 1 trang Products/Index.cshtml (form ở trên + bảng biến thể SKU bên dưới)
        public ActionResult Index(string category = "ALL", string keyword = null, int? editVariantId = null)
        {
            var categories = _db.Categories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CategoryId)
                .ToList();

            var brands = _db.Brands
                .AsNoTracking()
                .Where(b => b.IsActive)
                .OrderBy(b => b.BrandId)
                .ToList();

            var productsList = _db.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.ProductName)
                .ToList();

            IQueryable<ProductVariants> query = _db.ProductVariants
                .AsNoTracking()
                .Include(v => v.Products)
                .Include(v => v.Products.Brands)
                .Include(v => v.Products.Categories)
                .Where(v => v.IsActive && v.Products.IsActive);

            if (!string.IsNullOrWhiteSpace(category) && !category.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                string catTrim = category.Trim();
                int catId;
                if (int.TryParse(catTrim, out catId))
                {
                    query = query.Where(v => v.Products.CategoryId == catId);
                }
                else
                {
                    string catKey = catTrim.ToLower();
                    query = query.Where(v =>
                        v.Products.Categories.Slug.ToLower() == catKey ||
                        v.Products.Categories.Name.ToLower() == catKey);
                }
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string key = keyword.Trim().ToLower();
                query = query.Where(v =>
                    v.Products.ProductName.ToLower().Contains(key) ||
                    v.SKU.ToLower().Contains(key) ||
                    v.Products.Brands.BrandName.ToLower().Contains(key) ||
                    v.Products.Categories.Name.ToLower().Contains(key));
            }

            var variants = query
                .OrderByDescending(v => v.ProductId)
                .ThenByDescending(v => v.VariantId)
                .ToList();

            ProductFormViewModel formModel = new ProductFormViewModel();
            if (editVariantId.HasValue && editVariantId.Value > 0)
            {
                var editTarget = _db.ProductVariants
                    .AsNoTracking()
                    .Include(v => v.Products)
                    .FirstOrDefault(v => v.VariantId == editVariantId.Value && v.IsActive && v.Products.IsActive);

                if (editTarget != null)
                {
                    ViewBag.EditVariant = editTarget;
                    formModel = new ProductFormViewModel
                    {
                        ProductId = editTarget.ProductId,
                        VariantId = editTarget.VariantId,
                        CategoryId = editTarget.Products.CategoryId,
                        BrandId = editTarget.Products.BrandId,
                        ProductName = editTarget.Products.ProductName,
                        SKU = editTarget.SKU,
                        ShortStory = editTarget.Products.ShortStory,
                        WarrantyText = editTarget.Products.WarrantyText,
                        VatRate = editTarget.Products.VatRate,
                        Capacity = editTarget.Capacity,
                        ColorName = editTarget.ColorName,
                        ColorHex = editTarget.ColorHex,
                        TintHex = editTarget.TintHex ?? editTarget.Products.TintHex,
                        CostPrice = editTarget.CostPrice,
                        SalePriceInclVat = editTarget.SalePriceInclVat,
                        StockQty = editTarget.StockQty,
                        ImageUrl = editTarget.ImageUrl ?? editTarget.Products.DefaultImageUrl,
                        SpecsJson = editTarget.Products.SpecsJson
                    };
                }
                else
                {
                    TempData["Error"] = "Không tìm thấy biến thể cần chỉnh sửa.";
                }
            }

            ViewBag.Categories = categories;
            ViewBag.Brands = brands;
            ViewBag.ProductsList = productsList;
            ViewBag.SelectedCategory = string.IsNullOrWhiteSpace(category) ? "ALL" : category;
            ViewBag.Keyword = keyword;
            ViewBag.FormModel = formModel;

            return View(variants);
        }

        // POST: /Admin/Products/Create
        // Thêm sản phẩm mới + SKU đầu tiên; nếu truyền ProductId > 0 thì thêm biến thể SKU cho SP có sẵn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductFormViewModel model, HttpPostedFileBase imageFile)
        {
            if (model == null)
            {
                TempData["Error"] = "Dữ liệu sản phẩm không hợp lệ.";
                return RedirectToAction("Index");
            }

            bool addToExistingProduct = model.ProductId.HasValue && model.ProductId.Value > 0;
            if (addToExistingProduct)
            {
                ModelState.Remove("ProductName");
                ModelState.Remove("CategoryId");
                ModelState.Remove("BrandId");
                ModelState.Remove("VatRate");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = GetFirstModelError() ?? "Vui lòng kiểm tra lại các trường bắt buộc.";
                return RedirectToAction("Index");
            }

            string sku = (model.SKU ?? string.Empty).Trim().ToUpperInvariant();
            string skuLower = sku.ToLowerInvariant();
            if (_db.ProductVariants.Any(v => v.SKU.ToLower() == skuLower))
            {
                TempData["Error"] = string.Format("Mã SKU '{0}' đã tồn tại trên hệ thống.", sku);
                return RedirectToAction("Index");
            }

            string colorHex = NormalizeHex(model.ColorHex, "#8B6B4F");
            string tintHex = NormalizeHex(model.TintHex, "#5E4634");
            if (!HexColorRegex.IsMatch(colorHex) || !HexColorRegex.IsMatch(tintHex))
            {
                TempData["Error"] = "Mã màu HEX phải đúng định dạng (ví dụ: #8B6B4F).";
                return RedirectToAction("Index");
            }

            string specsJson = string.IsNullOrWhiteSpace(model.SpecsJson)
                ? BuildSpecsJsonFromForm()
                : model.SpecsJson.Trim();
            if (!addToExistingProduct && specsJson != null && !IsValidJson(specsJson))
            {
                TempData["Error"] = "Thông số kỹ thuật (SpecsJson) không đúng định dạng JSON.";
                return RedirectToAction("Index");
            }

            string uploadedVirtualPath = null;
            string uploadedPhysicalPath = null;
            string finalImageUrl = null;

            if (imageFile != null && imageFile.ContentLength > 0)
            {
                string imgError;
                if (!SaveUploadedImage(imageFile, out uploadedVirtualPath, out uploadedPhysicalPath, out imgError))
                {
                    TempData["Error"] = imgError;
                    return RedirectToAction("Index");
                }
                finalImageUrl = uploadedVirtualPath;
            }
            else if (!string.IsNullOrWhiteSpace(model.ImageUrl))
            {
                string urlError;
                if (!ValidateImageUrl(model.ImageUrl, out finalImageUrl, out urlError))
                {
                    TempData["Error"] = urlError;
                    return RedirectToAction("Index");
                }
            }

            int adminId = GetCurrentAdminId();

            using (var tx = _db.Database.BeginTransaction())
            {
                try
                {
                    Products targetProduct;
                    string auditModule;
                    string auditAction;

                    bool mergedExistingByName = false;
                    if (addToExistingProduct)
                    {
                        targetProduct = _db.Products.FirstOrDefault(p => p.ProductId == model.ProductId.Value && p.IsActive);
                        if (targetProduct == null)
                        {
                            DeletePhysicalFileQuietly(uploadedPhysicalPath);
                            tx.Rollback();
                            TempData["Error"] = "Không tìm thấy sản phẩm gốc để thêm biến thể.";
                            return RedirectToAction("Index");
                        }
                        auditModule = "ProductVariants";
                        auditAction = "CREATE_VARIANT";
                    }
                    else
                    {
                        if (!_db.Categories.Any(c => c.CategoryId == model.CategoryId && c.IsActive))
                        {
                            DeletePhysicalFileQuietly(uploadedPhysicalPath);
                            tx.Rollback();
                            TempData["Error"] = "Danh mục sản phẩm không tồn tại hoặc đang bị ẩn.";
                            return RedirectToAction("Index");
                        }

                        if (!_db.Brands.Any(b => b.BrandId == model.BrandId && b.IsActive))
                        {
                            DeletePhysicalFileQuietly(uploadedPhysicalPath);
                            tx.Rollback();
                            TempData["Error"] = "Thương hiệu không tồn tại hoặc đang bị ẩn.";
                            return RedirectToAction("Index");
                        }

                        string productName = model.ProductName.Trim();
                        string normalizedName = productName.ToLower();

                        // US-A03: Nếu trùng Tên sản phẩm + Hãng đang kinh doanh -> gộp thêm biến thể SKU mới
                        var existingSameProduct = _db.Products
                            .FirstOrDefault(p => p.IsActive
                                && p.BrandId == model.BrandId
                                && p.ProductName.ToLower() == normalizedName);

                        if (existingSameProduct != null)
                        {
                            targetProduct = existingSameProduct;
                            mergedExistingByName = true;
                            auditModule = "ProductVariants";
                            auditAction = "CREATE_VARIANT";
                        }
                        else
                        {
                            string uniqueSlug = BuildUniqueSlug(productName, null);

                            targetProduct = new Products
                            {
                                ProductName = productName,
                                Slug = uniqueSlug,
                                CategoryId = model.CategoryId,
                                BrandId = model.BrandId,
                                ShortStory = string.IsNullOrWhiteSpace(model.ShortStory) ? null : model.ShortStory.Trim(),
                                SpecsJson = specsJson,
                                VatRate = model.VatRate,
                                WarrantyText = string.IsNullOrWhiteSpace(model.WarrantyText) ? null : model.WarrantyText.Trim(),
                                TintHex = tintHex,
                                DefaultImageUrl = finalImageUrl,
                                IsActive = true
                            };

                            _db.Products.Add(targetProduct);
                            _db.SaveChanges();

                            auditModule = "Products";
                            auditAction = "CREATE_PRODUCT";
                        }
                    }

                    var newVariant = new ProductVariants
                    {
                        ProductId = targetProduct.ProductId,
                        SKU = sku,
                        Capacity = string.IsNullOrWhiteSpace(model.Capacity) ? null : model.Capacity.Trim(),
                        ColorName = model.ColorName.Trim(),
                        ColorHex = colorHex,
                        TintHex = tintHex,
                        CostPrice = model.CostPrice,
                        SalePriceInclVat = model.SalePriceInclVat,
                        StockQty = model.StockQty,
                        ImageUrl = finalImageUrl,
                        IsActive = true
                    };

                    _db.ProductVariants.Add(newVariant);
                    _db.SaveChanges();

                    _db.InventoryTransactions.Add(new InventoryTransactions
                    {
                        VariantId = newVariant.VariantId,
                        CreatedByAdminId = adminId,
                        Type = "IMPORT",
                        Quantity = newVariant.StockQty, // Luôn >= 1 để khớp Range trên Model
                        UnitCost = newVariant.CostPrice,
                        ReferenceCode = Truncate("INIT-" + newVariant.SKU, 60),
                        CreatedAt = DateTime.Now
                    });

                    WriteAuditLog(
                        adminId,
                        auditModule,
                        auditAction,
                        (addToExistingProduct || mergedExistingByName) ? newVariant.VariantId : targetProduct.ProductId,
                        string.Format("SP: {0} | SKU: {1} | Vốn: {2:N0} | Bán: {3:N0} | Tồn: {4}",
                            targetProduct.ProductName, newVariant.SKU, newVariant.CostPrice, newVariant.SalePriceInclVat, newVariant.StockQty));

                    _db.SaveChanges();
                    tx.Commit();

                    TempData["Success"] = (addToExistingProduct || mergedExistingByName)
                        ? string.Format("Đã thêm biến thể SKU '{0}' vào sản phẩm có sẵn '{1}'.", newVariant.SKU, targetProduct.ProductName)
                        : string.Format("Đã lưu sản phẩm '{0}' (SKU: {1}).", targetProduct.ProductName, newVariant.SKU);
                    return RedirectToAction("Index");
                }
                catch (DbEntityValidationException ex)
                {
                    tx.Rollback();
                    DeletePhysicalFileQuietly(uploadedPhysicalPath);
                    string firstErr = ex.EntityValidationErrors
                        .SelectMany(e => e.ValidationErrors)
                        .Select(e => e.ErrorMessage)
                        .FirstOrDefault();
                    TempData["Error"] = firstErr ?? "Dữ liệu không hợp lệ theo ràng buộc mô hình.";
                    return RedirectToAction("Index");
                }
                catch (DbUpdateException)
                {
                    tx.Rollback();
                    DeletePhysicalFileQuietly(uploadedPhysicalPath);
                    TempData["Error"] = "Không thể lưu dữ liệu (mã SKU hoặc Slug có thể bị trùng).";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    tx.Rollback();
                    DeletePhysicalFileQuietly(uploadedPhysicalPath);
                    TempData["Error"] = "Đã xảy ra lỗi khi lưu sản phẩm. Vui lòng thử lại.";
                    return RedirectToAction("Index");
                }
            }
        }

        // POST: /Admin/Products/Edit
        // Cập nhật thông tin sản phẩm & biến thể SKU (cho phép chỉnh tồn kho về 0)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductFormViewModel model, HttpPostedFileBase imageFile)
        {
            if (model == null || !model.VariantId.HasValue || model.VariantId.Value <= 0)
            {
                TempData["Error"] = "Không xác định được biến thể cần cập nhật.";
                return RedirectToAction("Index");
            }

            // ProductFormViewModel đặt Range(1, ...) cho StockQty, nên kiểm tra riêng để cho phép tồn = 0 khi sửa
            ModelState.Remove("StockQty");
            int parsedStock;
            if (!int.TryParse(Request.Form["StockQty"], out parsedStock) || parsedStock < 0)
            {
                TempData["Error"] = "Số lượng tồn kho phải là số nguyên không âm (>= 0).";
                return RedirectToAction("Index", new { editVariantId = model.VariantId.Value });
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = GetFirstModelError() ?? "Vui lòng kiểm tra lại thông tin cập nhật.";
                return RedirectToAction("Index", new { editVariantId = model.VariantId.Value });
            }

            var variant = _db.ProductVariants
                .Include(v => v.Products)
                .FirstOrDefault(v => v.VariantId == model.VariantId.Value && v.IsActive && v.Products.IsActive);

            if (variant == null)
            {
                TempData["Error"] = "Biến thể không tồn tại hoặc đã ngừng kinh doanh.";
                return RedirectToAction("Index");
            }

            string sku = (model.SKU ?? string.Empty).Trim().ToUpperInvariant();
            string skuLower = sku.ToLowerInvariant();
            if (_db.ProductVariants.Any(v => v.VariantId != variant.VariantId && v.SKU.ToLower() == skuLower))
            {
                TempData["Error"] = string.Format("Mã SKU '{0}' đã thuộc về biến thể khác.", sku);
                return RedirectToAction("Index", new { editVariantId = variant.VariantId });
            }

            if (!_db.Categories.Any(c => c.CategoryId == model.CategoryId && c.IsActive)
                || !_db.Brands.Any(b => b.BrandId == model.BrandId && b.IsActive))
            {
                TempData["Error"] = "Danh mục hoặc thương hiệu không hợp lệ.";
                return RedirectToAction("Index", new { editVariantId = variant.VariantId });
            }

            string colorHex = NormalizeHex(model.ColorHex, variant.ColorHex ?? "#8B6B4F");
            string tintHex = NormalizeHex(model.TintHex, variant.TintHex ?? variant.Products.TintHex ?? "#5E4634");
            if (!HexColorRegex.IsMatch(colorHex) || !HexColorRegex.IsMatch(tintHex))
            {
                TempData["Error"] = "Mã màu HEX phải đúng định dạng (ví dụ: #8B6B4F).";
                return RedirectToAction("Index", new { editVariantId = variant.VariantId });
            }

            string specsJson = string.IsNullOrWhiteSpace(model.SpecsJson)
                ? BuildSpecsJsonFromForm()
                : model.SpecsJson.Trim();
            if (specsJson != null && !IsValidJson(specsJson))
            {
                TempData["Error"] = "Thông số kỹ thuật (SpecsJson) không đúng định dạng JSON.";
                return RedirectToAction("Index", new { editVariantId = variant.VariantId });
            }

            string uploadedVirtualPath = null;
            string uploadedPhysicalPath = null;
            string newImageUrl = variant.ImageUrl;

            if (imageFile != null && imageFile.ContentLength > 0)
            {
                string imgError;
                if (!SaveUploadedImage(imageFile, out uploadedVirtualPath, out uploadedPhysicalPath, out imgError))
                {
                    TempData["Error"] = imgError;
                    return RedirectToAction("Index", new { editVariantId = variant.VariantId });
                }
                newImageUrl = uploadedVirtualPath;
            }
            else if (!string.IsNullOrWhiteSpace(model.ImageUrl))
            {
                string urlError;
                if (!ValidateImageUrl(model.ImageUrl, out newImageUrl, out urlError))
                {
                    TempData["Error"] = urlError;
                    return RedirectToAction("Index", new { editVariantId = variant.VariantId });
                }
            }

            int adminId = GetCurrentAdminId();
            int oldStock = variant.StockQty;
            int stockDelta = parsedStock - oldStock;

            using (var tx = _db.Database.BeginTransaction())
            {
                try
                {
                    // Giữ nguyên Slug khi cập nhật để không làm gãy link đã chia sẻ
                    var product = variant.Products;
                    product.ProductName = model.ProductName.Trim();
                    product.CategoryId = model.CategoryId;
                    product.BrandId = model.BrandId;
                    product.ShortStory = string.IsNullOrWhiteSpace(model.ShortStory) ? null : model.ShortStory.Trim();
                    product.WarrantyText = string.IsNullOrWhiteSpace(model.WarrantyText) ? null : model.WarrantyText.Trim();
                    product.VatRate = model.VatRate;
                    product.TintHex = tintHex;
                    if (specsJson != null)
                    {
                        product.SpecsJson = specsJson;
                    }
                    if (!string.IsNullOrWhiteSpace(newImageUrl) && string.IsNullOrWhiteSpace(product.DefaultImageUrl))
                    {
                        product.DefaultImageUrl = newImageUrl;
                    }

                    variant.SKU = sku;
                    variant.Capacity = string.IsNullOrWhiteSpace(model.Capacity) ? null : model.Capacity.Trim();
                    variant.ColorName = model.ColorName.Trim();
                    variant.ColorHex = colorHex;
                    variant.TintHex = tintHex;
                    variant.CostPrice = model.CostPrice;
                    variant.SalePriceInclVat = model.SalePriceInclVat;
                    variant.StockQty = parsedStock;
                    variant.ImageUrl = newImageUrl;

                    if (stockDelta != 0)
                    {
                        _db.InventoryTransactions.Add(new InventoryTransactions
                        {
                            VariantId = variant.VariantId,
                            CreatedByAdminId = adminId,
                            Type = stockDelta > 0 ? "IMPORT" : "ADJUST_OUT",
                            Quantity = Math.Abs(stockDelta), // Luôn dương (>= 1) để khớp Range trên Model
                            UnitCost = variant.CostPrice,
                            ReferenceCode = Truncate("ADJ-" + variant.SKU, 60),
                            CreatedAt = DateTime.Now
                        });
                    }

                    WriteAuditLog(
                        adminId,
                        "ProductVariants",
                        "UPDATE_VARIANT",
                        variant.VariantId,
                        string.Format("SP: {0} | SKU: {1} | Bán: {2:N0} | Tồn: {3} -> {4}",
                            product.ProductName, variant.SKU, variant.SalePriceInclVat, oldStock, parsedStock));

                    _db.SaveChanges();
                    tx.Commit();

                    TempData["Success"] = string.Format("Đã cập nhật biến thể SKU '{0}'.", variant.SKU);
                    return RedirectToAction("Index");
                }
                catch (DbEntityValidationException ex)
                {
                    tx.Rollback();
                    DeletePhysicalFileQuietly(uploadedPhysicalPath);
                    string firstErr = ex.EntityValidationErrors
                        .SelectMany(e => e.ValidationErrors)
                        .Select(e => e.ErrorMessage)
                        .FirstOrDefault();
                    TempData["Error"] = firstErr ?? "Dữ liệu cập nhật không hợp lệ.";
                    return RedirectToAction("Index", new { editVariantId = variant.VariantId });
                }
                catch (DbUpdateException)
                {
                    tx.Rollback();
                    DeletePhysicalFileQuietly(uploadedPhysicalPath);
                    TempData["Error"] = "Không thể cập nhật dữ liệu (mã SKU có thể bị trùng).";
                    return RedirectToAction("Index", new { editVariantId = variant.VariantId });
                }
                catch (Exception)
                {
                    tx.Rollback();
                    DeletePhysicalFileQuietly(uploadedPhysicalPath);
                    TempData["Error"] = "Đã xảy ra lỗi khi cập nhật biến thể.";
                    return RedirectToAction("Index", new { editVariantId = variant.VariantId });
                }
            }
        }

        // POST: /Admin/Products/DeleteVariant/5
        // Xóa mềm 1 biến thể SKU (giữ nguyên dữ liệu lịch sử đơn hàng & kho)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteVariant(int id)
        {
            var variant = _db.ProductVariants
                .Include(v => v.Products)
                .FirstOrDefault(v => v.VariantId == id && v.IsActive);

            if (variant == null)
            {
                TempData["Error"] = "Không tìm thấy biến thể SKU cần xóa.";
                return RedirectToAction("Index");
            }

            int adminId = GetCurrentAdminId();

            using (var tx = _db.Database.BeginTransaction())
            {
                try
                {
                    variant.IsActive = false;

                    WriteAuditLog(
                        adminId,
                        "ProductVariants",
                        "SOFT_DELETE_VARIANT",
                        variant.VariantId,
                        string.Format("Ngừng kinh doanh SKU: {0} ({1})", variant.SKU, variant.Products != null ? variant.Products.ProductName : ""));

                    _db.SaveChanges();
                    tx.Commit();

                    TempData["Success"] = string.Format("Đã ngừng kinh doanh biến thể SKU '{0}'.", variant.SKU);
                }
                catch (Exception)
                {
                    tx.Rollback();
                    TempData["Error"] = "Đã xảy ra lỗi khi ngừng kinh doanh biến thể.";
                }
            }

            return RedirectToAction("Index");
        }

        // POST: /Admin/Products/Delete/5
        // Xóa mềm toàn bộ sản phẩm gốc cùng tất cả biến thể SKU trực thuộc
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var product = _db.Products
                .Include(p => p.ProductVariants)
                .FirstOrDefault(p => p.ProductId == id && p.IsActive);

            if (product == null)
            {
                TempData["Error"] = "Không tìm thấy sản phẩm cần xóa.";
                return RedirectToAction("Index");
            }

            int adminId = GetCurrentAdminId();

            using (var tx = _db.Database.BeginTransaction())
            {
                try
                {
                    product.IsActive = false;
                    int deactivatedVariants = 0;
                    foreach (var v in product.ProductVariants.Where(x => x.IsActive))
                    {
                        v.IsActive = false;
                        deactivatedVariants++;
                    }

                    WriteAuditLog(
                        adminId,
                        "Products",
                        "SOFT_DELETE_PRODUCT",
                        product.ProductId,
                        string.Format("Ngừng kinh doanh SP: {0} ({1} biến thể SKU)", product.ProductName, deactivatedVariants));

                    _db.SaveChanges();
                    tx.Commit();

                    TempData["Success"] = string.Format("Đã ngừng kinh doanh sản phẩm '{0}'.", product.ProductName);
                }
                catch (Exception)
                {
                    tx.Rollback();
                    TempData["Error"] = "Đã xảy ra lỗi khi ngừng kinh doanh sản phẩm.";
                }
            }

            return RedirectToAction("Index");
        }

        private void WriteAuditLog(int adminUserId, string module, string action, int entityId, string summary)
        {
            if (adminUserId <= 0)
            {
                return;
            }

            string normalizedModule = Truncate(string.IsNullOrWhiteSpace(module) ? "Products" : module.Trim(), 60);
            string normalizedAction = Truncate(string.IsNullOrWhiteSpace(action) ? "UNKNOWN" : action.Trim(), 100);
            string detailText = entityId > 0
                ? string.Format("[#{0}] {1}", entityId, summary ?? string.Empty)
                : (summary ?? string.Empty);

            _db.AuditLogs.Add(new AuditLogs
            {
                AdminUserId = adminUserId,
                Module = normalizedModule,
                Action = normalizedAction,
                Detail = Truncate(detailText, 1000),
                CreatedAt = DateTime.Now
            });
        }

        private bool SaveUploadedImage(
            HttpPostedFileBase file,
            out string virtualPath,
            out string physicalPath,
            out string errorMessage)
        {
            virtualPath = null;
            physicalPath = null;
            errorMessage = null;

            if (file.ContentLength > MaxImageBytes)
            {
                errorMessage = "Dung lượng ảnh không được vượt quá 5 MB.";
                return false;
            }

            string ext = (Path.GetExtension(file.FileName) ?? string.Empty).ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(ext))
            {
                errorMessage = "Chỉ hỗ trợ định dạng ảnh JPG, JPEG, PNG hoặc WEBP.";
                return false;
            }

            if (!HasValidImageSignature(file, ext))
            {
                errorMessage = "Nội dung tệp tải lên không phải là ảnh JPG/PNG/WEBP hợp lệ.";
                return false;
            }

            string folderPath = Server.MapPath("~/Content/images/products");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string fileName = Guid.NewGuid().ToString("N") + ext;
            physicalPath = Path.Combine(folderPath, fileName);
            file.SaveAs(physicalPath);
            virtualPath = "/Content/images/products/" + fileName;
            return true;
        }

        private static bool HasValidImageSignature(HttpPostedFileBase file, string ext)
        {
            if (file.InputStream == null || !file.InputStream.CanSeek)
            {
                return false;
            }

            long originalPos = file.InputStream.Position;
            try
            {
                byte[] header = new byte[12];
                file.InputStream.Position = 0;
                int bytesRead = file.InputStream.Read(header, 0, header.Length);

                if (ext == ".jpg" || ext == ".jpeg")
                {
                    return bytesRead >= 3
                        && header[0] == 0xFF
                        && header[1] == 0xD8
                        && header[2] == 0xFF;
                }

                if (ext == ".png")
                {
                    return bytesRead >= 8
                        && header[0] == 0x89
                        && header[1] == 0x50
                        && header[2] == 0x4E
                        && header[3] == 0x47
                        && header[4] == 0x0D
                        && header[5] == 0x0A
                        && header[6] == 0x1A
                        && header[7] == 0x0A;
                }

                if (ext == ".webp")
                {
                    return bytesRead >= 12
                        && header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F'
                        && header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P';
                }

                return false;
            }
            finally
            {
                file.InputStream.Position = originalPos;
            }
        }

        private static bool ValidateImageUrl(string rawUrl, out string normalizedUrl, out string errorMessage)
        {
            normalizedUrl = null;
            errorMessage = null;

            string trimmed = (rawUrl ?? string.Empty).Trim();
            if (trimmed.Length == 0)
            {
                return true;
            }

            if (trimmed.Length > 500)
            {
                errorMessage = "Đường dẫn ảnh không được vượt quá 500 ký tự.";
                return false;
            }

            if (trimmed.StartsWith("/") && !trimmed.StartsWith("//"))
            {
                normalizedUrl = trimmed;
                return true;
            }

            Uri parsedUri;
            if (Uri.TryCreate(trimmed, UriKind.Absolute, out parsedUri)
                && (parsedUri.Scheme == Uri.UriSchemeHttp || parsedUri.Scheme == Uri.UriSchemeHttps))
            {
                normalizedUrl = trimmed;
                return true;
            }

            errorMessage = "URL ảnh phải bắt đầu bằng http://, https:// hoặc đường dẫn nội bộ /Content/...";
            return false;
        }

        private string BuildUniqueSlug(string productName, int? excludeProductId)
        {
            string baseSlug = GenerateSlug(productName);
            string candidate = baseSlug;
            int suffix = 2;

            while (_db.Products.Any(p => p.Slug == candidate && (!excludeProductId.HasValue || p.ProductId != excludeProductId.Value)))
            {
                string tail = "-" + suffix;
                int maxBaseLen = 220 - tail.Length;
                candidate = (baseSlug.Length > maxBaseLen ? baseSlug.Substring(0, maxBaseLen) : baseSlug) + tail;
                suffix++;
            }

            return candidate;
        }

        private static string GenerateSlug(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "san-pham";
            }

            string replaced = text.Trim().Replace('đ', 'd').Replace('Đ', 'd');
            string normalized = replaced.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (char ch in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(ch);
                }
            }

            string ascii = sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
            string slug = Regex.Replace(ascii, @"[^a-z0-9]+", "-").Trim('-');
            if (string.IsNullOrEmpty(slug))
            {
                slug = "san-pham";
            }

            return Truncate(slug, 200);
        }

        private static string NormalizeHex(string rawHex, string fallback)
        {
            string s = (rawHex ?? string.Empty).Trim();
            return string.IsNullOrEmpty(s) ? fallback : s.ToUpperInvariant();
        }

        private string BuildSpecsJsonFromForm()
        {
            if (Request == null || Request.Form == null)
            {
                return null;
            }

            var specs = new Dictionary<string, string>();
            var map = new[]
            {
                new { Key = "Màn hình", Field = "SpecScreen" },
                new { Key = "Chip", Field = "SpecChip" },
                new { Key = "RAM", Field = "SpecRam" },
                new { Key = "Camera", Field = "SpecCamera" },
                new { Key = "Pin & Sạc", Field = "SpecBattery" },
                new { Key = "Hệ điều hành", Field = "SpecOs" },
                new { Key = "Kết nối", Field = "SpecConnectivity" }
            };

            foreach (var item in map)
            {
                string val = (Request.Form[item.Field] ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(val))
                {
                    specs[item.Key] = val;
                }
            }

            if (specs.Count == 0)
            {
                return null;
            }

            return new JavaScriptSerializer().Serialize(specs);
        }

        private static bool IsValidJson(string json)
        {
            try
            {
                var serializer = new JavaScriptSerializer();
                serializer.DeserializeObject(json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private int GetCurrentAdminId()
        {
            if (Session != null && Session["UserId"] != null)
            {
                int id;
                if (int.TryParse(Session["UserId"].ToString(), out id) && id > 0)
                {
                    return id;
                }
            }

            string email = (User != null && User.Identity != null ? User.Identity.Name : string.Empty).Trim().ToLower();
            if (!string.IsNullOrEmpty(email))
            {
                var user = _db.Users.AsNoTracking().FirstOrDefault(u => u.Email.ToLower() == email && !u.IsDeleted && u.IsActive);
                if (user != null)
                {
                    return user.UserId;
                }
            }

            return 0;
        }

        private string GetFirstModelError()
        {
            return ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m));
        }

        private static void DeletePhysicalFileQuietly(string physicalPath)
        {
            if (string.IsNullOrEmpty(physicalPath))
            {
                return;
            }
            try
            {
                if (System.IO.File.Exists(physicalPath))
                {
                    System.IO.File.Delete(physicalPath);
                }
            }
            catch (Exception)
            {
                // Bỏ qua lỗi dọn file tạm
            }
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}