using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Keyboard_Manager : MonoBehaviour
{
    public Key [] keys;
    // Start is called before the first frame update
    void Start()
    {
        keys = GameObject.FindObjectsOfType <Key>();
        //destruir una tecla al azar cuando le de play en unity
        int randomIndex = Random.Range(0, keys.Length);
    Destroy(keys[randomIndex].gameObject);
    keys = GameObject.FindObjectsOfType <Key>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
