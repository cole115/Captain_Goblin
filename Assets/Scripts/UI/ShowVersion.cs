using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShowVersion : MonoBehaviour
{
    private void Awake()
    {
        TextMeshProUGUI versionText = GetComponent<TextMeshProUGUI>();
        versionText.text = "Ver." + Application.version;
    }
    
}
