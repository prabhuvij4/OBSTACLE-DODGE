using UnityEngine;
using UnityEngine.UIElements;

public class spinning : MonoBehaviour
{
    [SerializeField] float X = 0f;
    [SerializeField] float Y = 0f;
    [SerializeField] float Z = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(X, Y, Z);
            
        }
    }

