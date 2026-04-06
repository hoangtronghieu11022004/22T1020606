using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020606.BusinessLayers;
using SV22T1020606.Models.Catalog;
using SV22T1020606.Models.Common;
using System;
using System.IO;

namespace SV22T1020606.Admin.Controllers
{
    [Authorize(Roles = "admin,datamanager")]
    public class ProductController : Controller
    {
        public const int PAGESIZE = 20;
        public const string SEARCH_PRODUCT = "SearchProduct";

        #region Quản lý Mặt hàng (Product)

        /// <summary>
        /// Giao diện chính, lấy điều kiện tìm kiếm từ Session
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(SEARCH_PRODUCT)
                        ?? new ProductSearchInput { Page = 1, PageSize = PAGESIZE };
            return View(input);
        }

        /// <summary>
        /// Tìm kiếm mặt hàng (xử lý ép kiểu giá tiền từ chuỗi nhập vào)
        /// </summary>
        public async Task<IActionResult> Search(ProductSearchInput input, string MinPrice = "", string MaxPrice = "")
        {

            decimal.TryParse(MinPrice.Replace(",", ""), out decimal min);
            decimal.TryParse(MaxPrice.Replace(",", ""), out decimal max);

            input.MinPrice = min;
            input.MaxPrice = max;

            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);
            return PartialView(result);
        }

        /// <summary>
        /// Giao diện thêm mới mặt hàng
        /// </summary>
        [HttpGet]
        public IActionResult Create()
        {
            var data = new Product { ProductID = 0, IsSelling = true, Photo = "nophoto.png" };
            ViewBag.Title = "Bổ sung Mặt hàng";
            return View("Edit", data);
        }

        /// <summary>
        /// Giao diện cập nhật mặt hàng
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var data = await CatalogDataService.GetProductAsync(id);
            if (data == null) return RedirectToAction("Index");

            ViewBag.Title = "Cập nhật Mặt hàng";
            return View(data);
        }

        /// <summary>
        /// Lưu thông tin mặt hàng (bọc try-catch và kiểm tra dữ liệu chặt chẽ)
        /// Lưu ý: Mình đổi tên thành Save (thay vì SaveData) để đồng nhất với Category. 
        /// Nhớ sửa action trong form Edit.cshtml thành <form action="~/Admin/Product/Save"> nhé.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Save(Product data, string Price, IFormFile? uploadPhoto)
        {
            try
            {
                ViewBag.Title = data.ProductID == 0 ? "Bổ sung Mặt hàng" : "Cập nhật Mặt hàng";
                if (string.IsNullOrWhiteSpace(Price))
                {
                    data.Price = 0;
                }
                else
                {
                    data.Price = decimal.TryParse(Price.Replace(",", ""), out decimal p) ? p : 0;
                }
                if (string.IsNullOrWhiteSpace(data.ProductName)) ModelState.AddModelError(nameof(data.ProductName), "Tên không được để trống");
                if (data.CategoryID <= 0) ModelState.AddModelError(nameof(data.CategoryID), "Vui lòng chọn loại hàng");
                if (data.SupplierID <= 0) ModelState.AddModelError(nameof(data.SupplierID), "Vui lòng chọn nhà cung cấp");
                if (data.Price <= 0) ModelState.AddModelError(nameof(data.Price), "Giá phải lớn hơn 0");

                if (!ModelState.IsValid) return View("Edit", data);
                if (uploadPhoto != null)
                {
                    string fileName = $"{DateTime.Now.Ticks}_{uploadPhoto.FileName}";
                    string path = Path.Combine(ApplicationContext.HostEnvironment.WebRootPath, @"images\products", fileName);
                    using (var stream = new FileStream(path, FileMode.Create)) await uploadPhoto.CopyToAsync(stream);
                    data.Photo = fileName;
                }

                if (string.IsNullOrEmpty(data.Photo)) data.Photo = "nophoto.png";

                if (data.ProductID == 0)
                {
                    int id = await CatalogDataService.AddProductAsync(data);
                    ApplicationContext.SetSessionData(SEARCH_PRODUCT, new ProductSearchInput { Page = 1, PageSize = PAGESIZE, SearchValue = data.ProductName });
                }
                else
                {
                    await CatalogDataService.UpdateProductAsync(data);
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Có lỗi xảy ra: " + ex.Message);
                return View("Edit", data);
            }
        }

        /// <summary>
        /// Xóa mặt hàng
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            if (Request.Method == "POST")
            {
                bool isUsed = await CatalogDataService.IsUsedProductAsync(id);
                if (isUsed)
                {
                    TempData["Error"] = "Không thể xóa mặt hàng này vì đã có dữ liệu liên quan.";
                    return RedirectToAction("Index");
                }

                await CatalogDataService.DeleteProductAsync(id);
                return RedirectToAction("Index");
            }

            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null) return RedirectToAction("Index");

            ViewBag.AllowDelete = !(await CatalogDataService.IsUsedProductAsync(id));
            return View(model);
        }

        #endregion

        #region Ảnh Mặt hàng (Photos)

        /// <summary>
        /// Bộ định tuyến xử lý Modal Ảnh (Gộp Add, Edit, Delete, List)
        /// Chuyển hướng "delete" sẽ load lại trang Edit của sản phẩm tương ứng.
        /// </summary>
        public async Task<IActionResult> Photo(int id, string method, long photoId = 0)
        {
            var existingPhotos = await CatalogDataService.ListPhotosAsync(id);
            int currentPhotoCount = existingPhotos?.Count() ?? 0;

            switch (method)
            {
                case "add":
                    ViewBag.TotalPhotos = currentPhotoCount + 1;
                    return PartialView("EditPhoto", new ProductPhoto { ProductID = id, DisplayOrder = currentPhotoCount + 1 });

                case "edit":
                    ViewBag.TotalPhotos = currentPhotoCount == 0 ? 1 : currentPhotoCount;
                    return PartialView("EditPhoto", await CatalogDataService.GetPhotoAsync(photoId));

                case "delete":
                    await CatalogDataService.DeletePhotoAsync(photoId);
                    return RedirectToAction("Edit", new { id = id }); 

                case "list":
                    ViewData["ProductID"] = id;
                    return PartialView("ListPhotos", existingPhotos);

                default: return BadRequest();
            }
        }

        /// <summary>
        /// Lưu thông tin ảnh mặt hàng (Có áp dụng đổi chỗ DisplayOrder thông minh của bạn)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SavePhoto(ProductPhoto data, IFormFile? uploadPhoto)
        {
            try
            {
                var existingPhotos = await CatalogDataService.ListPhotosAsync(data.ProductID);

                if (data.PhotoID == 0 && uploadPhoto == null)
                {
                    ModelState.AddModelError("uploadPhoto", "Vui lòng chọn file ảnh tải lên!");
                    ViewBag.TotalPhotos = existingPhotos.Count + 1;
                    return View("EditPhoto", data);
                }

                data.Description = data.Description ?? "";

                if (uploadPhoto != null)
                {
                    string fileName = $"{DateTime.Now.Ticks}_{uploadPhoto.FileName}";
                    string folder = Path.Combine(ApplicationContext.HostEnvironment.WebRootPath, "images", "products");
                    using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
                    {
                        await uploadPhoto.CopyToAsync(stream);
                    }
                    data.Photo = fileName;
                }

                if (data.PhotoID == 0) 
                {
                    var conflict = existingPhotos.FirstOrDefault(p => p.DisplayOrder == data.DisplayOrder);
                    if (conflict != null)
                    {
                        conflict.DisplayOrder = (existingPhotos.Any() ? existingPhotos.Max(p => p.DisplayOrder) : 0) + 1;
                        await CatalogDataService.UpdatePhotoAsync(conflict);
                    }
                    await CatalogDataService.AddPhotoAsync(data);
                }
                else 
                {
                    var oldData = await CatalogDataService.GetPhotoAsync(data.PhotoID);
                    if (oldData != null && oldData.DisplayOrder != data.DisplayOrder)
                    {
                        var conflict = existingPhotos.FirstOrDefault(p => p.DisplayOrder == data.DisplayOrder && p.PhotoID != data.PhotoID);
                        if (conflict != null)
                        {
                            conflict.DisplayOrder = oldData.DisplayOrder;
                            await CatalogDataService.UpdatePhotoAsync(conflict);
                        }
                    }
                    await CatalogDataService.UpdatePhotoAsync(data);
                }

                // Redirect về giao diện Edit của Mặt hàng
                return RedirectToAction("Edit", new { id = data.ProductID });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("EditPhoto", data);
            }
        }

        #endregion

        #region Thuộc tính Mặt hàng (Attributes)

        /// <summary>
        /// Bộ định tuyến xử lý Modal Thuộc tính (Gộp Add, Edit, Delete, List)
        /// Chuyển hướng "delete" sẽ load lại trang Edit của sản phẩm.
        /// </summary>
        public async Task<IActionResult> Attribute(int id, string method, long attributeId = 0)
        {
            var existingAttributes = await CatalogDataService.ListAttributesAsync(id);
            int currentAttributeCount = existingAttributes?.Count() ?? 0;

            switch (method)
            {
                case "add":
                    ViewBag.TotalAttributes = currentAttributeCount + 1;
                    return PartialView("EditAttribute", new ProductAttribute { ProductID = id, DisplayOrder = currentAttributeCount + 1 });

                case "edit":
                    ViewBag.TotalAttributes = currentAttributeCount == 0 ? 1 : currentAttributeCount;
                    return PartialView("EditAttribute", await CatalogDataService.GetAttributeAsync(attributeId));

                case "delete":
                    await CatalogDataService.DeleteAttributeAsync(attributeId);
                    return RedirectToAction("Edit", new { id = id });

                case "list":
                    ViewData["ProductID"] = id;
                    return PartialView("ListAttributes", existingAttributes);

                default: return BadRequest();
            }
        }

        /// <summary>
        /// Lưu thông tin thuộc tính (Có áp dụng đổi chỗ DisplayOrder)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SaveAttribute(ProductAttribute data)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(data.AttributeName)) ModelState.AddModelError(nameof(data.AttributeName), "Nhập tên thuộc tính");
                if (string.IsNullOrWhiteSpace(data.AttributeValue)) ModelState.AddModelError(nameof(data.AttributeValue), "Nhập giá trị thuộc tính");

                if (!ModelState.IsValid)
                {
                    ViewBag.TotalAttributes = (await CatalogDataService.ListAttributesAsync(data.ProductID)).Count;
                    return View("EditAttribute", data);
                }

                var existingAttributes = await CatalogDataService.ListAttributesAsync(data.ProductID);

                if (data.AttributeID == 0) 
                {
                    var conflict = existingAttributes.FirstOrDefault(a => a.DisplayOrder == data.DisplayOrder);
                    if (conflict != null)
                    {
                        conflict.DisplayOrder = (existingAttributes.Any() ? existingAttributes.Max(a => a.DisplayOrder) : 0) + 1;
                        await CatalogDataService.UpdateAttributeAsync(conflict);
                    }
                    await CatalogDataService.AddAttributeAsync(data);
                }
                else 
                {
                    var oldData = await CatalogDataService.GetAttributeAsync(data.AttributeID);
                    if (oldData != null && oldData.DisplayOrder != data.DisplayOrder)
                    {
                        var conflict = existingAttributes.FirstOrDefault(a => a.DisplayOrder == data.DisplayOrder && a.AttributeID != data.AttributeID);
                        if (conflict != null)
                        {
                            conflict.DisplayOrder = oldData.DisplayOrder;
                            await CatalogDataService.UpdateAttributeAsync(conflict);
                        }
                    }
                    await CatalogDataService.UpdateAttributeAsync(data);
                }

                return RedirectToAction("Edit", new { id = data.ProductID });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("EditAttribute", data);
            }
        }

        #endregion
    }
}