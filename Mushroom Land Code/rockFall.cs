using TMPro;
using UnityEngine;

public class rockFall : MonoBehaviour
{
    [SerializeField] private GameObject rockFallPrefab;
    [SerializeField] private TextMeshProUGUI rockFallText;

    public void Awake()
    {
        rockFallText.gameObject.SetActive(false);
    }

    public void OnTriggerEnter(Collider other)
    {
        rockFallPrefab = Instantiate(rockFallPrefab, new Vector3(Random.Range(289, 300), Random.Range(10, 20), Random.Range(653, 670)), Quaternion.identity);
        rockFallText.gameObject.SetActive(true);
    }
}
