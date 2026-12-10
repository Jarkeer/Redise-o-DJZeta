using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GetValie : MonoBehaviour
{
    [SerializeField] private Slider slider;

    [SerializeField] private TextMeshProUGUI text;

    void Update()
    {
        text.text = ((slider.value + 80).ToString("F0") + "%");
    }
}
