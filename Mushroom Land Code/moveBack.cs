using UnityEngine;

public class moveBack : MonoBehaviour
{
    public void OnTriggerEnter(Collider other)
    {
        Vector3 pos = new Vector3(other.transform.position.x + 5, other.transform.position.y, other.transform.position.z);
        other.transform.position = pos;
    }
}
