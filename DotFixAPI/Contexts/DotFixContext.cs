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

    public virtual DbSet<Equipe> Equipe { get; set; }

    public virtual DbSet<Funcionario> Funcionario { get; set; }

    public virtual DbSet<SedeDaEmpresa> SedeDaEmpresa { get; set; }

    public virtual DbSet<StatusAgendamento> StatusAgendamento { get; set; }

    public virtual DbSet<StatusEquipe> StatusEquipe { get; set; }

    public virtual DbSet<TipoFuncionario> TipoFuncionario { get; set; }

    public virtual DbSet<CodigoRecuperacaoSenha> CodigoRecuperacaoSenha { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Agendamento>(entity =>
        {
            entity.HasKey(e => e.AgendamentoID).HasName("PK__Agendame__AE013113AF317713");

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

        modelBuilder.Entity<Equipe>(entity =>
        {
            entity.HasKey(e => e.EquipeID).HasName("PK__Equipe__DC0A3763A0C4E616");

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
            entity.HasKey(e => e.FuncionarioID).HasName("PK__Funciona__297ECD4AEDEE4A88");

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
            entity.HasKey(e => e.SedeDaEmpresaID).HasName("PK__SedeDaEm__5CABBDF808D1C828");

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
            entity.HasKey(e => e.StatusAgendamentoID).HasName("PK__StatusAg__0C862FF9423D6D20");

            entity.Property(e => e.NomeStatus)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StatusEquipe>(entity =>
        {
            entity.HasKey(e => e.StatusEquipeID).HasName("PK__StatusEq__03FE5E072780461B");

            entity.Property(e => e.NomeStatus)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TipoFuncionario>(entity =>
        {
            entity.HasKey(e => e.TipoFuncionarioID).HasName("PK__TipoFunc__C26355AA14D2ABC2");

            entity.Property(e => e.NomeTipo)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CodigoRecuperacaoSenha>(entity =>
        {
            entity.ToTable("codigo_recuperacao_senha");

            entity.HasKey(e => e.CodigoRecuperacaoSenhaID)
                .HasName("codigo_recuperacao_senha_pkey");

            entity.Property(e => e.CodigoRecuperacaoSenhaID)
                .HasColumnName("codigo_recuperacao_senha_id");
            entity.Property(e => e.FuncionarioID)
                .HasColumnName("funcionario_id");
            entity.Property(e => e.CodigoHash)
                .HasColumnName("codigo_hash")
                .HasMaxLength(64);
            entity.Property(e => e.ExpiraEm)
                .HasColumnName("expira_em");
            entity.Property(e => e.Usado)
                .HasColumnName("usado");
            entity.Property(e => e.CriadoEm)
                .HasColumnName("criado_em");

            entity.HasOne(d => d.Funcionario)
                .WithMany()
                .HasForeignKey(d => d.FuncionarioID)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_codigo_recuperacao_senha_funcionario_id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
