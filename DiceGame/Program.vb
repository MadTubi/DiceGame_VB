Imports System

Module Program
    Sub Main(args As String())
        'variables
        Dim playerOne As String
        Dim playerTwo As String

        Console.WriteLine("~~Welcome to Crazy Dice~~")
        Console.WriteLine("Rules:" & vbCrLf &
                          "1. Two players roll a set of dice to get 50 points" & vbCrLf &
                          "2. Getting doubles gives you 5 extra points!")

        'Get players' names
        Console.Write("Enter your name player one: ")
        playerOne = Console.ReadLine()

        Console.Write("Enter your name player two: ")
        playerTwo = Console.ReadLine()

        Console.WriteLine("--- LET THE GAME BEGIN ---")
        PlayGame(playerOne, playerTwo)
    End Sub

    Sub PlayGame(ByRef ply1Name As String, ByRef ply2Name As String)
        Dim playerOnePoints As Integer = 0, playerOneTurns As Integer = 0
        Dim playerTwoPoints As Integer = 0, playerTwoTurns As Integer = 0
        Dim rand As New Random()
        Dim targetScore As Integer = 50

        Do
            ' Player 1 turn
            PlayersTurn(ply1Name, playerOnePoints, playerOneTurns, playerTwoPoints, playerTwoTurns, rand, targetScore)
            If playerOnePoints >= targetScore Then Exit Do

            ' Player 2 turn
            PlayersTurn(ply2Name, playerTwoPoints, playerTwoTurns, playerOnePoints, playerOneTurns, rand, targetScore)
            If playerTwoPoints >= targetScore Then Exit Do
        Loop

        ' Final stats
        Console.WriteLine(vbCrLf & "GAME OVER!")
        Console.WriteLine($"{ply1Name}'s Stats: Points = {playerOnePoints}, Turns = {playerOneTurns}")
        Console.WriteLine($"{ply2Name}'s Stats: Points = {playerTwoPoints}, Turns = {playerTwoTurns}")
    End Sub

    Function rollDice(ByRef rand As Random) As Integer
        Dim dice1 = rand.Next(1, 7)
        Dim dice2 = rand.Next(1, 7)
        Dim total = dice1 + dice2
        Console.WriteLine($"You rolled {dice1} and {dice2}. Total: {total}")
        If dice1 = dice2 Then
            Console.WriteLine("Double! Extra 5 points added!")
            total += 5
        End If
        Return total
    End Function

    Sub viewScore(ByVal ply1Points, ByVal ply1Turns, ByVal ply2Points, ByVal ply2Turns)
        Console.WriteLine("-- Player One's Stats --")
        Console.WriteLine($"Points: {ply1Points}, Turns: {ply1Turns}")
        Console.WriteLine("-- Player Two's Stats --")
        Console.WriteLine($"Points: {ply2Points}, Turns: {ply2Turns}")
    End Sub

    Sub PlayersTurn(ByRef playerName As String, ByRef playerPoints As Integer, ByRef playerTurns As Integer,
                    ByRef otherPlayerPoints As Integer, ByRef otherPlayerTurns As Integer, ByRef rand As Random,
                    ByVal targetScore As Integer)

        Dim menu As String = "1. Roll Dice" & vbCrLf & "2. View Score" & vbCrLf & "3. Reset Game" & vbCrLf & "4. Exit"
        Dim choiceStr As String, choice As Integer

        Console.WriteLine(vbCrLf & $"{playerName}, it is your turn!")
        Console.WriteLine(menu)

        Do
            choiceStr = Console.ReadLine()
            If Integer.TryParse(choiceStr, choice) AndAlso choice >= 1 AndAlso choice <= 4 Then
                Exit Do
            Else
                Console.WriteLine("Invalid choice! Enter a number 1-4.")
            End If
        Loop

        Select Case choice
            Case 1 ' Roll Dice
                playerPoints += rollDice(rand)
                playerTurns += 1
                If playerPoints >= targetScore Then
                    Console.WriteLine($"{playerName} wins the game with {playerPoints} points!")
                End If

            Case 2 ' View Score
                viewScore(playerPoints, playerTurns, otherPlayerPoints, otherPlayerTurns)

            Case 3 ' Reset Game
                Console.WriteLine("ARE YOU SURE YOU WISH TO RESET THE GAME? Type 'RESET'")
                Dim resetInput As String
                Do
                    resetInput = Console.ReadLine().ToUpper()
                Loop While resetInput <> "RESET"

                playerPoints = 0 : playerTurns = 0
                otherPlayerPoints = 0 : otherPlayerTurns = 0
                Console.WriteLine("Game has been RESET!")

            Case 4 ' Exit
                Console.WriteLine("ARE YOU SURE YOU WISH TO EXIT? Type 'EXIT'")
                Dim exitInput As String
                Do
                    exitInput = Console.ReadLine().ToUpper()
                Loop While exitInput <> "EXIT"

                Environment.Exit(0) ' Immediately exit the program
        End Select
    End Sub
End Module