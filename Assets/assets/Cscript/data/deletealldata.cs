using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class deletealldata : MonoBehaviour
{
    public void DeleteAllData()
    {
        PlayerPrefs.DeleteAll();
    }
}
