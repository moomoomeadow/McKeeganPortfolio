using UnityEngine;

public class smallMushroom : MonoBehaviour
{

    public void makeSmall()
    {
        transform.localScale = new Vector3(transform.localScale.x/2, transform.localScale.y/2, transform.localScale.z/2);
    }
}
