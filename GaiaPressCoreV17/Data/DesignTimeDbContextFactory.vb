Imports GaiaPressCoreV17.Data
Imports GaiaPressCoreV17.Models
Imports GaiaPressShared.Data
Imports Microsoft.EntityFrameworkCore
Imports Microsoft.EntityFrameworkCore.Design

Namespace Data

    Public Class DesignTimeDbContextFactory
        Implements IDesignTimeDbContextFactory(Of GaiaPressDbContext)

        Public Function CreateDbContext(args As String()) As GaiaPressDbContext Implements IDesignTimeDbContextFactory(Of GaiaPressDbContext).CreateDbContext
            Dim optionsBuilder = New DbContextOptionsBuilder(Of GaiaPressDbContext)()
            optionsBuilder.UseSqlServer("Server=(localdb)\mssqllocaldb;Database=GaiaPressDb;Trusted_Connection=True;")

            Return New GaiaPressDbContext(optionsBuilder.Options)
        End Function
    End Class

End Namespace