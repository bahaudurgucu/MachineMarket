using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MachineMarket.MVC.Models;

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [MaxLength(150, ErrorMessage = "Ürün adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Ürün Adı")]
    public string Name { get; set; } = null!;

    [Range(1, int.MaxValue, ErrorMessage = "Kategori seçiniz.")]
    [Display(Name = "Kategori")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Makine durumu zorunludur.")]
    [Display(Name = "Makine Durumu")]
    public string Condition { get; set; } = "Good";

    [Range(1, 100000000, ErrorMessage = "Fiyat 1 ile 100.000.000 arasında olmalıdır.")]
    [Display(Name = "Fiyat (₺)")]
    public int Price { get; set; }

    [Range(0, 100000, ErrorMessage = "Stok 0 ile 100.000 arasında olmalıdır.")]
    [Display(Name = "Stok Adedi")]
    public int StockQuantity { get; set; }

    [Url(ErrorMessage = "Geçerli bir resim adresi giriniz (https://...).")]
    [Display(Name = "Resim Adresi (isteğe bağlı)")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Resim Yükle")]
    public IFormFile? ImageFile { get; set; }

    [MaxLength(2000, ErrorMessage = "Açıklama en fazla 2000 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }


    [ValidateNever]
    public List<CategoryDto> Categories { get; set; } = new();
}
