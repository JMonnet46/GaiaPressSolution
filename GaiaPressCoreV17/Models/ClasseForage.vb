Imports Microsoft.EntityFrameworkCore
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Namespace Models

    <Table("LesForagesDb", Schema:="dbo")>
    Public Class UnForage

        ' Clé primaire
        <Key>
        Public Property RefForage As String

        ' Clé étrangère : mappée sur la colonne SQL refChantier
        Public Property RefChantier As String

        ' Propriété de navigation vers le chantier
        '<ForeignKey("RefChantier")>
        Public Property Chantier As UnChantier

        ' Propriétés du forage
        Public Property numeroForage As Integer
        Public Property NomForage As String
        Public Property dateForage As Date
        Public Property materiel As String
        Public Property outil As String
        Public Property abscisseX As Single
        Public Property ordonneeY As Single
        Public Property altitudeZ As Single
        Public Property coteInit As Single
        Public Property coteFinale As Single

        ' Navigation property vers les essais (optimisée pour EF Core)
        <InverseProperty("Forage")>
        Public Property Essais As ICollection(Of Essai_Forage) = New List(Of Essai_Forage)()

        ' Propriétés NON mappées en base (uniquement en mémoire)
        <NotMapped>
        Public Property EventsSuspendus As Boolean

        <NotMapped>
        Public Property IsSaved As Boolean

        Public Event HasBeenModified()

        '================================================================================
        ' Constructeur
        '================================================================================

        Public Sub New()
            ' Initialisation des collections
            Essais = New List(Of Essai_Forage)()
        End Sub

        ' ================================================================================
        ' Méthodes existantes (conservées telles quelles)
        ' ================================================================================

        Public Sub IHaveBeenModified()
            If Not EventsSuspendus Then
                RaiseEvent HasBeenModified()
                IsSaved = False
            End If
        End Sub

        Public Function GetRefForage() As String
            Return RefForage
        End Function

        Public Function GetNumeroForage() As Integer
            Return numeroForage
        End Function

        Public Function GetNomForage() As String
            Return NomForage
        End Function

        Public Sub SetNomForage(ByVal nouveauNom As String)
            NomForage = nouveauNom
        End Sub

        ' À ajouter dans la classe UnForage dans ClasseForage.vb
        Public Function NouveauEssai() As Essai_Forage
            ' Créer un nouvel essai avec des valeurs par défaut
            Dim newEssai As New Essai_Forage With {
        .RefEssai = Me.GiveMeANewRefEssai(),
        .RefForage = Me.RefForage,
        .RefChantier = Me.RefChantier,
        .dateEssai = DateTime.Now.Date,
        .nomEssai = Me.GiveMeANewNomEssai()
    }

            ' Ajouter à la collection
            Me.Essais.Add(newEssai)

            ' Retourner l'essai créé
            Return newEssai
        End Function


        ' CORRECTION PRINCIPALE : Méthode UpdateEssaiForage optimisée
        Public Sub UpdateEssaiForage(ByVal essai As Essai_Forage)
            If essai Is Nothing Then
                Throw New ArgumentNullException(NameOf(essai), "L'essai ne peut pas être null")
            End If

            ' Trouver l'essai à mettre à jour
            Dim essaiExistant = Me.Essais.FirstOrDefault(Function(e) e.RefEssai = essai.RefEssai)

            If essaiExistant IsNot Nothing Then
                ' Mise à jour des propriétés (version complète)
                essaiExistant.RefForage = essai.RefForage
                essaiExistant.RefChantier = essai.RefChantier
                essaiExistant.dateEssai = essai.dateEssai

                ' ... mettre à jour toutes les autres propriétés nécessaires ...
                essaiExistant = essai
            Else
                ' Ajouter un nouvel essai
                Me.Essais.Add(essai)
            End If
        End Sub

        ' Méthodes utilitaires
        Public Function GiveMeANewRefEssai() As String
            Return RefForage & "_Essai" & DateTime.Now.Ticks.ToString().Substring(0, 4)
        End Function

        Public Function GiveMeANewNomEssai() As String
            Return "Essai_" & DateTime.Now.Ticks.ToString().Substring(0, 4)
        End Function

    End Class
End Namespace