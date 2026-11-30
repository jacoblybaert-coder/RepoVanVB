
Imports System

' Basisklasse voor alle organismen
Public MustInherit Class Organisme

    Private strNaam As String
    Private dblLeeftijdInDagen As Double

    Public Sub New(Naam As String, LeeftijdInDagen As Double)

        ' Controleer of de naam geldig is
        If Naam = "" Then
            Console.WriteLine("Naam mag niet leeg zijn")
            Me.strNaam = "Onbekend"
        Else
            Me.strNaam = Naam
        End If

        ' Controleer of de leeftijd niet negatief is
        If LeeftijdInDagen < 0 Then
            Console.WriteLine("Geef een geldige leeftijd")
            Me.dblLeeftijdInDagen = 0
        Else
            Me.dblLeeftijdInDagen = LeeftijdInDagen
        End If

    End Sub

    ' Geeft de naam van het organisme terug
    Public ReadOnly Property Naam As String
        Get
            Return strNaam
        End Get
    End Property

    ' Geeft de leeftijd terug in de juiste tijdseenheid en je kan het lezen als tekst, omdat het public is kan je het ook printen in de main
    Public ReadOnly Property LeeftijdAlsTekst As String
        Get
            Return GeefLeeftijd()
        End Get
    End Property

    ' Elke afgeleide klasse moet Groei zelf implementeren
    Public MustOverride Sub Groei()

    ' Berekent hoe de leeftijd weergegeven moet worden
    Protected Function GeefLeeftijd() As String

        If dblLeeftijdInDagen < 30 Then

            Return dblLeeftijdInDagen & " dagen"

        ElseIf dblLeeftijdInDagen < 365 Then

            Return dblLeeftijdInDagen / 7 & " weken"

        Else

            Return dblLeeftijdInDagen / 365 & " jaren"

        End If

    End Function

End Class


' Plant erft over van Organisme
Public Class Plant
    Inherits Organisme

    Protected dblHoogte As Double

    Public Sub New(Naam As String, LeeftijdInDagen As Double, Hoogte As Double)

        MyBase.New(Naam, LeeftijdInDagen)

        ' Controleer of de hoogte geldig is
        If Hoogte < 0 Then
            Console.WriteLine("De hoogte kan niet negatief zijn")
            Me.dblHoogte = 0
        Else
            Me.dblHoogte = Hoogte
        End If

    End Sub

    ' Een plant groeit 1 millimeter per aanroep
    Public Overrides Sub Groei()

        dblHoogte += 0.001

        Console.WriteLine(Naam & " is gegroeid, het is nu: " & dblHoogte & " meter hoog.")

    End Sub

    ' Laat de plant fotosynthese uitvoeren
    Public Sub FotoSynthese()

        Console.WriteLine(Naam & " is bezig met fotosynthese!")

    End Sub

End Class


' Boom erft over van Plant
Public Class Boom
    Inherits Plant

    Private strTypeBlad As String

    Public Sub New(Naam As String, LeeftijdInDagen As Double, Hoogte As Double, TypeBlad As String)

        MyBase.New(Naam, LeeftijdInDagen, Hoogte)

        ' Controleer of het type blad geldig is
        If TypeBlad = "" Then
            Console.WriteLine("Geef een geldig type blad")
            Me.strTypeBlad = "Onbekend"
        Else
            Me.strTypeBlad = TypeBlad
        End If

    End Sub

    ' Geeft het type blad terug
    Public ReadOnly Property TypeBlad As String
        Get
            Return strTypeBlad
        End Get
    End Property

    ' Een boom groeit 2 millimeter per aanroep
    Public Overrides Sub Groei()

        dblHoogte += 0.002

        Console.WriteLine(Naam & " is gegroeid met type blad: " & TypeBlad)

        Console.WriteLine("De nieuwe hoogte van de boom is: " & dblHoogte & " meter.")

    End Sub

End Class


' Dier erft over van Organisme
Public MustInherit Class Dier
    Inherits Organisme

    Protected strGeluid As String

    Public Sub New(Naam As String, LeeftijdInDagen As Double, Geluid As String)

        MyBase.New(Naam, LeeftijdInDagen)

        ' Controleer of het geluid geldig is
        If Geluid = "" Then
            Console.WriteLine("Geef een geluid")
            Me.strGeluid = "Onbekend"
        Else
            Me.strGeluid = Geluid
        End If

    End Sub

    ' Geeft het geluid van het dier terug
    Public ReadOnly Property Geluid As String
        Get
            Return strGeluid
        End Get
    End Property

    ' Een dier groeit op een unieke manier
    Public Overrides Sub Groei()

        Console.WriteLine(Naam & " is gegroeid, op een unieke dierlijke manier.")

    End Sub

    ' Elke klasse die van Dier erft, moet MaakGeluid implementeren
    Public MustOverride Sub MaakGeluid()

End Class


' Vogel erft over van Dier
Public Class Vogel
    Inherits Dier

    Private dblSpanwijdte As Double

    Public Sub New(Naam As String, LeeftijdInDagen As Double, Geluid As String, Spanwijdte As Double)

        MyBase.New(Naam, LeeftijdInDagen, Geluid)

        ' Controleer of de spanwijdte geldig is
        If Spanwijdte < 0 Then
            Console.WriteLine("Spanwijdte mag niet negatief zijn")
            Me.dblSpanwijdte = 0
        Else
            Me.dblSpanwijdte = Spanwijdte
        End If

    End Sub

    ' Geeft de spanwijdte van de vogel terug
    Public ReadOnly Property Spanwijdte As Double
        Get
            Return dblSpanwijdte
        End Get
    End Property

    ' Implementeert de abstracte methode uit Dier
    Public Overrides Sub MaakGeluid()

        Console.WriteLine(Naam & " met vleugelspanwijdte: " & dblSpanwijdte & " meter zingt: " & Geluid)

    End Sub

End Class


Module Program

    Sub Main(args As String())

        ' Maak een plant aan met naam, leeftijd in dagen en hoogte
        Dim objBlauweKorenbloem As New Plant("Blauwe Korenbloem", 0.1 * 365, 0.05 / 100)

        ' Maak een boom aan met naam, leeftijd in dagen, hoogte en type blad
        Dim objEik As New Boom("Eik", 50 * 365, 15, "Eivormig")

        ' Maak een vogel aan met naam, leeftijd in dagen, geluid en spanwijdte
        Dim objAdelaar As New Vogel("Zeearend", 5 * 365, "Krijs", 2)

        ' Laat de boom groeien en voer fotosynthese uit
        objEik.Groei()
        Console.WriteLine("Boom is zo oud: " & objEik.LeeftijdAlsTekst)
        objEik.FotoSynthese()

        Console.WriteLine("---")

        ' Laat de plant groeien en voer fotosynthese uit
        objBlauweKorenbloem.Groei()
        Console.WriteLine("Plant is zo oud: " & objBlauweKorenbloem.LeeftijdAlsTekst)
        objBlauweKorenbloem.FotoSynthese()

        Console.WriteLine("---")

        ' Laat het dier groeien en maak het geluid
        objAdelaar.Groei()
        Console.WriteLine("Dier is zo oud: " & objAdelaar.LeeftijdAlsTekst)
        objAdelaar.MaakGeluid()

        Console.WriteLine("---")


    End Sub

End Module
