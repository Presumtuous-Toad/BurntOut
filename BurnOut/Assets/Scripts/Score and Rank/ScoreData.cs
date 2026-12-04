using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public static class ScoreData
{
    static int currentLevel = 0;
    private static float startTime;
    private static int healthRemaining = 0;
    private static float waterShot = 0;

    public static void resetScores(int currentLevel)
    {
        startTime = 0;
        healthRemaining = 0;
        waterShot = 0;
    }

    public static void incrementWater(float water)
    {
        waterShot += water;
    }

    public static void getStartTime()
    {
        startTime = Time.time;
    }

    public static void getHealth(int health)
    {
        healthRemaining = health;
    }

    //assumes target level time is under 2 mins and over 4 mins grants no points
    public static string calculateRank()
    {

        int totalPoints = 0;
        float elapsedTime = getElapsedTimeFloat();
        //determine points from time
        totalPoints += calculatePoints(elapsedTime, 100, 240f, 120f);
        //determine points from water used
        totalPoints += calculatePoints(waterShot, 100, 90f, 55f );
        //determine points from player health reamining
        totalPoints += healthRemaining;

        switch (totalPoints)
        {
            case >= 270 and <= 300:
                return "S";
            case >= 250 and < 270:
                return "A";
            case >= 200 and < 250:
                return "B";
            case >= 100 and < 200:
                return "C";
            case < 100 and >= 0:
                return "D";
            default:
                return "INVALID GRADE";
        }
    }

    public static string toString()
    {
        return "Time: " + getElapsedTime().ToString(@"mm\:ss") + "\n\nWater Used: " + waterShot.ToString("F2") + " gallons" + "\n\nHealth Remaining: " + healthRemaining + " hp";
    }

    private static TimeSpan getElapsedTime()
    {
        float seconds = Time.time - startTime;
        return TimeSpan.FromSeconds(MathF.Max(seconds, 0));

    }
    private static float getElapsedTimeFloat()
    {
        return Time.time - startTime;
       
    }

    private static int calculatePoints(float actualValue, int maxPoints, float maxValue, float minValue)
    {
        return Mathf.RoundToInt(maxPoints * Mathf.InverseLerp(maxValue, minValue, actualValue));
    }


}
