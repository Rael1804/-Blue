using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine.SceneManagement;

public class SaveManager
{
    public static void SavePlayerData(IsraelMovement player)
    {
        SaveData save = new SaveData(player, SceneManager.GetActiveScene().buildIndex);
        string dataPath = Application.persistentDataPath + "/DataGame.save";
        FileStream filestream = new FileStream(dataPath, FileMode.Create);
        BinaryFormatter binaryFormatter = new BinaryFormatter();
        binaryFormatter.Serialize(filestream, save);
        filestream.Close();
    }

    public static SaveData LoadData()
    {
        string dataPath = Application.persistentDataPath + "/DataGame.save";
        if (File.Exists(dataPath))
        {
            FileStream filestream = new FileStream(dataPath, FileMode.Open);
            BinaryFormatter binaryFormatter = new BinaryFormatter();
            SaveData save = (SaveData) binaryFormatter.Deserialize(filestream);
            filestream.Close();
            return save;
        }
        else
        {
            return null;
        }
    }

    public static void DeleteSave()
    {
        string filePath = Application.persistentDataPath + "/DataGame.save";
        if (File.Exists(filePath))
        {
            // Borrar el archivo
            File.Delete(filePath);
            Debug.Log("Archivo de guardado eliminado correctamente.");
        }
    }


    public static void SavePuntuacionData(string nombre, float tiempo)
    {
        Debug.Log("nombre: " + nombre);
        Debug.Log("tiempo: " + tiempo);
        Debug.Log("escena: " + SceneManager.GetActiveScene().name);
        SavePuntuacion save = new SavePuntuacion(nombre, tiempo, SceneManager.GetActiveScene().buildIndex);
        string dataPath = Application.persistentDataPath + "/Puntuaciones.save";
        FileStream filestream = new FileStream(dataPath, FileMode.Create);
        BinaryFormatter binaryFormatter = new BinaryFormatter();
        binaryFormatter.Serialize(filestream, save);
        filestream.Close();
    }

    public static SavePuntuacion LoadDataPuntuacion()
    {
        string dataPath = Application.persistentDataPath + "/Puntuaciones.save";
        Debug.Log(dataPath);
        if (File.Exists(dataPath))
        {
            FileStream filestream = new FileStream(dataPath, FileMode.Open);
            BinaryFormatter binaryFormatter = new BinaryFormatter();
            SavePuntuacion save = (SavePuntuacion)binaryFormatter.Deserialize(filestream);
            filestream.Close();
            return save;
        }
        else
        {
            return null;
        }
    }
}
