
using System.IO;
using UnityEngine;

public class CharacterHandler : MonoBehaviour
{
    [SerializeField] MeshRenderer fakePlayerMR;

    string path;

    private void Start()
    {
        path = Application.persistentDataPath + "/playerDataFile.json";

        PlayerData data = LoadFromJson();

        if (data != null)
        {
            ChangeCharacter(data.selectedCharacter);
        }
    }

    public void ChangeCharacter(Character character)
    {
        fakePlayerMR.material = character.characterSkin;
        GameManager.Singleton.selectedCharacter = character;
        SaveToJson();
    }

    void SaveToJson()
    {
        PlayerData data = new PlayerData();
        data.selectedCharacter = GameManager.Singleton.selectedCharacter;

        string json = JsonUtility.ToJson(data, false);
        File.WriteAllText(path, json);
    }

    PlayerData LoadFromJson()
    {
        if (!File.Exists(path))
        {
            Debug.Log("Save file doesn't exist yet!");
            return null;
        }

        string json = File.ReadAllText(path);
        PlayerData data = JsonUtility.FromJson<PlayerData>(json);

        return data;
    }
}

