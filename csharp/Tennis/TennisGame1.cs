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
            else
            {
                for (var i = 1; i < 3; i++)
                {
                    var tempScore = 0;
                    if (i == 1) tempScore = _mScore1;
                    else { score += "-"; tempScore = _mScore2; }
                    switch (tempScore)
                    {
                        case 0:
                            score += "Love";
                            break;
                        case 1:
                            score += "Fifteen";
                            break;
                        case 2:
                            score += "Thirty";
                            break;
                        case 3:
                            score += "Forty";
                            break;
                    }
                }
            }
            return score;
        }

        private string GetEndGameScore()
        {
            string score;
            var minusResult = _mScore1 - _mScore2;
            if (minusResult == 1) score = "Advantage player1";
            else if (minusResult == -1) score = "Advantage player2";
            else if (minusResult >= 2) score = "Win for player1";
            else score = "Win for player2";
            return score;
        }

        private bool IsEndGame()
        {
            return _mScore1 >= 4 || _mScore2 >= 4;
        }

        private string GetEqualScore()
        {
            string score;
            switch (_mScore1)
            {
                case 0:
                    score = "Love-All";
                    break;
                case 1:
                    score = "Fifteen-All";
                    break;
                case 2:
                    score = "Thirty-All";
                    break;
                default:
                    score = "Deuce";
                    break;

            }

            return score;
        }

        private bool IsScoreEqual()
        {
            return _mScore1 == _mScore2;
        }
    }
}

