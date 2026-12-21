using System;
using ECommerce.Application.Requests;
using FluentValidation;

namespace ECommerce.Application.Validators;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
     public CreateProductRequestValidator()
     {
        RuleFor(r=>r.Name)
               .NotEmpty().WithMessage("Ürün adı boş olamaz")
               .MaximumLength(200).WithMessage("Ürün adı maksimum 200 karakter olmalı")
               .MinimumLength(2).WithMessage("En az iki karakter....");


        RuleFor(r=>r.Price)
              .GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalı");
        
        RuleFor(r=>r.Stock)
              .GreaterThanOrEqualTo(0).WithMessage("Stok negatif olamaz");
              
     }
}
