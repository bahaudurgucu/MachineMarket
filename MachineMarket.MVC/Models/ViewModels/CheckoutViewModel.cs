using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MachineMarket.MVC.Models;

public class CheckoutViewModel
{
    [ValidateNever]
    public CartDto Cart { get; set; } = new();

    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [MaxLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = null!;

    [Required(ErrorMessage = "Telefon zorunludur.")]
    [RegularExpression(@"^0?5\d{2}\s?\d{3}\s?\d{2}\s?\d{2}$", ErrorMessage = "Telefonu 05XX XXX XX XX biçiminde giriniz.")]
    [Display(Name = "Telefon")]
    public string Phone { get; set; } = null!;

    [MaxLength(300, ErrorMessage = "Not en fazla 300 karakter olabilir.")]
    [Display(Name = "Sipariş Notu (isteğe bağlı)")]
    public string? Note { get; set; }

    [Required(ErrorMessage = "Kart üzerindeki isim zorunludur.")]
    [Display(Name = "Kart Üzerindeki İsim")]
    public string CardHolder { get; set; } = null!;

    [Required(ErrorMessage = "Kart numarası zorunludur.")]
    [RegularExpression(@"^\d{4}\s?\d{4}\s?\d{4}\s?\d{4}$", ErrorMessage = "Kart numarası 16 haneli olmalıdır.")]
    [Display(Name = "Kart Numarası")]
    public string CardNumber { get; set; } = null!;

    [Required(ErrorMessage = "Son kullanma tarihi zorunludur.")]
    [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$", ErrorMessage = "Tarihi AA/YY biçiminde giriniz.")]
    [Display(Name = "Son Kullanma (AA/YY)")]
    public string Expiry { get; set; } = null!;

    [Required(ErrorMessage = "CVV zorunludur.")]
    [RegularExpression(@"^\d{3}$", ErrorMessage = "CVV 3 haneli olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "CVV")]
    public string Cvv { get; set; } = null!;
}
