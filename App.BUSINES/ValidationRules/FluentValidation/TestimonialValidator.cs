using App.ENTITIES.Concrete;
using FluentValidation;

namespace App.BUSINES.ValidationRules.FluentValidation
{
    public class TestimonialValidator : AbstractValidator<Testimonial>
    {
        public TestimonialValidator()
        {
            // FullName - Mütləq doldurulmalı, 3-100 simvol
            RuleFor(t => t.FullName)
                .NotEmpty().WithMessage("Ad Soyad boş ola bilməz.")
                .Length(3, 100).WithMessage("Ad Soyad 3-100 simvol arasında olmalıdır.")
                .Matches(@"^[\p{L}\s'-]+$").WithMessage("Ad Soyadda yalnız hərf, boşluq və apostrof istifadə edilə bilər.");


            RuleFor(t => t.Profesion)
                .MaximumLength(80).WithMessage("Vəzifə/Şirkət maksimum 80 simvol ola bilər.")
                .When(t => !string.IsNullOrWhiteSpace(t.Profesion));

            // Comment - Mütləq doldurulmalı, 10-1000 simvol
            RuleFor(t => t.Comment)
                .NotEmpty().WithMessage("Rəy mətni boş ola bilməz.")
                .Length(10, 1000).WithMessage("Rəy 10-1000 simvol arasında olmalıdır.");


            RuleFor(t => t.Rating)
                .InclusiveBetween(1, 5).WithMessage("Ulduz sayı 1 ilə 5 arasında olmalıdır.");

            RuleFor(t => t.CreatedAt)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Yaratma tarixi gələcəkdə ola bilməz.");
        }


    }
}