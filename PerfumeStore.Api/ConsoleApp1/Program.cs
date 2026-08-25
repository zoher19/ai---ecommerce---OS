// See https://aka.ms/new-console-template for more information
using BusinessLayerPerfume;
using DataLayerPerfume;
using DataLayerPerfume.Entities;
using Microsoft.EntityFrameworkCore;

var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=PerfumeStore;Trusted_Connection=True;TrustServerCertificate=True;");

using var context = new AppDbContext(optionsBuilder.Options);

