using System;


enum Grade
{
    A, B, C, D, F
}

class Program
{
    static void Main()
    {
        
        int[] scores = new int[5];

        
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Enter score for student {i + 1}: ");
            scores[i] = int.Parse(Console.ReadLine());
        }
        
        Console.WriteLine("\n---Report---");
        for (int i = 0; i < 5; i++)
        {
           
            Grade studentGrade = GetGrade(scores[i]);
            Console.WriteLine($"Student {i + 1}: Score = {scores[i]}, Grade = {studentGrade}");
        }

       
        double average = CalculateAverage(scores);
        GetMinMax(scores, out int minScore, out int maxScore);

        Console.WriteLine("\n");
        Console.WriteLine($"Average Score: {average:F1}"); 
        Console.WriteLine($"Minimum Score: {minScore}");
        Console.WriteLine($"Maximum Score: {maxScore}");
    }

   
    static Grade GetGrade(int score)
    {
        if (score >= 90) return Grade.A;
        if (score >= 80) return Grade.B;
        if (score >= 70) return Grade.C;
        if (score >= 60) return Grade.D;
        return Grade.F;
    }

   
    static double CalculateAverage(int[] scores)
    {
        int sum = 0;
        foreach (int s in scores) sum += s;
        return (double)sum / scores.Length;
    }

    
    static void GetMinMax(int[] scores, out int min, out int max)
    {
        min = scores[0];
        max = scores[0];
        foreach (int s in scores)
        {
            if (s < min) min = s;
            if (s > max) max = s;
        }
    }
}