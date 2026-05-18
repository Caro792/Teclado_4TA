using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown() {
    Debug.Log("Click");
    transform.Translate(0,0,-1);
}

void OnMouseUp() {
    transform.Translate(0, 0, 1);
}
}