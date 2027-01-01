public class NoteJudge
{
    public const double HitWindowMs = 165.0;
    public bool FullCombo {get ; private set;} = true;
    public int TotalScore {get ; private set;}
    public int NotesJudged {get ; private set;}
    
    public string JudgeHit(double errorMs)
    {
        // ignore whether the hit was early or late
        errorMs = System.Math.Abs(errorMs);

        // var to store the grade name
        string Grade;

        // check if the hit was within 45ms
        if (errorMs <= 45)
        {
            Grade = "Sick!";
            TotalScore += 350;      // add 350 points
        }

        // check if the hit was within 90ms
        else if (errorMs <= 90)
        {
            Grade = "Good!";
            TotalScore += 200;      // add 200 points
        }

        // check if the hit was within 135ms
        else if (errorMs <= 135)
        {
            Grade = "Bad!";
            TotalScore += 100;      // add 100 points
        }

        // check if the hit was within 165ms
        else if (errorMs <= HitWindowMs)
        {
            Grade = "Poor!";
            TotalScore -= 50;      // subtract 50 points
        }

        // if the hit was more than 165ms
        else
        {
            return JudgeMiss();
        }

        // increase the # of judged notes by 1
        NotesJudged++;

        // return grade name
        return Grade;
    }

    public string JudgeMiss()
    {
        // subtract 100 points for missing a note
        TotalScore -= 100;
        // a miss breaks the full combo
        FullCombo = false;  
        // increase the # of judged notes by 1
        NotesJudged++;
        // return the grade name
        return "Miss";   
    }
}