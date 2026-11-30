Imports System

Public Class SortedDeck

    ' Arrays met alle mogelijke kaartkleuren en kaartwaarden, dit is iets gemakkelijker dan de lijst aanmaken bij de module program, je kan hiet ook de index geven
    Private strSuits As String() = {"Harten", "Ruiten", "Schoppen", "Klaveren"}
    Private strValues As String() = {"2", "3", "4", "5", "6", "7", "8", "9", "10", "Boer", "Dame", "Heer", "Aas"}

    ' Houdt bij welke kaart momenteel aan de beurt is.
    Private intCurrentSuit As Integer = 0
    Private intCurrentValue As Integer = 0

    'als alle kaarten getrokken zijn word deze true, omdat je deck dan leeg is
    Private blnDeckEmpty As Boolean = False

    ' Toont de volgende kaart in het deck
    Public Sub ShowNextCard()

        ' Controleer of er nog kaarten over zijn
        If blnDeckEmpty Then
            Console.WriteLine("Geen kaarten meer in het deck!")
            Return
        End If

        ' Toon de huidige kaart met de bijbehorende kleur'
        Console.WriteLine(strValues(intCurrentValue) & " van " & strSuits(intCurrentSuit))

        ' Ga naar de volgende kaart
        IncrementCard()

    End Sub

    ' Verhoogt de kaartwaarde en gaat indien nodig naar de volgende kleur
    Private Sub IncrementCard()

        intCurrentValue += 1

        ' Als alle waarden van deze kleur gebruikt zijn, begin opnieuw bij de eerste waarde
        If intCurrentValue >= strValues.Length Then

            intCurrentValue = 0
            intCurrentSuit += 1

            ' Controleer of alle kaartkleuren gebruikt zijn
            If intCurrentSuit >= strSuits.Length Then
                blnDeckEmpty = True
            End If

        End If

    End Sub

End Class


Module Program

    Sub Main(args As String())

        ' Maak een nieuw deck aan
        Dim myDeck As New SortedDeck()

        ' Trek x keer een kaart.
        ' als alle kaarten op zijn en je probeert een nieuwe kaart te trekken dan gaat dat niet en dan krijg je een foutmelding
        Console.WriteLine("De getrokken kaarten zijn:")

        For i As Integer = 1 To 77
            myDeck.ShowNextCard()
        Next


    End Sub

End Module