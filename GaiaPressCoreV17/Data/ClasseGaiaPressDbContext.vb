Imports Microsoft.EntityFrameworkCore
Imports GaiaPressCoreV17.Models
Imports GaiaPressCoreV17.Data

Namespace Data

    Public Class GaiaPress_Db_Context
        Inherits DbContext

        'Public Property Essais As DbSet(Of Essai_Forage)
        Public Property LesForagesDb As DbSet(Of UnForage)
        Public Property LesChantiersDb As DbSet(Of UnChantier)
        Public Property ListeEssaiForageDb As DbSet(Of Essai_Forage)
        Public Property ListeMesureEssaiForageDb As DbSet(Of MesureEssaiForage)
        Public Property ListeEssaiExpansionsDb As DbSet(Of Essai_Expansion)
        Public Property ListeMesureEssaiExpansionsDb As DbSet(Of MesureExpansion)
        Public Property ListeEssaiResistanceDb As DbSet(Of Essai_Resistance)
        Public Property ListeMesureEssaiResistanceDb As DbSet(Of MesureResistance)
        Public Property ListeSolDb As DbSet(Of Sol)
        Public Property ListeSondeDb As DbSet(Of Sonde)

        Public Sub New(options As DbContextOptions(Of GaiaPress_Db_Context))
            MyBase.New(options)
        End Sub

        Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
            MyBase.OnModelCreating(modelBuilder)

            ' ListeSondeDb : la classe Sonde est la ligne stockée dans cette table.
            modelBuilder.Entity(Of Sonde)(Sub(sonde)
                                              sonde.ToTable("ListeSondeDb", "dbo")
                                              sonde.HasKey(Function(s) s.RefSonde)
                                          End Sub)

            ' La collection métier ListSondes n'est pas une relation SQL.
            ' Sans FK/navigation déclarée sur Sonde, la convention EF crée ici
            ' une FK shadow UnChantierRefChantier sur Sonde.
            modelBuilder.Entity(Of UnChantier)(Sub(chantier)
                                                   chantier.Ignore(Function(c) c.ListSondes)
                                               End Sub)

            ' Relation UnForage -> UnChantier via la FK RefChantier
            modelBuilder.Entity(Of UnForage)(Sub(forage)
                                                 forage.HasOne(Function(f) f.Chantier) _
                                                     .WithMany(Function(c) c.ListForages) _
                                                     .HasForeignKey(Function(f) f.RefChantier)
                                             End Sub)

            modelBuilder.Entity(Of Essai_Forage)(Sub(entity)
                                                     entity.ToTable("ListeEssaiForageDb", "dbo")
                                                     entity.HasKey(Function(e) e.RefEssai)

                                                     ' Propriétés de la classe non présentes dans la table SQL
                                                     entity.Ignore(Function(e) e.Ie)
                                                     entity.Ignore(Function(e) e.Pe)
                                                     entity.Ignore(Function(e) e.Ds)
                                                     entity.Ignore(Function(e) e.MonSol)
                                                     entity.Ignore(Function(e) e.MaSonde)
                                                     entity.Ignore(Function(e) e.Mesures)
                                                     entity.Ignore(Function(e) e.MaResistance)
                                                     entity.Ignore(Function(e) e.MaExpansion)
                                                     entity.Ignore(Function(e) e.EventsSuspendus)
                                                     entity.Ignore(Function(e) e.IsSaved)

                                                     ' Relation vers UnForage (clé étrangère RefForage)
                                                     entity.HasOne(Function(e) e.Forage) _
                                                         .WithMany(Function(f) f.Essais) _
                                                         .HasForeignKey(Function(e) e.RefForage)

                                                     ' Relation vers UnChantier (clé étrangère RefChantier)
                                                     entity.HasOne(Function(e) e.Chantier) _
                                                         .WithMany(Function(c) c.ListEssaiForages) _
                                                         .HasForeignKey(Function(e) e.RefChantier)
                                                 End Sub)

            ' ListeEssaiResistancesDb : la vraie colonne FK est MySondeResistanceRefSonde
            ' ListeEssaiResistancesDb : la vraie colonne FK est MySondeResistanceRefSonde
            modelBuilder.Entity(Of Essai_Resistance)(Sub(entity)
                                                         entity.ToTable("ListeEssaiResistancesDb", "dbo")
                                                         entity.HasKey(Function(e) e.RefEssai)

                                                         ' Mappe la colonne shadow générée par la navigation vers la vraie colonne SQL
                                                         entity.Property(Of String)("MaSondeResistanceRefSonde") _
                                                            .HasColumnName("MySondeResistanceRefSonde")
                                                     End Sub)

            ' ListeMesureEssaiResistanceDb
            modelBuilder.Entity(Of MesureResistance)(Sub(entity)
                                                         entity.ToTable("ListeMesureResistanceDb", "dbo")
                                                         entity.HasKey(Function(m) m.Ind)
                                                     End Sub)


            modelBuilder.Entity(Of MesureResistance)(Sub(entity)
                                                         entity.ToTable("ListeMesureResistanceDb", "dbo")
                                                         entity.HasKey(Function(e) e.Ind)
                                                     End Sub)

        End Sub

        ' La configuration SQL Server est fournie via DbContextOptions (par ex. AddDbContext).
    End Class
End Namespace
