using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using _31241026871_NguyenMuoiNhien.Models; 
namespace _31241026871_NguyenMuoiNhien.Data;

public class ApplicationDbContext : IdentityDbContext
{
public DbSet<Movie> Movies { get; set; }
public DbSet<Genre> Genres { get; set; }
public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
public DbSet<HoaDon> HoaDons { get; set; }
public DbSet<ShippingDetail> ShippingDetails { get; set; }

public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
: base(options)
{
}
}