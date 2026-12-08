Imports Microsoft.EntityFrameworkCore
Imports Microsoft.EntityFrameworkCore.Design
Imports GaiaPressCoreV17.Models

Namespace Data

    Public Class DesignTimeDbContextFactory
        Implements IDesignTimeDbContextFactory(Of GaiaPress_Db_Context)

        Public Function CreateDbContext(args As String()) As GaiaPress_Db_Context Implements IDesignTimeDbContextFactory(Of GaiaPress_Db_Context).CreateDbContext
            Dim optionsBuilder = New DbContextOptionsBuilder(Of GaiaPress_Db_Context)()
            optionsBuilder.UseSqlServer("Server=(localdb)\mssqllocaldb;Database=GaiaPressDb;Trusted_Connection=True;")

            Return New GaiaPress_Db_Context(optionsBuilder.Options)
        End Function
    End Class

End Namespace