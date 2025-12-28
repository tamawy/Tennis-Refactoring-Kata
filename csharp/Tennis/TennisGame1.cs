using System;

namespace Tennis
{
    public class TennisGame1(string player1Name, string player2Name) : ITennisGame
    {
        private int _mScore1 = 0;
        private int _mScore2 = 0;

        public void WonPoint(string playerName)
        {
            if (IsPlayerOne(playerName))
                AddPointToPlayerOne();
            else
                AddPointToPlayerTwo();
        }

        private int AddPointToPlayerTwo()
        {
            return _mScore2 += 1;
        }

        private int AddPointToPlayerOne()
        {
            return _mScore1 += 1;
        }

        private static bool IsPlayerOne(string playerName)
        {
            return playerName == "player1";
        }

        public string GetScore()
        {
            var score = "";
            if (IsScoreEqual())
                return GetEqualScore();
            if (IsEndGame())
                return GetEndGameScore();
            return GetNormalScore(score);
        }

        private string GetNormalScore(string score)
        {
            return $"{GetNormalScoreBeforeDeuce(_mScore1)}-{GetNormalScoreBeforeDeuce(_mScore2)}";
        }

        private static string GetNormalScoreBeforeDeuce(int score)
        {
            return score switch
            {
                0 => "Love",
                1 => "Fifteen",
                2 => "Thirty",
                3 => "Forty",
                _ => throw new ArgumentOutOfRangeException(nameof(score), score, null)
            };
        }

        private string GetEndGameScore()
        {
            var leadingPlayer = GetLeadingPlayer();
            var diffScore = Math.Abs(_mScore1 - _mScore2);
            var score = GetDiffScoreAsString(diffScore);
            return $"{score} {leadingPlayer}";
        }

        private static string GetDiffScoreAsString(int diffScore)
        {
            return diffScore switch
            {
                1 => "Advantage",
                >= 2 => "Win for",
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private string GetLeadingPlayer()
        {
            var minusResult = _mScore1 - _mScore2;
            return minusResult > 0 ? "player1" :  "player2";
        }

        private bool IsEndGame()
        {
            return _mScore1 >= 4 || _mScore2 >= 4;
        }

        private string GetEqualScore()
        {
            return _mScore1 switch
            {
                0 => "Love-All",
                1 => "Fifteen-All",
                2 => "Thirty-All",
                _ => "Deuce"
            };
        }

        private bool IsScoreEqual()
        {
            return _mScore1 == _mScore2;
        }
    }
}

