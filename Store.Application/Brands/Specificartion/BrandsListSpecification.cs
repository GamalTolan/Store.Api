using Store.Application.Brands.Dtos;
using Store.Application.Specifications;
using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Application.Brands.Specificartion;

public class BrandsListSpecification :Specification<Brand, GetAllBrandsResponce>
{
    public BrandsListSpecification()
    {
        Query.Select(brand => new GetAllBrandsResponce(
            brand.Id,
            brand.Name
        )).OrderBy(b => b.Name);
    }
}
