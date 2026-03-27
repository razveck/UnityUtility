//Author: João Azuaga

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace razveck.UnityUtility {
	public class WorldToScreenTracker : MonoBehaviour {

		private RectTransform _rect;

		public Camera Cam;
		public Transform TrackedObject;
		public Vector3 WorldOffset;
		public Vector3 ScreenOffset;
		public Canvas Canvas;

		// Use this for initialization
		private void Start() {
			_rect = transform as RectTransform;
		}

		// Update is called once per frame
		private void Update() {
			_rect.anchoredPosition = (Cam.WorldToScreenPoint(TrackedObject.position + WorldOffset) + ScreenOffset) / Canvas.scaleFactor;
		}
	}
}
