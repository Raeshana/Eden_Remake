using UnityEngine;

public class NoRotate : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var newRotation = Quaternion.identity;
        gameObject.transform.rotation = newRotation;
    }
}
