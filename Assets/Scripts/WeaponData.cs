using UnityEngine;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Scriptable Objects/WeaponData")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public GameObject helldPrefab;
    public float damage = 10f;
    public float range = 50f;
    public float fireRate = 4f;
}
