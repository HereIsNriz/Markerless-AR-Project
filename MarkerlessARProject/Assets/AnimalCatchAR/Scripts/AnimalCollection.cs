using System.Collections.Generic;
using UnityEngine;

public static class AnimalCollection
{
    private const string CaughtPrefix = "AnimalCaught_";

    private static readonly string[] AllAnimalIds =
    {
        "beaver",
        "bee",
        "bunny",
        "cat",
        "caterpillar",
        "chick",
        "cow",
        "crab",
        "deer",
        "dog",
        "elephant",
        "fish",
        "fox",
        "giraffe",
        "hog",
        "koala",
        "lion",
        "monkey",
        "panda",
        "parrot",
        "penguin",
        "pig",
        "polar",
        "tiger"
    };
    public static bool IsCaught(string animalId)
    {
        if (string.IsNullOrEmpty(animalId))
            return false;

        return PlayerPrefs.GetInt(CaughtPrefix + animalId, 0) == 1;
    }

    public static bool CatchAnimal(string animalId)
    {
        if (string.IsNullOrEmpty(animalId) || IsCaught(animalId))
            return false;

        PlayerPrefs.SetInt(CaughtPrefix + animalId, 1);
        PlayerPrefs.Save();

        return true;
    }
    public static List<string> GetCaughtAnimalIds()
    {
        List<string> caughtAnimals = new List<string>();

        foreach (string animalId in AllAnimalIds)
        {
            if (IsCaught(animalId))
            {
                caughtAnimals.Add(animalId);
            }
        }

        return caughtAnimals;
    }
}