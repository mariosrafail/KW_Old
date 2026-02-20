using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class changeRoom : MonoBehaviour
{
    void changeroomm()
    {
        SceneManager.LoadScene("Lobby", LoadSceneMode.Single);
    }
}
