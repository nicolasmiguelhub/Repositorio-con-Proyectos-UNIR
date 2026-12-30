using System;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public string name;
    [TextArea] public string description;
    public Sprite icon;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        Inventory inventory = FindAnyObjectByType<Inventory>();

        if (inventory !=null)
        {
            inventory.Add(this);
        }
        Destroy(gameObject);
    }
}
