
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TechXpress.Data.Entities;
using TechXpress.Services.Interfaces;

namespace TechXpress.Controllers
{
    // Controller مسؤول عن عرض وإدارة تصنيفات المتجر
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        // حقن خدمة التصنيفات لاستخدام عملياتها
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // عرض جميع التصنيفات
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return View(categories);
        }

        // عرض صفحة إضافة تصنيف
        [Authorize(Roles = "Admin")]
        public IActionResult Create()

        {
            return View();
        }

        // استقبال بيانات التصنيف وحفظها
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (ModelState.IsValid)
            {
                await _categoryService.AddCategoryAsync(category);
                return RedirectToAction(nameof(Index));
            }

            return View(category);
        }

        // عرض صفحة تعديل التصنيف
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        // استقبال التعديلات وحفظها
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                await _categoryService.UpdateCategoryAsync(category);
                return RedirectToAction(nameof(Index));
            }

            return View(category);
        }

        // عرض صفحة تأكيد حذف التصنيف
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        // تنفيذ الحذف بعد التأكيد
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _categoryService.DeleteCategoryAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}
