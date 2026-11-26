using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public partial class SettingPanel
{
   private Image _image1;
   private RectTransform _gameObject111;
   private Image _image2;
   private Image _image3;
   private Image _image4;
   private Image _image5;
   private Toggle _toggle1;
   private Toggle _toggle3;
   private RectTransform _gameObject1;
   private Toggle _toggle2;
   private Slider _slider1;
   private ScrollRect _scrollView1111;
   private Slider _slider2;
   private void Awake()
   {
        _ = this.GetComponent<SettingPanel>() ?? this.gameObject.AddComponent<SettingPanel>();
        _AutoBindComponents();
        NewAwake();
   }
   private void _AutoBindComponents()
   {
       _image1 = this.transform.Find("Root/Image (1)").GetComponent<Image>();
       _gameObject111 = this.transform.Find("Root/GameObject111").GetComponent<RectTransform>();
       _image2 = this.transform.Find("Root/GameObject111/Image (2)").GetComponent<Image>();
       _image3 = this.transform.Find("Root/GameObject111/Image (3)").GetComponent<Image>();
       _image4 = this.transform.Find("Root/GameObject111/Image (4)").GetComponent<Image>();
       _image5 = this.transform.Find("Root/Image (5)").GetComponent<Image>();
       _toggle1 = this.transform.Find("Root/Toggle (1)").GetComponent<Toggle>();
       _toggle3 = this.transform.Find("Root/Toggle (3)").GetComponent<Toggle>();
       _gameObject1 = this.transform.Find("Root/GameObject (1)").GetComponent<RectTransform>();
       _toggle2 = this.transform.Find("Root/GameObject (1)/Toggle (2)").GetComponent<Toggle>();
       _slider1 = this.transform.Find("Root/GameObject (1)/Slider (1)").GetComponent<Slider>();
       _scrollView1111 = this.transform.Find("Root/GameObject (1)/ScrollView1111").GetComponent<ScrollRect>();
       _slider2 = this.transform.Find("Root/Slider (2)").GetComponent<Slider>();
   }
}
