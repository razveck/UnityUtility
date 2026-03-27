//Author: João Azuaga

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace razveck.UnityUtility {
	public class EventAfterDelay : MonoBehaviour {

		public float Delay;
		public bool IgnoreTimescale;
		public UnityEvent OnInvoke;

		// Use this for initialization
		private IEnumerator Start() {
			if(IgnoreTimescale)
				yield return new WaitForSecondsRealtime(Delay);
			else
				yield return new WaitForSeconds(Delay);
			OnInvoke?.Invoke();
		}
	}
}
