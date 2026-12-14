using UnityEngine;

public class bigMushroom : MonoBehaviour
{
    public void makeBig()
    {
        transform.localScale = new Vector3(transform.localScale.x * 2, transform.localScale.y * 2, transform.localScale.z * 2);
    }
}
