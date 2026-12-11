using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DonationHup.Application.Features.Categories;

public record CategoryDto(Guid Id, string NameAr, string NameEn, string? DescriptionAr, string? DescriptionEn);






public record PublicCategoryDto(Guid Id, string Name, string? Description);
