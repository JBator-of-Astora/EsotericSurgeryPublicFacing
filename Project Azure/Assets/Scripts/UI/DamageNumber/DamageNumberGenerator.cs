using UnityEngine;
using DamageNumberTypes;

public class DamageNumberGenerator : MonoBehaviour
{
    
    public GameObject damageNumberExample;

    public int widthField;
    public int heightField;

    public bool enemy;

    public void SpawnDamageNumber(int damage, DamageNumberType type) {

        GameObject newNumber = GameObject.Instantiate(damageNumberExample, gameObject.transform);

        // Because enemies will have backwards x values, so they face player team, which will be inherited here

        if (enemy) {

            newNumber.transform.localScale = new Vector3(-1, 1, 1);
        }

        newNumber.GetComponent<DamageNumber>().SetText(damage, type);

        // +1 because max is exclusive
        int xPos = Random.Range((-1) * widthField / 2, widthField / 2 + 1);
        int yPos = Random.Range((-1) * heightField / 2, heightField / 2 + 1);

        newNumber.transform.position += new Vector3(xPos, yPos, 0);
    }
}