using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AnimalCollectionUI : MonoBehaviour
{
    [Header("Collection UI References")]
    [SerializeField] private Transform animalContent;
    [SerializeField] private GameObject animalItemPrefab;
    [SerializeField] private TMP_Text emptyCollectionText;

    private void Start()
    {
        RefreshCollection();
    }
    public void RefreshCollection()
    {
        // Remove previously generated entries
        foreach (Transform child in animalContent)
        {
            Destroy(child.gameObject);
        }

        // Get all collected animal IDs
        List<string> caughtAnimals = AnimalCollection.GetCaughtAnimalIds();

        // Show empty message if collection is empty
        bool isEmpty = caughtAnimals.Count == 0;

        emptyCollectionText.gameObject.SetActive(isEmpty);

        if (isEmpty)
            return;

        // Generate an entry for every collected animal
        foreach (string animalId in caughtAnimals)
        {
            GameObject newItem = Instantiate(animalItemPrefab, animalContent);

            TMP_Text animalName = newItem.GetComponentInChildren<TMP_Text>(true);

            if (animalName != null)
            {
                animalName.text = char.ToUpper(animalId[0]) + animalId.Substring(1);
            }
            else
            {
                Debug.LogWarning("AnimalName TextMeshPro component not found!");
            }
        }
    }
}