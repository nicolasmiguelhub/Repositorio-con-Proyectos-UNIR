using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public GameObject panel;
    public GameObject inventorySlot;
    public Image detailedIcon;
    public TMP_Text detailedText;

    private List<Collectible> taken = new List<Collectible>();
    private bool activated;

    private void Start()
    {
        if (panel != null)
            panel.SetActive(false);

        activated = false;
        LimpiarDetalle();
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("i"))
        {
            activated = !activated;
            panel.SetActive(activated);
            Time.timeScale = activated ? 0f : 1f;
        }
    }

    private void LimpiarDetalle()
    {
        if (detailedIcon != null)
        {
            detailedIcon.sprite = null;
            detailedIcon.enabled = false;
        }
        if (detailedText != null)
        {
            detailedText.text = "";
        }
    }

    public void Add(Collectible item)
    {
        if (item == null || inventorySlot == null)
            return;

        Transform parent = inventorySlot.transform.parent;
        if (parent == null)
            return;

        taken.Add(item);

        GameObject slot = Instantiate(inventorySlot, parent);
        slot.SetActive(true);

        slot.transform.localScale = Vector3.one;

        Image slotIcon = slot.GetComponentInChildren<Image>();
        if (slotIcon != null)
        {
            slotIcon.sprite = item.icon;
            slotIcon.enabled = item.icon != null;
        }

        Button btn = slot.GetComponent<Button>();
        if (btn != null)
        {
            string title = item.name; 
            string desc = item.description;
            Sprite icon = item.icon;

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
            {
                if (detailedIcon != null)
                {
                    detailedIcon.sprite = icon;
                    detailedIcon.enabled = icon != null;
                }

                if (detailedText != null)
                    detailedText.text = title + "\n\n" + desc;
            });
        }
    }
}
