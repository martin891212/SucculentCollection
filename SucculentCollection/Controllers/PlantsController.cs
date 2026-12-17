using Microsoft.AspNetCore.Hosting;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SucculentCollection.Data;
using SucculentCollection.Models;

namespace SucculentCollection.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlantsController : ControllerBase
{
private readonly AppDbContext _db;
private readonly IWebHostEnvironment _environment;

public PlantsController(AppDbContext db, IWebHostEnvironment environment)
{
    _db = db;
    _environment = environment;
}

    // 查詢所有植物
    [HttpGet]
    public async Task<ActionResult<List<Plant>>> GetAll()
    {
        return await _db.Plants.ToListAsync();
    }

    // 查詢單一植物
    [HttpGet("{id}")]
    public async Task<ActionResult<Plant>> GetById(int id)
    {
        var plant = await _db.Plants.FindAsync(id);

        if (plant == null)
        {
            return NotFound();
        }

        return plant;
    }

    // 新增植物
    [HttpPost]
    public async Task<ActionResult<Plant>> Create(Plant plant)
    {
        plant.Id = 0;

        _db.Plants.Add(plant);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = plant.Id }, plant);
    }

    // 修改植物
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Plant updatedPlant)
    {
        var plant = await _db.Plants.FindAsync(id);

        if (plant == null)
        {
            return NotFound();
        }

        plant.ChineseName = updatedPlant.ChineseName;
        plant.ScientificName = updatedPlant.ScientificName;
        plant.Category = updatedPlant.Category;
        plant.IsOwned = updatedPlant.IsOwned;
        plant.Priority = updatedPlant.Priority;
        plant.InquiryPrice = updatedPlant.InquiryPrice;   // 新增
        plant.SellerName = updatedPlant.SellerName;       // 新增
        plant.SellerUrl = updatedPlant.SellerUrl;         // 新增
        plant.EstimatedPrice = updatedPlant.EstimatedPrice;
        plant.ActualPrice = updatedPlant.ActualPrice;
        plant.PurchaseDate = updatedPlant.PurchaseDate;
        plant.Notes = updatedPlant.Notes;

        await _db.SaveChangesAsync();

        return NoContent();
    }
            // 刪除植物
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var plant = await _db.Plants.FindAsync(id);

        if (plant == null)
        {
            return NotFound("找不到這株植物");
        }

        var imagePath = plant.ImagePath;

        _db.Plants.Remove(plant);
        await _db.SaveChangesAsync();

        DeleteImageFile(imagePath);

        return NoContent();
    }
        // 上傳植物照片
    [HttpPost("{id}/image")]
    public async Task<IActionResult> UploadImage(int id, [FromForm] IFormFile image)
    {
        var plant = await _db.Plants.FindAsync(id);

        if (plant == null)
        {
            return NotFound("找不到這株植物");
        }

        if (image == null || image.Length == 0)
        {
            return BadRequest("請選擇圖片");
        }

        if (image.Length > 5 * 1024 * 1024)
        {
            return BadRequest("圖片不能超過 5 MB");
        }

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest("只接受 JPG、PNG 或 WebP 圖片");
        }

        var webRoot = _environment.WebRootPath
            ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var uploadFolder = Path.Combine(webRoot, "uploads");
        Directory.CreateDirectory(uploadFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadFolder, fileName);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await image.CopyToAsync(stream);
        }

        plant.ImagePath = $"/uploads/{fileName}";
        await _db.SaveChangesAsync();

        return Ok(new { imagePath = plant.ImagePath });
    }
    [HttpDelete("{id}/image")]
    public async Task<IActionResult> DeleteImage(int id)
    {
        var plant = await _db.Plants.FindAsync(id);

        if (plant == null)
        {
            return NotFound("找不到這株植物");
        }

        var imagePath = plant.ImagePath;
        plant.ImagePath = null;

        await _db.SaveChangesAsync();
        DeleteImageFile(imagePath);

        return NoContent();
    }

    private void DeleteImageFile(string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
        {
            return;
        }

        var webRoot = _environment.WebRootPath
            ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

        var fileName = Path.GetFileName(imagePath);
        var filePath = Path.Combine(webRoot, "uploads", fileName);

        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
        }
    }
}