using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using IMS.Models;

//namespace IMS.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Item>()
            .Property(i => i.Price)
            .HasColumnType("decimal(18,2)");

        builder.Entity<StockGraphViewModel>().HasNoKey();
    }

    public DbSet<Item> Items { get; set; }
    public DbSet<StockTransaction> StockTransactions { get; set; }
    public DbSet<StockGraphViewModel> StockGraphData { get; set; }
    public DbSet<StockTake> StockTakes { get; set; }
}

public class Item
{
    [Key]
    public int ItemId { get; set; }

    [Required]
    [StringLength(150)]
    public string ItemName { get; set; }

    [Required]
    [StringLength(50)]
    public string ItemCode { get; set; }

    [StringLength(100)]
    public string? Category { get; set; }

    [Required]
    public decimal Price { get; set; }

    [Required]
    public int Quantity { get; set; }

    public DateTime CreatedDate { get; set; }
}

public class StockTransaction
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ItemId { get; set; }

    [Required]
    [StringLength(10)]
    public string TransactionType { get; set; } = string.Empty; // "IN" or "OUT"

    [Required]
    public int Quantity { get; set; }

    [StringLength(100)]
    public string? Reference { get; set; }

    [StringLength(200)]
    public string? Remarks { get; set; }

    public DateTime TransactionDate { get; set; } = DateTime.Now;

    // Navigation property
    public virtual Item? Item { get; set; }
}

public class StockTake
{
    [Key]
    public int StockTakeId { get; set; }
    public int ItemId { get; set; }
    public int SystemQty { get; set; }
    public int CountedQty { get; set; }
    public int Variance { get; set; }
    public DateTime StockTakeDate { get; set; } = DateTime.Now;

    // Navigation property
    public virtual Item? Item { get; set; }
}
