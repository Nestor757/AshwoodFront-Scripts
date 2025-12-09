using UnityEngine;
using System.Collections.Generic;

public class SaveManager : MonoBehaviour
{
    public ISavible[] savibleObjects;

    private void Awake()
    {
        savibleObjects = GetComponentsInChildren<ISavible>();
        print(savibleObjects.Length);
        LoadAll();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Y))
        {
            SaveAll();
        }
    }

    private void SaveAll()
    {
        foreach (ISavible savible in savibleObjects)
        {
            savible.Save();
        }   
    }

    private void LoadAll()
    {
        foreach (ISavible savible in savibleObjects)
        {
            savible.Load();
        }
    }

    public T GetSaver<T>() where T : MonoBehaviour, ISavible
    {
        foreach (ISavible savible in savibleObjects)
        {
            if (savible is T saver)
            {
                return saver;
            }
        }

        return default;
    }

  

}

