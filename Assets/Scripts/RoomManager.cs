using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public static RoomManager Instance;

    public string currentRoomCode = "";

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    public string GenerateRoomCode()
    {
        currentRoomCode = Random.Range(10000, 99999).ToString();
        return currentRoomCode;
    }

    public bool CheckRoomCode(string input)
    {
        return input == currentRoomCode;
    }
}
