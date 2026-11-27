using System;
using System.Collections.Generic;
using InvestNote.Models;
using Microsoft.EntityFrameworkCore;

namespace InvestNote.Data;

public partial class InvestNoteDbContext : DbContext
{
    public InvestNoteDbContext(DbContextOptions<InvestNoteDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AssetType> AssetTypes { get; set; }

    public virtual DbSet<Broker> Brokers { get; set; }

    public virtual DbSet<BrokerageAccount> BrokerageAccounts { get; set; }

    public virtual DbSet<CashOperation> CashOperations { get; set; }

    public virtual DbSet<CashOperationType> CashOperationTypes { get; set; }

    public virtual DbSet<Currency> Currencies { get; set; }

    public virtual DbSet<Instrument> Instruments { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<TransactionType> TransactionTypes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AssetType>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_AssetTypes_Name").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Broker>(entity =>
        {
            entity.HasIndex(e => e.FullName, "UQ_Brokers_FullName").IsUnique();

            entity.HasIndex(e => e.ShortName, "UQ_Brokers_ShortName").IsUnique();

            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.ShortName).HasMaxLength(30);
        });

        modelBuilder.Entity<BrokerageAccount>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_BrokerageAccounts_Name").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_BrokerageAccounts_IsActive");
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.Broker).WithMany(p => p.BrokerageAccounts)
                .HasForeignKey(d => d.BrokerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BrokerageAccounts_Brokers");

            entity.HasOne(d => d.Currency).WithMany(p => p.BrokerageAccounts)
                .HasForeignKey(d => d.CurrencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BrokerageAccounts_Currencies");
        });

        modelBuilder.Entity<CashOperation>(entity =>
        {
            entity.Property(e => e.Amount).HasColumnType("decimal(19, 2)");
            entity.Property(e => e.Note).HasMaxLength(250);

            entity.HasOne(d => d.BrokerageAccount).WithMany(p => p.CashOperations)
                .HasForeignKey(d => d.BrokerageAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CashOperations_BrokerageAccounts");

            entity.HasOne(d => d.CashOperationType).WithMany(p => p.CashOperations)
                .HasForeignKey(d => d.CashOperationTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CashOperations_CashOperationTypes");
        });

        modelBuilder.Entity<CashOperationType>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_CashOperationTypes_Name").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Currency>(entity =>
        {
            entity.HasIndex(e => e.Code, "UQ_Currencies_Code").IsUnique();

            entity.HasIndex(e => e.Name, "UQ_Currencies_Name").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Instrument>(entity =>
        {
            entity.HasIndex(e => e.Isin, "UQ_Instruments_Isin").IsUnique();

            entity.Property(e => e.Isin)
                .HasMaxLength(12)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Symbol).HasMaxLength(30);

            entity.HasOne(d => d.AssetType).WithMany(p => p.Instruments)
                .HasForeignKey(d => d.AssetTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Instruments_AssetTypes");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.Property(e => e.Fee).HasColumnType("decimal(19, 2)");
            entity.Property(e => e.Note).HasMaxLength(250);
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(19, 4)");

            entity.HasOne(d => d.BrokerageAccount).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.BrokerageAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transactions_BrokerageAccounts");

            entity.HasOne(d => d.Instrument).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.InstrumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transactions_Instruments");

            entity.HasOne(d => d.TransactionType).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.TransactionTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transactions_TransactionTypes");
        });

        modelBuilder.Entity<TransactionType>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_TransactionTypes_Name").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
