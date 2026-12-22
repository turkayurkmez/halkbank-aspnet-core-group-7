using System;
using ECommerce.Application.Requests;
using ECommerce.Domain.Contracts;
using FluentValidation;

namespace ECommerce.Application.Validators;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
     public CreateProductRequestValidator(IUnitOfWork uow)
     {
        RuleFor(r=>r.Name)
               .NotEmpty().WithMessage("Ürün adı boş olamaz")
               .MaximumLength(200).WithMessage("Ürün adı maksimum 200 karakter olmalı")
               .MinimumLength(2).WithMessage("En az iki karakter....");


        RuleFor(r=>r.Price)
              .GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalı");
        
        RuleFor(r=>r.Stock)
              .GreaterThanOrEqualTo(0).WithMessage("Stok negatif olamaz");


        RuleFor(r=>r.CategoryId)
            .MustAsync(async(id, _)=> await uow.CategoryRepository.IsExistsAsync(id) )
            .WithMessage(x=>$"id'si  {x.CategoryId} olan kategori yok. ");

        RuleFor(r=> r.Sku)
            .NotEmpty().WithMessage("Sku değeri boş olamaz")
            .Matches("^[A-Z0-9-]{4,20}$").WithMessage("Sadece büyük harf, rakam ve - işareti olabilir")
            .MustAsync(async(sku, _) =>  (await uow.ProductRepository.ListProductsAsync(p=>p.Sku == sku)).Count == 0)
            .WithMessage(x=> $"Girdiğiniz {x.Sku} değeri başka bir ürün için kullanılıyor...");


              
     }
}
