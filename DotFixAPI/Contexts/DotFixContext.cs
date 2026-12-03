using System;
using System.Collections.Generic;
using DotFixAPI.Domains;
using Microsoft.EntityFrameworkCore;

namespace DotFixAPI.Contexts;

public partial class DotFixContext : DbContext
{
    public DotFixContext()
    {
    }

    public DotFixContext(DbContextOptions<DotFixContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Agendamento> Agendamento { get; set; }

    public virtual DbSet<CodigoRecuperacaoSenha> CodigoRecuperacaoSenha { get; set; }

    public virtual DbSet<Equipe> Equipe { get; set; }

    public virtual DbSet<Funcionario> Funcionario { get; set; }

    public virtual DbSet<SedeDaEmpresa> SedeDaEmpresa { get; set; }

    public virtual DbSet<StatusAgendamento> StatusAgendamento { get; set; }

    public virtual DbSet<StatusEquipe> StatusEquipe { get; set; }

    public virtual DbSet<TipoFuncionario> TipoFuncionario { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=DotFix;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Agendamento>(entity =>
        {
            entity.HasKey(e => e.AgendamentoID).HasName("PK__Agendame__AE013113536A8938");

            entity.Property(e => e.Bairro).HasMaxLength(100);
            entity.Property(e => e.CEP)
                .HasMaxLength(12)
                .IsUnicode(false);
            entity.Property(e => e.Cidade).HasMaxLength(100);
            entity.Property(e => e.Complemento).HasMaxLength(150);
            entity.Property(e => e.DataAgendamento).HasPrecision(0);
            entity.Property(e => e.Descricao).IsUnicode(false);
            entity.Property(e => e.EmailCliente)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.Property(e => e.JustificativaReagendamento).IsUnicode(false);
            entity.Property(e => e.Latitude).HasColumnType("decimal(10, 8)");
            entity.Property(e => e.Logradouro).HasMaxLength(100);
            entity.Property(e => e.Longitude).HasColumnType("decimal(11, 8)");
            entity.Property(e => e.NomeCliente).HasMaxLength(100);
            entity.Property(e => e.NomeServico)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Numero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TelefoneCliente)
                .HasMaxLength(15)
                .IsUnicode(false);

            entity.HasOne(d => d.Equipe).WithMany(p => p.Agendamento)
                .HasForeignKey(d => d.EquipeID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Agendamento_EquipeID");

            entity.HasOne(d => d.StatusAgendamento).WithMany(p => p.Agendamento)
                .HasForeignKey(d => d.StatusAgendamentoID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Agendamento_StatusAgendamentoID");
        });

        modelBuilder.Entity<CodigoRecuperacaoSenha>(entity =>
        {
            entity.HasKey(e => e.CodigoRecuperacaoSenhaID).HasName("PK__CodigoRe__0B2B5C0A1D0F6F31");

            entity.Property(e => e.CodigoHash)
                .HasMaxLength(64)
                .IsUnicode(false)
                .IsFixedLength();

            entity.Property(e => e.CriadoEm).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Funcionario).WithMany()
                .HasForeignKey(d => d.FuncionarioID)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_CodigoRecuperacaoSenha_FuncionarioID");
        });

        modelBuilder.Entity<Equipe>(entity =>
        {
            entity.HasKey(e => e.EquipeID).HasName("PK__Equipe__DC0A3763EB420DC0");

            entity.Property(e => e.Latitude).HasColumnType("decimal(10, 8)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(11, 8)");
            entity.Property(e => e.NomeEquipe)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.StatusEquipe).WithMany(p => p.Equipe)
                .HasForeignKey(d => d.StatusEquipeID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Equipe_StatusEquipeID");
        });

        modelBuilder.Entity<Funcionario>(entity =>
        {
            entity.HasKey(e => e.FuncionarioID).HasName("PK__Funciona__297ECD4A22FF39B4");

            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Senha).HasMaxLength(32);

            entity.HasOne(d => d.Equipe).WithMany(p => p.Funcionario)
                .HasForeignKey(d => d.EquipeID)
                .HasConstraintName("FK_Funcionario_EquipeID");

            entity.HasOne(d => d.TipoFuncionario).WithMany(p => p.Funcionario)
                .HasForeignKey(d => d.TipoFuncionarioID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Funcionario_TipoFuncionarioID");
        });

        modelBuilder.Entity<SedeDaEmpresa>(entity =>
        {
            entity.HasKey(e => e.SedeDaEmpresaID).HasName("PK__SedeDaEm__5CABBDF884A06F58");

            entity.Property(e => e.Bairro).HasMaxLength(100);
            entity.Property(e => e.CEP)
                .HasMaxLength(12)
                .IsUnicode(false);
            entity.Property(e => e.Cidade).HasMaxLength(100);
            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.Property(e => e.Latitude).HasColumnType("decimal(10, 8)");
            entity.Property(e => e.Logradouro).HasMaxLength(200);
            entity.Property(e => e.Longitude).HasColumnType("decimal(11, 8)");
            entity.Property(e => e.Numero)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StatusAgendamento>(entity =>
        {
            entity.HasKey(e => e.StatusAgendamentoID).HasName("PK__StatusAg__0C862FF94393B4BD");

            entity.Property(e => e.NomeStatus)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StatusEquipe>(entity =>
        {
            entity.HasKey(e => e.StatusEquipeID).HasName("PK__StatusEq__03FE5E071C927985");

            entity.Property(e => e.NomeStatus)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TipoFuncionario>(entity =>
        {
            entity.HasKey(e => e.TipoFuncionarioID).HasName("PK__TipoFunc__C26355AA79660F14");

            entity.Property(e => e.NomeTipo)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
