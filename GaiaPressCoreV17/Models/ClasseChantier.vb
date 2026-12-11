Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema
Imports Microsoft.EntityFrameworkCore
Imports GaiaPressCoreV17.Logic
Imports GaiaPressCoreV17.Services
Imports GaiaPressCoreV17.Data

Namespace Models

    Public Class UnChantier

        ' Propriétés métiers (avec préfixe  )
        <Key>       ' Column("RefChantier")
        Public Property RefChantier As String

        Public Property NomChantier As String

        ' Column("DescriptionChantier")
        Public Property DescriptifChantier As String
        Public Property DateChantier As DateTime
        Public Property RefClient As String
        Public Property Entreprise As String
        Public Property Adresse As String
        Public Property Telephone As String
        Public Property Reference As String

        Public FichierChantier As String
        Public MyFenetreChantier As ChantierLogic
        Public MyFile As String
        Public MyFileTitle As String
        Public DataSetName As String

        ' Collections (remplacez les tableaux par des List)
        Public Property ListForages As New List(Of UnForage)
        Public Property ListEssaiForages As New List(Of Essai_Forage)
        Public Property ListMesuresForage As New List(Of MesureEssaiForage)
        Public Property ListSols As New List(Of Sol)
        Public Property ListSondes As New List(Of Sonde)

        ' Propriétés de gestion (optionnel, avec préfixe  )
        Public Property IsSaved As Boolean = False
        Public Property FilePath As String
        Public Property FileTitle As String

        Public Property EventsSupendus As Boolean

        Public Sub IHaveBeenModified()
            ' Génère un événement indiquant que des modifications du Chantier ont eu lieu
            If Not EventsSupendus Then
                RaiseEvent HasBeenModified()
                IsSaved = False
            End If
        End Sub

        ' ===============================================================================
        ' Gestion de   ListForages
        ' ===============================================================================

        Public Sub AddForage(forage As UnForage)
            Me.ListForages.Add(forage)
            ' Lier le forage au Chantier (si nécessaire)
            forage.RefChantier = Me.RefChantier
        End Sub

        ' Delete un forage par référence
        Public Sub DeleteForage(refForage As String)
            Dim forageADelete As UnForage = GetForageParRef(refForage)
            If forageADelete IsNot Nothing Then
                Me.ListForages.Remove(forageADelete)
            End If
        End Sub


        Public Function GetForageParRef(refForage As String) As UnForage
            For Each f As UnForage In ListForages
                If f.RefForage = refForage Then
                    Return f
                End If
            Next

            Return Nothing
        End Function

        ''' <summary>
        ''' Met à jour un forage dans la liste  ListForage, y compris ses objets complexes.
        ''' </summary>
        Public Sub MettreAJourForage(ForageModifie As UnForage, context As GaiaPress_Db_Context)
            ' 1. Récupérer le forage existant depuis la base de données
            Dim forage As UnForage = context.LesForagesDb.Find(ForageModifie.RefForage)

            If forage IsNot Nothing Then
                ' 2. Mise à jour des propriétés (SAUF la clé primaire !)
                forage.RefChantier = ForageModifie.RefChantier
                forage.numeroForage = ForageModifie.numeroForage
                forage.NomForage = ForageModifie.NomForage
                forage.dateForage = ForageModifie.dateForage
                forage.materiel = ForageModifie.materiel
                forage.outil = ForageModifie.outil
                forage.abscisseX = ForageModifie.abscisseX
                forage.ordonneeY = ForageModifie.ordonneeY
                forage.altitudeZ = ForageModifie.altitudeZ
                forage.coteInit = ForageModifie.coteInit
                forage.coteFinale = ForageModifie.coteFinale
                forage.EventsSuspendus = ForageModifie.EventsSuspendus

                ' 3. Sauvegarde en base de données
                context.SaveChanges()

                ' 4. Mise à jour de IsSaved (si nécessaire)
                forage.IsSaved = True
            Else
                Throw New Exception($"Forage avec RefForage={ForageModifie.RefForage} introuvable en base de données.")
            End If
        End Sub


        ' ===============================================================================
        ' Gestion de   ListEssaiForages
        ' ===============================================================================

        Public Sub AddEssaiForage(essai As Essai_Forage)
            Me.ListEssaiForages.Add(essai)
            ' Lier le forage au Chantier (si nécessaire)
            essai.RefChantier = Me.RefChantier
        End Sub

        ' Delete un forage par référence
        Public Sub DeleteessaiForage(refessai As String)
            Dim EssaiADelete As Essai_Forage = GetessaiForage(refessai)
            If EssaiADelete IsNot Nothing Then
                Me.ListEssaiForages.Remove(EssaiADelete)
            End If
        End Sub

        Public Function GetessaiForage(refEssai As String) As Essai_Forage
            For Each E As Essai_Forage In Me.ListEssaiForages
                If E.RefEssai = refEssai Then
                    Return E
                End If
            Next
            Return Nothing
        End Function


        ''' Met à jour un essai de forage avec toutes ses propriétés, y compris les objets complexes.
        Public Sub MettreAJourEssaiForage(EssaiModifie As Essai_Forage)

            Dim Essai As Essai_Forage = GetessaiForage(EssaiModifie.RefEssai)

            If EssaiModifie IsNot Nothing Then
                ' Mise à jour des objets complexes
                MySonde = EssaiModifie.MaSonde
                MySol = EssaiModifie.MonSol
                'MyForage = EssaiModifie.MyForage
                MyResistance = EssaiModifie.MaResistance
                MyExpansion = EssaiModifie.MaExpansion

                ' Mise à jour des propriétés simples
                Essai.ClassPrecis = EssaiModifie.ClassPrecis
                Essai.coefPoisson = EssaiModifie.coefPoisson
                Essai.coteZeroGeomeca = EssaiModifie.coteZeroGeomeca
                Essai.Cohesion = EssaiModifie.Cohesion
                Essai.dateEssai = EssaiModifie.dateEssai
                Essai.heureEssai = EssaiModifie.heureEssai
                Essai.difPresEauAir = EssaiModifie.difPresEauAir
                Essai.Enregistreur = EssaiModifie.Enregistreur
                Essai.Frottement = EssaiModifie.Frottement
                Essai.FrottementIntergranulaire = EssaiModifie.FrottementIntergranulaire
                Essai.hauteurCpv = EssaiModifie.hauteurCpv
                Essai.modElastique = EssaiModifie.modElastique
                Essai.modElastiqueNf = EssaiModifie.modElastiqueNf
                Essai.modPressio = EssaiModifie.modPressio
                Essai.modPressioNf = EssaiModifie.modPressioNf
                Essai.nomEssai = EssaiModifie.nomEssai
                Essai.Operateur = EssaiModifie.Operateur
                Essai.Pe = EssaiModifie.Pe
                Essai.Ie = EssaiModifie.Ie
                Essai.presFluage = EssaiModifie.presFluage
                Essai.presLimite = EssaiModifie.presLimite
                Essai.presLimiteNF = EssaiModifie.presLimiteNF
                Essai.presLimiteTheo = EssaiModifie.presLimiteTheo
                Essai.presP0 = EssaiModifie.presP0
                Essai.PrecisPression = EssaiModifie.PrecisPression
                Essai.PrecisVolume = EssaiModifie.PrecisVolume
                Essai.poidsVol = EssaiModifie.poidsVol
                Essai.poidsVolDejauge = EssaiModifie.poidsVolDejauge
                Essai.profNappe = EssaiModifie.profNappe
                Essai.profSonde = EssaiModifie.profSonde
                Essai.U0 = EssaiModifie.U0
                Essai.VolSonde = EssaiModifie.VolSonde
                Essai.PrecisVolSonde = EssaiModifie.PrecisVolSonde

                ' Mise à jour des références
                Essai.refSonde = EssaiModifie.refSonde
                Essai.refEssaiResistancePropre = EssaiModifie.refEssaiResistancePropre
                Essai.refEssaiExpansionPropre = EssaiModifie.refEssaiExpansionPropre
                Essai.refEssaiPerteDeCharge = EssaiModifie.refEssaiPerteDeCharge
                Essai.RefSol = EssaiModifie.RefSol
            End If
        End Sub


        ' ===============================================================================
        ' Gestion de   ListMesureEssaiForage
        ' ===============================================================================

        Public Sub AddMesureEssaiForage(essai As Essai_Forage)
            Me.ListEssaiForages.Add(essai)
            ' Lier le forage au Chantier (si nécessaire)
            essai.RefChantier = Me.RefChantier
        End Sub

        ' Delete un forage par référence
        Public Sub DeleteMesureEssaiForage(refessai As String)
            Dim EssaiADelete As Essai_Forage = GetessaiForage(refessai)
            If EssaiADelete IsNot Nothing Then
                Me.ListEssaiForages.Remove(EssaiADelete)
            End If
        End Sub

        Public Function GetMesureEssaiForage(refEssai As String) As Essai_Forage
            For Each E As Essai_Forage In Me.ListEssaiForages
                If E.RefEssai = refEssai Then
                    Return E
                End If
            Next
            Return Nothing
        End Function

        ''' <summary>
        ''' Met à jour une mesure d'essai de forage dans une liste de mesures.
        ''' </summary>
        Public Sub UpdateMesureEssaiForage(MesureModifiee As MesureEssaiForage)
            ' Get la mesure dans la liste (ex:  ListMesuresForage ou ObjetDataMesures)
            ' Exemple pour une liste dans un Chantier :
            Dim mesure As MesureEssaiForage = ListMesuresForage.FirstOrDefault(
        Function(m) m.RefEssai = MesureModifiee.RefEssai AndAlso m.IndiceMesure = MesureModifiee.IndiceMesure
    )

            If mesure IsNot Nothing Then
                ' Mise à jour des propriétés de la mesure
                mesure.RefEssai = MesureModifiee.RefEssai
                mesure.IndiceMesure = MesureModifiee.IndiceMesure
                mesure.Pression = MesureModifiee.Pression
                mesure.Volume15 = MesureModifiee.Volume15
                mesure.Volume30 = MesureModifiee.Volume30
                mesure.Volume60 = MesureModifiee.Volume60
                mesure.ContrainteRadiale = MesureModifiee.ContrainteRadiale
                mesure.ContrainteVerticale = MesureModifiee.ContrainteVerticale
                mesure.Deformation = MesureModifiee.Deformation
                mesure.PNF = MesureModifiee.PNF
                mesure.VNF = MesureModifiee.VNF
                mesure.Qi = MesureModifiee.Qi
                mesure.Pi = MesureModifiee.Pi
                mesure.Qp = MesureModifiee.Qp
                mesure.Pp = MesureModifiee.Pp
            End If
        End Sub

        ' ===============================================================================
        ' Gestion de   ListSondes
        ' ===============================================================================
        ' Add une sonde
        Public Sub AddSonde(Sonde As Sonde)
            Me.ListSondes.Add(Sonde)
        End Sub

        ' Get une Sonde
        Public Function GetSonde(RefSonde As String) As Sonde
            For Each P As Sonde In Me.ListSondes
                If RefSonde = RefSonde Then
                    Return P
                End If
            Next
            Return Nothing
        End Function

        ' Delete une Sonde par référence
        Public Sub DeleteSonde(refsonde As String)
            Dim SondeADelete As Sonde = GetSonde(refsonde)
            If SondeADelete IsNot Nothing Then
                Me.ListSondes.Remove(SondeADelete)
            End If
        End Sub

        ' Mettre à jour une Sonde
        ''' <summary>
        ''' Met à jour une sonde dans la liste  ListSondes.
        ''' </summary>
        Public Sub MettreAJourSonde(NouvelleSonde As Sonde)
            ' Get la sonde à modifier dans  ListSondes
            Dim SondeAModifier As Sonde = GetSonde(NouvelleSonde.RefSonde)

            If SondeAModifier IsNot Nothing Then
                ' Mise à jour des propriétés de la sonde
                SondeAModifier.MaExpansion = NouvelleSonde.MaExpansion
                SondeAModifier.MaResistance = NouvelleSonde.MaResistance
                SondeAModifier.RefSonde = NouvelleSonde.RefSonde
                'SondeAModifier.NomSond = NouvelleSonde.NomSonde
                SondeAModifier.ClassPrecis = NouvelleSonde.ClassPrecis
                SondeAModifier.RefEssai = NouvelleSonde.RefEssai
                SondeAModifier.TypeSonde = NouvelleSonde.TypeSonde
                SondeAModifier.TypeDeformee = NouvelleSonde.TypeDeformee
                SondeAModifier.TypeContrainte = NouvelleSonde.TypeContrainte
                SondeAModifier.Ls = NouvelleSonde.Ls
                SondeAModifier.Lg = NouvelleSonde.Lg
                SondeAModifier.lt = NouvelleSonde.lt
                SondeAModifier.LongInjectePompage = NouvelleSonde.LongInjectePompage
                SondeAModifier.Vs = NouvelleSonde.Vs
                SondeAModifier.Ds = NouvelleSonde.Ds
                SondeAModifier.ClassPrecis = NouvelleSonde.ClassPrecis
                SondeAModifier.EpMembraneGarde = NouvelleSonde.EpMembraneGarde
                SondeAModifier.PrEpMembraneGarde = NouvelleSonde.PrEpMembraneGarde
                SondeAModifier.EpMembraneMesure = NouvelleSonde.EpMembraneMesure
                SondeAModifier.PrEpMembraneMesure = NouvelleSonde.PrEpMembraneMesure
                SondeAModifier.EpTubeFendu = NouvelleSonde.EpTubeFendu
                SondeAModifier.PrEpTubeFendu = NouvelleSonde.PrEpTubeFendu
                SondeAModifier.EpInitMembrane = NouvelleSonde.EpInitMembrane
                SondeAModifier.PrEpInitMembrane = NouvelleSonde.PrEpInitMembrane
                SondeAModifier.PrLong = NouvelleSonde.PrLong
                SondeAModifier.PrDiam = NouvelleSonde.PrDiam
                SondeAModifier.PrP = NouvelleSonde.PrP
                SondeAModifier.PrV = NouvelleSonde.PrV
                SondeAModifier.PrPV = NouvelleSonde.PrPV
                SondeAModifier.PrZ = NouvelleSonde.PrZ
                SondeAModifier.Prt = NouvelleSonde.Prt
                SondeAModifier.Pm = NouvelleSonde.Pm
            End If
        End Sub


        ' ==============================================================================
        ' Gestion de  ListSols
        ' ==============================================================================
        ' Add un sol
        Public Sub AddSol(NouveauSol As Sol)
            Me.ListSols.Add(NouveauSol)
        End Sub

        ' Get un sol
        Public Function GetSol(RefSol As String) As Sol
            For Each S As Sol In Me.ListSols
                If S.RefSol() = RefSol Then
                    Return S
                End If
            Next
            Return Nothing
        End Function

        ' Delete un Sol par référence
        Public Sub DeleteSol(refSol As String)
            Dim SolADelete As Sol = GetSol(refSol)
            If SolADelete IsNot Nothing Then
                Me.ListSols.Remove(SolADelete)
            End If
        End Sub

        ' ==============================================================================
        ' Mettre à jour un Sol
        ' ==============================================================================
        Public Sub MettreAJourSol(NouveauSol As Sol)
            Dim SolAModifier As Sol = GetSol(NouveauSol.RefSol)
            If SolAModifier IsNot Nothing Then
                ' Mise à jour des propriétés de la Sonde
                SolAModifier.RefSol = NouveauSol.RefSol
                'SolAModifier. NomSol=NouveauSol.GetNomSol
                ' ✅ Corrigé : Passer une instance de Sol
                SolAModifier.nomSol = SolAModifier.nomSol ' ou GetNomSol=NouveauSol
                SolAModifier.zoneGeo = NouveauSol.zoneGeo
                SolAModifier.famille = NouveauSol.famille
                SolAModifier.ClasseDuSol = NouveauSol.ClasseDuSol
                SolAModifier.SousClasse = NouveauSol.SousClasse
                SolAModifier.ClasseInférieure = NouveauSol.ClasseInférieure
                SolAModifier.SousClasseInférieure = NouveauSol.SousClasseInférieure
                SolAModifier.nomSolNormalise = NouveauSol.nomSolNormalise
                SolAModifier.Dmax = NouveauSol.Dmax
                SolAModifier.Tamisat50mm = NouveauSol.Tamisat50mm
                SolAModifier.Tamisat2mm = NouveauSol.Tamisat2mm
                SolAModifier.tamisat80microns = NouveauSol.tamisat80microns
                SolAModifier.VBS = NouveauSol.VBS
                SolAModifier.Ip = NouveauSol.Ip
                SolAModifier.Es = NouveauSol.Es
                SolAModifier.Phimu = NouveauSol.Phimu
            End If
        End Sub


        Public Event HasBeenModified()

        ' Constructeur de Chantier
        Public Sub New()
            ' Initialisation des collections avec List(Of T)
            ListForages = New List(Of UnForage)
            ListEssaiForages = New List(Of Essai_Forage)
            ListMesuresForage = New List(Of MesureEssaiForage)
            ListSols = New List(Of Sol)
            ListSondes = New List(Of Sonde)

            ' Initialisation des propriétés par défaut
            FichierChantier = "à remplir"
            RefChantier = "à remplir"
            NomChantier = "Nouveau Chantier"
            DescriptifChantier = "à remplir"
            RefClient = "à remplir"
            Entreprise = "à remplir"
            Adresse = "à remplir"
            Telephone = "à remplir"
            Reference = "à remplir"

            ' Initialisation des autres propriétés
            MyFile = ""
            MyFileTitle = "à remplir"
            DataSetName = "à remplir"
            EventsSupendus = True

            ' ❌ Supprimez cette ligne (référence à Windows Forms)
            '  MyNodeChantier = New TreeNode
        End Sub

        Public Function GetRefChantier()
            GetRefChantier = RefChantier
        End Function

        Public Function GetNomChantier()
            GetNomChantier = NomChantier
        End Function


        Public Function GetDescriptifChantier()
            GetDescriptifChantier = DescriptifChantier
        End Function

        Public Function GetRefClient()
            GetRefClient = RefClient
        End Function

        Public Function GetEntreprise()
            GetEntreprise = Entreprise
        End Function

        Public Function GetAdresse()
            GetAdresse = Adresse
        End Function

        Public Function GetTelephone()
            GetTelephone = Telephone
        End Function

        Public Function GetForagesCount()
            GetForagesCount = ListForages.Count
        End Function

        Public Sub SetRefChantier(ByVal ref As String)
            RefChantier = ref
        End Sub


        Public Sub SetNomChantier(ByVal nom As String)
            NomChantier = nom
        End Sub

        Public Sub SetDescriptifChantier(ByVal descriptif As String)
            DescriptifChantier = descriptif
        End Sub

        Public Sub SetRefClient(ByVal ref As String)
            RefClient = ref
        End Sub

        Public Sub SetEntreprise(ByVal entrep As String)
            Entreprise = entrep
        End Sub

        Public Sub SetAdresse(ByVal adr As String)
            Adresse = adr

            ' Génère un événement indiquant que des modifications ont eu lieu
            If Not EventsSupendus Then
                RaiseEvent HasBeenModified()
            End If
        End Sub

        Public Sub SetTelephone(ByVal tel As String)
            Telephone = tel

            ' Génère un événement indiquant que des modifications ont eu lieu
            If Not EventsSupendus Then
                RaiseEvent HasBeenModified()
            End If
        End Sub

        Public Sub CloseChantier()

            'Call MaskChantier()
            Dim i As Integer
            If ListForages IsNot Nothing Then
                For i = 0 To ListForages.Count - 1
                    ' ListForages(i).CloseForage()
                    ListForages(i) = Nothing
                Next
            End If
            ' ListForages.Count = 0
        End Sub

        Public Sub SupForage(ByVal Ind As Integer)
            Dim J As Integer


            ' Effaçage du forage

            ListForages(Ind) = Nothing

            ' Décalage des forages suivant d'une case
            For J = Ind To ListForages.Count - 1
                ListForages(J) = ListForages(J + 1)
            Next

            ' Redimensionnement du tableau   ListForages
            If ListForages.Count > 1 Then
                'ReDim Preserve  ListForages( ListForages.Count - 1)
                '  ListForages.RemoveAt(  ListForages.Count - 1)
            Else
                'ReDim  ListForages(0)
                '  ListForages.RemoveAt(0)
            End If

            ' Appel de la procédure indiquant que des modifications ont eu lieu
            Call IHaveBeenModified()

        End Sub

        Public Function GetIndexNomForage(ByVal Nom As String) As Integer
            ' Recherche du forage ayant pour référence 'ref' avec arrêt dès que possible
            Dim i As Integer
            i = 0
            GetIndexNomForage = 0
            '    MsgBox "GetIndexForage"
            If Nom = "" Then Exit Function
            Do While ((i < (MyChantier.ListForages.Count) - 1) And (MyChantier.ListForages(i).NomForage <> Nom))
                i = i + 1
            Loop
            GetIndexNomForage = i
        End Function

        Public Function GetIndexRefForage(ByVal ref As String) As Integer
            ' Recherche du forage ayant pour référence 'ref' avec arrêt dès que possible
            Dim i As Integer
            i = 0
            GetIndexRefForage = 0
            '    MsgBox "GetIndexForage"
            If ref = "" Then Exit Function
            Do While ((i < MyChantier.ListForages.Count) And (ListForages(i).GetRefForage <> ref))
                'Do While (i <   ListForages.Count) And (MyChantier.GetForage(i).GetRefForage <> ref)
                i = i + 1
            Loop
            GetIndexRefForage = i
        End Function

        Public Sub SuspendreEvents()
            EventsSupendus = True
        End Sub
        Public Sub RetablirEvents()
            EventsSupendus = False
        End Sub

        ' Création d'un nouveau fichier à partir de MyChantier
        Public Function NouveauFichier(FichierChantier As String) As Boolean
            Dim NomFichierInitial As String
            Dim Racine As String
            NouveauFichier = False
            Racine = AppDomain.CurrentDomain.BaseDirectory
            Racine = System.IO.Path.GetFullPath(System.IO.Path.Combine(Racine, "..\..\..\.."))
            FichierChantier = Racine & "\Chantier\" & FichierChantier & ".mdb"
            'NomFichierInitial = FichierChantierousDossier(FichierChantier, "Chantier", "Ressources", ".mdb")
            Racine = AppDomain.CurrentDomain.BaseDirectory
            Racine = System.IO.Path.GetFullPath(System.IO.Path.Combine(Racine, "..\..\..\.."))
            NomFichierInitial = Racine & "\Ressources\Chantier.mdb"
            Call FileCopy(NomFichierInitial, FichierChantier)
            NouveauFichier = True
        End Function

        '        Public Function EnregistreChantier(FichierChantier As String, ByVal Nouveau As Boolean) As Boolean
        '            On Error GoTo errFind

        '            Dim RowNumber As Integer
        '            Dim Requete, refForage As String
        '            Dim MonModifChantier As DataSet
        '            Dim i, jMax, kMax, NbAcces, NbTable, iTable As Integer
        '            Dim Essai As Essai_Forage
        '            Dim row As DataRow
        '            Dim RowEssai As Essai_Forage
        '            Dim Found As Boolean
        '            Dim refEssais As New Dictionary(Of String, Boolean)

        '            On Error GoTo errFind   ' En cas d'erreur, aller à la section errFind (en fin de fonction)

        '            ' On crée une commanDebuilder pour renvoyer les données à la BD

        '            On Error GoTo errFind

        '            ' Ouverture de la console
        '            ' System.Console.Title = "Debug Console"

        '            ' Ouverture de la connection avec la BD

        '            ' *********************************************************************
        '            ' Enregistrement de la Table "Chantier"
        '            ' *********************************************************************

        '            ''ma requete
        '            ' exemple plasserre.developpez.com/cours/vb-net : strSql = "SELECT FICHEPATIENT.* FROM FICHEPATIENT"
        '            'Requete = "SELECT RefChantier AS  RefChantier, NomChantier AS  NomChantier, DescriptifChantier as  DescriptifChantier, RefClient as  RefClient, Entreprise as  Entreprise, Adresse as  Adresse , Telephone as  Telephone, Reference as  Reference FROM Chantier"
        '            Requete = "SELECT RefChantier , NomChantier , DescriptifChantier , RefClient , Entreprise , Adresse , Telephone , Reference FROM Chantier"

        '            ' Définition de l'AdaptateurChantier

        '            iTable = 0

        '            ' definition de la commande

        '            iTable = 0
        '            ObjetDataConstructionsSitesDb = MonChantier.Tables("Chantier")

        '            ' Définition de l'AdaptateurChantier

        '            'Pour modifier les valeurs changées dans le DataAdapter

        '            columns(0) = MonChantier.Tables("Chantier").Columns("RefChantier")
        '            MonChantier.Tables("Chantier").PrimaryKey = columns

        '            iTable = 0
        '            ObjetDataConstructionsSitesDb = MonChantier.Tables("Chantier")

        '            ' ChantierCount = MonChantier.Tables("Chantier").Rows.Count
        '            'If  ChantierInitCount <  ChantierCount Then
        '            '    ' On ajoute un enregistrement à la Table
        '            'End If

        '            ' Définition de la clef primaire de la Table "Chantier"
        '            Dim columns() As DataColumn
        '            ReDim columns(7)

        '            columns(0) = MonChantier.Tables("Chantier").Columns("RefChantier")
        '            MonChantier.Tables("Leantiers").PrimaryKey = columns

        '            If MonChantier.Tables("Chantier") IsNot Nothing Then
        '                'AdaptateurChantier.Update(MonChantier, "Chantier")
        '                'ChantierInitCount = MonChantier.Tables("Chantier").Rows.Count

        '                '' On vide la Table et on la remplit à nouveau
        '                'MonChantier.Tables("Chantier").Clear()
        '                'AdaptateurChantier.Fill(MonChantier, "Chantier")

        '                ' Mise à jour de MyChantier
        '                If MonChantier.Tables("Chantier").Rows.Count > 0 Then

        '                    MyChantier. RefChantier = MonChantier.Tables("Chantier").Rows(0).Item("RefChantier").ToString

        '                    'AdaptateurChantier.Update(MonChantier, "Chantier")

        '                    '' On vide la Table et on la remplit à nouveau
        '                    'MonChantier.Tables("Chantier").Clear()
        '                    'AdaptateurChantier.Fill(MonChantier, "Chantier")
        '                End If

        '                MsgBox("Update -Chantier- successful")
        '            End If
        '            ' *********************************************************************
        '            ' Enregistrement de la Table "LesForages"
        '            ' *********************************************************************

        '            'ma requete
        '            'Requete = "SELECT RefChantier AS  RefChantier, refForage as  refForage, NumeroForage as  NumeroForage, NomForage as  NomForage, " _
        '            '       & "dateForage as  dateForage, materiel as  materiel, outil as  outil, abscisseX as  abscisseX, ordonneeY as  ordonneeY, altitudeZ as  altitudeZ, " _
        '            '       & "coteInit as  coteInit, coteFinale as  coteFinale FROM LesForages"
        '            Requete = "SELECT RefChantier , refForage , NumeroForage , NomForage , " &
        '                "dateForage , materiel , outil , abscisseX , ordonneeY , altitudeZ , " &
        '                "coteInit , coteFinale  FROM LesForages"

        '            iTable = 1
        '            'definition de la commande

        '            ' Définition de l'AdaptateurChantier

        '            ' Définition de l'AdaptateurChantier

        '            ' Définition de la clef primaire de la Table "LesForages"
        '            ReDim columns(0)

        '            columns(0) = MonChantier.Tables("LesForages").Columns("refForage")
        '            MonChantier.Tables("LesForages").PrimaryKey = columns

        '            '' Remise à jour de la Table "LesForages"
        '            'FrmForage.UpDateLesForages(MyChantier.refForage)

        '            'Pour modifier les valeurs changées dans le DataAdapter

        '            ' Adaptation du fichier Accès à la dimension de la Table
        '            NbAcces = MonChantier.Tables("LesForages").Rows.Count


        '            ' Mise à jour de la Base de données Access 
        '            iTable = 1
        '            ObjetDataLesForages = MonChantier.Tables("LesForages")

        '            For Each row In MonChantier.Tables("LesForages").Rows
        '                Debug.WriteLine("Row State: " & row.RowState.ToString())
        '            Next

        '            If MonChantier.Tables("LesForages") IsNot Nothing Then
        '                ' ListForages.Count = MonChantier.Tables("LesForages").Rows.Count
        '                'If  ForageInitCount <  ListForages.Count Then
        '                ' On ajoute un enregistrement à la Table
        '                'End If

        '                '' Définition de la clef primaire de la Table "LesForages"
        '                'columns(0) = New DataColumn
        '                'columns(0) = MonChantier.Tables("LesForages").Columns("refForage")
        '                'MonChantier.Tables("LesForages").PrimaryKey = columns

        '                ' Mettre à jour la base de données
        '                'AdaptateurChantier.Update(MonChantier, "LesForages")
        '                'MsgBox("Update -LesForages- successful")

        '                '' Recharger la table après la mise à jour
        '                'MonChantier.Tables("LesForages").Clear()
        '                'AdaptateurChantier.Fill(MonChantier, "LesForages")
        '            End If

        '            ' *********************************************************************
        '            ' Enregistrement de la Table "LesEssaiForage"
        '            ' *********************************************************************
        '            iTable = 2
        '            ObjetDataEssai = MonChantier.Tables("LesEssaiForage")

        '            ' Mise à jour de la Table "LesEssaiForage"
        '            ''ma requete

        '            'Requete = "SELECT  RefChantier,  refForage, refEssai, refSonde, refEssaiResistancePropre, refEssaiExpansionPropre, refEssaiPerteDeCharge, refSol, Enregistreur, Operateur, VolSonde, ClassPrecis, PrecisVolSonde, nomEssai, dateEssai, heureEssai, difPresEauAir, hauteurCpv, " _
        '            '   & "presP0, presFluage, presLimite, presLimiteNf, poidsVol, poidsVolDejauge, coefPoisson, modPressio, modPressioNf, modElastique, modElastiqueNf, cohesion, frottement, frottementintergranulaire, " _
        '            '   & "U0, profNappe, profSonde, coteZeroGeomeca FROM LesEssaiForage"
        '            Requete = "SELECT RefChantier, refForage, refEssai, refSonde, refEssaiResistancePropre, refEssaiExpansionPropre, refEssaiPerteDeCharge, refSol, Enregistreur, Operateur, VolSonde, ClassPrecis, PrecisVolSonde, nomEssai, dateEssai, heureEssai, difPresEauAir, hauteurCpv, " &
        '                    "presP0, presFluage, presLimite, presLimiteNf, poidsVol, poidsVolDejauge, coefPoisson, modPressio, modPressioNf, modElastique, modElastiqueNf, cohesion, frottement, frottementintergranulaire, " &
        '                    "U0, profNappe, profSonde, coteZeroGeomeca FROM LesEssaiForage"

        '            iTable = 2
        '            ' Vérification de la Table
        '            With MonChantier.Tables("LesEssaiForage")
        '                For i = 0 To .Rows.Count - 1

        '                    row = MonChantier.Tables("LesEssaiForage").Rows(i)
        '                    'Debug.WriteLine("refEssai = " & row("refEssai").ToString)
        '                    'Debug.WriteLine("RefChantier = " & row("RefChantier").ToString)
        '                    'Debug.WriteLine("refForage = " & row("refForage").ToString)
        '                    'Debug.WriteLine("refSonde = " & row("refSonde").ToString)
        '                    'Debug.WriteLine("refEssaiResistancePropre = " & row("refEssaiResistancePropre").ToString)
        '                    'Debug.WriteLine("refEssaiExpansionPropre = " & row("refEssaiExpansionPropre").ToString)
        '                    'Debug.WriteLine("refEssaiPerteDeCharge = " & row("refEssaiPerteDeCharge").ToString)
        '                    'Debug.WriteLine("refSol = " & row("refSol").ToString)
        '                    'Debug.WriteLine("Enregistreur = " & row("Enregistreur").ToString)
        '                    'Debug.WriteLine("Operateur = " & row("Operateur").ToString)
        '                    'Debug.WriteLine("VolSonde = " & row("VolSonde").ToString)
        '                    'Debug.WriteLine("ClassPrecis = " & row("ClassPrecis").ToString)
        '                    'Debug.WriteLine("PrecisVolSonde = " & row("PrecisVolSonde").ToString)
        '                    'Debug.WriteLine("dateEssai = " & row("dateEssai").ToString)
        '                    'Debug.WriteLine("heureEssai = " & row("heureEssai").ToString)
        '                    'Debug.WriteLine("difPresEauAir = " & row("difPresEauAir").ToString)
        '                    'Debug.WriteLine("hauteurCpv = " & row("hauteurCpv").ToString)
        '                    'Debug.WriteLine("presP0 = " & row("presP0").ToString)
        '                    'Debug.WriteLine("presFluage = " & row("presFluage").ToString)
        '                    'Debug.WriteLine("presLimite = " & row("presLimite").ToString)
        '                    'Debug.WriteLine("presLimiteNf = " & row("presLimiteNf").ToString)
        '                    'Debug.WriteLine("presLimiteTheo = " & row("presLimiteTheo").ToString)
        '                    'Debug.WriteLine("PrecisVolume = " & row("PrecisVolume").ToString)
        '                    'Debug.WriteLine("PrecisPression = " & row("PrecisPression").ToString)
        '                    'Debug.WriteLine("poidsVolDejauge = " & row("poidsVolDejauge").ToString)
        '                    'Debug.WriteLine("coefPoisson = " & row("coefPoisson").ToString)
        '                    'Debug.WriteLine("modPressio = " & row("modPressio").ToString)
        '                    'Debug.WriteLine("modPressioNf = " & row("modElastique").ToString)
        '                    'Debug.WriteLine("modElastique = " & row("refEssai").ToString)
        '                    'Debug.WriteLine("modElastiqueNf = " & row("modElastiqueNf").ToString)
        '                    'Debug.WriteLine("cohesion = " & row("cohesion").ToString)
        '                    'Debug.WriteLine("frottement = " & row("frottement").ToString)
        '                    'Debug.WriteLine("frottementintergranulaire = " & row("frottementintergranulaire").ToString)
        '                    'Debug.WriteLine("U0 = " & row("U0").ToString)
        '                    'Debug.WriteLine("profNappe = " & row("profNappe").ToString)
        '                    'Debug.WriteLine("profSonde = " & row("profSonde").ToString)
        '                    'Debug.WriteLine("coteZeroGeomeca = " & row("coteZeroGeomeca").ToString)
        '                Next i
        '            End With

        '            'definition de la commande

        '            ' Définition de l'AdaptateurChantier

        '            'definition de la commande

        '            ' Définition de l'AdaptateurChantier

        '            ' Définition de l'AdaptateurChantier

        '            ' Définition de la clef primaire de la Table "LesEssaiForage"
        '            ReDim columns(11)
        '            columns(0) = New DataColumn
        '            columns(0) = MonChantier.Tables("LesEssaiForage").Columns(2)
        '            MonChantier.Tables("LesEssaiForage").PrimaryKey = columns

        '            '' Remise à jour de la Table "LesEssaiForage"
        '            'FrmForage.UpDateLesForages(MyChantier.refForage)

        '            'Pour modifier les valeurs changées dans le DataAdapter

        '            ' Adaptation du fichier Accès à la dimension de la Table
        '            NbAcces = MonChantier.Tables("LesEssaiForage").Rows.Count

        '            MsgBox("Update -LesEssaiForage- successful")
        '            ' EssaiInitCount = MonChantier.Tables("LesEssaiForage").Rows.Count


        '            ' Mise à jour de la Base de données Access 
        '            iTable = 1
        '            ObjetDataLesForages = MonChantier.Tables("LesEssaiForage")

        '            If MonChantier.Tables("LesEssaiForage") IsNot Nothing Then
        '                ' ListForages.Count = MonChantier.Tables("LesEssaiForage").Rows.Count
        '                'If  ForageInitCount <  ListForages.Count Then
        '                '    ' On ajoute un enregistrement à la Table
        '                'End If

        '                ' Définition de la clef primaire de la Table "LesEssaiForage"
        '                columns(0) = New DataColumn
        '                columns(0) = MonChantier.Tables("LesEssaiForage").Columns("refEssai")
        '                MonChantier.Tables("LesEssaiForage").PrimaryKey = columns

        '                '' On vide la Table et on la remplit à nouveau
        '                'MonChantier.Tables("LesEssaiForage").Clear()
        '                'AdaptateurChantier.Fill(MonChantier, "LesEssaiForage")

        '                'AdaptateurChantier.Update(MonChantier, "LesEssaiForage")
        '                'MsgBox("Update -LesEssaiForage- successful")
        '                'ForageInitCount = MonChantier.Tables("LesEssaiForage").Rows.Count

        '                '' On vide la Table et on la remplit à nouveau
        '                'MonChantier.Tables("LesEssaiForage").Clear()
        '                'AdaptateurChantier.Fill(MonChantier, "LesEssaiForage")
        '            End If


        '            ' *********************************************************************
        '            ' Enregistrement de la Table "LesMesuresForage"
        '            ' *********************************************************************

        '            With MonChantier.Tables("LesMesuresForage")
        '                For i = 0 To .Rows.Count - 1

        '                    row = MonChantier.Tables("LesMesuresForage").Rows(i)
        '                    'Debug.WriteLine("refEssai = " & row("refEssai").ToString)
        '                    'Debug.WriteLine("indiceMesure = " & row("indiceMesure").ToString)
        '                    'Debug.WriteLine("pression = " & row("pression").ToString)
        '                    'Debug.WriteLine("volume15 = " & row("volume15").ToString)
        '                    'Debug.WriteLine("volume30 = " & row("volume30").ToString)
        '                    'Debug.WriteLine("volume60 = " & row("volume60").ToString)
        '                    'Debug.WriteLine("contrainteRadiale = " & row("contrainteRadiale").ToString)
        '                    'Debug.WriteLine("contrainteVerticale = " & row("contrainteVerticale").ToString)
        '                    'Debug.WriteLine("deformation = " & row("deformation").ToString)
        '                    'Debug.WriteLine("PNF = " & row("PNF").ToString)
        '                    'Debug.WriteLine("VNF = " & row("VNF").ToString)

        '                Next i
        '            End With

        '            ' Lecture des mesures de l'essai
        '            Requete = "SELECT Ind, refEssai, indiceMesure, pression, volume15, volume30, volume60, contrainteRadiale, contrainteVerticale, deformation, PNF, VNF, Qi, Pi, Qp, Pp FROM LesMesuresForage"

        '            iTable = 3
        '            'definition de la commande
        '            'AdaptateurChantier.SelectCommand = Commande

        '            ' Définition de l'AdaptateurChantier

        '            '' Remise à jour de la Table "LesMesuresForage"
        '            'FrmEssai.UpDateLesMesuresForages(MyEssaiForage.RefEssai)

        '            ' 1. Définition de la clef primaire de la Table "LesMesuresForage" une seule fois
        '            ReDim columns(35)
        '            columns(0) = New DataColumn

        '            columns(0) = MonChantier.Tables("LesMesuresForage").Columns("Ind") ' Exemple : colonne "Ind" comme clé primaire
        '            MonChantier.Tables("LesMesuresForage").PrimaryKey = columns

        '            ''Pour modifier les valeurs changées dans le DataAdapter

        '            ' 2. Créer l'OleDbCommandBuilder et l'adaptateur

        '            If MonChantier.Tables("LesMesuresForage") IsNot Nothing Then

        '                ' Adaptation du fichier Accès à la dimension de la Table
        '                NbAcces = MonChantier.Tables("LesMesuresForage").Rows.Count

        '                'AdaptateurChantier.AcceptChangesDuringUpdate = True

        '                '' Mise à jour de la Base de données Access 
        '                'iTable = 3
        '                'ObjetDataMesures = MonChantier.Tables("LesMesuresForage")

        '                '' 3. Mettre à jour la base de données AVANT de vider ou recharger
        '                'AdaptateurChantier.Update(MonChantier, "LesMesuresForage")

        '                ' Mesures.count = MonChantier.Tables("LesMesuresForage").Rows.Count
        '                'If  MesureInitCount <   Mesures.count Then
        '                '    ' On ajoute un enregistrement à la Table
        '                'End If


        '                'AdaptateurChantier.Update(MonChantier, "LesMesuresForage")
        '                'MsgBox("Update -LesMesuresForage- successful")
        '                'MesureInitCount = MonChantier.Tables("LesMesuresForage").Rows.Count


        '                'AdaptateurChantier.Fill(MonChantier, "LesMesuresForage")

        '                ' 4. Optionnel : recharger la table après la mise à jour
        '                MonChantier.Tables("LesMesuresForage").Clear()
        '                'AdaptateurChantier.Fill(MonChantier, "LesMesuresForage")

        '                'AdaptateurChantier.Update(MonChantier, "LesMesuresForage")
        '                'MsgBox("Update -LesMesuresForage- successful")
        '                ' MesureInitCount = MonChantier.Tables("LesMesuresForage").Rows.Count

        '                ''MonChantier.Tables(3).Clear()
        '                ''AdaptateurChantier.Fill(MonChantier, "LesMesuresForage")

        '                '' On vide la Table et on la remplit à nouveau
        '                'MonChantier.Tables("LesMesuresForage").Clear()
        '                'AdaptateurChantier.Fill(MonChantier, "LesMesuresForage")
        '            End If

        '             IsSaved = True
        '            EnregistreChantier = True


        '            RaiseEvent HasBeenModified()
        '            Exit Function

        'errFind:

        '            ' En cas d'erreur on édite la Table
        '            EnregistreChantier = False
        '            MsgBox(Err.Description)
        '            'Dim Message As String
        '            'Debug.Print(Message)
        '            ''MsgBox(Erreur.Message)
        '            'Select Case iTable
        '            '    'Case 0 : FrmTable = MyChantier.
        '            '    Case 1 : FrmTable = MyChantier.  ListForages
        '            '    Case 2
        '            'End Select
        '            'FrmTable = New FrmTable
        '            'FrmTable.ShowDialog()
        '        End Function

        'Public Sub New()
        '    ' Enregistrement de la référence du Chantier auprès de sa feuille
        '    'Call MyFenetreChantier.SetMyChantier(Me)
        '    ' MyChantier = Me

        '     NomChantier = "Nouveau Chantier"
        '     RefChantier = "à remplir"
        '     DescriptifChantier = "à remplir"
        '     RefClient = "à remplir"
        '     Entreprise = "à remplir"
        '     Adresse = "à remplir"
        '     Telephone = "à remplir"
        '    IsSaved = True
        '    MyFile = ""
        '    MyFileTitle = "Chantier"

        'End Sub



        'Public Sub SelectMyNode()
        '    MyNodeChantier.Checked = True
        'End Sub

        'Public Function GiveMeANewRefForage()
        '    ' Détermination d'une nouvelle référence pour un Forage
        '    Dim k As Integer

        '    '    MsgBox "GiveMeANewRefForage"

        '    k = 1

        '    Do While Not MyChantier.IsRefUnique(" refForage " & k)
        '        k = k + 1
        '    Loop
        '    GiveMeANewRefForage = " refForage " & k

        'End Function


    End Class



End Namespace

