
using System;
using System.Collections.Generic;
using System.Linq;

namespace ConnectFour;

public class GameState
{
    static GameState()
    {
        CalculateWinningPlaces();
    }

    public enum WinState
    {
        No_Winner = 0,
        Player1_Wins = 1,
        Player2_Wins = 2,
        Tie = 3
    }

    // Player 1 starts first.
    public int PlayerTurn => TheBoard.Count(x => x != 0) % 2 + 1;

    // Total number of moves played.
    public int CurrentTurn => TheBoard.Count(x => x != 0);

    public static readonly List<int[]> WinningPlaces = new();

    public List<int[]> GetWinningPositions()
    {
    return WinningPlaces;
    }

    public static void CalculateWinningPlaces()
    {
        WinningPlaces.Clear();

        // Horizontal winning combinations
        for (int row = 0; row < 6; row++)
        {
            int rowStart = row * 7;

            for (int col = 0; col < 4; col++)
            {
                int position = rowStart + col;

                WinningPlaces.Add(new[]
                {
                    position,
                    position + 1,
                    position + 2,
                    position + 3
                });
            }
        }

        // Vertical winning combinations
        for (int col = 0; col < 7; col++)
        {
            for (int row = 0; row < 3; row++)
            {
                int position = row * 7 + col;

                WinningPlaces.Add(new[]
                {
                    position,
                    position + 7,
                    position + 14,
                    position + 21
                });
            }
        }

        // Forward slash diagonal (/)
        for (int row = 3; row < 6; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int position = row * 7 + col;

                WinningPlaces.Add(new[]
                {
                    position,
                    position - 6,
                    position - 12,
                    position - 18
                });
            }
        }

        // Backslash diagonal (\)
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int position = row * 7 + col;

                WinningPlaces.Add(new[]
                {
                    position,
                    position + 8,
                    position + 16,
                    position + 24
                });
            }
        }
    }

    public WinState CheckForWin()
    {
        if (CurrentTurn < 7)
            return WinState.No_Winner;

        foreach (var scenario in WinningPlaces)
        {
            int firstPosition = TheBoard[scenario[0]];

            if (firstPosition == 0)
                continue;

            if (firstPosition == TheBoard[scenario[1]] &&
                firstPosition == TheBoard[scenario[2]] &&
                firstPosition == TheBoard[scenario[3]])
            {
                return (WinState)firstPosition;
            }
        }

        if (CurrentTurn == 42)
            return WinState.Tie;

        return WinState.No_Winner;
    }

    public byte PlayPiece(int column)
    {
        if (CheckForWin() != WinState.No_Winner)
            throw new ArgumentException("Game is over");

        if (column < 0 || column >= 7)
            throw new ArgumentException("Invalid column");

        // Find the lowest available position in the selected column.
        int landingSpot = -1;

        for (int row = 5; row >= 0; row--)
        {
            int position = row * 7 + column;

            if (TheBoard[position] == 0)
            {
                landingSpot = position;
                break;
            }
        }

        if (landingSpot == -1)
            throw new ArgumentException("Column is full");

        TheBoard[landingSpot] = PlayerTurn;

        return ConvertLandingSpotToRow(landingSpot);
    }

    public List<int> TheBoard { get; private set; } =
        new List<int>(new int[42]);

    public void ResetBoard()
    {
        TheBoard = new List<int>(new int[42]);
    }

    private byte ConvertLandingSpotToRow(int landingSpot)
    {
        return (byte)(Math.Floor(landingSpot / 7m) + 1);
    }
}
