using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020606.BusinessLayers;
using SV22T1020606.Models.Catalog;
using SV22T1020606.Models.Common;

namespace SV22T1020606.Admin.Controllers
{
    [Authorize(Roles = "admin,datamanager")]
    public class ProductController : Controller
    {
        public const int PAGESIZE = 20;
        public const string SEARCH_PRODUCT = "SearchProduct";

        public async Task<IActionResult> Index()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(SEARCH_PRODUCT)
                        ?? new ProductSearchInput { Page = 1, PageSize = PAGESIZE };
            return View(input);
        }

        public async Task<IActionResult> Search(ProductSearchInput input)
        {
            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);
            return PartialView(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var data = new Product { ProductID = 0, IsSelling = true, Photo = "nophoto.png" };
            return View("Edit", data);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var data = await CatalogDataService.GetProductAsync(id);
            if (data == null) return RedirectToAction("Index");
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Product data, string Price, IFormFile? uploadPhoto)
        {
            data.Price = decimal.TryParse(Price.Replace(",", ""), out decimal p) ? p : 0;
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

        /// <summary>
        /// Xóa mặt hàng (bao gồm thuộc tính và ảnh liên quan)
        /// </summary>
        /// <param name="id">Mã mặt hàng</param>
        public async Task<IActionResult> Delete(int id)
        {
            if (Request.Method == "POST")
            {
                bool isUsed = await CatalogDataService.IsUsedProductAsync(id);
                if (isUsed)
                {
                    TempData["Error"] = "Không thể xóa mặt hàng này vì đã có dữ liệu liên quan (trong đơn hàng...).";
                    return RedirectToAction("Index");
                }

                await CatalogDataService.DeleteProductAsync(id);
                return RedirectToAction("Index");
            }

            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.AllowDelete = !(await CatalogDataService.IsUsedProductAsync(id));
            return View(model);
        } 

        #region Ảnh và Thuộc tính (Dùng cho Modal/Partial)

        public async Task<IActionResult> ListPhotos(int id)
        {
            var data = await CatalogDataService.ListPhotosAsync(id);
            ViewData["ProductID"] = id;
            return PartialView("ListPhotos", data);
        }
        /// <summary>
        /// danh sách thuộc tính cảu đơn hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        public async Task<IActionResult> ListAttributes(int id)
        {
            var data = await CatalogDataService.ListAttributesAsync(id);
            ViewData["ProductID"] = id;
            return PartialView("ListAttributes", data);
        }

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
                    var photos = await CatalogDataService.ListPhotosAsync(id);
                    ViewData["ProductID"] = id;
                    return PartialView("ListPhotos", photos);

                default: return BadRequest();
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="uploadPhoto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SavePhoto(ProductPhoto data, IFormFile? uploadPhoto)
        {
            if (data.PhotoID == 0 && uploadPhoto == null)
            {
                ModelState.AddModelError("uploadPhoto", "Vui lòng chọn file ảnh tải lên!");
                var photos = await CatalogDataService.ListPhotosAsync(data.ProductID);
                ViewBag.TotalPhotos = photos.Count + 1;

                return View("EditPhoto", data);
            }
            data.Description = data.Description ?? "";
            var existingPhotos = await CatalogDataService.ListPhotosAsync(data.ProductID);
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

            return RedirectToAction("Edit", new { id = data.ProductID });
        }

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
                    var attributes = await CatalogDataService.ListAttributesAsync(id);
                    ViewData["ProductID"] = id;
                    return PartialView("ListAttributes", attributes);

                default: return BadRequest();
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveAttribute(ProductAttribute data)
        {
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
        #endregion
    }
}