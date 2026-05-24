// FILE: Models/ViewModels/InvoiceViewModel.cs

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcomSaaS.Models.ViewModels
{
    // ── EF Entities ──────────────────────────────────────────────
    // Keep here or move to Models/ — your choice.
    // Register in AppDbContext:
    //   public DbSet<Invoice>         Invoices     { get; set; }
    //   public DbSet<InvoiceLineItem> InvoiceItems { get; set; }
    // Then: Add-Migration AddInvoiceTables  →  Update-Database

    public class Invoice
    {
        [Key] public int Id { get; set; }

        public string? InvoiceNumber { get; set; }
        public string? ReferenceNumber { get; set; }
        public DateTime InvoiceDate { get; set; } = DateTime.Now;
        public DateTime? DueDate { get; set; }
        public string Status { get; set; } = "Unpaid";
        public string Currency { get; set; } = "USD";
        public string? PaymentMethod { get; set; }

        public string? FromCompany { get; set; }
        public string? FromAddress { get; set; }
        public string? FromEmail { get; set; }
        public string? FromPhone { get; set; }

        public string? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerPhone { get; set; }
        public string? CustomerAddress { get; set; }

        public string? Notes { get; set; }
        public string? Terms { get; set; }
        public decimal ExtraDiscount { get; set; } = 0;
        public bool EnableTax { get; set; } = true;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public ICollection<InvoiceLineItem> Items { get; set; } = new List<InvoiceLineItem>();
    }

    public class InvoiceLineItem
    {
        [Key] public int Id { get; set; }
        public int InvoiceId { get; set; }
        public string Name { get; set; } = "";
        public decimal Qty { get; set; } = 1;
        public string Unit { get; set; } = "Pcs";

        [Column(TypeName = "decimal(18,2)")] public decimal Rate { get; set; }
        [Column(TypeName = "decimal(5,2)")] public decimal Discount { get; set; }
        [Column(TypeName = "decimal(5,2)")] public decimal Tax { get; set; }

        public Invoice? Invoice { get; set; }
    }

    // ── Form ViewModel  (POST body for SaveInvoice) ──────────────

    public class InvoiceFormViewModel
    {
        public int Id { get; set; }   // 0 = insert, >0 = update
        public string? InvoiceNumber { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? InvoiceDate { get; set; }   // "yyyy-MM-dd" from JS
        public string? DueDate { get; set; }
        public string? Status { get; set; }
        public string? Currency { get; set; }
        public string? PaymentMethod { get; set; }

        public string? FromCompany { get; set; }
        public string? FromAddress { get; set; }
        public string? FromEmail { get; set; }
        public string? FromPhone { get; set; }

        public string? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerPhone { get; set; }
        public string? CustomerAddress { get; set; }

        public string? Notes { get; set; }
        public string? Terms { get; set; }
        public decimal ExtraDiscount { get; set; }
        public bool EnableTax { get; set; }

        public List<InvoiceItemViewModel>? Items { get; set; }
    }

    public class InvoiceItemViewModel
    {
        public string Name { get; set; } = "";
        public decimal Qty { get; set; } = 1;
        public string Unit { get; set; } = "Pcs";
        public decimal Rate { get; set; }
        public decimal Discount { get; set; }
        public decimal Tax { get; set; }
    }
}