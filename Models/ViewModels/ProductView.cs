using System;
using MyWebApplication.Models.DomainModels;

namespace MyWebApplication.Models.ViewModels;

public class ProductView
{
public ICollection<Product> Products {get;set;} =[]; 

public Product? Product {get;set;}
}
